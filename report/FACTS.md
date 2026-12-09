# FACTS: every number in REPORT.md and where it comes from

Paths are relative to the mic-display repo. v1 read 2026-12-08; v2 read 2026-12-09 (docs/records/LOG.md to the 0.4.2 entry). The working records moved to docs/records/ on 2026-12-09, so "docs/LOG.md" and "docs/PLAN.md" below mean docs/records/LOG.md and docs/records/PLAN.md. "§N" = docs/ENGINEERING.md section N.

## Introduction
- Idea 14 Nov 2026, quote "maybe even like a dial or something": README.md:19; docs/LOG.md (first entries)
- AI-assisted CAD, firmware and app; dated log: AGENTS.md, docs/LOG.md

## Theory
- dBFS definition, 20·log10(A), half scale about −6 dBFS: Wikipedia contributors (n.d.) dBFS
- Dial range −60 to 0: firmware/mic_display/ui.h (dial scale); docs/previews/settings/f1_dial.png
- Clip threshold 0.98 of full scale: pcapp/mic_display_app.py:51; equation gives −0.18 dBFS (own calculation)
- BS.1770: K weighting, 400 ms blocks 75 % overlap, absolute gate −70 LKFS, relative gate −10 dB, −0.691 constant, full-scale 1 kHz sine −3.01 LKFS: ITU-R BS.1770-5 (2023), PDF text read with pymupdf
- −23.0 LUFS for 1 kHz at −20 dBFS at 48 and 44.1 kHz: docs/PLAN.md:94 and :210 (PC app checks)
- Snap-fit formula y = 0.67·ε·l²/h: Bayer MaterialScience (n.d.) snap-fit guide
- D03 fingers 5, 10.8 mm long, 1.6 mm wall, 0.60 catch: docs/PLAN.md:139; deflection = catch + 0.05: cad/source/md_display_b.py:248-251
- Strain 1.34 %, limit 2.5 %, PETG yields near 4-5 %: cad/checks/d03_fit_check.json:140-142; cad/source/md_display_b.py:254
- T = K·F·d, K about 0.2 dry steel: The Engineering ToolBox (2018)
- 0.1 N·m per screw, 250 N squeeze, 40 N needed, x6.2, face bending 11.6 MPa: docs/PLAN.md:176; cad/checks/arm_adapter_fit_check.json:36, :46
- μ = 0.25: cad/source/md_arm_adapter.py:525, :539
- 6060-T5 yields about 120 MPa: cad/source/md_arm_adapter.py:533

## Component Design & Manufacturing
- Board 466 × 466, CO5300, 1.75 in: Waveshare (n.d.); docs/PARTS.md:14-20
- D01 1.2 mm lip, M2×6 screws, Ø53.4 × 20.0 mm: docs/PLAN.md:130; cad/source/md_model.py (P dict, od 53.4)
- Zero overlap, 0.22 mm per side, 0.57 mm behind header: cad/checks/fit_check.json:41, :46; cad/source/md_model.py:33
- MI-1 20.00 / 16.54 / 3.00 / 60°, rail 0.20 off, 0.15 preload: docs/PLAN.md:131; docs/HANDOFF_EINO_CLAMP.md:15; cad/checks/arm_adapter_fit_check.json:66
- MI-1 bump 1.2 mm into 0.4 mm groove: docs/PLAN.md:131
- Desk foot 15° back, 21° off axis: docs/USE_SETUP.md:31
- Pack and Go 17 Nov: docs/LOG.md (17 Nov entries); docs/OPEN_ITEMS.md:18
- Bar 30 × 15 × 1.5, 72 mm from pivot, 110 mm out on the right: docs/PLAN.md:166; docs/HANDOFF_EINO_CLAMP.md:33
- Walls 0.5 mm below bar top: docs/PLAN.md:168
- Pad on 2.5 mm strips, M4×10 set screws: docs/PLAN.md:175; docs/PARTS.md:35
- Hinge M5×25 nyloc, 1.31 N·m vs 0.27 N·m at 54.6 mm: docs/PLAN.md:177; cad/checks/arm_adapter_fit_check.json:91, :189; cad/source/md_arm_adapter.py (r = 27.9 + 26.7)
- Right side chosen 19 Nov: docs/LOG.md:19
- 117 head poses, 137 arm poses, 389-401 mm: docs/PLAN.md:169, :171; cad/checks/arm_adapter_fit_check.json:96, :111, :190
- 31 fit checks pass: AGENTS.md:34; cad/checks/arm_adapter_fit_check.json (31 entries, all pass)

## Components & Design Decisions
- Basic build 308 SEK ≈ €27: docs/PARTS.md:5
- Ordered 14 Nov from The Pi Hut, £68.28, EUR 5.00 import charge, arrived 17 Nov: docs/DELIVERY.md:3-4; docs/PLAN.md:13
- No signal after 3 s: firmware/mic_display/ui.h:296, :516
- Hardware €14.24 at K-Rauta, decided 18 Nov: docs/PARTS.md:41, :58

## First Prototype
- Flashed 0.2.0 on 18 Nov, 297 level lines, −96 to −56 dBFS: docs/PLAN.md:17
- "already working quite well": docs/LOG.md:13; AGENTS.md:36
- At most 25 redraws a second: docs/PLAN.md:66; firmware/mic_display/mic_display.ino:12

## Second Prototype: 3D Printing
- 19 Nov, JHC printer 2 MK4S HF0.4, 5 parts, 1 h 54 min 37 s, 54.86 g: docs/PLAN.md:151
- PrusaSlicer 2.9.7: docs/LOG.md:15
- About €1.40 of filament: docs/PARTS.md:29
- 6.3 MPa U wall, 7.1 MPa pad: cad/checks/arm_adapter_fit_check.json:41
- Glass bore 49.40 for 48.96, 0.22 per side: cad/source/md_model.py:33
- Clamp U 22.7 +0.3/−0.1: cad/source/md_arm_drawing.py:227, :234
- Nut slot 7.2 +0.3/−0.05: cad/source/md_arm_drawing.py:231, :236

## Frame Rate Calculation
- 20 levels a second: docs/PLAN.md:94
- QSPI 40 MHz: docs/PLAN.md:68; quad SPI byte rate: Espressif Systems (n.d.)
- 21.7 ms per full frame: own calculation (466 × 466 × 2 / 2e7)
- 434 KB, 8 bands of 60 rows, two 55.9 KB internal buffers, row hashes: docs/PLAN.md:66-67
- 150-300 of 466 rows, about 8-18 ms (estimated): docs/PLAN.md:69
- Measured 16.6-16.9 ms render, 0.8-1.2 ms push, 51-59 fps: docs/PLAN.md:43
- Perf report every 5 s: docs/PLAN.md:69

## Prototype 1 Evaluation
- -B version, glass fixed to case, 19 Nov: docs/LOG.md:24; AGENTS.md:33
- Clamp came out right first time: AGENTS.md:34
- D03 sizes Ø51.00 case, 0.60 catch, 3.0 outside touch area, six crush ribs, 13 × 7.5 window: docs/PLAN.md:139, :142
- MI-1 identical 0.0000 mm³: docs/PLAN.md:144
- D03 Ø54.6 × 18.3, 16 checks, 29 min 32 s, 10.69 g: docs/PLAN.md:139, :145; cad/checks/d03_fit_check.json (16 entries); docs/LOG.md:24

## Version 2
- 0.3.0 flashed 19 Nov, eight faces, Apple style request: docs/LOG.md:21; docs/PLAN.md:43, :52
- Swipe 93 px / 0.35 px/ms: docs/PLAN.md:63
- Needle 30 ms up, 80 ms down: firmware/mic_display/ui.h:470
- Inter replaces SF Pro: docs/PLAN.md:52
- Screen sleep 15 min: docs/PLAN.md:212; docs/USE_SETUP.md:33
- "Needs the PC app", PC app built 19 Nov: docs/LOG.md:22; docs/PLAN.md:90
- Level 20/s, loudness 4/s: docs/PLAN.md:94
- Eino's redesign decided 3 Dec, plate 4 h 19 min, 46 g, MK3S: docs/LOG.md:41-46; AGENTS.md:35
- A22 19.25 / 16.07 / 2.75 vs 19.25 / 16.08 / 2.75; D03 MK3S 1 h 03 min, 11.07 g: docs/LOG.md:42-44
- 22 of 22, 0.03-0.12 s (simulated), 0.08-0.5 s: docs/OPEN_ITEMS.md:47; docs/PLAN.md:90, :111, :112
- 0.7 % CPU, 109 MB: docs/PLAN.md:98

## Added in v2 (2026-12-09)
- Open source, MIT + CC BY 4.0, repo URL: LICENSE; README.md:7, :121; AGENTS.md Current state
- Engineering record §1–§11: docs/ENGINEERING.md (cited as Soininen & Laakso, 2026)
- §1 library: GFX 1.6.4 vs core 3.3.10, pinned by commit, failed 15 Nov, toolchain rebuilt 18 Nov: docs/ENGINEERING.md §1
- §3 clip ring 219–231 px moved to 207.5–211.5 px, lip radius 212 px: docs/ENGINEERING.md §3
- §2 bus kept at 40 MHz (GPIO matrix limit): docs/ENGINEERING.md §2
- §5 retry every 2 s, 12 s dead-link timeout, hello every 5 s: docs/ENGINEERING.md §5
- D02 volume 9,438.65 mm³ before and after mi1_female_cut: docs/ENGINEERING.md §6
- MI-1 kit, checker fails a rail moved 0.3 mm: docs/ENGINEERING.md §7
- Printer 2 is a Prusa MK3S 0.4 since 3 Dec; D03 re-sliced 1 h 03 min, 11.07 g; Eino's plate 4 Dec, 4 h 19 min, 46 g; D03 printed 8 Dec: docs/ENGINEERING.md §8; AGENTS.md Current state; docs/records/LOG.md (2026-12-04, 2026-12-08)
- A20–A22 + P15, Eino's redesign decided 3 Dec, M6 throughout: docs/HARDWARE_A20.md; docs/records/LOG.md
- Knob pocket Ø10.39 mm, hex boss 4.85 mm; wall 12.4 + gap 1.7; 5.1 mm knob-to-wall; hinge stack 1.6 + 14.7 + 6.0 = 22.3 → M6×25; nut slot 10.4 hex: docs/HARDWARE_A20.md §2
- Hardware from JHC, nothing bought (M6×20, M6×25, washer, two nylocs; second nyloc in the nut slot): docs/HARDWARE_A20.md §5; LOG 2026-12-09
- Assembly guide URL: docs/records/LOG.md 2026-12-09 (GitHub Pages)
- §9: AMD mic array, 2.5 s of 100 % zero samples, 3 s below −55 dBFS, "Quiet", "Waiting for PC", "Muted": docs/ENGINEERING.md §9; firmware/mic_display/ui.h:289
- §10: CO5300 mirrors only, logical coordinates, USB-C down, one value (ROT): docs/ENGINEERING.md §10; ui.h:47-49
- §11: eight faces, eleven-screen settings app, about 350 lines removed in 0.4.1, fixed brightness/sleep/peak hold/orientation, 2 s start-up screen: docs/ENGINEERING.md §11; docs/records/PLAN.md:51-52
- Ring over 240°, green to −18, yellow to −6, peak tick, −60 to 0 dB scale: ui.h:287, :459
- 0.4.1 flashed 9 Dec, 622,592 bytes, 20 % of 3 MB: docs/records/PLAN.md:43; docs/ENGINEERING.md Results
- 0.4.2: no "Live" word, no clock, "By Kalev & Eino" at the bottom: docs/records/LOG.md (0.4.2 entry); AGENTS.md Current state; docs/previews/settings/
- First full assembly on a plywood test post, 0.4.1 reading Live, −56 dB, −59 LUFS, USB-C down: docs/records/LOG.md 2026-12-09; photo report/img/photo_assembled_live_on_test_post.jpg
- D03 slid onto Eino's A22: photo report/img/photo_d03_back_with_a22.jpg; LOG 2026-12-09 (assembly)
- "No signal" photo is firmware before 0.4.0: photo report/img/photo_d03_face_on_desk.jpg (0.3.x modular face, "No signal")
- Still not done: mounting on Eino's arm, real sessions, PC app installer MD-005: AGENTS.md Current state; docs/records/OPEN_ITEMS.md
- Removed from v1 text: the settings-screen figure (settings app no longer exists), the "No signal after 3 s" decision line (now "Quiet", §9)

## Added in v3 (2026-12-09)
- Two Sisu sub-projects, Microphone Display Product (3 cr) and Microphone Display Software (2 cr), agreed with the professors 9 Dec, one shared report; what each covers: AGENTS.md Current state; docs/records/LOG.md (2026-12-09 academic split); coordinator brief (Kalev)
- Open-source wording (anyone can read code, models, documents and the dated history; reuse under MIT and CC BY 4.0 with attribution): LICENSE; README.md:7, :121
- SolidWorks assembly model of Eino's arm with the display, D03 and A20–A22; clamp position provisional until Eino picks it: cad/solidworks/professors_view.png, cad/solidworks/display_closeup.png (copied and cropped to report/img/fig06_*); coordinator brief
- Removed in v3 to stay inside the word limit: the A10–A12 render on the arm (old Figure 2), the PC app load figures (0.7 % CPU, 109 MB; still in §4)
