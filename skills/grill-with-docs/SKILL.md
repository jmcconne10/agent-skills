---
name: grill-with-docs
description: Interview the user about a plan or design, one question at a time, until nothing important is assumed, and record the outcome as it settles (terms in GLOSSARY.md, hard-to-reverse decisions in docs/adr/, the rest in the plan). Use when the user says "grill me" or "grill this", or asks to challenge, stress-test or poke holes in a plan or design before building it. Writes no code.
---

# Grill with docs

Interview the user until you both understand the plan the same way, and write down what gets settled as you
go. **Don't write or change project code during a grilling session.** The output is decisions and docs.

## Project notes come first

This skill is generic. Before starting, look in the project's instructions file (`CLAUDE.md`, `AGENTS.md`
or `GEMINI.md`), and any grilling notes it points to, for the areas to probe, decisions already made, and
where docs and plans live. Where those notes and this skill disagree, follow the notes.

## 1. Pick the target

Usually a plan, a design doc, or an idea the user just described. If it isn't clear, list the most recent
plans and ask which one. Read the target in full, plus `GLOSSARY.md` and `docs/adr/` if they exist. Then
restate the goal in a sentence or two, with what's in and out of scope, so the user can correct you.

## 2. Ask one question at a time

Treat the plan as a tree: each decision opens up the decisions that depend on it. The **frontier** is every
open decision whose prerequisites are settled. Ask the single frontier question where a wrong answer would
cost the most to undo, wait for the answer, then work out the new frontier.

```
❓ **<area>: <question title>**: <the question, with a concrete scenario and the options>

➡️ <your recommended answer, and the one-line reason>
```

- **One question per message**, with no extra ones tucked inside. If the user prefers batches, ask the whole
  frontier at once, numbered, and hold back any question that depends on another in the batch.
- **Word it so "yes" accepts your recommendation.**
- **Facts are your job; decisions are the user's.** Look facts up in the code, the docs or on the web. Say
  where each came from, and whether you verified it or are inferring it.
- **Use concrete scenarios.** "The network drops halfway through the upload. What does the user see?" beats
  "How do we handle errors?"
- **Don't accept vague answers.** If it's "it should just work", ask what happens in the case that breaks it.
- **Check claims against the code.** If the user says one thing and the code does another, point it out and
  ask which is right.

## 3. Areas to probe

Cover the ones the target touches, plus any in the project notes. Skip what's already settled unless the
target contradicts it.

- **Purpose:** who it's for, the problem it solves, and how you'll know it worked.
- **Scope:** the smallest useful version, and what's deliberately left out.
- **Failure:** bad input, no network, an interruption halfway, the same action twice, undo.
- **Data:** what's stored, for how long, and whether existing data still loads after the change.
- **Boundaries:** which part owns this, what it depends on, and which parts shouldn't grow.
- **Platforms:** the devices, screen sizes, versions and accessibility settings that matter.
- **Privacy and security:** what's logged, displayed or sent, and who can reach it.
- **Release:** how it ships, upgrades and rolls back.
- **Proof:** what gets tested automatically and what's checked by hand.

## 4. Write things down as they settle

Record each item when it's resolved, not in a batch at the end:

- **Terms → `GLOSSARY.md`**, in the format in [GLOSSARY-FORMAT.md](GLOSSARY-FORMAT.md). Create it when the first
  term is settled. When the user uses a vague word, or one that conflicts with the glossary, say so and
  propose a precise one. No implementation details.
- **Big decisions → `docs/adr/NNNN-slug.md`**, in the format in [ADR-FORMAT.md](ADR-FORMAT.md). Only when a
  decision is hard to reverse, surprising without context **and** the result of a real trade-off. Suggest
  each one, and create it only if the user agrees.
- **Everything else → the plan** being grilled: the decision and its reason. If there's no plan file, list
  the decisions at the end and offer to save them as one.
- **The instructions file:** if a decision changes something in it, show the exact edit and make it only
  after the user approves.

## 5. Finish

You're done when the frontier is empty: every branch visited, every fact looked up, nothing silently assumed.
End with:

1. The decisions made, one line each.
2. The files created or changed.
3. Anything still open, and what would settle it.

Then stop. Don't start building until the user confirms that you both understand the plan the same way.

---
<sub>Adapted from the `grill-with-docs`, `grilling` and `domain-modeling` skills in
[mattpocock/skills](https://github.com/mattpocock/skills) (MIT, © 2026 Matt Pocock). `GLOSSARY-FORMAT.md` and
`ADR-FORMAT.md` are unmodified copies. See [LICENSE](LICENSE).</sub>
