# MI-1: the joint between the display holder and the stand-side piece

One definition, shared by both designers. Kalev designs the display holder (D03, female side); Eino designs the stand-side piece (the clamp, male rail). If both pieces follow this folder, they fit, and `md mi1 check` proves it before anything is printed.

**MI-1 never changes.** It is printed on D03 and on the current A12. A change needs both Kalev and Eino to agree, and is then written here and in `docs/records/LOG.md` first.

## Files (made by `md mi1` from `cad/source/md_model.py`; never edit them by hand)
| File | What it is |
|---|---|
| `MI1_male_rail_reference.step` | **The rail to put on your stand-side piece.** Exact shape and position, snap tongue and bump included. |
| `D03_in_MI1_frame.step` | The display holder in the same coordinates, to see how your piece meets it. |
| `MI1_female_channel_void.step` | The channel D03 has on its back (the space the rail slides into). |
| `MI1_test_coupon_male.stl` / `_female.stl` | Small test prints: a rail on a plate, and a plate with D03's exact channel. About 10 min each at JHC. |
| `mi1_spec.json` | Every number below, as data. |

## The coordinates (the MI-1 frame, mm)
- Origin at the centre of the screen. X to the right as you look at the glass, Y up (the USB-C port points down, -Y), Z out of the glass towards you.
- The display's back face is the plane **Z = -15.90**. The rail's root sits on it and the rail rises towards +Z into D03.
- The display slides **down** (towards -Y) onto the rail until the rail's top end, at **Y = 16.00**, meets the channel's stop. It lifts off upwards.

## The numbers
| | Value |
|---|---|
| Channel on D03 | 20.00 wide at its floor, 16.54 at the back face, 3.00 deep, flanks 60° to the face, open at Y = -27.50, stop at Y = 16.00 |
| Detent groove in the channel floor | centre Y = 8.00, R 1.50, 0.40 deep |
| Rail on the stand-side piece | 2.75 high, 30.0 long (Y = -14.00 to 16.00), 0.20 clear of each flank (measured square to the flank) |
| Snap tongue in the rail | 8.0 wide, 1.40 thick, from 5.0 to 17.0 below the rail's top end, 0.8 slots round it |
| Snap bump on the tongue | 1.20 high, R 1.50, centre 8.0 below the rail's top end; it presses 0.15 into the groove when home, so the display doesn't wobble |

## For the stand-side designer (SolidWorks)
1. Open `MI1_male_rail_reference.step` as a part (File > Open, STEP). Do not move it: its position is the joint.
2. Build your clamp onto the rail's back face (the flat face at Z = -15.90), or Insert > Part your clamp and join it, with the rail staying where it is. Apart from the rail, nothing of yours may come in front of Z = -15.90 where D03 is (the check tells you if it does).
3. Save the finished part as STEP without moving it, e.g. `cad/print/A20_PETG_clamp_with_rail.step`.
4. Run `md mi1 check cad/print/A20_PETG_clamp_with_rail.step`. It must say ALL PASS. Commit the STEP together with the result `cad/checks/mi1_check_A20_PETG_clamp_with_rail.json` and a LOG line.
5. Then rotate it for printing and export the STL/3MF however you like: the check is done on the STEP in the MI-1 frame.

What the check proves: your part has the whole rail in the right place, touches D03 only where the reference rail does, keeps the 0.20 mm clearance clear, and lets D03 slide on from fully off to home without hitting anything. A rail moved by 0.3 mm fails it.

## For the display-holder designer
D03 cuts its channel with `md_model.mi1_female_cut()` at Z = -15.90; any future holder uses the same function at the same place. `md mi1` re-exports the kit after any change to D03.

## Physical proof
- The printed A12 from the first clamp carries this exact rail: slide the printed D03 onto it. That is the first real check of D03's channel.
- For a new stand-side piece, print `MI1_test_coupon_female.stl` first (10 min) and slide your piece's rail into it before printing anything big.

## Where Eino puts it, and which way is up
- Eino chooses where the display sits and how the stand-side piece attaches (2026-12-03, Kalev: "he changing completely where he gonna put the display, like redesign location and atatcher to mic stand. i think he doesnt change display holder tho"). D03 stays as it is.
- The rail's direction sets the display's direction: the rail's top end (the stop, Y = 16.00) is the top of the screen, and the USB-C port points the other way (towards the rail's open end). Mount the rail at whatever angle suits the new spot.
- Keep the rail's open end pointing down, or at least sideways: then the display's weight pushes it onto the stop. Upside down, only the snap holds it.
- If the rail is not vertical (USB-C not pointing down), write the angle in `docs/records/LOG.md`; the screen picture and touch get turned in the firmware to match (any angle works, the screen is round).

