---
name: milestone-wrap
description: Close out a milestone so the next one can start in a fresh session with nothing lost. Checks the milestone's "done when" criteria from the milestone table (MILESTONES.md by default), moves conclusions out of the conversation into files (facts, decision records, proposed instructions-file edits, the plan), marks the milestone Done in the table, writes a handoff for the next milestone, and lists what's ready to commit. Use when the user types /milestone-wrap, says a milestone is done, asks to "wrap up", or asks whether it's safe to start a new session. Not for starting or resuming a milestone; milestone-start does that.
---

# Milestone wrap

The project is built one milestone per session. When a session ends, the conversation is lost. Anything
that matters has to be in the repo before then. This skill is the checklist for that hand-off. **Don't
write or change project code here**: if something is unfinished, record it, don't fix it.

The milestone table is `MILESTONES.md` and plans live in `docs/plans/`, unless the project's instructions
file (`CLAUDE.md`, `AGENTS.md` or `GEMINI.md`) names other paths.

## 1. Find the milestone

Identify the milestone being wrapped (e.g. M1) and its plan. Read:
- the milestone's row in the table, and its detail section if it has one;
- the plan file;
- the instructions file, and any decision records (for example `docs/adr/`).

If there's no plan file, say so. The handoff in step 5 then goes in a new
`<plans folder>/YYYY-MM-DD-<milestone>-handoff.md`.

## 2. Check "done when"

Go through each "done when" criterion for the milestone and mark it **met**, **not met**, or **not
verified**. "Met" needs evidence from this session: a test run, a manual check the user reported, or
output you saw. Without that, mark it "not verified". Don't mark something met because the code exists.
Run the test command if there is one and report the result honestly.

If anything is not met, tell the user before continuing. They decide whether to finish it now or carry
it over in the handoff.

## 3. Move conclusions out of the conversation

Look back through the session for anything a fresh agent would need, and put each item in its home:

| What | Where | Rule |
|---|---|---|
| A verified external fact (how a tool or API behaves, a platform quirk) | the project's research or design notes | Include the source or how it was observed, and the date. Correct facts that turned out wrong instead of adding a contradicting one. |
| A hard-to-reverse decision made through a real trade-off | a decision record, e.g. `docs/adr/NNNN-slug.md` | Ask before creating one. |
| A change to an architecture decision or convention | the instructions file | **Show the exact edit and make it only after the user approves.** |
| Plan changes, things tried and abandoned, and why | the plan file | Brief. The "why" saves the next session from retrying a dead end. |

Leave out anything git history or the code already makes clear. If the project has none of these
files, put the item in the plan's Handoff instead of creating new docs unasked.

## 4. Update milestone status and commands

These are routine edits and don't need separate approval, but show them in your summary:
- The milestone's Status cell in the table: `Done ([plan](<path to plan>))`, but only if every "done
  when" criterion is met. Otherwise leave it `In progress` and say why. This table is what
  milestone-start reads to find the next milestone.
- The instructions file's status line, if it has one: which milestone is complete and which is next.
- The instructions file's commands (build, test, run), once they exist. Run each one, or say it wasn't
  run.

## 5. Write the handoff

Add a `## Handoff` section at the end of the plan file. If an earlier wrap left one, update it instead of
adding a second:
- **State:** one or two sentences on what works now.
- **Open issues:** "done when" items not met or not verified, known bugs, and manual checks the user
  still needs to run.
- **Deferred:** anything intentionally pushed to a later milestone, and which one.
- **Next:** the next session starts with milestone-start, which finds the next milestone from the table
  and reads this handoff. Also add a short **starter prompt** as a fallback, ready to paste into a fresh
  session: it names the milestone, the files to read first (the instructions file, the table row, this
  handoff), asks for a plan before any code, and says to work on a new branch.

If the milestone is staying `In progress`, **Next** points back to this same milestone: list what's left to
do, and have the starter prompt resume it on its existing branch and plan.

## 6. Stop

List the files changed and what's ready to commit, with a suggested commit message. **Don't commit
unless the user asks.**

End by telling the user whether it's safe to start a fresh session. It's safe only when both are true:
- everything from steps 2 and 3 is resolved or recorded in the handoff;
- `git status` is clean, or the user has seen the uncommitted files and chosen to leave them.

Otherwise say it isn't safe yet and what's missing. If only the commit is left, offer to make it.
