# Engineering challenges and solutions

Mic Stand Audio Display · Kalev Soininen, Eino Laakso · LAB University of Applied Sciences, Engineering Curiosity, 2026 · CC BY 4.0

## About this project

We built a round 1.75" display that clips onto a microphone arm and shows, at a glance, what the PC's microphone is doing: whether it is live or muted, how loud it is, its loudness in LUFS, whether it clipped, and the time. It has one face and no menus; the Windows PC app that feeds it can also switch the microphone mute, devices and volumes. Kalev Soininen built the display unit, the firmware, the Windows PC app and the companion web page; Eino Laakso designed the microphone arm and the clamp that carries the display on it. The aim of the course project was to take one idea from a sketch to a working, mounted device, and to learn the hardware, software and fabrication steps on the way.

This document records the problems we met while building it, in the order they happened. Every section gives the problem as we observed it, the evidence or measurement, the root cause, the solution, where the solution lives in the code, and what we learned. The code carries a matching "Design note: docs/ENGINEERING.md §N" comment at each place, so the essay and the code can be read side by side. Dates and numbers come from the project log, `docs/records/LOG.md`, and the build plan, `docs/records/PLAN.md`.

System in one line: the PC (Windows PC app, or the companion page in Chrome) measures the microphone and sends text lines over USB serial; the ESP32-S3 board draws the face and reports back its version and speed (protocol: `docs/PROTOCOL.md`).

---

## §1 The graphics library did not compile

**Observed (2026-11-15).** The first build of the firmware for the Waveshare ESP32-S3-Touch-AMOLED-1.75 failed inside the graphics library, before any of our own code ran.

**Evidence.** "GFX Library for Arduino" 1.6.4 from the Arduino Library Manager does not compile against the Espressif ESP32 Arduino core 3.3.10, which the board's documentation requires. Waveshare's demo repository ships its own copy of the same library version, and that copy compiles.

**Root cause.** Waveshare's copy carries a fix for core 3.3.10 that the published 1.6.4 release does not; the version number alone does not identify the code.

**Solution.** We pinned the exact library copies by Git commit (`e4344e7` of waveshareteam/ESP32-S3-Touch-AMOLED-1.75) together with the core, the arduino-cli version and the slicer in `env/pins.json`, and wrote one setup script per operating system that builds the whole toolchain outside the repository. Tested from scratch on 2026-11-18: the script installed everything and `md fw-build` compiled the firmware (617,478 bytes at the time).

**In the code.** `env/pins.json`; `scripts/setup-windows.ps1`, `scripts/setup-macos.sh`; `scripts/md.py` (`cmd_toolchain`, `cmd_doctor`); the build note in the header of `firmware/mic_display/mic_display.ino`.

**Lessons.** A version number is not a build: pin the exact source of every dependency and make the environment reproducible from one script, so a second computer (Eino's) builds the same thing.

## §2 The screen was too slow: 25 frames a second

**Observed (2026-11-19).** Firmware 0.2.0 worked on the glass ("the metre was already working quite well"), but the level indicator moved in visible steps and touch felt slow.

**Evidence.** 0.2.0 drew the whole 466 × 466 picture into PSRAM and sent all 434 KB over the QSPI bus on every redraw, one after the other. That capped the screen at 25 redraws a second; the level jumped 20 times a second, once per serial line from the PC; a lifted finger was only noticed after 120 ms without a touch report.

**Root cause.** Two costs were paid in series on every frame (drawing in slow external RAM, then sending the full frame), although most rows of the picture do not change from one frame to the next.

**Solution (firmware 0.3.0).**
1. Draw the screen in 8 bands of 60 rows into two 55.9 KB buffers in fast internal RAM instead of PSRAM.
2. Give every row a 32-bit FNV-1a hash and send only the rows whose hash changed, as full-width runs that start on an even row with an even height (the CO5300 controller's window rule).
3. Run the sending on the second core: core 0 sends band k over QSPI while core 1 draws band k+1.
4. Ease the level, the peak tick and page movement on every frame (attack 30 ms, release 80 ms), so motion is smooth without the PC sending more data.
5. End a touch on the controller's own release report after 25 ms (120 ms fallback).

We first estimated 40–60 frames a second. The board reports its real speed every 5 s in a `C,perf` line, so we measured it instead of trusting the estimate.

**Result (measured on the board, 2026-11-19).** 16.6–16.9 ms to draw a frame, 0.8–1.2 ms to send it, **51–59 frames a second** (0.2.0: at most 25). Sending fell from the largest cost to about a twentieth of the drawing time, so drawing is now the limit. The QSPI clock stayed at 40 MHz, because the display pins pass through the ESP32-S3's GPIO matrix, which Espressif only specifies up to 40 MHz; 80 MHz is one build flag (`-DMD_QSPI_HZ`) for a later test.

**In the code.** `firmware/mic_display/mic_display.ino`: `drawFrame` (bands, `hashRow`, runs), `pushTask` (core 0), `reportPerf`; `firmware/mic_display/ui.h`: `renderBand`, `animate`.

**Lessons.** Measure before and after on the real hardware, and build the measurement into the product (`C,perf`); the biggest win came from not sending work that had not changed, not from a faster bus.

## §3 Part of the picture would have been hidden by our own shell

**Observed (2026-11-15, while designing the touch interface).** Comparing the screen layout with the printed shell showed that the red clip ring would sit under the shell's lip.

**Evidence.** The shell covers the glass outside a 424 px circle (radius 212 px). The clip ring was drawn at radius 219–231 px: invisible once mounted.

**Root cause.** The screen layout and the housing were designed separately, and the housing's visible window was not a constraint in the drawing code.

**Solution.** The clip ring moved to radius 207.5–211.5 px and every element now stays inside radius 212. The preview tool renders every screen from the firmware's own drawing code and shades the shell's lip on the contact sheet, so the check is visual and repeatable; the device name was cut with "..." at 190 px to stay clear of the ring.

**In the code.** `firmware/mic_display/ui.h`: `clipRing`; `firmware/tools/previews.py` (`sheet`, the lip shading); `firmware/tools/preview/preview.cpp`.

**Lessons.** The mechanical design is an input to the software design: put the physical limit (the 212 px window) into the drawing rules and check it with a tool, not by eye.

## §4 A browser cannot change Windows sound settings

**Observed (2026-11-19).** With firmware 0.3.0 (which still had a touch settings app, see §11) the settings app opened, but every PC setting was greyed out with "Needs the PC app".

**Evidence.** The companion page runs in Chrome and can read the microphone and pick which input it measures (Web Audio, Web Serial), but a browser has no access to Windows' microphone mute, volumes or default devices.

**Root cause.** A deliberate browser security limit, not a bug: web pages may not change system settings.

**Solution.** A small Windows tray application in Python replaces the page as the data source and answers the display's setting commands:
- measurement from every sample of the default recording device through WASAPI (PortAudio via `sounddevice`), channels mixed to mono: RMS level with VU-like ballistics (attack 50 ms, release 300 ms), peak since the previous line, clip at 98 % of full scale or more;
- loudness per ITU-R BS.1770: K-weighting at the device's own sample rate (coefficients as in libebur128), short-term over 3 s, integrated over 400 ms blocks with 75 % overlap and gates at −70 LUFS and −10 LU. Check: a 1 kHz tone at −20 dBFS reads −23.0 LUFS at both 48 kHz and 44.1 kHz;
- Windows Core Audio through `comtypes` for mute and volume, and the undocumented `IPolicyConfig` interface (layout from the open-source EarTrumpet mixer) for switching the default device, as Windows' own Sound panel does.

**Result (Kalev's laptop, 2026-11-19).** 22 of 22 end-to-end checks passed. A command from the display (simulated over the protocol) changed Windows and the board held the new value **0.03–0.12 s** later; a change made in Windows reached the board **0.08–0.5 s** later. Load: about 0.11 CPU seconds per second (0.7 % of 16 threads) and 109 MB of memory. Audio settings were recorded before the test and restored exactly after it.

**In the code.** `pcapp/core_audio.py` (`CoreAudio.set_mute`, `set_volume`, `set_default`); `pcapp/mic_display_app.py`: `Meter._block`, `k_weighting`, `Meter.loudness`, `Engine.on_board`.

**Lessons.** Know the platform's limits before choosing it: the browser was right for a quick prototype on any computer, and a native app was needed for system control. Keeping one text protocol let both coexist without changing the firmware.

## §5 Two programs, one USB port, and a laptop that sleeps

**Observed (2026-11-19, while building the PC app).** Only one of the two PC programs could talk to the display at a time, and a link could look open while nothing came through.

**Evidence.** A serial port can be held by one program only: when the companion page holds it, the PC app's open fails with "access denied". After unplugging, replugging or a Windows sleep, a port handle can stay open with no data arriving.

**Root cause.** Exclusive access is how Windows serial ports work; and an open port handle says nothing about whether the board on the other end is alive.

**Solution.** The PC app finds the board by its USB vendor id (Espressif, 0x303A) instead of a fixed COM number; reports "COMx busy: close the companion page" in its tray tooltip and retries every 2 s; and treats a write failure or 12 s without a line from the board (which says hello every 5 s) as a dead link and reopens the port. Checked: a busy port shows "busy" and connects by itself when released; a port that does not exist is retried without a crash; a second copy of the app refuses to start.

**In the code.** `pcapp/mic_display_app.py`: `Link.find`, `Link.run`, `Link.send`; the board's 5 s hello in `firmware/mic_display/ui.h` (`hello`, `tick`).

**Lessons.** Design a link for failure: a heartbeat and a timeout tell you more than "the port is open", and the user should see why it is not connected.

## §6 The first display holder did not fit the board

**Observed (2026-11-19).** The printed display shell (D01 front, D02 back) was too wide for the board ("The width of the screen is a little too big"), and on the bench the glass turned out to be fixed to Waveshare's outer case.

**Evidence.** D01/D02 were designed and fit-checked in CAD against Waveshare's 3D model of the bare board (`cad/checks/fit_check.json`). The unit we bought was the "-B" version (board plus case), and its round glass is glued to the case's front ring, so the board cannot be taken out.

**Root cause.** We checked the fit against a model of the board, not against the physical part we owned.

**Solution.** D03, a new holder that keeps Waveshare's unit whole: a PETG cup round the case, five flexible fingers with a 45° lip that snap over the case's front bevel, six crush ribs for radial play, notches for the buttons and a window for USB-C. Its back carries the same female MI-1 joint, cut by the same function as D02 (refactored into `mi1_female_cut()`; D02's volume was 9,438.65 mm³ before and after, so the refactor changed nothing). The case dimensions were read from the vector paths of Waveshare's -B drawing. 16 of 16 CAD checks pass (`cad/checks/d03_fit_check.json`). D03 was printed on 2026-12-08 (1 h 03 min, 11.07 g of PETG on the MK3S). The clamp printed in the same first batch (A10–A12, 31 CAD checks) fitted the first time.

**In the code.** `cad/source/md_display_b.py` (`waveshare_envelope`, `d03`); `cad/source/md_model.py` (`mi1_female_cut`).

**Lessons.** Measure the part you will actually use before designing around it; a CAD fit check only proves the fit against the model you gave it.

## §7 Two designers, two CAD tools, one joint

**Observed (2026-12-03).** Eino started redesigning the stand-side clamp in SolidWorks while the display holder D03 stayed in our Python CAD (CadQuery). The joint between them had to keep fitting.

**Evidence.** The joint MI-1 (a dovetail rail with a snap tongue) existed only as numbers inside `md_model.py`; nothing let Eino check his part against D03 before printing.

**Root cause.** A shared interface without one shared, checkable definition.

**Solution.** A joint kit generated from the same code that cuts D03: a reference rail as STEP, the channel void, D03 placed in the joint's own frame, two test coupons and `mi1_spec.json` with every number. `md mi1 check PART.step` proves a stand-side part fits: the whole rail is present, it touches D03 only where the reference rail does, the clearance is kept, and D03 slides on from open to home. Tested: a correct part passes; the same rail moved 0.3 mm fails; a lump in front of the back face fails. When Eino's printed plate arrived as G-code only, we measured his rail from the toolpaths: 19.25 / 16.07 mm wide and 2.75 mm high, against 19.25 / 16.08 / 2.75 mm in our model, so D03 needed no change.

**In the code.** `cad/source/md_mi1_kit.py` (`build_kit`, `check`, `spec_numbers`); `cad/interface/README.md`.

**Lessons.** When two people design two halves, make the interface a single file both can test against, and make the test pass or fail on its own.

## §8 The printer changed under us

**Observed (2026-12-03).** JHC's 3D printer 2, for which every print file was sliced (Prusa MK4S with a 0.4 mm high-flow nozzle), had been replaced by a Prusa MK3S with a regular 0.4 mm nozzle.

**Evidence.** Eino's plate arrived as G-code sliced for the MK3S (it begins with the printer check `M862.3 P "MK3S"`). We first judged it unprintable on "printer 2", then learned the printer itself had changed, which made his file the right one. Our D03 file was sliced for the MK4S HF0.4 (29 min 32 s, 10.69 g).

**Root cause.** G-code is machine-specific, and the facility had changed the machine; our files encoded an assumption about the hardware.

**Solution.** We flattened a second PrusaSlicer profile for the MK3S 0.4 (printer, 0.20 mm SPEED, Prusament PETG) from Prusa's vendor bundle into one committed file and re-sliced D03 with it: 1 h 03 min, 11.07 g. Both profiles are now in the repository, and the print guide names which file belongs to which machine. Eino's plate (A20, A21, A22, P15 knob; 4 h 19 min, 46 g) printed on 2026-12-04 and D03 on 2026-12-08.

**In the code.** `cad/slicing/flatten_profile.py`; `cad/slicing/mk3s_04_petg_SPEED.ini`, `cad/slicing/mk4s_hf04_petg_SPEED.ini`; `scripts/md.py` (`cmd_slice`, `cmd_profile`); `cad/print/README.md`.

**Lessons.** Confirm the machine on the day before printing, keep the slicer profile next to the part, and never discard a "wrong" file before checking the assumption that made it look wrong.

## §9 "No signal" in a quiet room

**Observed (2026-12-09).** The face showed "No signal" while the microphone was working, whenever the room was quiet.

**Evidence.** We recorded the laptop's AMD microphone array between words: its noise suppression outputs exact digital zeros, 2.5 s of 100 % zero samples in a quiet room. The firmware showed "No signal" after 3 s below −55 dBFS, so a quiet room met the rule.

**Root cause.** Our rule assumed that silence means a broken signal. With modern noise suppression, silence is the normal output of a working microphone in a quiet room.

**Solution (firmware 0.4.0).** Three seconds below −55 dBFS now reads "Quiet", in neutral grey. A real loss of signal is when no level lines arrive from the PC at all ("Waiting for PC"), and a muted microphone reads "Muted" from Windows' own mute state. In the same release the eight faces became one face (§11), and the frequency-band data that only one old face used was removed from the protocol.

**In the code.** `firmware/mic_display/ui.h`: `silent`, `drawFace`, `micMuted`; `companion/index.html`: `drawFace` and the silence rule in `frame`; preview `f4_quiet.png` in `docs/previews/settings/`.

**Lessons.** Test with the real device in the real environment: a "No signal" rule that is correct for an analogue microphone is wrong for one with digital noise suppression. Name a state by what the user can act on.

## §10 The screen faced the wrong way on the arm

**Observed (2026-12-09).** Mounted in D03 with the USB-C cable leaving at the bottom, the picture was turned a quarter turn.

**Evidence.** The panel's own "up" has the USB-C port on the left. The CO5300 display controller can mirror its axes but has no 90° rotation (`Arduino_CO5300.cpp`).

**Root cause.** The mounting direction (set by the holder and the rail) and the panel's native direction differ by 90°, and the hardware cannot turn the picture.

**Solution.** All drawing works in logical coordinates ("up" is up for the user). The pixel writer turns each pixel onto the panel in 90° steps, and each band of panel rows is mapped back to the logical rectangle it covers (touch points were turned the inverse way while the display still had touch controls). The direction is USB-C down, as D03 holds it; a mount that holds the board another way changes one value in the firmware. The previews render both the user's view and what the panel receives (`f7_panel_view.png`).

**In the code.** `firmware/mic_display/ui.h`: `blend` (logical to panel), `renderBand` (band mapping), `ROT` (the mount direction).

**Lessons.** Separate the logical model from the physical device: one small coordinate transform made every future mount direction one value instead of a redesign.

## §11 Simplifying the interface

**Observed (2026-12-09).** Firmware 0.3.x had eight swipeable faces and an eleven-screen touch settings app (brightness, sleep, peak hold, microphone and output device, mute and volumes, about). Using it on the real device, mounted on the arm next to the microphone, the extra screens got in the way: the user had to swipe back to the right face, a tap meant for the face opened a menu, and every tap on the arm travelled into the microphone (`docs/USE_SETUP.md`, check 4).

**Evidence.** The device is read at a glance from about 40 cm while speaking (`docs/USE_SETUP.md`, check 2); everything the menus changed can also be changed on the PC, where the user already is. The PC-side controls had passed 22 of 22 checks (§4), so the settings app added a second way to do the same things, on a much smaller screen.

**Root cause.** We had designed the display like a watch, a small computer with its own apps, when its real job is one glanceable answer: is my microphone live, and is the level right.

**Solution (firmware 0.4.0, finished in 0.4.1).** One face with only the essentials (Live or Muted, level ring with peak tick, dB or "Quiet", LUFS, clips, time) and no touch menu. 0.4.0 still opened the old settings pages on a tap; testing it on the real device the same day showed the pages got in the way, so 0.4.1 removed the settings app from the code altogether (about 350 lines), together with the settings stored in flash: brightness, screen sleep (15 min), peak hold (1 s) and orientation (USB-C down) are now fixed values in `ui.h`, and a touch only wakes a sleeping screen. The authors moved from the About page to a 2 s start-up screen. The board's protocol shrank to the lines it still needs (`C,hello`, `C,face`, `C,authors`, `C,perf`); the PC app keeps answering the 0.3.x setting commands, so nothing on the PC side was lost. The companion page was rewritten to draw exactly the same single face.

**In the code.** `firmware/mic_display/ui.h`: `drawFace`; `companion/index.html`: `drawFace`; `docs/PROTOCOL.md` (Board to PC).

**Lessons.** Features are not free: each screen we added was one more thing between the user and the one answer they needed, and testing on the real device in its real place showed it faster than any review of the design.

---

## Results at a glance

| Quantity | Value | Source |
|---|---|---|
| Frame rate, firmware 0.2.0 → 0.3.0 | at most 25 → 51–59 frames per second (measured on the board) | §2 |
| Draw / send time per frame (0.3.0) | 16.6–16.9 ms / 0.8–1.2 ms | §2 |
| Command over the protocol → Windows → board holds the value (0.3.x) | 0.03–0.12 s | §4 |
| Change in Windows → board shows it | 0.08–0.5 s | §4 |
| Loudness calibration, 1 kHz at −20 dBFS | −23.0 LUFS at 48 and 44.1 kHz | §4 |
| PC app end-to-end checks | 22 / 22 pass | §4 |
| PC app load | 0.11 CPU s per s, 109 MB | §4 |
| CAD fit checks: clamp A10–A12 / D03 / MI-1 kit | 31 / 31, 16 / 16, correct part passes and both faulty parts fail | §6, §7 |
| D03 print (MK3S 0.4, PETG) | 1 h 03 min, 11.07 g | §8 |
| Firmware 0.4.1 size | 622,592 bytes written (20 % of 3 MB program space) | flash, 2026-12-09 |

## What we learned

Across the whole project, the same few lessons came back:

1. **Test against reality early.** The two biggest surprises (the glued glass in §6, the digital zeros in §9) were invisible in CAD and in theory, and obvious within minutes on the bench. A quick physical test was worth more than a careful model.
2. **Measure, then optimise.** Building a speed report into the firmware (§2) turned "it feels slow" into numbers, showed which half of the pipeline to fix, and proved the fix.
3. **Make interfaces explicit and testable.** The serial protocol let the browser page and the PC app drive the same firmware (§4); the MI-1 kit let two people in two CAD tools design two halves that fit (§7).
4. **Pin and record everything.** Exact library commits, slicer profiles per printer and a dated log of every decision meant a second computer, a changed printer or a new team member could continue without guessing (§1, §8).
5. **Separate the logical design from the physical one.** Logical screen coordinates (§10), a shell window as a drawing rule (§3) and a shared joint definition (§7) all let the physical side change without rewriting the rest.
6. **Design for the person at the microphone.** The best changes were removals (one face instead of eight, no touch menu, "Quiet" instead of an alarm), and each came from watching how the device was actually used, not from adding features (§9, §11).
