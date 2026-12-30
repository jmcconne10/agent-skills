---
name: puzzle-box
description: Designs 3D-printable maze puzzle boxes (a tube and a lid that only comes off with the right sequence of twists, pulls and pushes) and delivers checked STL files, opening and closing steps, and a riddle that gives the moves. Use whenever the user wants a new puzzle box, secret box, riddle box, trick or hidden-compartment gift box, wants to change the moves, size, dead ends or riddle of one, says a printed box is too tight or loose, or asks how to print or open one, even if they don't say "maze" or "puzzle box" by name.
---

# Puzzle box

A pin inside the lid follows a groove cut into the tube. One command builds a box, checks it and saves the files. Everything needed is
in this skill's folder (the one holding this file) and runs on the user's computer, without Onshape.

## Before the first box

1. **Node.js:** run `node --version`. It must be 20 or newer. If it's missing or older, tell the user why it's needed and point them to
   the LTS installer at https://nodejs.org, which includes `npm`. Ask before installing or upgrading it yourself, as other projects on
   their computer may rely on the version they have. They may need to restart this app or terminal before it's found.
2. **Packages:** if there's no `node_modules` here, run `npm ci` in this folder. It downloads about 26 MB.
3. **Preferences:** read `~/.puzzle-box/preferences.md` if it exists. It has the user's printer, the gap that fits it and where to save
   files, and it wins over the defaults below. If it doesn't exist but this folder has a `preferences.local.md` (the old place), copy that
   there first and use the copy. If there's neither, ask for what you need as you go, and write it once a print has fitted, creating the
   folder if needed. Never save preferences in this skill's folder, as updating the skill can delete them.
4. **A printer that hasn't been tried** needs a fit test before a full box, as a box takes hours and the gap varies between printers:
   build one with `--fit-test`, have the user print and try it, then adjust as in "If a print doesn't fit".

## 1. Settle the design

Ask only for what's missing and matters, usually what goes inside and how hard it should be. Otherwise use the defaults:

| Setting | Default | Notes |
|---|---|---|
| Inside size | 40 × 70 mm | Diameter 15 to 200, height 15 to 300. Outside is 13.4 mm wider and 4.7 mm taller at the default gap |
| Gap | 0.7 mm per side | Found on an Ender-3 V3 SE in PLA, where 0.3 was too tight. Printers differ |
| Moves | 4 to 6 | Three is easy; past about eight is tedious rather than clever |
| Dead ends | 2 | They make a wrong guess feel right for a moment |

If the user gives a sequence, keep it. If it can't work, explain why and propose the smallest change; don't change it quietly.

### Writing moves

`left 60, pull 20, right 120, push 10, right 60, pull`

- Twists are degrees, pulls and pushes are mm. Left is counterclockwise seen from above, like loosening a jar.
- Alternate twists with pulls or pushes, and end with a bare `pull`, which takes the lid off.
- The groove can't come within 7.2 mm of itself, center to center, or there'd be a shortcut. Around a 40 mm box that's 18°. So to turn
  back over earlier ground, change height by at least 8 mm first, and make the final upright run clear every earlier twist.
- A push can't go below closed. Before the final pull, the lid can be raised at most the inside height less 14 mm, so 55 mm in a 70 mm box.
- A push in the middle is the best trick: people don't expect to press the lid down to open it.

### Writing dead ends

`after 2 left 40, after 3 pull 15` means: after move 2 the lid can also twist left 40°, and after move 3 it can also be pulled 15 mm.
Put them where the wrong way is tempting, such as a pull where the answer is a push. They can't follow the real path or meet another groove.

## 2. Build and check

```sh
cd "THIS SKILL'S FOLDER" && npx tsx scripts/make-puzzle-box.ts --name fox --to "FOLDER" \
  --moves "left 60, pull 20, right 120, push 10, right 60, pull" --dead-ends "after 2 left 40, after 3 pull 15"
```

Options: `--diameter`, `--height`, `--gap`, `--fit-test` (a short box for checking the gap), `--replace`. It takes about 10 seconds.
`FOLDER` is a full path: the one in the preferences, or else the folder the user is working in. Don't pass `--replace` unless they agree to overwrite that box.

It slides the lid along the path, tries every position the lid can reach to look for shortcuts, checks the files are watertight, and
test-slices them if OrcaSlicer is installed. It saves two STL files and a picture, or nothing if a check fails.

- **"cross or nearly touch":** change a distance or direction as described above, and rerun.
- **"couldn't be modeled exactly":** the moves are fine but the modeler choked. Change one twist by 5° or one pull by 1 mm.
- **"CAN BE SKIPPED" or "NOT BLOCKED":** a real flaw. Change the design; never deliver it by going around the check.

Look at the picture before handing over.

## 3. Write the riddle

One hint per move, in order, plus a nudge past each dead end. Keep left and right decodable without being told outright, and use the
same image for the same direction throughout. If twist sizes matter, hint at them ("twice as far"); otherwise the lid simply stops.
Then solve your own riddle from the words alone and compare it with the moves. An example for the moves above:

> Face the sunset to begin, / then draw a breath, but don't give in. / Chase the sunrise, twice as far, /
> press on down to where secrets are. / Once more to where the sun will rise, / then lift the crown and claim your prize.

(On a map west is left, so sunset is left and sunrise is right.) Vary the images from box to box, so one doesn't give away the next.

## 4. Hand over

Send the picture, link both STL files, and give:

- **Opening and closing steps,** copied from the command's output. Reversing them by hand is easy to get wrong.
- **Print time and filament** from the test slice. They're estimates; the slicer's own figures are the ones to trust.
- **Print settings:** OrcaSlicer, 0.4 mm nozzle, PLA, the **Puzzle Box 0.20mm** preset (made for the Ender-3 V3 SE), supports off, parts left the way up they come in.
  Supports would fill the lid around the pin and could snap it. If it needs importing, it's `orcaslicer/Puzzle Box 0.20mm.json`: File → Import → Import Configs. For other printers or slicers, give the settings
  instead: 0.2 mm layers, 3 walls, 10% infill, no supports, outer walls at 60 mm/s.
- **Before hiding anything:** practice opening and closing it, and pencil a mark on the lid and base while closed, since nothing shows
  where the pin is.

Say what the checks don't cover: they're done on the computer, not on a real print, and don't allow for forcing or tilting the lid.
Give STL files, not STEP. Say exactly where to click if the user is new to slicing.

## If a print doesn't fit

The tube's groove and wall don't depend on the gap, so keep the printed tube and reprint only the lid with a new `--gap`, in 0.1 or
0.2 mm steps (0.9 is the most, as beyond that the pin loses its grip). First have them clear strings and brim, and check X-Y compensation is 0. A new printer, filament or
speed needs a `--fit-test` first. When a new gap works, record it in `~/.puzzle-box/preferences.md`.

## Changing the design itself

The box is a FeatureScript feature, `design/puzzleBox.fs`. New features such as clicks or engraving mean editing it, then running
`npm test` and rebuilding a few different boxes. Extend `scripts/check-slide.ts` when a change affects how the lid moves. Clicks need
their own fit test. `box` is a reserved word, and the modeler can't do lofts, sweeps, shells or helixes. The same file can be pasted
into an Onshape Feature Studio, though it hasn't been tried there yet.
