# agent-skills

Skills I use with **Claude Code** and **Google Antigravity**. Both tools read the same format (a folder
with a `SKILL.md`), so one copy serves both.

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
/plugin install milestones@jmcconne10-skills
```

Plugin skills are namespaced: `/milestones:milestone-start`.

**One project only:** copy `skills/milestone-start` and `skills/milestone-wrap` into `.claude/skills/`
(Claude Code) or `.agents/skills/` (Antigravity).

### Using them

In either tool, type `/milestone-start` or `/milestone-wrap`, or ask in plain words ("what's next?",
"wrap up this milestone"). Start a new session after installing so the skills are picked up.

If a project has its own skill with the same name, Claude Code uses the global one. Put project-specific
paths and rules in that project's instructions file instead of a customized copy of the skill.

## Real-world example

These began as project-specific skills in [Tether](https://github.com/jmcconne10/tether), a macOS app
built over ten milestones this way. Its [plans](https://github.com/jmcconne10/tether/tree/main/.claude/plans)
show real plans, progress logs and handoffs.

## License

MIT
