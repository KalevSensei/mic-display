# Mic Stand Audio Display

**A glanceable microphone status display for a mic arm, driven by the PC**

**Authors:** Kalev Soininen, Eino Laakso  
**Institution:** LAB University of Applied Sciences, Engineering Curiosity course, 2026  
**Licence:** MIT (software), CC BY 4.0 (CAD, drawings, documents), see [LICENSE](LICENSE)  
**Engineering write-up:** [docs/ENGINEERING.md](docs/ENGINEERING.md) (challenges, solutions and what we learned)

<p align="center"><img src="docs/previews/settings/f1_live.png" width="240" alt="The display's face while speaking: Live, a level ring at −14 dB, −18 LUFS, the time"></p>

## Abstract

People who record or stream at a desk cannot see, without opening Windows menus, whether their microphone is live, muted or too loud. We built a 1.75" round display that clips onto the microphone arm, right where the speaker is already looking, and shows the microphone's live state from data the PC already has: Live or Muted, the level as a coloured ring with a peak tick, the level in dB, short-term loudness in LUFS (ITU-R BS.1770), clips and the time. The display has one face and no menus; the PC app on Windows can also control the microphone mute, devices and volumes. The system has three software parts (ESP32-S3 firmware, a Windows PC app and a browser companion page) joined by a plain-text serial protocol, and printed PETG parts designed as code: a snap-in holder for the display and a clamp for Eino's custom microphone arm, joined by a shared dovetail interface. Measured results: the display draws 51–59 frames per second after a redesign of the frame pipeline (from at most 25), a mute or volume command sent to the PC app over the protocol reaches Windows and is confirmed back in 0.03–0.12 s, and the loudness meter reads −23.0 LUFS for a −20 dBFS 1 kHz tone, as the standard requires.

## System overview

```mermaid
flowchart LR
  mic["USB / built-in microphone"] --> pc
  subgraph pc["PC"]
    app["PC app (Windows, Python)<br/>WASAPI capture · VU · LUFS<br/>Core Audio control"]
    page["Companion page (Chrome / Edge)<br/>Web Audio · Web Serial"]
  end
  pc -- "S, L, T, H, P, O lines<br/>115200 baud over USB" --> board
  board -- "C lines: hello,<br/>authors, perf" --> pc
  subgraph board["Display unit"]
    fw["ESP32-S3 firmware<br/>band renderer · one face"] --> amoled["466 × 466 round AMOLED"]
  end
  board --- holder["D03 holder"] --- clamp["Clamp A20–A22 on the mic arm"]
```

Either the PC app or the companion page measures the microphone and streams text lines to the board; only one of them holds the USB port at a time. The board draws the face and reports its speed; it has no menus. The PC app also accepts mute, volume and device commands over the same protocol and carries them out in Windows. The full line-by-line protocol is in [docs/PROTOCOL.md](docs/PROTOCOL.md).

## Hardware

| Part | What it is | Source |
|---|---|---|
| Display board | Waveshare ESP32-S3-Touch-AMOLED-1.75 (-B, in Waveshare's case): ESP32-S3, 466 × 466 round AMOLED (CO5300 controller over QSPI), CST9217 capacitive touch; one USB-C cable for power and data, no wiring | bought; [docs/PARTS.md](docs/PARTS.md) |
| D03 display holder | PETG cup that grips Waveshare's whole case with five snap fingers and carries the female half of the MI-1 dovetail joint | `cad/source/md_display_b.py` |
| MI-1 joint | dovetail rail with a snap tongue; one shared definition, a reference STEP and a fit checker | `cad/source/md_mi1_kit.py`, [cad/interface/README.md](cad/interface/README.md) |
| Clamp A20–A22 (+ P15 knob) | Eino's clamp for his Yeti microphone arm, carrying the male MI-1 rail and a tilt hinge | Eino Laakso; `cad/print/` |
| Clamp A10–A12, desk foot A00 | the first clamp and a desk stand, designed as code with CAD fit checks against Eino's arm | `cad/source/md_arm_adapter.py`, `cad/source/md_model.py` |

Print files and settings: [cad/print/README.md](cad/print/README.md). Dimensioned drawings: `cad/drawings/`.

## Firmware architecture (`firmware/mic_display/`, C++ / Arduino, version 0.4.0)

- **One face** (`ui.h`, `drawFace`): Live/Muted, the level ring (green to −18 dBFS, yellow to −6, red above) with a peak tick, the level in dB or "Quiet", short-term LUFS, clips, the time. Nothing else: no menus, and a tap does nothing (firmware 0.3.x had eight faces and a touch settings app; see [docs/ENGINEERING.md](docs/ENGINEERING.md) §11).
- **Band renderer with row-hash diff push on two cores** (`mic_display.ino`, `drawFrame`, `pushTask`): the screen is drawn in 8 bands of 60 rows into two small buffers in internal RAM; each row is hashed and only changed rows are sent over QSPI; core 0 sends one band while core 1 draws the next. The board reports its own speed in a `C,perf` line.
- **Logical-coordinate rotation** (`ui.h`, `blend`, `renderBand`, `toLogical`): drawing uses the user's "up"; each pixel is turned onto the panel in software, because the controller can only mirror. The mount direction (USB-C down, as D03 holds it) is one value in the firmware.
- **Hardware-free UI code**: `ui.h` contains no Arduino calls, so the same file is compiled on the PC by `firmware/tools/previews.py` to render every screen into [docs/previews/settings/](docs/previews/settings/contact_sheet.png), pixel for pixel.

## PC app (`pcapp/`, Python, Windows)

- **WASAPI capture** of the Windows default recording device, every sample, through PortAudio (`sounddevice`), mixed to mono.
- **VU ballistics**: RMS over about 40 ms, attack 50 ms, release 300 ms; peak since the previous line; clip at 98 % of full scale.
- **BS.1770 loudness**: K-weighting at the device's own rate (libebur128 coefficients), short-term over 3 s, integrated over gated 400 ms blocks.
- **Core Audio control** (`core_audio.py`): microphone and output mute and volume, and the default device switch through `IPolicyConfig`, as Windows' own Sound panel does.
- Tray icon, automatic reconnect after unplug or sleep, optional start with Windows.

The **companion page** (`companion/index.html`) does the measuring part in Chrome or Edge on any computer, with nothing to install, and draws the same face as the display.

## Results

| Quantity | Value |
|---|---|
| Display frame rate, before → after the pipeline redesign | at most 25 → 51–59 frames per second (measured on the board) |
| Time per frame after the redesign | 16.6–16.9 ms drawing, 0.8–1.2 ms sending |
| Mute, volume or device command over the protocol → changed in Windows and confirmed on the board | 0.03–0.12 s |
| Change made in Windows → shown on the board | 0.08–0.5 s |
| Loudness calibration (1 kHz tone at −20 dBFS) | −23.0 LUFS at 48 kHz and 44.1 kHz |
| PC app end-to-end checks | 22 of 22 pass |
| PC app load | 0.11 CPU seconds per second (0.7 % of 16 threads), 109 MB |
| CAD fit checks | clamp A10–A12: 31 of 31; D03: 16 of 16 |
| D03 print (Prusa MK3S, 0.4 mm, PETG) | 1 h 03 min, 11.07 g |

How each number was obtained, and what went wrong on the way: [docs/ENGINEERING.md](docs/ENGINEERING.md).

## Build and run

One setup script per OS installs the pinned toolchain outside the repository (Python 3.12, CadQuery, arduino-cli with the ESP32 core and Waveshare's libraries, PrusaSlicer):

- Windows: `powershell -ExecutionPolicy Bypass -File scripts\setup-windows.ps1`
- macOS: `sh scripts/setup-macos.sh`

Then every task is one command (`scripts\md.ps1 <cmd>` on Windows, `scripts/md.sh <cmd>` on macOS):

| Command | Does |
|---|---|
| `doctor` | checks every tool and version |
| `fw-build`, `fw-flash [PORT]` | compiles the firmware; compiles and uploads it |
| `app [--console]` | starts the Windows PC app |
| `companion` | serves the companion page at http://127.0.0.1:8765 (open in Chrome or Edge) |
| `previews` | renders every screen from the firmware's own code |
| `cad`, `mi1`, `mi1 check PART.step`, `slice` | builds the CAD, the joint kit, checks a part against the joint, slices for printing |

Contributor rules, environment details and the current project state: [AGENTS.md](AGENTS.md).

## Repository map

| Path | Contents |
|---|---|
| `firmware/mic_display/` | display firmware: `mic_display.ino` (hardware, frame pipeline), `ui.h` (the face, line parsing), `fonts.h` (generated) |
| `firmware/tools/` | font builder, preview renderer, bench test feeder, the Inter fonts (OFL) |
| `pcapp/` | Windows PC app: `mic_display_app.py`, `core_audio.py` |
| `companion/` | companion web page |
| `cad/source/` | CAD as code (CadQuery): display holders, joint kit, clamp, drawings |
| `cad/print/`, `cad/slicing/` | print files and slicer profiles |
| `cad/interface/`, `cad/checks/` | the MI-1 joint kit and fit-check results |
| `docs/ENGINEERING.md` | engineering challenges, solutions and lessons |
| `docs/PROTOCOL.md` | the serial protocol |
| `docs/PARTS.md`, `docs/WIRING.md`, `docs/USE_SETUP.md` | parts, wiring, the layout of real use |
| `docs/previews/settings/` | every screen as drawn by the firmware |
| `docs/records/` | working records: dated log, build plan, open items |
| `report/` | the course report |
| `env/`, `scripts/` | pinned environment and the `md` command |

## Licence

© 2026 Kalev Soininen and Eino Laakso. Software under the MIT licence; CAD models, drawings and documents under CC BY 4.0 ([LICENSE](LICENSE)). Third-party material (the Inter typeface under the SIL Open Font License, PrusaSlicer profile values, the libraries the firmware builds against) is listed in [NOTICE.md](NOTICE.md). The git history records who wrote what and when.
