// Runs the FeatureScript tests in puzzleBox_test.fs: npm test
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { Evaluator } from "../toolkit/src/eval/index.ts";
import { featureScriptTests, runFeatureScriptTest } from "../toolkit/src/eval/testing.ts";
import { nodeFiles } from "../toolkit/src/util/node-files.ts";

const here = dirname(fileURLToPath(import.meta.url));
const tests = new Evaluator(nodeFiles, dirname(here)).module(join(here, "puzzleBox_test.fs"));
let failed = 0;
const all = featureScriptTests(tests);
for (const { name } of all) {
    try { runFeatureScriptTest(tests, name); console.log(`ok      ${name}`); }
    catch (error) { failed++; console.log(`FAILED  ${name}: ${String(error)}`); }
}
console.log(`${all.length - failed} of ${all.length} passed`);
process.exitCode = failed || !all.length ? 1 : 0;
