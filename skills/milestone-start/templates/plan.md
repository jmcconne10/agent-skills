# M2: Config file

**Approved:** not yet

<!-- milestone-start replaces "not yet" with the date you approve the plan. No code before that. -->

## Goal

Read settings from a file instead of hard-coded values.

**Done when:**
- Changing the file changes the output.
- A malformed file gives a clear error instead of a crash.

## Out of scope

- Reloading the file while the program runs.

## Key decisions

- **Format:** TOML, because ... (record the reason, not just the choice).

## Files

- `src/config.*`: new, parses and validates the file.
- `src/main.*`: reads the config at startup.

## Steps

1. Write failing tests for parsing a valid file and rejecting a malformed one.
2. Implement the parser until the tests pass.
3. Wire it into startup.
4. Manual check: edit the file, run the program, see the change.

## From the M1 handoff

- (Each Open issue or Deferred item that named this milestone, and what this plan does about it.)

## Open questions

- (Asked one at a time before work starts. Move each answer into Key decisions.)

## Progress

<!-- Updated after every step, so a fresh session can resume. -->
- Step 1 done: tests added, failing as expected.
- Next: step 2.
- Deviation: (anything that differs from the plan, and why).

## Handoff

<!-- Written by milestone-wrap at the end of the milestone. -->
- **State:** what works now.
- **Open issues:** criteria not met or not verified, known bugs, manual checks still to run.
- **Deferred:** what was pushed to a later milestone, and which one.
- **Next:** start the next session with milestone-start. Starter prompt, as a fallback:
  > Start M3 (Tests in CI). Read the instructions file, the M3 row in MILESTONES.md and the Handoff in
  > docs/plans/2026-01-08-m2-config-file.md. Write a plan in docs/plans/ before any code, on a new branch.
