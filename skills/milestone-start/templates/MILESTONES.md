# Milestones

Each milestone is small, ends with something runnable, and is reviewed before the next one starts.
`milestone-start` reads the **Status** column to find what's next; `milestone-wrap` marks a row Done.
`Backlog` rows are never started directly.

| # | Status | Milestone | Done when |
|---|---|---|---|
| **M1** | Done ([plan](docs/plans/2026-01-05-m1-hello-world.md)) | **Hello world.** The smallest end-to-end version: one command that runs and prints something real. | `make run` prints the expected output on a clean checkout. |
| **M2** | In progress ([plan](docs/plans/2026-01-08-m2-config-file.md)) | **Config file.** Read settings from a file instead of hard-coded values. | Changing the file changes the output, and a malformed file gives a clear error instead of a crash. |
| **M3** | Not started | **Tests in CI.** Run the test suite on every push. | A failing test turns the pull request red. |
| Later | Backlog | Ideas that aren't planned yet. Move one into a numbered `Not started` row before starting it. | |
