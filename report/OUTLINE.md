# OUTLINE: Mic Stand Audio Display, project report (v2, 2026-12-09)

| # | Section | Holds | Figure / equation / table |
|---|---|---|---|
| 1 | Introduction | Origin (Eino's arm, 14 Nov idea), who did what, purpose, learning goals, AI-use line, open source + repo, §1–§11 record, research question | none |
| 2 | Theoretical Framework | dBFS and clipping; LUFS per BS.1770; cantilever snap fits; clamp force from screw torque | Eq. 1 L_clip, Eq. 2 L_K, Eq. 3 snap strain, Eq. 4 clamp force |
| 3 | Component Design & Manufacturing | Board, D01/D02, MI-1 + A00, clamp Vol. 1 (A10-A12), clamp Vol. 2 (Eino's A20-A22 + P15, M6 hardware, assembly guide) | Fig 1 (D01, D02, desk foot), Fig 2 (clamp on the arm), Fig 3 (A20, P15, D03 on A22 photos) |
| 4 | Components & Design Decisions | Board, PC data only, joint and clamp, one face vs menus (§11) | none |
| 5 | First Prototype | Companion page, library build §1, clip ring §3, firmware 0.2.0 on 18 Nov | Fig 4 (companion page, dial) |
| 6 | Second Prototype: 3D Printing | First print 19 Nov, settings, tolerances | Fig 5 (A10 drawing, A12) |
| 7 | Frame Rate Calculation | §2: 21.7 ms full frame, bands + changed rows + two cores, 51-59 fps | Eq. 5 t_frame, Eq. 6 f_max |
| 8 | Prototype 1 Evaluation | §6: glass glued to the case, D03 | Fig 6 (D03 renders) |
| 9 | Version 2 Prototype & Evaluation | Firmware 0.3.0, PC app §4, serial link §5, MI-1 kit §7, printer change §8, prints 4 and 8 Dec, 22/22 test | Table 1 (0.2.0 vs 0.3.0), Fig 7 (three 0.3.0 faces) |
| 10 | Version 3: One Face (Firmware 0.4) | §9 "No signal" → "Quiet", §11 one face (0.4.1, 0.4.2), §10 orientation, first full assembly on a test post | Fig 8 ("No signal" photo vs "Quiet"), Fig 9 (0.4.2 start-up, live, muted), Fig 10 (assembled unit, main result) |
| 11 | Key Findings and Reflection | Four lessons, each citing its § | none |
| 12 | Conclusion | Answer to the research question; next step: Eino's arm | none |
| 13 | References | Seven APA 7 sources (incl. docs/ENGINEERING.md) | none |

Totals: 10 figures (24 images), 6 equations, 1 comparison table, 7 references. Built: 14 pages, 4,493 words.
Photos still only Kalev can take: the unit mounted on Eino's arm (would replace or join Figure 10).
