// Builds the puzzle box with the offline FeatureScript toolkit and writes a STEP file and a picture.
import { writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { meshPart } from "../toolkit/src/cli/part-mesh.ts";
import { stepFile } from "../toolkit/src/cli/part-step.ts";
import { png, render } from "../toolkit/src/cli/raster.ts";
import { buildFeature } from "../toolkit/src/eval/build-part.ts";
import { loadGeometryKernel } from "../toolkit/src/eval/geometry-node.ts";
import { Evaluator } from "../toolkit/src/eval/index.ts";
import { nodeFiles } from "../toolkit/src/util/node-files.ts";

export interface Box { fitTest: boolean; moves: string; deadEnds: string; height: number; diameter: number; gap: number }

const root = dirname(dirname(fileURLToPath(import.meta.url)));
let evaluator: Evaluator | undefined;

/** Writes NAME.step, and NAME.png with `picture`, into `folder`. Throws with the reason if the box can't be built. */
export async function build(box: Box, view: "CLOSED" | "PRINT", folder: string, name: string, picture = false): Promise<string> {
    await loadGeometryKernel();
    evaluator ??= new Evaluator(nodeFiles, root, { geometry: true });
    const model = buildFeature(evaluator, "puzzleBox.fs", "puzzleBox", {
        view: `PuzzleBoxView.${view}`, fitTest: String(box.fitTest), moves: JSON.stringify(box.moves), deadEnds: JSON.stringify(box.deadEnds),
        insideHeight: `${box.height} * millimeter`, insideDiameter: `${box.diameter} * millimeter`, gap: `${box.gap} * millimeter`,
    });
    writeFileSync(join(folder, `${name}.step`), stepFile(model));
    if (picture) writeFileSync(join(folder, `${name}.png`), png(render(meshPart(model), "iso", 900, 900, undefined, 1.4)));
    return join(folder, `${name}.step`);
}
