// Builds a puzzle box, checks it, test-slices it, and saves its STL files and a picture. Works offline.
//   npx tsx scripts/make-puzzle-box.ts --name fox --to FOLDER --moves "left 60, pull 20, right 120, pull" --dead-ends "after 2 left 40"
// Options: --diameter 40, --height 70 (inside, mm), --gap 0.7, --fit-test, --replace (overwrite files of the same name)
import { spawn } from "node:child_process";
import { copyFileSync, existsSync, mkdtempSync, readFileSync, readdirSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { parseArgs } from "node:util";
import { build } from "./build.ts";

const root = dirname(dirname(fileURLToPath(import.meta.url)));
const { values: o } = parseArgs({
    options: {
        name: { type: "string", default: "" }, to: { type: "string", default: "" }, moves: { type: "string", default: "" },
        "dead-ends": { type: "string", default: "" }, diameter: { type: "string", default: "40" }, height: { type: "string", default: "70" },
        gap: { type: "string", default: "0.7" }, "fit-test": { type: "boolean", default: false }, replace: { type: "boolean", default: false },
    },
});
const work = mkdtempSync(join(tmpdir(), "puzzle-box-"));
process.on("exit", () => rmSync(work, { recursive: true, force: true }));
const stop = (message: string): never => { console.error(`\nSTOPPED: ${message}`); process.exit(1); };
const number = (key: "diameter" | "height" | "gap", least: number, most: number) => {
    const value = Number(o[key]);
    return value >= least && value <= most ? value : stop(`--${key} must be from ${least} to ${most} mm`);
};

if (!/^[a-z0-9-]+$/.test(o.name)) stop("--name needs lowercase letters, numbers and dashes, such as fox-box");
if (!o.to || !existsSync(o.to)) stop("--to must be a folder that exists");
if (!o["fit-test"] && !o.moves) stop("--moves is missing");
const fitTest = o["fit-test"];
const [moves, deadEnds] = fitTest ? ["left 45, pull", ""] : [o.moves, o["dead-ends"]];
const box = { fitTest, moves, deadEnds, diameter: number("diameter", 15, 200), height: number("height", 15, 300), gap: number("gap", 0.05, 0.9) };
const folder = resolve(o.to);
const base = `puzzle-box-${o.name}`;
const files = [`${base}-tube.stl`, `${base}-lid.stl`, `${base}.png`];
const taken = files.filter((file) => existsSync(join(folder, file)));
if (taken.length && !o.replace) stop(`${taken.join(" and ")} already in ${folder}. Use another --name, or --replace if the user agrees`);

function run(command: string, args: string[], cwd = root): Promise<{ code: number | null; text: string }> {
    return new Promise((done) => {
        const child = spawn(command, args, { cwd, timeout: 150_000 });
        let text = "";
        child.stdout.on("data", (d) => (text += d));
        child.stderr.on("data", (d) => (text += d));
        child.on("error", (e) => done({ code: 1, text: String(e) }));
        child.on("close", (code) => done({ code, text }));
    });
}

let closed = "", print = "";
try {
    closed = await build(box, "CLOSED", work, "closed");
    print = await build(box, "PRINT", work, base, true);
} catch (error) {
    stop((error as Error).message);
}
const tsx = join(root, "node_modules/.bin/tsx");
const stls = files.slice(0, 2).map((file) => join(work, file));
const [slide, stl] = await Promise.all([
    run(tsx, ["scripts/check-slide.ts", closed, moves, deadEnds]),
    run(tsx, ["scripts/to-stl.ts", print, ...stls]),
]);
console.log(`${slide.text}\n${stl.text}`);
if (slide.code !== 0 || stl.code !== 0) stop("a check failed, so no files were delivered");

const orca = "/Applications/OrcaSlicer.app/Contents/MacOS/OrcaSlicer";
if (existsSync(orca)) {
    const p = (part: string) => join(root, `orcaslicer/test-slice-${part}.json`);
    // A settings folder of its own, so the user's OrcaSlicer isn't touched.
    const sliced = await run(orca, ["--datadir", join(work, "orca"), "--load-settings", `${p("printer")};${p("process")}`,
        "--load-filaments", p("pla"), "--arrange", "1", "--slice", "0", "--outputdir", work, ...stls], work); // it leaves a log where it runs
    const gcode = readdirSync(work).find((file) => file.endsWith(".gcode"));
    const text = gcode ? readFileSync(join(work, gcode), "utf8") : "";
    const find = (label: string) => text.match(new RegExp(`^; ${label} = (.+)$`, "m"))?.[1];
    if (gcode) console.log(`Test slice: about ${find("estimated printing time \\(normal mode\\)")}, ${find("total filament used \\[g\\]")} g, both parts together, no brim`);
    else console.log(`TEST SLICE FAILED (exit ${sliced.code}), so the print time is unknown. ${sliced.text.slice(-500)}`);
} else console.log("Not test-sliced, as OrcaSlicer isn't in Applications: the slicer will show the print time");

// Closing is opening backwards, with the last pull becoming a push all the way in from the rim.
const opposite: Record<string, string> = { left: "right", right: "left", pull: "push", push: "pull" };
const list = moves.toLowerCase().split(",").map((move) => move.trim().split(/\s+/) as [string, string?]);
const unit = (word: string, amount?: string) => (amount ? `${word} ${amount}${word === "left" || word === "right" ? "°" : " mm"}` : word);
console.log(`\nOpen:  ${list.map(([w, a]) => unit(w, a)).join(", ")} off`);
console.log(`Close: pin in the rim slot, ${list.reverse().map(([w, a], i) => (i ? unit(opposite[w]!, a) : "push down until it stops")).join(", ")}`);
for (const file of files) copyFileSync(join(work, file), join(folder, file));
console.log(`\nSaved in ${folder}:\n  ${files.join("\n  ")}`);
