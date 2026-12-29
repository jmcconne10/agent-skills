// Converts a STEP file to STL, in millimeters: one file of every part, or one per part, and checks each part is watertight.
//   npx tsx scripts/to-stl.ts IN.step OUT.stl            every part in one file
//   npx tsx scripts/to-stl.ts IN.step A.stl B.stl        one file per part, in the STEP file's order
import { readFileSync, writeFileSync } from "node:fs";
import * as brepkit from "brepkit-wasm";

const [input, ...outputs] = process.argv.slice(2) as [string, ...string[]];
const kernel = new brepkit.BrepKernel();
const parts = [...kernel.importStep(readFileSync(input))].map((solid) => Buffer.from(kernel.exportStl(solid, 0.02)));
if (outputs.length !== 1 && outputs.length !== parts.length) throw new Error(`${input} has ${parts.length} parts`);

function check(stl: Buffer, name: string): void {
    const count = stl.readUInt32LE(80);
    const edges = new Map<string, number>();
    const low = [Infinity, Infinity, Infinity];
    const high = [-Infinity, -Infinity, -Infinity];
    let volume = 0;
    for (let t = 0; t < count; t++) {
        const q = [0, 1, 2].map((v) => [0, 1, 2].map((k) => stl.readFloatLE(84 + t * 50 + 12 + v * 12 + k * 4)));
        for (const p of q) p.forEach((x, k) => { low[k] = Math.min(low[k]!, x); high[k] = Math.max(high[k]!, x); });
        const keys = q.map((p) => p.map((x) => Math.round(x * 1e4)).join());
        if (new Set(keys).size < 3) continue;
        for (let e = 0; e < 3; e++) {
            const [a, b] = [keys[e]!, keys[(e + 1) % 3]!];
            const [key, sign] = a < b ? [`${a}|${b}`, 1] : [`${b}|${a}`, -1];
            edges.set(key, (edges.get(key) ?? 0) + sign);
        }
        const [a, b, c] = q as [number[], number[], number[]];
        volume += (a[0]! * (b[1]! * c[2]! - b[2]! * c[1]!) + a[1]! * (b[2]! * c[0]! - b[0]! * c[2]!) + a[2]! * (b[0]! * c[1]! - b[1]! * c[0]!)) / 6;
    }
    const open = [...edges.values()].filter((n) => n !== 0).length;
    console.log(`${name}: ${count} triangles, ${high.map((h, k) => (h - low[k]!).toFixed(1)).join(" x ")} mm, bottom at ${low[2]!.toFixed(3)}, ${(volume / 1000).toFixed(2)} cm^3, ${open} open edges`);
    if (open) process.exitCode = 1;
}
parts.forEach((part, i) => check(part, `part ${i + 1}`));

if (outputs.length === 1) {
    const all = Buffer.concat([Buffer.alloc(84), ...parts.map((part) => part.subarray(84))]);
    all.writeUInt32LE((all.length - 84) / 50, 80);
    writeFileSync(outputs[0]!, all);
} else outputs.forEach((output, i) => writeFileSync(output, parts[i]!));
