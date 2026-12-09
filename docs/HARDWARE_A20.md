# Hardware for Eino's clamp A20 / A21 / A22 / P15

Measured 2026-12-09 from the print file Eino sent, `cad/print/MD_plate_A20_A21_A22_0.4n_0.2mm_PETG_MK3S_4h19m.gcode` (PrusaSlicer 2.9.7, 0.2 mm layers, 0.45 mm walls). Eino's CAD was not available, so every number below comes from that file's toolpaths: each layer was redrawn at 0.1 mm resolution with its real line widths, so the sizes are the empty space in the part, not the nozzle path. The photos of the printed parts match.

Everything is **M6**. The old A10–A12 hardware (M4 set screws, M4 nuts, M5 hinge, `docs/PARTS.md`) does **not** fit these parts.

## 1. Buy list

| Qty | Item (standard) | What it is for |
|---|---|---|
| 1 | M6 × 20 socket head cap screw, ISO 4762 / DIN 912 (steel 8.8 or stainless A2) | Clamp screw. Glued head-first into the star knob P15 and screwed through A20 to push the pad A21 against the arm bar |
| 1 | M6 hex nut, ISO 4032 / DIN 934 (10 mm across flats, 5 mm thick) | Clamp nut. Drops into the nut trap in A20's thick wall; no glue |
| 1 | M6 × 25 socket head cap screw, ISO 4762 / DIN 912 | Tilt hinge through A20's knuckle and A22's two fingers |
| 1 | M6 nyloc nut, ISO 10511 / DIN 985 (10 mm across flats, 6 mm thick) | Tilt hinge. Sits in a hex pocket in A20, so it needs no spanner, and the nylon ring stops the hinge loosening |
| 1 | M6 washer, ISO 7089 / DIN 125 (6.4 × 12 × 1.6 mm) | Under the hinge screw head |
| 1 | 2-part epoxy glue (a normal 5-minute or 24-hour epoxy, e.g. Bison or Loctite, any hardware shop) | Holds the knob P15 on the M6 × 20 head |

No threaded inserts are needed. Eino said he already has M6 screws (`docs/PARTS.md`, 2026-11-18): check his box before buying.

Tools: **5 mm hex key** (both screws). Nothing else.

## 2. The measurements behind each line

Axes are the print's axes (z = height on the print bed). "Bore Ø" is the hole size, line width already taken off.

### P15 star knob (printed 12.0 mm tall, solid bottom, no through hole)
| Feature | Measured | Layers (z) |
|---|---|---|
| Round pocket for the screw head | Ø 10.39 mm, 6.2 mm deep | z 5.8–12.0 (open at the top face) |
| Hex boss in the pocket floor | 4.85 mm across flats, ~5.5 across corners, 2.4 mm tall | z 5.8–8.2 |

Reading: an M6 ISO 4762 head is Ø 10.0 × 6.0 mm with a 5 mm hex socket at least 3.0 mm deep. The head fills the pocket (0.2 mm gap all round for glue) and the boss sits in the socket, so turning the knob turns the screw through the boss, not the glue. The glue only keeps the knob from pulling off. A button head or a hex head does not fit.

### A20 clamp body: grip on the arm bar
| Feature | Measured | Layers (z) |
|---|---|---|
| Channel for the bar (U shape, open on the bed face) | 23.1 mm wide (y 86.85–109.95), 29.6 mm deep, 35.8 mm long | z 0–29.6 |
| Arm bar (Eino's STEP P03) | 30 × 15 mm tube | – |
| Pad A21 | 36.0 × 29.5 × 6.4 mm | z 0–6.4 |
| Gap left for the screw to close | 23.1 − 15 − 6.4 = 1.7 mm | – |
| Thick wall on the screw side | 12.4 mm: outer skin 2.0 + nut pocket 8.4 + inner skin 2.0 | – |
| Screw hole through both skins | Ø 6.6–6.7 mm (M6 clearance), centred x 77.5, z 14.5 | z 11.2–17.8 |
| Nut trap | hex 10.4 mm across flats, corner pointing up to z 20.4, 8.4 mm long along the screw | z 8.8–20.4 |
| Slot to drop the nut in | 10.2 × 8.4 mm, from the open face of the U up to the trap | z 0–11.2 |
| Dimple in A21 for the screw tip | Ø 6.8 mm, 0.6 mm deep, on A21's bed face | A21 z 0–0.6 |

Screw length: the screw head sits 0.2 mm inside the knob, so 19.8 mm of an M6 × 20 sticks out of the knob. To touch the pad it must pass 12.4 (wall) + 1.7 (gap) = 14.1 mm, 14.7 mm into the dimple. That leaves 5.1 mm between knob and wall when tight, so the knob never bottoms out before the pad grips. Loosened until the tip is flush with the inner skin (to slide the bar in), the screw still runs through the whole nut. An M6 × 16 would leave only 1.1 mm of travel to spare, so 20 is the pick.

### A20 knuckle + A22 fingers: tilt hinge
| Feature | Measured | Layers (z) |
|---|---|---|
| Hinge hole in A20 | Ø 6.2–6.4 mm, centre x 125.5, z 66.5 | z 63.4–69.6 |
| A20 knuckle, along the hinge | outer tine 3.1, slot 3.2, middle tine 3.1, slot 3.2, inner tine 2.1 = 14.7 mm (y 87.05–101.75) | z ~61–74 |
| A22 fingers | two × 3.0 mm thick, 3.3 mm apart, hole Ø 6.4 | A22 z 10.8–17.2 |
| Hex pocket for the hinge nut (A20, inner side) | 10.4 mm across flats, 12.0 across corners, 6.0 mm deep (y 101.75–107.75), flats top and bottom | z 61.3–71.7 |
| Outer side of the knuckle | flat face, no counterbore (head and washer sit on it) | – |

Screw length: washer 1.6 + knuckle 14.7 + nyloc 6.0 = 22.3 mm; with 2 threads past the nut, 24.3 → **M6 × 25**. Its tip ends 2.7 mm past A20's face, so the nylon ring is fully on the thread.

### Nothing else
No other holes in A20, A21, A22 or P15. A22's MI-1 rail takes D03 with no screws (LOG 2026-12-04).

## 3. Assembly, step by step

1. **Glue the knob onto its screw (do this first, it must cure).** Put the M6 × 20 head down into the round pocket of the star knob and check it goes all the way in, with the little hex in the pocket floor sitting in the screw's hex hole. Take it out, mix a pea-sized blob of epoxy, smear a thin layer on the pocket wall only (none on the thread), push the screw back in to the bottom, wipe off what squeezes out. Stand it thread-up. Leave it 24 hours before you tighten anything with it (5-minute epoxy can be handled after 1 hour but is only at full strength after 24 h).
2. **Fit the tilt block to the clamp.** Slide A22's two fingers into the two slots on the round end of A20 so the three holes line up.
3. **Put the hinge nut in.** Press the M6 nyloc nut, nylon ring facing out, into the hex-shaped hole on the side of the knuckle that has it.
4. **Put the hinge screw in.** Washer onto the M6 × 25, push it through from the flat (round-hole) side through all the fingers into the nut. Turn it with the 5 mm hex key until it is snug: the tilt block should stay where you put it but still move when you push it by hand. Do not crank it; that cracks the fingers.
5. **Put the clamp nut in.** Turn A20 so the open side of the U faces you. In the thick wall there is a rectangular slot: drop the M6 hex nut in, flat side first, and push it in with the hex key until it sits in the hex seat (look through the round hole in the wall: you should see the nut's hole lined up).
6. **Start the knob screw (after the glue has cured).** From the outside of the thick wall, screw the knob in by hand until the screw tip just shows on the inside of the channel, no further.
7. **Put the pad in.** Lay A21 in the channel against the thick wall, with its small round dimple facing the screw tip.
8. **Clamp it on the arm, last.** Slide the U over Eino's upper arm bar (the bar's 30 mm side goes into the depth of the U, the 15 mm side across it) where Eino wants it. Turn the knob by hand until it is firm. Hand-tight only, no tool.
9. **Fit the display.** Slide D03 down onto A22's rail until it clicks.

## 4. Open questions

1. **Nut trap with the knob screw out:** the slot that takes the clamp nut opens on the same face as the bar channel, so if the knob screw is taken right out the nut can fall out. Nothing is lost while the screw is in. A strip of tape over the slot fixes it if it bothers anyone.
2. **Printed sizes vs file sizes:** all numbers are from the file. A tight print can make the Ø 6.2–6.4 hinge holes too small for the M6 screw. If the screw will not push through, turn a 6 mm drill bit through the hole by hand; do not force the screw.
3. **Hinge tip clearance:** the M6 × 25 sticks out 2.7 mm past A20's inner knuckle face. Without Eino's arm and D03 in one model this was not checked against the display through the whole tilt. Look at it when it is together; a 2.7 mm stub is easy to see.
4. **Clamp force:** not measured. A PETG wall with a 2 mm skin in front of the nut is enough for hand tightening, not for a spanner. The knob is the limit: hand-tight only.

## 5. What we use (Kalev, 9 Dec 2026: hardware from JHC, nothing bought)
Kalev has from JHC: 1 × M6×20 socket head (Allen) screw, 1 × M6×25 socket head screw, 1 × M6 washer, 2 × M6 nyloc (lock) nuts.
- Clamp screw: the M6×20, head into the knob P15.
- Hinge: the M6×25 + washer + one nyloc in A20's hex pocket.
- Nut slot in A20: the second nyloc instead of a plain DIN 934 nut. It fits (nyloc 10 mm across flats, 8 mm tall; slot 10.4 × 8.4). The nylon ring adds some turning friction to the knob and stops it loosening by vibration.
- Glue: optional. The knob turns the screw through its hex boss without glue; glue only keeps the knob from slipping off the head. Any superglue (cyanoacrylate) or epoxy at hand. Without glue, press the knob onto the head while turning.
- Tool: 5 mm Allen key (JHC).
