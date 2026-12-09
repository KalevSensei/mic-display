# Mic Stand Audio Display
[TOC]
## Introduction
### Origin of the Idea
The idea came from my classmate Eino's microphone. Eino had designed and built his own boom arm for a Blue Yeti, and when you talk into a microphone on an arm you never really know what the computer is hearing: whether the level is too low, whether it is clipping, or whether the mic is muted at all. On 14 November 2026 I wrote the idea down in my own words: a display that sits on his microphone stand, is connected to his computer and shows the microphone's current state, "maybe even like a dial or something".

I built the display unit, the firmware, the Windows PC app and the companion web page; Eino designed the arm and, later, the clamp that carries the display on it. I built and tested everything on my own PC first, so the display could go on Eino's arm at the end.

### Project Purpose
The purpose was to learn how a small embedded display can show live data from a PC, and how to design printed parts that fit a real product and a real stand. My learning goals were:

- **Embedded software:** programming an ESP32-S3 board with a round touch screen and sending data from the PC to it over USB.
- **Audio measurement:** understanding what a level in dBFS and a loudness in LUFS mean, and measuring them correctly.
- **CAD and fit:** designing printed parts as code in CadQuery, checking them against the manufacturer's 3D model, and defining one joint that every stand adapter can share.

I used an AI coding assistant to write and check the CAD scripts, the firmware and the PC app from my instructions; every decision, test and print is recorded with its date in the project's repository, which is open source (MIT for software, CC BY 4.0 for CAD and documents) at [https://github.com/KalevSensei/mic-display](https://github.com/KalevSensei/mic-display). Its engineering record numbers the problems we met §1 to §11 (Soininen & Laakso, 2026); this report cites those numbers, so the paper and the code tell the same story.

(Can a small display on a microphone arm show what the PC hears, fast and clearly enough to read at a glance?)

## Theoretical Framework
### Signal Level in Decibels Full Scale (dBFS)
A digital audio signal is a stream of numbers between −1 and +1. Levels are given in decibels relative to the largest possible value, so 0 dBFS is the maximum digital level and every real signal is a negative number of dBFS (Wikipedia contributors, n.d.).

- **Logarithmic scale:** a sample with amplitude A has a level of 20·log10(A), so half of full scale is about −6 dBFS (Wikipedia contributors, n.d.). The level ring therefore runs from −60 to 0: each 20 dB is a factor of ten in amplitude.
- **Clipping:** a signal that reaches full scale is flattened, and that cannot be repaired afterwards. My PC app counts a clip at 98 % of full scale or more, just under 0 dBFS:

$$L_"clip"=20×log_10 (0.98)=−0.18 "dBFS"$$

### Loudness in LUFS (ITU-R BS.1770)
Level says how close the signal is to the maximum, not how loud it sounds. ITU-R BS.1770 measures loudness by passing the signal through a "K" frequency weighting, taking its mean square, and gating it in 400 ms blocks that overlap by 75 %, with an absolute gate at −70 LKFS and a relative gate 10 dB below the measured level (International Telecommunication Union, 2023). LKFS and LUFS are the same unit.

- **The constant −0.691:** it cancels the K-weighting gain at 1 kHz, so a full-scale 1 kHz sine reads −3.01 LKFS (International Telecommunication Union, 2023).
- **Worked check:** a sine with a peak amplitude of 0.1 (−20 dBFS) has a mean square of 0.1²/2, so:

$$L_K=10×log_10 ((0.1^2)/2)=−23.0 "LUFS"$$

My PC app read exactly −23.0 LUFS for a 1 kHz tone at −20 dBFS, at both 48 kHz and 44.1 kHz, so the weighting and gating are implemented correctly.

### Cantilever Snap-Fit Joints
A snap fit is a flexible finger with a hook that bends while two parts are pushed together and springs back behind an edge. For a finger of constant rectangular section the allowed deflection is y = 0.67·ε·l²/h, where ε is the strain at the root, l the finger length and h its thickness (Bayer MaterialScience, n.d.).

- **D03's fingers:** the second display holder (D03) grips the display with five PETG fingers, each 10.8 mm long and 1.6 mm thick, which must deflect 0.65 mm (a 0.60 mm catch plus 0.05 mm clearance):

$$ε=(1.5×1.6×0.65)/(10.8^2 )=0.0134=1.34 "%"$$

1.34 % is well under the 2.5 % limit I set for PETG in the CAD checks (PETG yields at about 4–5 %), so the fingers can snap on and off many times.

### Clamping Force from Screw Torque
A screw's axial force follows T = K·F·d, where T is the torque, d the screw diameter and K ≈ 0.2 for dry steel (The Engineering ToolBox, 2018). The first clamp for Eino's arm has two M4 set screws, each tightened snug to about 0.1 N·m:

$$F=(2×0.1)/(0.2×0.004)=250 "N"$$

With a friction coefficient of 0.25 on two faces, a 20 N push along the bar needs only 40 N, a margin of 6.2 times.

## Component Design & Manufacturing
### Display Unit Vol. 1 (D01 shell and D02 back)
The display is a Waveshare ESP32-S3-Touch-AMOLED-1.75: a round 1.75-inch AMOLED screen of 466 × 466 pixels with a CO5300 driver, a touch controller and the processor on one board (Waveshare, n.d.). One USB-C cable powers it and carries the data.

The first housing had two printed parts: the D01 shell holds the glass behind a 1.2 mm lip, and the D02 back closes it with M2×6 screws and carries the female half of the mounting joint, Ø53.4 × 20.0 mm together. Both were checked in CadQuery against Waveshare's 3D model of the board: zero overlap, 0.22 mm clearance round the glass and 0.57 mm behind the pin header (Figure 1).

### Mounting Interface MI-1 and Desk Foot A00
One display unit should fit every stand, so only a small adapter changes per stand. They meet at one fixed joint, MI-1: a dovetail channel 20.00 mm wide at its floor and 16.54 mm at its face, 3.00 mm deep, with 60° flanks. The male rail sits 0.20 mm off the flanks, and a flexible tongue clicks a 1.2 mm bump into a 0.4 mm groove with 0.15 mm of preload, so the display does not wobble. It slides on and off with no tools. The desk foot A00 carries the same rail and holds the display 15° back on my desk, so I could test the joint before the arm clamp existed.

![This shows the first display unit as CAD renders: the D01 shell (left), the D02 back with the female MI-1 dovetail (middle), and the display on the A00 desk foot (right).](img/fig01_a_d01_shell.png|img/fig01_b_d02_back.png|img/fig01_c_desk_foot_assembly.png)

### Stand Adapter Vol. 1 for Eino's Arm (A10, A11, A12)
Eino sent me his arm as a SolidWorks Pack and Go on 17 November. The adapter sits on the arm's upper bar, a 30 × 15 × 1.5 mm aluminium tube, 72 mm from the head pivot bolt:

- **A10 clamp saddle:** a U that hangs under the bar, with walls 0.5 mm below its top so the Yeti can still fold down.
- **A11 pressure pad:** pushed by two M4×10 set screws only on 2.5 mm strips next to the tube's walls, so the faces do not bend.
- **A12 tilt block:** the male MI-1 rail and a friction hinge on an M5×25 screw that holds 1.31 N·m, against 0.27 N·m from a 5 N press on the edge of the glass.

The display sits 110 mm out on the user's right, the side Eino chose on 19 November (Figure 2). Traced in CAD through 117 head poses and 137 arm poses, it touches nothing and stays 389–401 mm from the eye. All 31 fit checks passed.

![This shows stand adapter Vol. 1 (blue) under the upper bar of Eino's arm, with the display (black) beside the head, rendered from Eino's CAD model.](img/fig02_clamp_on_arm.png)

### Stand Adapter Vol. 2: Eino's Clamp (A20, A21, A22, P15)
On 3 December Eino decided to move the display on his arm and redesign the clamp himself in SolidWorks: a clamp body (A20), a pad (A21), a tilt block (A22) with the same MI-1 rail, and a star knob (P15), all for M6 hardware. His CAD was not available to me, so I measured every hole from the toolpaths of his print file (Figure 3):

- **Clamp screw:** an M6×20 sits in the knob's Ø10.39 mm pocket, where a 4.85 mm hex boss turns it. It passes 12.4 mm of wall and a 1.7 mm gap to the pad, leaving 5.1 mm between knob and wall when tight.
- **Tilt hinge:** washer, knuckle and nyloc nut add up to 1.6 + 14.7 + 6.0 = 22.3 mm; with two threads past the nut, an M6×25.
- **Clamp nut:** the second nyloc fits A20's 10.4 mm hex slot.

The screws, washer and two nylocs came from JHC's stock on 9 December, so nothing was bought. The steps are in a visual assembly guide: [https://kalevsensei.github.io/mic-display/docs/assembly/](https://kalevsensei.github.io/mic-display/docs/assembly/).

![This shows Eino's printed clamp body A20 (left), the P15 knob with its pocket for the M6×20 head (middle), and D03 with Eino's A22 tilt block on its MI-1 joint (right).](img/fig03_a_a20_a22_printed.jpg|img/fig03_b_p15_knob.jpg|img/fig03_c_d03_on_a22.jpg)

## Components & Design Decisions
### Board: Basic Build vs Waveshare AMOLED
On 14 November I priced a basic build, a Seeed XIAO ESP32C3 with a separate 240 × 240 LCD, at 308 SEK (about €27), but it needed wiring and soldering. I chose the Waveshare board: screen, touch and processor in one piece, a much sharper screen, and a 3D model to design the housing against. It cost £68.28 from The Pi Hut plus a €5.00 import charge.

### Only PC Data vs a Sensor on the Mic
My first plan had a light sensor to read the Yeti's mute light. I dropped it on day one: the display shows only what the PC can read, and Windows' own mute state still shows a muted mic.

### Joint and Clamp: Slide and Friction vs Screws and Drilling
A screwed joint needs a tool every time the display changes stand; the dovetail with a snap catch needs none, at the price of a tight tolerance kept in one shared definition. Eino's arm could not be drilled, so both clamps hold by friction: a U that cannot turn and a pad pushed by a screw.

### Interface: One Face vs Many Faces and a Menu
Firmware 0.3 had eight faces and an eleven-screen touch settings app, like a watch. On the real device the extra screens got in the way: a tap meant for the face opened a menu, and every tap on the arm travels into the microphone. Everything the menu changed can also be changed on the PC, where the user already is, so firmware 0.4 has one face and no menu (Soininen & Laakso, 2026, §11).

## First Prototype
### Initial Design and Assembly
Before any part arrived I built the dial as a web page, the companion page. It runs in Chrome or Edge, measures the microphone and draws the dial exactly as the display would (Figure 4).

The first firmware build on 15 November failed inside the graphics library: "GFX Library for Arduino" 1.6.4 from the Library Manager does not compile against ESP32 core 3.3.10, while Waveshare's copy of the same version does. I pinned that copy by its Git commit with the core and tools, and wrote one setup script per operating system; on 18 November it rebuilt the toolchain from scratch (§1). The same week I found that the red clip ring, at a radius of 219–231 px, would hide under D01's lip, which covers everything outside 212 px, so I moved it to 207.5–211.5 px and made a preview tool that shades the lip (§3).

On 18 November I flashed firmware 0.2.0. The board took 297 level lines from my laptop's microphone over 15 s without a reset, and the needle followed my voice; my verdict was that the meter was "already working quite well". Its weakness: the picture updated at most 25 times a second, so the needle moved in steps.

![This shows the companion page with the demo signal running (left) and the same dial as firmware 0.2.0 draws it on the round screen (right).](img/fig04_a_companion_page.png|img/fig04_b_dial_face.png)

## Second Prototype: 3D Printing
### First Print
I printed the first parts on 19 November on JHC 3D printer 2, a Prusa MK4S with a 0.4 mm high-flow nozzle: D01, D02, A10, A11 and A12 on one plate, sliced in PrusaSlicer 2.9.7 with a profile saved in the project. It took 1 h 54 min 37 s and 54.86 g, about €1.40 of filament.

- **PETG, 0.20 mm layers, 2 perimeters, 15 % infill:** the clamp's stresses are 6.3 MPa in the U wall and 7.1 MPa in the pad, far below the roughly 50 MPa at which PETG yields.
- **No supports:** every part prints flat with 45° slopes under overhangs, so nothing has to be cut out of the dovetail or the nut slots.

### Tolerances & Fit
Each fitting feature got its own allowance instead of one general tolerance:

- **Glass bore:** 49.40 mm for 48.96 mm of glass, 0.22 mm per side, because PETG prints holes slightly small.
- **Clamp U:** 22.7 mm (+0.3/−0.1) for the 15.0 mm bar, the 6.0 mm pad, 1.0 mm of screw travel and two 0.1 mm gaps.
- **Nut slots:** 7.2 mm (+0.3/−0.05) across flats for a 7.0 mm M4 nut, so it drops in but cannot turn.

These limits are on the clamp drawings (Figure 5).

![This shows the A10 clamp saddle drawing with its functional limits (left) and the A12 tilt block with the male MI-1 rail and snap tongue (right).](img/fig05_a_a10_drawing.png|img/fig05_b_a12_tilt_block.png)

## Frame Rate Calculation
### Target Frame Rate Rationale
The PC sends a new level 20 times a second, and with firmware 0.2.0 the needle jumped to each value. My target was up to 60 pictures a second, so the level can ease towards each new value every frame.

### Calculation
The screen has 466 × 466 pixels at 2 bytes each, driven over quad SPI at 40 MHz. With four data lines the write speed is the clock divided by 2 in bytes per second (Espressif Systems, n.d.), so 2 × 10⁷ bytes per second. One full picture takes at least:

$$t_"frame"=(466×466×2)/(2×10^7 )=0.0217 "s"=21.7 "ms"$$

That is longer than one 60 fps frame (16.7 ms), so 60 fps is impossible while every picture is sent whole. Firmware 0.2.0 drew the picture in external PSRAM and then sent all 434 KB, one after the other: at most 25 pictures a second (§2).

Firmware 0.3.0 draws in 8 bands of 60 rows into two 55.9 KB buffers in fast internal memory, hashes every row and sends only the rows that changed, while core 1 draws the next band as core 0 sends the last. The frame time is then the slower of the two, not their sum. On the board drawing took 16.6–16.9 ms and sending 0.8–1.2 ms, so drawing sets the limit:

$$f_"max"=(1000 "ms")/(16.9 "ms")≈59 "fps"$$

The board reports its own speed every 5 s and measured 51–59 frames per second, at the calculated ceiling and more than twice the 25 of 0.2.0. The bus stayed at 40 MHz, the most Espressif specifies for pins routed through the GPIO matrix (§2).

## Prototype 1 Evaluation
### Assembly and Integration
On 19 November I started fitting the board into the printed shell. It had come as Waveshare's "-B" version, inside Waveshare's own case, and the round glass was attached to the case's front ring, so the board could not come out without risking the glass and its ribbon cable.

### Testing Results and Performance Evaluation
The first print was a split result. The clamp (A10, A11, A12) fitted first time; the display holder (D01, D02) could not be used, because with the case on the screen was too wide for D01. The root cause: I had checked D01 and D02 against Waveshare's model of the bare board, not the part I owned, and a CAD check only proves a fit against the model it is given (§6). The same day I kept the case whole and designed a new holder round it, D03:

- **A snap-in cup:** it depends only on the outside sizes on Waveshare's drawing of the case (Ø51.00 mm, the front bevel, the buttons, the USB-C port) and needs no screws.
- **Five fingers with a 45° lip** catch the case's bevel by 0.60 mm at 1.34 % strain; six crush ribs take up the play, and notches and a 13 × 7.5 mm window free the buttons and the USB-C plug.
- **The same MI-1:** the dovetail is cut by the same code as on D02, whose volume stayed 9,438.65 mm³ when that code was shared, so D03 slides onto every rail like D02.

D03 measures Ø54.6 × 18.3 mm and passed all 16 of its fit checks (Figure 6).

![This shows the D03 holder that replaced D01 and D02: the cup with its five snap fingers and crush ribs (left), and its back with the same female MI-1 dovetail (right).](img/fig06_a_d03_inside.png|img/fig06_b_d03_back.png)

## Version 2 Prototype & Evaluation
### What Changed in the Firmware
After seeing 0.2.0 on the glass I asked for a cleaner, Apple-style look and a more responsive screen. Firmware 0.3.0, flashed on 19 November, brought **eight watch faces** and the drawing pipeline above (Figure 7).

| Feature | Firmware 0.2.0 | Firmware 0.3.0 | Why 0.3.0 is Better |
|---|---|---|---|
| Frame rate | At most 25 per second | 51–59 per second, measured | The level moves smoothly |
| Drawing memory | Whole picture in external PSRAM | 8 bands in two 55.9 KB internal buffers | Internal memory is faster |
| Data sent per frame | All 434 KB | Only the rows that changed | Most frames send far less |
| Drawing and sending | One after the other | In parallel on two cores | Frame time is the slower of the two |
| Motion | Jumped 20 times a second | Eases every frame (30 ms up, 80 ms down) | Reads like a real meter |

![This shows three of the eight faces of firmware 0.3.0: rings (left), the big number (middle) and the modular face with sample rate, clips and loudness (right).](img/fig07_a_rings.png|img/fig07_b_big_number.png|img/fig07_c_modular.png)

### Electronics and the Windows PC App
The electronics stayed one board on one USB-C cable, with nothing soldered and nothing on the microphone. On 0.3.0 every PC setting on the display said "Needs the PC app": a browser may not change Windows sound settings, a security limit rather than a bug (§4). So I wrote a small Windows tray app in Python that replaces the browser as the data source. It finds the board by its USB ID, measures the default microphone sample by sample (level 20 times a second, BS.1770 loudness 4 times a second), and switches mute, devices and volumes through Windows Core Audio.

Only one program can hold a serial port, and after a sleep a port can look open while nothing arrives. The app shows "busy: close the companion page" and retries every 2 s, and treats 12 s without a line from the board, which says hello every 5 s, as a dead link (§5).

### Mounting All Together
When Eino took over the clamp, I put the joint into a shared kit generated from the code that cuts D03: a reference rail, D03 in the joint's frame and a checker that passes a correct part and fails one moved by 0.3 mm (§7). His A22 rail, measured from his print file, is 19.25, 16.07 and 2.75 mm against my 19.25, 16.08 and 2.75 mm, so D03 needed no change.

Since 3 December printer 2 has been a Prusa MK3S with a regular 0.4 mm nozzle, so my MK4S file no longer fitted the machine; I made a second slicer profile and re-sliced D03 (§8). Eino's plate printed on 4 December (4 h 19 min, 46 g) and D03 on 8 December (1 h 03 min, 11.07 g). The board snapped into D03, and D03 slid onto Eino's A22 (Figure 3).

### First Test
I tested version 2 on my laptop on 19 November with firmware 0.3.1 and the PC app, after recording the audio settings so they could be restored exactly. All 22 end-to-end checks passed:

- **Display to Windows:** commands sent over the serial link exactly as the display sends them changed Windows, and the display held the new value 0.03–0.12 s later.
- **Windows to display:** a change made in Windows appeared on the display 0.08–0.5 s later.
- **Robustness:** a busy port, a missing port and a second copy of the app caused no crash.

The app used about 0.7 % of the laptop's processor and 109 MB of memory.

## Version 3: One Face (Firmware 0.4)
### What the Real Device Showed
Using version 2 on the real device showed two problems. The first was "No signal" whenever the room was quiet (Figure 8). Recorded between words, the laptop's AMD microphone array sent exact digital zeros, 2.5 s of 100 % zero samples, because of its noise suppression. The firmware showed "No signal" after 3 s below −55 dBFS, so a working microphone in a quiet room met the rule. Firmware 0.4.0 calls that state "Quiet"; a real loss of signal is no lines from the PC at all ("Waiting for PC"), and a muted mic reads "Muted" from Windows (§9).

The second was the menus. Firmware 0.4.1 removed the settings app from the code altogether, about 350 lines (§11): brightness, screen sleep, peak hold and orientation are fixed values, a touch only wakes the screen, and the authors moved to a 2 s start-up screen. Firmware 0.4.2 also took the "Live" word and the clock off the face. What is left is a level ring over 240° (green to −18 dBFS, yellow to −6, red above, with a peak tick), the level in dB or "Quiet", the loudness in LUFS, the clip count once anything clipped, "Muted" in red when the mic is muted, and "By Kalev & Eino" at the bottom (Figure 9). The companion page draws exactly the same face.

![This shows D03 on the desk with firmware from before 0.4.0 reading "No signal" in a quiet room (left), and the same state on firmware 0.4.2, "Quiet", as its preview tool draws it (right).](img/fig08_a_no_signal_on_desk.jpg|img/fig08_b_quiet.png)

![This shows firmware 0.4.2 as drawn by its own code: the start-up screen with the authors (left), the face while speaking (middle), and the face with the microphone muted (right).](img/fig09_a_startup.png|img/fig09_b_live.png|img/fig09_c_muted.png)

### Orientation in Software
In D03 the USB-C cable leaves at the bottom, but the panel's own "up" has the port on the left, and the CO5300 controller can mirror but not rotate. All drawing now works in logical coordinates and the pixel writer turns each pixel onto the panel, so another mount direction is one value in the firmware (§10).

### First Full Assembly
On 9 December I flashed firmware 0.4.1 (622,592 bytes, 20 % of the program space) and assembled the whole unit for the first time: the board in D03 on Eino's A22, the M6×25 hinge with washer and nyloc, and the M6×20 knob screw in P15. Clamped on a plywood test post and fed by the PC app, it read Live, −56 dB and −59 LUFS, upright, with the cable leaving at the bottom (Figure 10).

![This shows the assembled unit on a plywood test post with the 0.4.1 build reading Live, −56 dB and −59 LUFS (left), and the M6 hinge on A22 with the P15 knob on A20 (right).](img/fig10_a_assembled_live.jpg|img/fig10_b_hinge_and_knob.jpg)

Still to do: mounting it on Eino's arm, using it in his real sessions, and a one-file installer of the PC app for his PC.

## Key Findings and Reflection
- **Test against reality early:** the glass glued to its case and the digital zeros in a quiet room were invisible in CAD and in theory and obvious within minutes on the bench (§6, §9).
- **Measure, then optimise:** a speed report built into the firmware turned "it feels slow" into numbers, and sending only changed rows raised the rate from 25 to 51–59 frames per second (§2).
- **Make interfaces explicit and pin everything:** one text protocol served the web page and the PC app, the MI-1 kit let two people in two CAD tools design halves that fit, and pinned libraries and per-printer profiles survived a new computer and a new printer (§1, §4, §7, §8).
- **Design for the person at the microphone:** the best changes were removals, one face instead of eight, no menu and "Quiet" instead of an alarm (§9, §11).

## Conclusion
I built a round 1.75-inch display that shows a microphone's live state from what the PC can read: level, loudness, clips and mute, on one face, over one USB cable, with my own firmware, a companion web page and a Windows app. The first display holder failed because the glass is fixed to its case; its snap-in replacement kept the same joint and fitted Eino's own clamp without a change. On my laptop the display ran at 51–59 frames per second, passed 22 of 22 end-to-end checks and followed Windows within 0.5 s, and the assembled unit ran live on a test post. So a small display on a microphone stand can show what the PC hears, fast and clearly enough to read at a glance. The last step is fitting it on Eino's arm.

## References
- Bayer MaterialScience. (n.d.). Snap-fit joints for plastics: A design guide. https://fab.cba.mit.edu/classes/S62.12/people/vernelle.noel/Plastic_Snap_fit_design.pdf
- Espressif Systems. (n.d.). SPI master driver: ESP32-S3. ESP-IDF Programming Guide. https://docs.espressif.com/projects/esp-idf/en/stable/esp32s3/api-reference/peripherals/spi_master.html
- International Telecommunication Union. (2023). Algorithms to measure audio programme loudness and true-peak audio level (Recommendation ITU-R BS.1770-5). https://www.itu.int/rec/R-REC-BS.1770
- Soininen, K., & Laakso, E. (2026). Engineering challenges and solutions. Mic Stand Audio Display [Source code and documentation]. GitHub. https://github.com/KalevSensei/mic-display/blob/main/docs/ENGINEERING.md
- The Engineering ToolBox. (2018). Bolt torque calculator: Loads and preloads. https://www.engineeringtoolbox.com/bolt-torque-load-calculator-d_2065.html
- Waveshare. (n.d.). ESP32-S3-Touch-AMOLED-1.75. Waveshare Wiki. https://www.waveshare.com/wiki/ESP32-S3-Touch-AMOLED-1.75
- Wikipedia contributors. (n.d.). dBFS. Wikipedia. https://en.wikipedia.org/wiki/DBFS
