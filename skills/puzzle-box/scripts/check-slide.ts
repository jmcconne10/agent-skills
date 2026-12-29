// Slides a puzzle box's lid along its path and measures the space around the pin, from its STEP file in the closed view. make-puzzle-box.ts runs this.
// Also tries every position the lid can reach, to find shortcuts. Dead ends go in a third argument, as in the feature.
//   npx tsx scripts/check-slide.ts CLOSED.step "left 60, pull 20, right 120, push 10, right 60, pull"
import { readFileSync } from "node:fs";
import * as brepkit from "brepkit-wasm";

type P = [number, number, number];
const [file, moves, deadEnds = ""] = process.argv.slice(2) as [string, string, string?];
const kernel = new brepkit.BrepKernel();
const solids = [...kernel.importStep(readFileSync(file))];

const meshes = solids.map((solid) => {
    const mesh = kernel.tessellateSolid(solid, 0.02, 0.05);
    const [p, idx] = [mesh.positions, mesh.indices];
    const at = (i: number): P => [p[i * 3]!, p[i * 3 + 1]!, p[i * 3 + 2]!];
    return Array.from({ length: idx.length / 3 }, (_, i): [P, P, P] => [at(idx[i * 3]!), at(idx[i * 3 + 1]!), at(idx[i * 3 + 2]!)]);
});
const radii = (mesh: [P, P, P][]) => mesh.flat().map((q) => Math.hypot(q[0], q[1]));
const smallest = (values: number[]) => values.reduce((a, b) => Math.min(a, b), Infinity);
const largest = (values: number[]) => values.reduce((a, b) => Math.max(a, b), -Infinity);
// The tube reaches down to the bottom of the box; the lid doesn't.
const [tube, lid] = meshes.sort((a, b) => smallest(a.flat().map((q) => q[2])) - smallest(b.flat().map((q) => q[2]))) as [[P, P, P][], [P, P, P][]];

// The lid's points nearer the center than its inside wall, below its top, are the pin's.
const top = largest(lid.flat().map((q) => q[2]));
const outer = largest(radii(lid));
const inside = outer - 2.4;
const mix = (a: P, b: P, c: P, u: number, v: number): P => [0, 1, 2].map((k) => a[k]! + (b[k]! - a[k]!) * u + (c[k]! - a[k]!) * v) as P;
// One point per 0.2 mm is plenty: the mesh itself is much finer than that where the pin curves.
const kept = new Map<string, P>();
for (const [a, b, c] of lid) {
    if ([a, b, c].some((q) => q[2] > top - 3)) continue;
    const n = 6;
    for (let i = 0; i <= n; i++)
        for (let j = 0; i + j <= n; j++) {
            const q = mix(a, b, c, i / n, j / n);
            if (Math.hypot(q[0], q[1]) < inside - 0.05) kept.set(q.map((x) => Math.round(x / 0.2)).join(), q);
        }
}
const pin = [...kept.values()];
const middle = (smallest(pin.map((q) => q[2])) + largest(pin.map((q) => q[2]))) / 2;
const tubeTop = largest(tube.flat().map((q) => q[2]));
const tubeRadius = largest(tube.flat().filter((q) => q[2] > 9).map((q) => Math.hypot(q[0], q[1])));
/** The twist that moves the pin this many mm around the tube, so checks mean the same at any diameter. */
const twist = (mm: number) => (mm / tubeRadius) * (180 / Math.PI);

const sub = (a: P, b: P): P => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
const dot = (a: P, b: P) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const cross = (a: P, b: P): P => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const RAY: P = [0.5773, 0.2113, 0.7887];

function crosses(q: P, [a, b, c]: [P, P, P]): boolean {
    const [e1, e2] = [sub(b, a), sub(c, a)];
    const h = cross(RAY, e2);
    const det = dot(e1, h);
    if (Math.abs(det) < 1e-12) return false;
    const s = sub(q, a);
    const u = dot(s, h) / det;
    const k = cross(s, e1);
    const v = dot(RAY, k) / det;
    return u >= 0 && v >= 0 && u + v <= 1 && dot(e2, k) / det > 0;
}
function toSegment(q: P, a: P, b: P): number {
    const e = sub(b, a);
    const t = Math.max(0, Math.min(1, dot(sub(q, a), e) / (dot(e, e) || 1)));
    const d = sub(q, [a[0] + e[0] * t, a[1] + e[1] * t, a[2] + e[2] * t]);
    return Math.hypot(...d);
}
function distance(q: P, [a, b, c]: [P, P, P]): number {
    const n = cross(sub(b, a), sub(c, a));
    const area = dot(n, n);
    if (area > 1e-18) {
        const w = sub(q, a);
        const v = dot(cross(w, sub(c, a)), n) / area;
        const u = dot(cross(sub(b, a), w), n) / area;
        if (u >= 0 && v >= 0 && u + v <= 1) return Math.abs(dot(w, n)) / Math.sqrt(area);
    }
    return Math.min(toSegment(q, a, b), toSegment(q, b, c), toSegment(q, c, a));
}

/** The least space around the pin with the lid turned and raised, or 0 if the pin is in the tube's wall. */
function space(degrees: number, rise: number): number {
    const [cos, sin] = [Math.cos((degrees * Math.PI) / 180), Math.sin((degrees * Math.PI) / 180)];
    const moved = pin.map(([x, y, z]): P => [x * cos - y * sin, x * sin + y * cos, z + rise]);
    const low = [0, 1, 2].map((k) => smallest(moved.map((q) => q[k]!)) - 3);
    const high = [0, 1, 2].map((k) => largest(moved.map((q) => q[k]!)) + 3);
    const near = tube.filter((t) => [0, 1, 2].every((k) => Math.max(t[0][k]!, t[1][k]!, t[2][k]!) >= low[k]! && Math.min(t[0][k]!, t[1][k]!, t[2][k]!) <= high[k]!));
    let least = 3;
    for (const q of moved) {
        if (tube.filter((t) => crosses(q, t)).length % 2) return 0;
        for (const t of near) least = Math.min(least, distance(q, t));
    }
    return least;
}

console.log(`${tube.length} tube triangles, ${pin.length} pin points, outside width ${(outer * 2).toFixed(2)} mm, pin height ${middle.toFixed(2)} mm`);
let [angle, rise, failed] = [0, 0, false];
const corners = [[0, 0]];
for (const [i, move] of moves.split(",").entries()) {
    const [word, amount] = move.trim().toLowerCase().split(/\s+/) as [string, string?];
    const size = amount === undefined ? tubeTop - middle - rise : Number(amount);
    const [turn, lift] = { left: [size, 0], right: [-size, 0], pull: [0, size], push: [0, -size] }[word]!;
    let least = Infinity;
    for (let s = 0; s <= 10; s++) least = Math.min(least, space(angle + (turn! * s) / 10, rise + (lift! * s) / 10));
    // A dead end that carries straight on is meant to go further. The shortcut check below tests where it stops.
    const carriesOn = deadEnds.toLowerCase().split(",").some((d) => d.trim().startsWith(`after ${i + 1} ${word} `));
    const past = amount === undefined || carriesOn ? undefined : space(angle + turn! + Math.sign(turn!) * twist(1.65), rise + lift! + Math.sign(lift!) * 1.5);
    [angle, rise] = [angle + turn!, rise + lift!];
    corners.push([angle, rise]);
    if (least === 0 || past) failed = true;
    console.log(`move ${i + 1} (${move.trim()}): least space ${least.toFixed(2)} mm${past === undefined ? (carriesOn ? ", then carries on into a dead end" : "") : past ? ", but it can GO TOO FAR" : ", stops at the end"}`);
}
const first = moves.trim().toLowerCase().split(/\s+/)[0];
for (const [name, a, r] of [["pull", 0, 3], ["left", twist(3), 0], ["right", -twist(3), 0]] as const) {
    if (name === first) continue;
    const blocked = space(a, r) === 0;
    if (!blocked) failed = true;
    console.log(`wrong first move, ${name}: ${blocked ? "blocked" : "NOT BLOCKED"}`);
}

// Shortcuts. The outside of the tube becomes a map of radius by angle and height, so a position is quick to test.
const [STEPS, ROW, ROWS] = [3600, 0.1, Math.round(tubeTop / 0.1)];
const map = new Float32Array(STEPS * ROWS);
for (const t of tube) {
    const q = t.map(([x, y, z]) => [(Math.atan2(y, x) * STEPS) / (2 * Math.PI), z / ROW, Math.hypot(x, y)] as P);
    for (const p of q) p[0] -= Math.round((p[0] - q[0]![0]) / STEPS) * STEPS;
    const [a, b, c] = q as [P, P, P];
    const area = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1]);
    if (Math.abs(area) < 1e-9) continue;
    for (let i = Math.ceil(Math.min(a[0], b[0], c[0])); i <= Math.max(a[0], b[0], c[0]); i++)
        for (let j = Math.max(0, Math.floor(Math.min(a[1], b[1], c[1]))); j < Math.min(ROWS, Math.max(a[1], b[1], c[1])); j++) {
            const v = ((i - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (j + 0.5 - a[1])) / area;
            const w = ((b[0] - a[0]) * (j + 0.5 - a[1]) - (i - a[0]) * (b[1] - a[1])) / area;
            if (v < -1e-6 || w < -1e-6 || v + w > 1 + 1e-6) continue;
            const k = (((i % STEPS) + STEPS) % STEPS) * ROWS + j;
            map[k] = Math.max(map[k]!, a[2] + (b[2] - a[2]) * v + (c[2] - a[2]) * w);
        }
}
const holes = map.filter((r) => r === 0).length;
if (holes) { console.log(`the map has ${holes} holes (heights ${[...new Set([...map.keys()].filter((k) => map[k] === 0).map((k) => ((k % ROWS) * ROW).toFixed(1)))].slice(0, 5).join(", ")}), so the shortcut check can't be trusted`); failed = true; }

const [TURN, LIFT] = [0.5, 0.2]; // degrees and mm between positions
const [turns, lifts] = [360 / TURN, Math.ceil((tubeTop - middle + 6) / LIFT)];
/** Every position the pin fits in, with the pin pulled away from the tube by "back" mm. */
function fits(back: number): Uint8Array {
    const points = pin.map(([x, y, z]) => [(Math.atan2(y, x) * STEPS) / (2 * Math.PI), z, Math.hypot(x, y) + back] as P);
    const free = new Uint8Array(turns * lifts);
    for (let t = 0; t < turns; t++)
        for (let l = 0; l < lifts; l++)
            free[t * lifts + l] = points.every(([a, z, r]) => {
                const j = Math.floor((z + l * LIFT) / ROW);
                return j >= ROWS || r > map[((Math.round(a + (t * TURN * STEPS) / 360) + STEPS) % STEPS) * ROWS + j]! - 0.02;
            }) ? 1 : 0;
    return free;
}
function reach(free: Uint8Array): Uint8Array {
    const seen = new Uint8Array(free.length);
    const queue = [0];
    seen[0] = 1;
    while (queue.length) {
        const n = queue.pop()!;
        const [t, l] = [Math.floor(n / lifts), n % lifts];
        for (const [dt, dl] of [[1, 0], [-1, 0], [0, 1], [0, -1]] as const) {
            if (l + dl < 0 || l + dl >= lifts) continue;
            const m = ((t + dt + turns) % turns) * lifts + l + dl;
            if (free[m] && !seen[m]) { seen[m] = 1; queue.push(m); }
        }
    }
    return seen;
}
const cell = (a: number, r: number) => (((Math.round(a / TURN) % turns) + turns) % turns) * lifts + Math.min(lifts - 1, Math.max(0, Math.round(r / LIFT)));
const opens = (seen: Uint8Array) => seen[cell(0, 1e9)] === 1;

const gap = inside - tubeRadius;
for (const [name, back] of [["lid centered", 0], [`lid pushed ${gap.toFixed(1)} mm to one side`, gap]] as const) {
    const free = fits(back);
    const seen = reach(free);
    if (!opens(seen)) { console.log(`${name}: the lid can't come off`); failed = true; continue; }
    // Wall off the middle of each move in turn. If the lid still comes off, there's a way round it.
    const skippable = corners.slice(1).flatMap(([a1, r1], i) => {
        const [a0, r0] = corners[i]!;
        const walled = free.slice();
        for (let d = -3; d <= 3; d += 0.02) walled[a0 === a1 ? cell(a0! + twist(d), (r0! + r1!) / 2) : cell((a0! + a1!) / 2, (r0! + r1!) / 2 + d)] = 0;
        return opens(reach(walled)) ? [i + 1] : [];
    });
    if (skippable.length) failed = true;
    console.log(`${name}: comes off, ${skippable.length ? `but moves ${skippable.join(", ")} CAN BE SKIPPED` : "and no move can be skipped"}`);
    for (const part of deadEnds.split(",").filter((d) => d.trim())) {
        const [, after, word, amount] = part.trim().toLowerCase().split(/\s+/) as [string, string, string, string];
        const [a, r] = corners[Number(after)] as [number, number];
        const [da, dr] = { left: [1, 0], right: [-1, 0], pull: [0, 1], push: [0, -1] }[word]!;
        const entered = seen[cell(a + da! * Number(amount), r + dr! * Number(amount))] === 1;
        const past = seen[cell(a + da! * (Number(amount) + twist(2.5)), r + dr! * (Number(amount) + 3))] === 1;
        if (!entered || past) failed = true;
        console.log(`  dead end (${part.trim()}): ${entered ? "can be entered" : "CAN'T BE ENTERED"}, ${past ? "DOESN'T STOP" : "stops"}`);
    }
}
process.exitCode = failed ? 1 : 0;
