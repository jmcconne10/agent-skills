---
name: milestone-start
description: Start or resume the project's next milestone in a fresh session. Reads the Status column of the milestone table (MILESTONES.md by default). If a milestone is "In progress", it works out where that milestone stands (its plan's Progress section, the branch's commits, uncommitted changes, a test run) and continues from the next step. Otherwise it picks the first "Not started" milestone, reads the previous milestone's Handoff, checks that the previous branch is merged, creates a new branch and writes a plan for approval. Offers to create the table if the project has none. Use when the user types /milestone-start, asks "what's next?", "where are we?", or wants to start or resume a milestone. Not for closing a milestone; milestone-wrap does that.
---

# Milestone start

The project is built one milestone per session, and conversations don't carry over. This skill rebuilds
the context from the repo alone.

## Where things live

- **Milestone table:** `MILESTONES.md` in the repo root, unless the project's instructions file
  (`CLAUDE.md`, `AGENTS.md` or `GEMINI.md`) names another file. Its **Status** column is the single source
  of milestone status: `Done ([plan](...))`, `In progress ([plan](...))`, `Not started`
  or `Backlog` (an idea that isn't ready to start).
- **Plans:** `docs/plans/`, unless the instructions file names another folder.
- **Approval:** each plan has an `**Approved:**` line near the top, either `not yet` or the date the user
  approved it.
- **Templates:** `templates/MILESTONES.md` and `templates/plan.md`, next to this file.
- **Test command:** the one in the instructions file. If there is none, ask the user once and suggest
  adding it there.

## 1. Find out where things stand

1. Read the milestone table. If there isn't one, go to "First run" below. If the instructions file also
   states the current milestone and the two disagree, the table wins: say so and fix the other file.
2. Run `git status`, `git branch --show-current` and `git log --oneline -10`, and list branches that
   aren't merged into the main branch (`git branch --no-merged main`, or the project's default branch).
3. Decide which case applies and **tell the user in one or two lines** before doing anything else:
   - **A milestone is In progress** → step 2 (resume).
   - **None is in progress, and at least one is Not started** → step 3 (start the first Not started one).
   - **None is in progress and none is Not started** → stop and say so. Offer to turn a Backlog item into a
     numbered `Not started` row with its own "done when". Never start a Backlog row, or an unnumbered row
     such as "Later", directly.
   - **More than one is In progress, or the table looks wrong** → stop and ask the user which is right.

### First run: no milestone table

1. Tell the user there's no table, and offer to create one at the path above. Create nothing until they agree.
2. If the folder isn't a git repo, say so and offer to run `git init`: this workflow depends on branches and
   commits.
3. Ask what they're building, then propose a few small milestones, each ending in something runnable with
   a "done when" that can be checked. Use the project's README or design docs if it has them.
4. Once they approve the list, write the table in the format of `templates/MILESTONES.md`. Its rows are
   examples: replace them all. Then go to step 3.

## 2. Resume an in-progress milestone

**Check approval first.** Read the `**Approved:**` line in the milestone's plan:
- **A date** → approved; carry on below.
- **`not yet`** → the last session ended before approval. Summarize the plan, ask any open questions, and
  stop for approval as in step 3.7. Write no code.
- **No such line** (an older plan) → treat it as approved only if the Progress section or commits show that
  work on its steps began. Otherwise ask.
- **No plan file** → look on the milestone's branch first. If it isn't there either, write one, starting from
  step 3.6.

Work out the current position from:
- the plan's **Handoff** section, if it has one: the milestone was wrapped with criteria still open. Its
  Open issues are the remaining work, along with any unfinished Steps;
- the milestone's plan (linked in the table): its Steps, its **Progress** section, any manual checks and
  their results;
- the milestone branch: check it out if you aren't on it (ask first if there are uncommitted changes on
  the current branch), and read its commits since it left main (`git log --oneline main..HEAD`);
- uncommitted changes (`git status`, `git diff --stat`): finish or report them, never discard them;
- a fresh run of the test command, reported honestly.

Then report in a few lines: the steps done, the step in progress or next, and anything that contradicts
the plan (a commit the Progress section doesn't mention, failing tests, a skipped step). If the evidence is
unclear, ask the user rather than guess. Otherwise continue from the next step of the
approved plan without asking again, and update the plan's Progress section after each step.

## 3. Start the next milestone

1. **Read first:** the instructions file; the milestone's row in the table (and any detail section it
   links to); the **Handoff** section of the previous milestone's plan, especially Open issues and
   Deferred items that name this milestone. Also read design docs, decision records (for example
   `docs/adr/`) or a glossary if the project has them.
2. **Uncommitted changes:** if `git status` shows any, list them and ask whether to commit them on the
   current branch, stash them, or bring them along. Don't create the branch until the user answers, and
   never discard them.
3. **Previous branch:** if the previous milestone's branch isn't merged, say so and ask before merging.
   Don't push unless asked.
4. **Branch:** create `m<N>-<short-slug>` off main.
5. **Status:** set the milestone's Status cell to `In progress ([plan](<path to plan>))`, and update the
   instructions file's status line to match if it has one.
6. **Plan:** write `<plans folder>/YYYY-MM-DD-m<N>-<slug>.md`. Use the same shape as earlier plans, or
   `templates/plan.md` for the first one (its content is an example: replace it). Always include
   `**Approved:** not yet` under the title and an empty **Progress** section. Leave Handoff to
   milestone-wrap. Fold in every handoff item addressed to this milestone, or say why one is skipped.
7. **Stop for approval.** Give the user a short summary of the plan. If there are open questions, ask
   them **one at a time**. Write no code until the plan is approved. When the user
   approves, change the line to `**Approved:** YYYY-MM-DD` before starting the first step.

## Rules

- Never mark a milestone Done here; milestone-wrap does that after checking "done when".
- Don't write code before the plan is approved, and don't redo steps the evidence shows are
  finished (step 2).
- Commit the status and plan changes with the first step's work, or on their own if the user asks.
