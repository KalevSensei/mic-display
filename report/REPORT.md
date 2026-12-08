# Mic Stand Audio Display
[TOC]
## Introduction
### Origin of the Idea
The idea came from my classmate Eino's microphone. Eino had designed and built his own boom arm for a Blue Yeti, and when you talk into a microphone on an arm you never really know what the computer is hearing: whether the level is too low, whether it is clipping, or whether the mic is muted at all. On 14 November 2026 I wrote the idea down in my own words: a display that sits on his microphone stand, is connected to his computer and shows the microphone's current state, "maybe even like a dial or something".

I decided to build and test everything on my own PC and microphone first, and to mount it on Eino's arm and install the software on his PC at the end. That split the project into two halves: the electronics and software on my desk, and the printed parts that hold the display on a stand.

### Project Purpose
The purpose was to learn how a small embedded display can show live data from a PC, and how to design printed parts that fit a real product and a real stand first time. My learning goals were:

- **Embedded software:** programming an ESP32-S3 board with a round touch screen and sending data from the PC to it over USB.
- **Audio measurement:** understanding what a level in dBFS and a loudness in LUFS mean, and measuring them correctly.
- **CAD and fit:** designing printed parts as code in CadQuery, checking them against the manufacturer's 3D model before printing, and defining one joint that every stand adapter can share.

I used an AI coding assistant to write and check the CAD scripts, the firmware and the PC app from my instructions; every decision, hardware test and print is recorded with its date in the project's public repository.

(Can a small display on a microphone arm show what the PC hears, fast and clearly enough to read at a glance?)

## Theoretical Framework
### Signal Level in Decibels Full Scale (dBFS)
A digital audio signal is a stream of numbers between −1 and +1. Levels are given in decibels relative to the largest possible value, so 0 dBFS is the maximum digital level and every real signal is a negative number of dBFS (Wikipedia contributors, n.d.).

- **Logarithmic scale:** a sample with amplitude A has a level of 20·log10(A), so half of full scale is about −6 dBFS (Wikipedia contributors, n.d.). The dial therefore runs from −60 to 0: each 20 dB is a factor of ten in amplitude.
- **Clipping:** a signal that reaches full scale is flattened, and that cannot be repaired afterwards. My PC app counts a clip at 98 % of full scale or more, just under 0 dBFS:

$$L_"clip"=20×log_10 (0.98)=−0.18 "dBFS"$$

### Loudness in LUFS (ITU-R BS.1770)
Level says how close the signal is to the maximum, not how loud it sounds. ITU-R BS.1770 measures loudness by passing the signal through a "K" frequency weighting, taking its mean square, and gating it in 400 ms blocks that overlap by 75 %, with an absolute gate at −70 LKFS and a relative gate 10 dB below the measured level (International Telecommunication Union, 2023). LKFS and LUFS are the same unit.

- **The constant −0.691:** it cancels the K-weighting gain at 1 kHz, so a full-scale 1 kHz sine reads −3.01 LKFS (International Telecommunication Union, 2023).
- **Worked check:** a sine with a peak amplitude of 0.1 (−20 dBFS) has a mean square of 0.1²/2, so:

$$L_K=10×log_10 ((0.1^2)/2)=−23.0 "LUFS"$$

My PC app read exactly −23.0 LUFS for a 1 kHz tone at −20 dBFS, at both 48 kHz and 44.1 kHz, which showed that the weighting and gating were implemented correctly.

### Cantilever Snap-Fit Joints
A snap fit is a flexible finger with a hook that bends while two parts are pushed together and springs back behind an edge. For a finger of constant rectangular section the allowed deflection is y = 0.67·ε·l²/h, where ε is the strain at the root, l the finger length and h its thickness (Bayer MaterialScience, n.d.). Turned around, it gives the strain for a known deflection.

- **D03's fingers:** the second display holder (D03) grips the display with five PETG fingers, each 10.8 mm long and 1.6 mm thick, which must deflect 0.65 mm (a 0.60 mm catch plus 0.05 mm clearance):

$$ε=(1.5×1.6×0.65)/(10.8^2 )=0.0134=1.34 "%"$$

1.34 % is well under the 2.5 % limit I set for PETG in the CAD checks (PETG yields at about 4–5 %), so the fingers can snap on and off many times.

### Clamping Force from Screw Torque
The clamp on Eino's arm squeezes the aluminium bar with two set screws. A screw's axial force follows T = K·F·d, where T is the torque, d the screw diameter and K ≈ 0.2 for dry steel (The Engineering ToolBox, 2018). Tightened snug with the short arm of a 2 mm hex key, about 0.1 N·m each, the two M4 screws give:

$$F=(2×0.1)/(0.2×0.004)=250 "N"$$

Assuming a friction coefficient of 0.25 on the two clamped faces, a 20 N push along the bar needs only 20/(2 × 0.25) = 40 N of squeeze, a margin of 6.2 times. The bar is safe: the bending stress in the tube face is 11.6 MPa, against about 120 MPa at which aluminium 6060-T5 yields.

## Component Design & Manufacturing
### Display Unit Vol. 1 (D01 shell and D02 back)
The display is a Waveshare ESP32-S3-Touch-AMOLED-1.75: a round 1.75-inch AMOLED screen of 466 × 466 pixels with a CO5300 driver, a touch controller and the processor on one board (Waveshare, n.d.). There is nothing to wire: one USB-C cable powers it and carries the data.

The first housing had two printed parts. The D01 shell holds the glass behind a 1.2 mm lip, with the USB-C opening at the bottom. The D02 back closes it with M2×6 screws into the board's own standoffs and carries the female half of the mounting joint. Together they measured Ø53.4 × 20.0 mm. Both were checked in CadQuery against Waveshare's 3D model of the board: zero overlap, 0.22 mm clearance round the glass and 0.57 mm behind the pin header (Figure 1).

### Mounting Interface MI-1
One display unit should fit every stand, so only a small adapter changes per stand. They meet at one fixed joint, MI-1: a dovetail channel 20.00 mm wide at its floor and 16.54 mm at its face, 3.00 mm deep, with 60° flanks, open at the bottom and stopped at the top. The male rail sits 0.20 mm off the flanks, and a flexible tongue on it clicks a 1.2 mm bump into a 0.4 mm groove with 0.15 mm of preload, so the display does not wobble. It slides down on and pulls up off, with no tools, and its numbers never change once printed.

### Desk Foot A00
The desk foot is adapter number zero: a stand with the male rail that holds the display 15° back on my desk, so I could test the joint while the clamp for Eino's arm was being designed. From a seated eye the glass is seen 21° off its axis, where an AMOLED shows no colour shift.

![This shows the first display unit as CAD line renders: the D01 shell (left), the D02 back with the female MI-1 dovetail and its snap groove (middle), and the display on the A00 desk foot (right).](img/fig01_a_d01_shell.png|img/fig01_b_d02_back.png|img/fig01_c_desk_foot_assembly.png)

### Stand Adapter #1 for Eino's Arm (A10, A11, A12)
Eino sent me his arm as a SolidWorks Pack and Go on 17 November. The adapter sits on the arm's upper bar, a 30 × 15 × 1.5 mm aluminium tube, 72 mm from the head pivot bolt: further back the spring plugs are in the way, further forward the head fork. It has three printed parts:

- **A10 clamp saddle:** a U that hangs under the bar, with an outrigger arm and a tilt knuckle. Its walls end 0.5 mm below the top of the bar, so the Yeti can still fold down onto it.
- **A11 pressure pad:** pushed against the bar by two M4×10 set screws in captive nuts, only on 2.5 mm strips next to the tube's walls, so the faces do not bend.
- **A12 tilt block:** the male MI-1 rail on one face and a friction hinge on an M5×25 screw with a nyloc nut on the other. The hinge holds 1.31 N·m; a 5 N press on the edge of the glass, 54.6 mm away, gives only 0.27 N·m.

The display sits 110 mm out on the user's right, beside the Yeti head (Figure 2); Eino chose the right side on 19 November. Traced in CAD through 117 head poses and 137 arm poses, it touches nothing, stays 389–401 mm from the eye and never covers the monitor. All 31 fit checks passed.

![This shows stand adapter #1 (blue) under the upper bar of Eino's arm, with the display unit (black) beside the head, rendered from Eino's own CAD model of the arm.](img/fig02_clamp_on_arm.png)

## Components & Design Decisions
### Board: Basic Build vs Waveshare AMOLED
I priced two builds on 14 November. The basic build, a Seeed XIAO ESP32C3 with a separate 1.28-inch 240 × 240 LCD, cost 308 SEK (about €27) but needed wiring and soldering. I chose the Waveshare board: screen, touch and processor in one piece, native USB, a much sharper screen, and Waveshare's example code and 3D model, which let me design the housing before it arrived. I bought it from The Pi Hut, which met my rule for sellers (a physical shop, or 300 Trustpilot reviews and a real online presence): £68.28 with DHL Express plus a €5.00 import charge, delivered three days after the order.

### Only PC Data vs a Sensor on the Mic
My first plan had a light sensor to read the Yeti's mute light. I dropped it on day one: the display shows only what the PC can read. The Yeti's mute still shows, because the level falls to silence and after 3 s the display says "No signal".

### Joint: Dovetail Slide vs Screws
A screwed joint needs a tool every time the display changes stand. The dovetail with a snap catch needs none and lets one display serve any number of adapters; the price was a tight tolerance, kept in one shared definition.

### Clamp: Set Screws and Pad vs Drilling the Bar
Eino's arm is his design and could not be drilled, and a strap round the tube would have stopped the Yeti folding down. The U with a pad holds by friction alone, cannot turn because of its shape, and still carries itself, the display and a 5 N press with only 10 % of its squeeze left.

### Hardware: As Designed vs Redesign for Other Screws
The lab was said to have only M3 screws and Eino's stock is M6 and M8. On 18 November Eino decided to buy the hardware as designed rather than redesign: M4 set screws and nuts and the M5 hinge set, €14.24 at K-Rauta.

## First Prototype
### Initial Design and Assembly
Before any part arrived I built the dial as a web page, the companion page. It runs in Chrome or Edge, measures the microphone's level, peak and clipping and draws the needle dial exactly as the display would; a demo signal runs it without a microphone. The display then only had to copy something already tested against a real microphone (Figure 3).

The board arrived on 17 November. On 18 November I flashed firmware 0.2.0 over USB. The board took 297 level lines from my laptop's microphone over 15 s (from −96 to −56 dBFS) without a reset, and the needle followed my voice on the glass; my verdict that day was that the meter was "already working quite well". The prototype proved the data path from PC to glass, and showed its weakness: the picture updated at most 25 times a second, so the needle moved in steps.

![This shows the companion page in the browser with the demo signal running (left) and the same needle dial as the display's firmware draws it on the 466 × 466 round screen (right).](img/fig03_a_companion_page.png|img/fig03_b_dial_face.png)

## Second Prototype: 3D Printing
### First Print
I printed the first parts on 19 November on JHC 3D printer 2, a Prusa MK4S with a 0.4 mm high-flow nozzle: D01, D02 and the clamp parts A10, A11 and A12 on one plate. I sliced it in PrusaSlicer 2.9.7 with a profile saved in the project: Prusament PETG, 0.20 mm layers, 2 perimeters, 15 % infill, no supports. It took 1 h 54 min 37 s and 54.86 g, about €1.40 of filament.

- **PETG:** tougher than PLA, which matters for the snap tongue and the clamp.
- **2 perimeters, 15 % infill:** the clamp's stresses are 6.3 MPa in the U wall and 7.1 MPa in the pad, far below the roughly 50 MPa at which PETG yields.
- **No supports:** every part prints flat on its largest face with 45° slopes under overhangs, so nothing has to be cut out of the dovetail or the nut slots.

### Tolerances & Fit
Each fitting feature got its own allowance instead of one general tolerance:

- **Glass bore:** 49.40 mm for 48.96 mm of glass, 0.22 mm per side, because PETG prints holes slightly small.
- **Clamp U:** 22.7 mm (+0.3/−0.1) for the 15.0 mm bar, the 6.0 mm pad, 1.0 mm of screw travel and two 0.1 mm gaps.
- **Nut slots:** 7.2 mm (+0.3/−0.05) across flats for a 7.0 mm M4 nut, so it drops in but cannot turn.

These limits are on the clamp drawings (Figure 4), so anyone printing it knows which sizes matter.

![This shows the A10 clamp saddle drawing with its functional limits (left) and the A12 tilt block with the male MI-1 rail and the snap tongue (right).](img/fig04_a_a10_drawing.png|img/fig04_b_a12_tilt_block.png)

## Frame Rate Calculation
### Target Frame Rate Rationale
The PC sends a new level 20 times a second, and with firmware 0.2.0 the needle jumped to each value. My target was up to 60 pictures a second, so the needle can ease towards each new value every frame. The question was whether the link between the processor and the screen could carry that.

### Calculation
The screen has 466 × 466 pixels at 2 bytes each and is driven over quad SPI at 40 MHz. With four data lines the maximum write speed is the clock divided by 2 in bytes per second (Espressif Systems, n.d.), so 2 × 10⁷ bytes per second. One full picture takes at least:

$$t_"frame"=(466×466×2)/(2×10^7 )=0.0217 "s"=21.7 "ms"$$

That is longer than one 60 fps frame (16.7 ms), so 60 fps is impossible while every picture is sent whole. Firmware 0.2.0 drew the whole picture and then sent all 434 KB, one after the other, capped at 25 pictures a second.

Firmware 0.3.0 changed both halves. It draws in 8 bands of 60 rows into two 55.9 KB buffers in fast internal memory, hashes every row and sends only the rows that changed: by my estimate a typical frame changes 150–300 of the 466 rows, about 8–18 ms of sending. And core 1 draws the next band while core 0 sends the last one, so the frame time is the slower of the two, not their sum. On the board drawing took 16.6–16.9 ms and sending 0.8–1.2 ms, so drawing sets the limit:

$$f_"max"=(1000 "ms")/(16.9 "ms")≈59 "fps"$$

The board reports its own speed every 5 s and measured 51–59 frames per second, at the calculated ceiling and more than twice the 25 of firmware 0.2.0.

## Prototype 1 Evaluation
### Assembly and Integration
On 19 November, the day of the print, I started fitting the board into the printed shell. It had come as Waveshare's "-B" version, the board inside Waveshare's own case. The case back came off with three screws and two more held the board, but the round glass was attached to the front ring of the case, so the board could not come out without risking the glass and its ribbon cable.

### Testing Results and Performance Evaluation
The first print was a split result. The clamp (A10, A11, A12) came out right first time. The display holder (D01 and D02) could not be used: with the case on, the screen was too wide for D01.

The root cause was the reference model. I had checked D01 and D02 against Waveshare's model of the bare board, while I owned the version with its glass fixed to a case, and a CAD check only proves a fit against the model it is given. Cutting the case would have damaged the screen, so the same day I kept the case whole and designed a new holder round it, D03:

- **A snap-in cup, not a new back cover:** a new cover on Waveshare's screws depended on four numbers I did not have; the cup depends only on the outside sizes on Waveshare's drawing of the case (Ø51.00 mm, the front bevel, the buttons, the USB-C port) and needs no screws.
- **Five fingers with a 45° lip** catch the case's front bevel by 0.60 mm, 3.0 mm outside the touch area, at 1.34 % strain; six crush ribs take up the play, and notches and a 13 × 7.5 mm window free the buttons and the USB-C plug.
- **The same MI-1:** the dovetail is cut by the same code as on D02, so D03 slides onto the desk foot and the clamp exactly like D02; the two channels differ by 0.0000 mm³ in CAD.

D03 measures Ø54.6 × 18.3 mm, passed all 16 of its fit checks (Figure 5), and slices to 29 min 32 s and 10.69 g on the MK4S.

![This shows the D03 display holder that replaced D01 and D02: the cup with its five snap fingers, crush ribs and button notches (left), and its back with the same female MI-1 dovetail (right).](img/fig05_a_d03_inside.png|img/fig05_b_d03_back.png)

## Version 2 Prototype & Evaluation
Version 2 kept the board, the joint and the clamp, and changed what the first prototype showed to be weak: the display holder (D03), the firmware and the PC side.

### What Changed in the Firmware
After seeing 0.2.0 on the glass I asked for a cleaner, Apple-style look, a more responsive screen and more faces. Firmware 0.3.0, flashed on 19 November, brought **eight watch faces** to swipe between and the drawing pipeline above (Figure 6). A swipe follows the finger and moves on past a fifth of the screen (93 px) or a flick faster than 0.35 px/ms. For the text I used Inter, a free look-alike of Apple's SF Pro, which may not be redistributed.

| Feature | Firmware 0.2.0 | Firmware 0.3.0 | Why 0.3.0 is Better |
|---|---|---|---|
| Frame rate | At most 25 per second | 51–59 per second, measured | The needle moves smoothly |
| Drawing memory | Whole picture in external PSRAM | 8 bands in two 55.9 KB internal buffers | Internal memory is faster |
| Data sent per frame | All 434 KB | Only the rows that changed | Most frames send far less |
| Drawing and sending | One after the other | In parallel on two cores | Frame time is the slower of the two, not the sum |
| Needle motion | Jumped 20 times a second | Eases every frame (30 ms up, 80 ms down) | Reads like a real meter |

![This shows three of the eight watch faces drawn by firmware 0.3.0: rings for level, peak and talk time (left), the big number (middle) and the modular face with sample rate, clip count and loudness (right).](img/fig06_a_rings.png|img/fig06_b_big_number.png|img/fig06_c_modular.png)

### Electronics
The electronics stayed one Waveshare board on one USB-C cable, with nothing soldered and nothing on the microphone. A screen-sleep setting (15 min by default) turns it dark when nobody records, so the AMOLED does not keep a ghost of the static dial.

### Software: the Windows PC App
On 0.3.0, five of the six PC settings on the display said "Needs the PC app", because a web page cannot change Windows sound settings. So I wrote a small Windows app in Python that replaces the browser as the data source. It sits in the notification area, finds the board by its USB ID, measures the default microphone sample by sample (level 20 times a second, BS.1770 loudness 4 times a second), and makes mic mute, input device, input volume, output device, PC volume and output mute live through Windows Core Audio (Figure 7).

![This shows three of the display's settings screens working with the PC app: microphone muted (left), input volume (middle) and PC volume (right).](img/fig07_a_mic_mute.png|img/fig07_b_input_volume.png|img/fig07_c_pc_volume.png)

### Mounting All Together
The display is the Waveshare case snapped into D03, which slides onto any MI-1 rail. On 3 December Eino decided to move the display on his arm and redesign the stand-side clamp himself, so I put the joint into a shared kit: a reference rail, D03 in the joint's frame, test coupons and a checker every stand-side part must pass. Eino's new parts (A20, A21, A22 and a knob) were printed on 4 December on printer 2, by then a Prusa MK3S with a 0.4 mm nozzle: 4 h 19 min, 46 g. His A22 rail measures 19.25, 16.07 and 2.75 mm against my 19.25, 16.08 and 2.75 mm, so D03 needs no change; its MK3S file is ready (1 h 03 min, 11.07 g).

### First Test
I tested version 2 on my laptop on 19 November with firmware 0.3.1 and the PC app, after recording the laptop's audio settings so they could be restored exactly. All 22 end-to-end checks passed:

- **Display to Windows:** the display's commands, sent over the serial link exactly as the display sends them, changed Windows each time, and the display held the new value 0.03–0.12 s later.
- **Windows to display:** a change made in Windows appeared on the display 0.08–0.5 s later.
- **Robustness:** a busy port, a missing port and a second copy of the app were all handled without a crash.

Touch worked on the glass: a tap on the face opened the settings app.

### Performance
On the desk the display does what it set out to do: the needle moves at up to 59 frames per second, the loudness matches the standard's reference tone, and the PC's sound settings change from the arm in under half a second. The app uses about 0.7 % of the laptop's processor and 109 MB of memory. Still to do: print D03, buy the screws, tap each PC setting on the glass, and fit the display on Eino's arm.

## Key Findings and Reflection
- **Check against the part you bought:** D01 and D02 passed every CAD check and still did not fit, because the model was of the bare board. D03 was designed from the drawing of the exact version in my hand.
- **Speed comes from sending less:** a full picture takes 21.7 ms at 40 MHz, so only sending changed rows, and drawing while sending, raised the rate from 25 to 51–59 frames per second.
- **One shared joint makes two designers independent:** MI-1 was fixed early, so Eino could redesign the whole clamp himself and his rail still matched mine to 0.01 mm.
- **Test the software before the hardware arrives:** the dial built as a web page first meant the display worked on the day it was flashed.

## Conclusion
I built a round 1.75-inch touch display that shows a microphone's live state from what the PC can read: a needle dial, clipping, loudness and seven other faces, plus a settings app that changes the PC's sound settings from the microphone arm. It runs on one USB cable with my own firmware, a companion web page and a Windows app. I designed every printed part as code and checked it against the manufacturer's models; the clamp came out right first time, and the first display holder, which failed because the glass is fixed to its case, was replaced by a snap-in holder on the same joint. On my laptop the display ran at 51–59 frames per second, passed 22 of 22 end-to-end checks and followed Windows in under 0.5 s. So a small display on the microphone arm can show what the PC hears, fast and clearly enough to read at a glance. The last step is printing D03 and fitting it on Eino's arm.

## References
- Bayer MaterialScience. (n.d.). Snap-fit joints for plastics: A design guide. https://fab.cba.mit.edu/classes/S62.12/people/vernelle.noel/Plastic_Snap_fit_design.pdf
- Espressif Systems. (n.d.). SPI master driver: ESP32-S3. ESP-IDF Programming Guide. https://docs.espressif.com/projects/esp-idf/en/stable/esp32s3/api-reference/peripherals/spi_master.html
- International Telecommunication Union. (2023). Algorithms to measure audio programme loudness and true-peak audio level (Recommendation ITU-R BS.1770-5). https://www.itu.int/rec/R-REC-BS.1770
- The Engineering ToolBox. (2018). Bolt torque calculator: Loads and preloads. https://www.engineeringtoolbox.com/bolt-torque-load-calculator-d_2065.html
- Waveshare. (n.d.). ESP32-S3-Touch-AMOLED-1.75. Waveshare Wiki. https://www.waveshare.com/wiki/ESP32-S3-Touch-AMOLED-1.75
- Wikipedia contributors. (n.d.). dBFS. Wikipedia. https://en.wikipedia.org/wiki/DBFS
