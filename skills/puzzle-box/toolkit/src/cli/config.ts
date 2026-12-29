/**
 * Where the evaluator finds things. Written for the puzzle-box skill, in place of the original toolkit's config.ts, which
 * reads a settings file and pulls in its editor and Onshape syncing code.
 */

import type { Files } from "../util/files.ts";
import { join } from "../util/path.ts";

export interface Config {
    root: string;
    codeDir: string;
    stdDir: string;
    studiosPath: string;
}

/** `start` is the skill's folder. */
export function loadConfig(files: Files, start: string): Config {
    const root = files.resolve(start);
    return { root, codeDir: join(root, "design"), stdDir: join(root, "toolkit/std"), studiosPath: join(root, "design/studios.json") };
}
