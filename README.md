# agent-skills

Skills I use with **Claude Code** and **Google Antigravity**. Both tools read the same format (a folder
with a `SKILL.md`), so one copy serves both.

| Skill | What it does |
|---|---|
| [milestone-start](skills/milestone-start/SKILL.md) | Starts or resumes the next milestone from what's in the repo |
| [milestone-wrap](skills/milestone-wrap/SKILL.md) | Closes a milestone and writes the handoff |
| [grill-with-docs](skills/grill-with-docs/SKILL.md) | Interviews you about a plan, one question at a time, and records the decisions |
| [tdd](skills/tdd/SKILL.md) | Builds test-first, showing you each failing test before the code |
| [puzzle-box](skills/puzzle-box/SKILL.md) | Designs 3D-printed puzzle boxes that open with a secret sequence of moves |

## milestone-start and milestone-wrap

AI coding sessions forget everything when they end. These two skills make the repo the memory instead,
so you can build a project one small milestone per session and start each one fresh.

```
milestone-start ─▶ plan written, you approve ─▶ agent works through the steps ─▶ milestone-wrap
      ▲                                          (Progress updated each step)            │
      └──────────────────────────── new session ◀────────────────────────────────────────┘
```

- **milestone-start** reads the Status column of `MILESTONES.md`. If a milestone is in progress, it works
  out where things stand from the plan's Progress section, the branch's commits, uncommitted changes and a
  test run, then carries on. Otherwise it reads the last handoff, makes a branch, and writes a plan for
  the next milestone, and stops for your approval before writing any code.
- **milestone-wrap** checks each "done when" criterion against real evidence (not "the code exists"),
  moves anything learned in the chat into files, marks the milestone Done, writes a handoff for the next
  session, and tells you whether it's safe to close this one.

### What your project needs

1. A `MILESTONES.md` table with a Status column. See the
   [example](skills/milestone-start/templates/MILESTONES.md). If you don't have one, milestone-start offers to
   create it.
2. A `docs/plans/` folder. The first plan can follow [the plan template](skills/milestone-start/templates/plan.md);
   later ones copy the shape of earlier ones.
3. An instructions file (`CLAUDE.md`, `AGENTS.md` or `GEMINI.md`) with your test command. To use other
   paths, say so there, e.g. "Milestone table: `docs/roadmap.md`. Plans: `.claude/plans/`."

The habit matters more than the files: keep milestones small, approve the plan before code, and always
wrap before you close a session.

## grill-with-docs and tdd

Generic versions of two of [Matt Pocock's skills](https://github.com/mattpocock/skills), adapted to work in any
project. They read project details from your instructions file, or from notes it points to:

```md
## Testing notes (for the tdd skill)
- Run everything: `npm test`. One file: `npm test -- path/to/file`.
- Agreed seams: `utils/` functions, custom hooks. Checked by hand: gestures, animation.

## Grilling notes (for the grill-with-docs skill)
- Always probe: phone vs. tablet layout, saved data from older versions, undo.
```

If the notes get long, put them in a file such as `docs/testing.md` and name it in the instructions file.

## puzzle-box

Describe a box ("a small one for a ring, fairly easy, with a pirate riddle") and it picks the size, moves and dead ends, builds the
tube and lid, checks on the computer that the lid opens and no move can be skipped, and gives you STL files, a riddle and the steps to
open it.

Everything runs on your computer, and it needs **Node.js 20 or newer**. Run `node --version` to see if you have it. If not, install the
LTS version from [nodejs.org](https://nodejs.org), which includes `npm`, then open a new terminal. The skill downloads its other
packages the first time you use it (`npm ci`, about 26 MB).

Once a print fits, the skill saves your printer, gap and save folder in `~/.puzzle-box/preferences.md`, outside the skill's folder so
updates don't touch it. Edit that file to change them, or delete it to start over.

[OrcaSlicer](https://github.com/OrcaSlicer/OrcaSlicer) on a Mac is optional, for print time estimates. The default gap was found on an
Ender-3 V3 SE in PLA, so on another printer start with the small fit test it offers.

## Install

**Both tools, all projects** (links the skills, so `git pull` updates them):

```sh
git clone https://github.com/jmcconne10/agent-skills.git ~/Code/agent-skills
~/Code/agent-skills/install.sh            # --uninstall removes the links
```

This links each skill into `~/.claude/skills/` and `~/.gemini/config/skills/`.

**Claude Code plugin:**

```
/plugin marketplace add jmcconne10/agent-skills
/plugin install milestones@jmcconne10-skills       # milestone-start, milestone-wrap
/plugin install plan-and-test@jmcconne10-skills    # grill-with-docs, tdd
/plugin install puzzle-box@jmcconne10-skills       # puzzle-box
```

Plugin skills are namespaced: `/milestones:milestone-start`.

**One project only:** copy the skill folders you want from `skills/` into `.claude/skills/` (Claude Code) or `.agents/skills/` (Antigravity).

### Using them

In either tool, type the skill's name (`/milestone-start`, `/tdd`), or ask in plain words ("what's next?",
"grill me on this plan"). Start a new session after installing so the skills are picked up.

If a project has its own skill with the same name, Claude Code uses the global one. Put project-specific
paths and rules in that project's instructions file instead of a customized copy of the skill.

## Real-world example

The milestone skills began as project-specific skills in [Tether](https://github.com/jmcconne10/tether), a macOS app
built over ten milestones this way. Its [plans](https://github.com/jmcconne10/tether/tree/main/.claude/plans)
show real plans, progress logs and handoffs.

## License and credits

MIT. `grill-with-docs` and `tdd` are adapted from [mattpocock/skills](https://github.com/mattpocock/skills)
(MIT, © 2026 Matt Pocock); each folder includes his license. If you copy one, keep its `LICENSE` file.
`puzzle-box` includes code from FRCDesignApp and Onshape's standard library (both MIT) and downloads an AGPL-3.0 package; see its
[toolkit notes](skills/puzzle-box/toolkit/README.md).
