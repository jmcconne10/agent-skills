---
name: puzzle-box
description: Designs 3D-printable maze puzzle boxes (a tube and a lid that only comes off with the right sequence of twists, pulls and pushes) and delivers checked STL files, opening and closing steps, and a riddle that gives the moves. Use whenever the user wants a new puzzle box, secret box, riddle box, trick or hidden-compartment gift box, wants to change the moves, size, dead ends or riddle of one, says a printed box is too tight or loose, or asks how to print or open one, even if they don't say "maze" or "puzzle box" by name.
---

# Puzzle box

A pin inside the lid follows a groove cut into the tube. One command in the toolkit project builds a box, checks it and saves the files.

**The toolkit** is a separate project, expected at `~/Code/onshape`. If `scripts/make-puzzle-box.ts` isn't there, ask where it is; without
it this skill can't build or check a box, so say so rather than improvising. Its `CLAUDE.md` holds the user's own details: their printer,
the gap that fits it, and where to save files. Read its Printing section first; it wins over the defaults here. Everything runs on the
user's computer. Don't use Onshape tools for this, as they spend a limited yearly allowance.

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
cd ~/Code/onshape && npx tsx scripts/make-puzzle-box.ts --name fox --to "FOLDER" \
  --moves "left 60, pull 20, right 120, push 10, right 60, pull" --dead-ends "after 2 left 40, after 3 pull 15"
```

Options: `--diameter`, `--height`, `--gap`, `--fit-test` (a short box for checking the gap), `--replace`. It takes about 15 seconds.
Deliver to the folder named in the toolkit's `CLAUDE.md`, or else the one the user is working in. Don't pass `--replace` unless they agree to overwrite that box.

It slides the lid along the path, tries every position the lid can reach to look for shortcuts, checks the files are watertight, and
test-slices them. It delivers nothing if a check fails.

- **"cross or nearly touch":** change a distance or direction as described above, and rerun.
- **"couldn't be modeled exactly":** the moves are fine but the modeler choked. Change one twist by 5° or one pull by 1 mm.
- **"CAN BE SKIPPED" or "NOT BLOCKED":** a real flaw. Change the design; never deliver it by going around the check.

Look at the picture it names before handing over.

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
- **Print time and filament** from the test slice.
- **Print settings:** OrcaSlicer, 0.4 mm nozzle, PLA, the **Puzzle Box 0.20mm** preset (made for the Ender-3 V3 SE), supports off, parts left the way up they come in.
  Supports would fill the lid around the pin and could snap it. The preset is `scripts/orca/Puzzle Box 0.20mm.json` if it needs importing.
- **Before hiding anything:** practice opening and closing it, and pencil a mark on the lid and base while closed, since nothing shows
  where the pin is.

Say what the checks don't cover: they're done on the computer, not on a real print, and don't allow for forcing or tilting the lid.
Give STL files, not STEP. Say exactly where to click if the user is new to slicing.

## If a print doesn't fit

The tube's groove and wall don't depend on the gap, so keep the printed tube and reprint only the lid with a new `--gap`, in 0.1 or
0.2 mm steps (1.0 is the most). First have them clear strings and brim, and check X-Y compensation is 0. A new printer, filament or
speed needs a `--fit-test` first. When a new gap works, record it in the toolkit's `CLAUDE.md` and update the defaults in the script and `puzzleBox.fs`.

## Changing the design itself

Clicks, engraving and other new features mean editing `featurescripts/puzzleBox/puzzleBox.fs`. Read `~/Code/onshape/CLAUDE.md` first,
and extend `scripts/check-slide.ts` when a change affects how the lid moves. Clicks need their own fit test.
