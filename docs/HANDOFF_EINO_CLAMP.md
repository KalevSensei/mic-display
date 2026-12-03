# Handoff to Eino: redesign the stand-side piece (the clamp)

From Kalev, 2026-12-03. Read this first, then `AGENTS.md` (the repo's rules) if you work with an agent.

## What you are redesigning
The piece that attaches to your mic arm: **A10 clamp saddle, A11 pressure pad, A12 tilt block** (plan M06 in `docs/PLAN.md`). Your design, your call: shape, where it sits on the arm, how it grips, the hinge, the screws.

**Not yours to change:** the display holder **D03** (`cad/source/md_display_b.py`, Kalev's side). It is a printed cup the round screen snaps into while it stays in Waveshare's own case (the glass is glued to that case, so the case cannot come apart). It replaces the old D01/D02 holder, which did not fit.

## The one thing your piece must keep: the slide-on joint (MI-1)
D03 has the female half of the joint on its back. Your piece needs the male rail. **Everything about the joint is in `cad/interface/README.md`**: open `cad/interface/MI1_male_rail_reference.step` in SolidWorks, build your clamp onto it without moving it, save as STEP and run `md mi1 check <your.step>`. ALL PASS means the printed D03 will slide on and click. Commit the check result with your part.

| MI-1 (fixed, never changes) | Value |
|---|---|
| Dovetail channel on D03 | 20.00 mm wide at its floor, 16.54 mm at the face, 3.00 mm deep, flanks 60° |
| Your rail | 0.20 mm smaller than the channel on each flank |
| Direction | the display slides **down** onto the rail; the rail's top end is the stop |
| Snap | the **rail** carries a flexible tongue with a 1.2 mm bump that clicks into a 0.4 mm groove across D03's channel floor; it is already in the reference rail STEP |

Source of truth for these numbers: `mi1_female_cut()` and the rail code in `cad/source/md_model.py` (D03 and A00 desk foot use them).

**Rail direction = display direction:** the rail's top end is the top of the screen, USB-C points the other way. Keep the open end down or sideways so the display's weight holds it on; if it is not vertical, log the angle and Kalev turns the screen picture in the firmware. Details: `cad/interface/README.md` > Where Eino puts it.

## The display you are holding
| | Value |
|---|---|
| D03 cup (screen in its case inside) | Ø54.6 mm, 18.3 mm deep |
| Waveshare case alone | Ø51.00 mm, 12.10 mm deep |
| Ports | USB-C at the bottom; 2 buttons on the side (D03 has openings, keep them reachable) |
| Model of the whole thing | `cad/print/D03_PETG_display_back_waveshare_case.step` + `cad/print/W00_waveshare_B_case_envelope.step` |

## What the current clamp does (so you know what you are replacing)
- Hangs under your upper bar (30 × 15 × 1.5 rectangular tube), 72 mm from the head pivot bolt, display 110 mm out on the user's right, tilt −3…103°.
- Grip: 2 × M4×10 set screws in captive M4 nuts push A11 against the bar. Hinge: M5×25 + washer + nyloc through A10's knuckle and A12.
- Kalev printed it and it worked first time. The fit checks, clearances over your arm's whole range and the strength numbers are all in plan M06.
- Drawings: `cad/drawings/A10-A12_arm_adapter_drawings.pdf`. Model code: `cad/source/md_arm_adapter.py` (`md arm`, needs your arm STEPs in `cad/reference/arm_eino_step/`, see AGENTS.md).

## Printing
Prusa MK4S with the HF 0.4 nozzle at JHC, PETG. Slice with the profile in the repo: `md slice OUT.bgcode IN.stl` (or `cad/slicing/mk4s_hf04_petg_SPEED.ini` in PrusaSlicer). How to print: `cad/print/README.md`.

## Where your work goes
- Work in SolidWorks if you like. Put the finished parts as STEP + STL in `cad/print/` with new names (e.g. `A20_...`), keep the old A10–A12 files.
- Your arm's own CAD stays out of git (the hook blocks it); only your new clamp parts go in.
- In the same commit: one line in `docs/LOG.md` (`- 2026-12-xx · Eino · what and why`), and update plan M06 and `docs/PARTS.md` if the screws change.
- `git pull --rebase` before you start and before you push. Never force-push.
- The repo is public now (all rights reserved): no emails, phone numbers or passwords in it.
