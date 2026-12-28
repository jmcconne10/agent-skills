---
name: tdd
description: Test-driven development, one failing test at a time (red, green), in any language. Agrees with the user where the tests go, shows a real failing test run before any implementation is written, then writes the minimum code to pass. Use when building a feature or fixing a bug test-first, or when the user says "TDD", "test first" or "red-green". Not for visual or hardware behavior that has to be checked by hand.
---

# Test-driven development

TDD is a red → green loop: write one failing test, watch it fail, write just enough code to pass it, watch
it pass. **The user sees a failing test run before any implementation code is written.**

## Project notes come first

This skill is generic. Before starting, look in the project's instructions file (`CLAUDE.md`, `AGENTS.md`
or `GEMINI.md`), and any testing notes it points to, for:
- the test framework, the test commands (whole suite and a single test), and where tests live;
- the seams already agreed, and the cases to cover at each;
- what is checked by hand instead.

Where those notes and this skill disagree, follow the notes. If there's no test command, look at how
existing tests run; if there are none, ask, and suggest recording the answer in the instructions file.

Read `GLOSSARY.md` if it exists, so test names use the project's words, and respect decision records (for
example `docs/adr/`) in the area you're touching.

## Agree on the seams

A **seam** is the public interface a test drives, so it sees behavior without reaching inside. Tests live at
seams, never against internals.

Before writing tests, list the seams you plan to test, each with one line on what it catches and what it
misses, and **get the user's agreement**. Seams already agreed in the project notes or an approved plan
don't need asking again. You can't test everything: aim at critical paths and complex logic.

## The loop

For each behavior, in order:

1. **Write one test** at an agreed seam. Name it for *what* happens ("a cancelled order is refunded"), not how.
2. **Run it and show the red run:** the exact command and the failing lines, verbatim. It must fail **on the
   assertion, for the reason you expect**. A compile error, bad import or broken fixture doesn't count: add
   the smallest stub that compiles, or fix the test, and run it again.
3. **Write the minimum implementation** that passes. Add nothing for tests you haven't written yet.
4. **Run it and show the green run**, then run the whole suite. If the full suite is slow, follow the project
   notes on when to run it.
5. Go back to step 1 for the next behavior.

Rules:

- **Work in vertical slices:** one test, its implementation, then the next test. A batch of tests written up
  front checks imagined behavior, and each cycle should learn from the last.
- **Never weaken or delete a test to get to green.** If the test itself was wrong, say so, explain why, and
  fix it as its own visible step.
- **Refactor only on green,** as a separate step after the slice, with the suite green before and after.
- **Bug fix:** reproduce the bug as a failing test first, then fix it.

## What makes a test worth keeping

It checks behavior through a public interface, reads like a specification, and survives a refactor. See
[tests.md](tests.md) for good and bad examples, and [mocking.md](mocking.md) for what to replace and how. The
examples are in TypeScript; the ideas apply in any language.

Catch these:

- **Tied to the implementation:** mocks internal collaborators, tests private methods, or checks through a
  side channel. The tell: it breaks when you refactor though behavior didn't change.
- **Tautological:** the expected value is computed the way the code computes it, so the test can't fail.
  Expected values come from an independent source: a known literal, a worked example, the spec.
- **Mock drift:** a mock does something the real dependency never would. Base it on a recorded response, or
  the dependency's docs or types. Scrub real names, paths and secrets from recordings before committing.
- **Real waiting:** the test sleeps. Inject a clock and move it forward; for truly async work, wait on the
  result with a timeout.

## What isn't test-driven

Some work has to be looked at: layout, animation, gestures, real devices. For that:
- pull any pure calculation out into a function, and test-drive that;
- for the rest, write a short manual checklist (steps and what to expect) in the plan, or in your reply if
  there's no plan. Ask the user to run it, and record the result.

---
<sub>Adapted from the `tdd` skill in [mattpocock/skills](https://github.com/mattpocock/skills) (MIT, © 2026 Matt
Pocock). `tests.md` and `mocking.md` are unmodified copies. See [LICENSE](LICENSE).</sub>
