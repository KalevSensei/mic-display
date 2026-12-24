# mic-display: contributor guide

A round 1.75" display that clips onto a microphone arm and shows the PC microphone's live state: Live or Muted, the level ring, the level in dB, loudness in LUFS, clips and the time, on one face with no menus (firmware 0.4.1). Engineering project at LAB University of Applied Sciences (Engineering Curiosity), started 2026-11-14 by Kalev Soininen and Eino Laakso.

This file is the entry point for everyone who works on the repository, people and coding tools alike (`CLAUDE.md` only imports it, so tools that look for either file find the same text). The project front page is `README.md`; the engineering write-up is `docs/ENGINEERING.md`. Everything known about the project is in this repository.

## Where the answer is
- **3D printing (files and settings)**: `cad/print/README.md`. Hardware to buy afterwards: `docs/PARTS.md`.
- **Flash the display**: plan M03 in `docs/records/PLAN.md`; `md fw-flash`.
- **Run the companion page**: `md companion`, then Chrome or Edge.
- **Run the PC app** (feeds the display and controls Windows mute, devices and volumes): `md app` (Windows; tray icon, no window; close the companion page first, only one program can hold the port). Plan M03c in `docs/records/PLAN.md`.
- **The joint MI-1 between the display holder and a stand-side piece**: `cad/interface/README.md`. Every stand-side piece passes `md mi1 check PART.step` (exported in the MI-1 frame) before it is printed; commit `cad/checks/mi1_check_*.json` with the part.
- **The completion report**: `report/`, built from `report/REPORT.md` (English), `report/REPORT_FI.md` (Finnish, builder option `--lang fi`) and `report/REPORT_ET.md` (Estonian, `--lang et`); keep all three in step; facts and sources in `report/FACTS.md`.
- **Fit the clamp on Eino's arm**: plan M06 "Steps" in `docs/records/PLAN.md`, drawings in `cad/drawings/`.
- **What went wrong and how it was solved**: `docs/ENGINEERING.md`.

## Who is who
| Person | GitHub | Role | Decides |
|---|---|---|---|
| Kalev Soininen | `KalevSensei` | builds the display unit, firmware, PC app and companion page | scope, the display unit, software, budget, what gets bought and printed |
| Eino Laakso | `laaksoneino` | designed the Yeti mic arm and the stand-side clamp; first end user | everything about his arm: where the clamp sits, what mounts on it, his seat, his PC; his arm CAD stays his |

When the two disagree on something on Eino's arm, Eino's call stands. Every change is logged under the name of the person it was made for.

## Reading order
1. This file (rules, environment, current state).
2. `docs/records/LOG.md`, the last 20 lines: what happened most recently and who did it.
3. `docs/records/PLAN.md`: build steps M01 to M07 with status, the design facts and what is not yet verified.
4. `docs/records/OPEN_ITEMS.md`: open and parked items (codes MD-nnn).
5. As needed: `docs/PROTOCOL.md` (PC ↔ display serial lines), `docs/USE_SETUP.md` (who and what is where in real use), `docs/PARTS.md` (what to buy), `docs/WIRING.md`, `docs/records/DELIVERY.md`.

`docs/records/` holds the working records (log, plan, open items, delivery, hand-over notes to Eino). They are kept as written at the time; the presentation documents are `README.md` and `docs/ENGINEERING.md`.

## Current state (keep this section current in the same commit as any change to it)
- Academic split (agreed with the professors 2026-12-09): two sub-projects in Sisu, one report. "Microphone Display Product" (3 cr): holder, clamp, CAD, printing, hardware, fitting. "Microphone Display Software" (2 cr): firmware, PC app, companion page, protocol, open-source release.
- Repository on GitHub (KalevSensei/mic-display), public since 2026-11-22; open source since 2026-12-09 (MIT for software, CC BY 4.0 for CAD and documents, `LICENSE`, `NOTICE.md`). Everything committed is world-readable: rule 5 below matters.
- Display holder: D01/D02 (first design) did not fit the board, because the glass is glued to Waveshare's case; **D03** (`cad/source/md_display_b.py`, a snap-in cup round the whole case, same MI-1 joint) replaces them. D03 printed 2026-12-08 on JHC printer 2 (Prusa MK3S, 0.4 nozzle, `cad/print/D03_display_back_waveshare_case_MK3S_04_PETG.gcode`, 1 h 03 min). Checks: `cad/checks/d03_fit_check.json`.
- Clamp for Eino's arm: A10–A12 (31 CAD fit checks, printed, fitted first time); Eino's redesign A20–A22 (+ P15 knob) printed 2026-12-04, carrying the same MI-1 rail, so D03 slides on unchanged.
- Board (Waveshare ESP32-S3-Touch-AMOLED-1.75): firmware **0.4.2** flashed 2026-12-09: a 2 s start-up screen with the authors, then one face (level ring, dB or "Quiet", LUFS, clips, "Muted" when muted, "By Kalev & Eino" at the bottom; no clock, no "Live" word); no touch menu and no settings stored in flash (the 0.3.x settings app is removed from the code; a touch only wakes a sleeping screen), the picture turned in software (USB-C down), frame pipeline 51–59 fps (measured on 0.3.0; 0.2.0 managed at most 25).
- Windows PC app (`pcapp/`, `md app`): measures the microphone and feeds the display; still answers the 0.3.x setting commands (22/22 end-to-end checks on Kalev's laptop, commands simulated over the protocol). Still to see: a second output device, a restart with Start with Windows on (plan M03c). One-file installer for Eino's PC: MD-005.
- Hardware for the A20–A22 clamp: nothing to buy; Kalev has from JHC an M6×20 and an M6×25 socket head screw, an M6 washer and two M6 nyloc nuts (`docs/HARDWARE_A20.md`). Visual assembly guide: `docs/assembly/index.html`.
- Next: D03 on Eino's printed A22 and photographed for the report; hardware and fitting on Eino's arm (M06); PC app installer (MD-005); hand-over (M07).

## Environment (Windows and macOS, always current)
Everything is pinned in `env/`; one setup script per OS builds it all outside the repo (in `%LOCALAPPDATA%\mic-display` or `~/.mic-display`; set `MD_HOME` to move it), so a repo inside OneDrive or iCloud never syncs gigabytes of tools.

| Piece | Pinned | Where pinned |
|---|---|---|
| Python | 3.12 | `env/pins.json` |
| CAD | CadQuery 2.8.0, OCP 7.9.3.1.1, every transitive package | `env/requirements-cad.txt`, `env/constraints-cad.txt` |
| Firmware | arduino-cli 1.5.1, esp32 core 3.3.10, Waveshare's GFX Library for Arduino 1.6.4 + SensorLib 0.3.1 copies at commit `e4344e7` of waveshareteam/ESP32-S3-Touch-AMOLED-1.75 (the Library Manager's GFX 1.6.4 does not compile on core 3.3.10) | `env/pins.json` |
| Slicer | PrusaSlicer 2.9.7; flattened profiles `cad/slicing/mk4s_hf04_petg_SPEED.ini` and `cad/slicing/mk3s_04_petg_SPEED.ini`, resolved from Prusa's vendor bundle by `cad/slicing/flatten_profile.py` | `env/pins.json`, `cad/slicing/` |
| Previews | Pillow + ziglang 0.17.1 (C++ compiler for `firmware/tools/previews.py`); fonts: Inter 4.1 TTFs (OFL) committed in `firmware/tools/fonts/` | `env/requirements-cad.txt` |
| Companion page | `companion/index.html`, nothing to install; Chrome or Edge (Web Serial + microphone) | – |
| PC app (Windows only) | pyserial 3.5, sounddevice 0.5.6, comtypes 1.5.0, pystray 0.19.5 (+ numpy, scipy, Pillow from the CAD set), in the same project venv; not installed on macOS | `env/requirements-app.txt`, `env/constraints-app.txt`, `env/pins.json` |

Setup (first time, and again whenever `env/` or the setup scripts change; the git hook says so after a pull):
- Windows: `powershell -ExecutionPolicy Bypass -File scripts\setup-windows.ps1`
- macOS: `sh scripts/setup-macos.sh`

It installs Python 3.12 if missing (winget / Homebrew), the venv (on Windows with the PC app's packages too), arduino-cli with the core and libraries, PrusaSlicer, and the git hooks, then runs `doctor`.

Every task after that is one command (`scripts\md.ps1 <cmd>` on Windows, `scripts/md.sh <cmd>` on macOS):
| Command | Does |
|---|---|
| `doctor` | checks every tool, version and the hooks; says what is missing or stale |
| `mi1` / `mi1 check PART.step` | MI-1 joint kit to `cad/interface/` / proves a stand-side part fits D03 |
| `cad` / `arm` / `drawing` / `render` | display unit + desk foot / Eino's clamp + fit checks / A10–A12 drawing PDF / renders |
| `slice OUT.bgcode IN.stl ...` | slices with the committed MK4S HF0.4 PETG profile |
| `profile` | regenerates the flattened profile from PrusaSlicer's bundle |
| `fw-build`, `fw-ports`, `fw-flash [PORT]` | compiles; lists ports; compiles and uploads (finds the board's port by itself) |
| `companion` | serves the companion page at http://127.0.0.1:8765 |
| `previews` | re-renders `docs/previews/settings/` from `firmware/mic_display/ui.h` |
| `app [--console]` | Windows only: starts the PC app in the notification area (`--console`: in the terminal with a log) |

Files that stay out of git and how to get them:
- Waveshare's board model `cad/reference/ESP32-S3-Touch-AMOLED-1_75.stp` (18.7 MB, needed by `cad`): download link in `cad/reference/README.md`.
- Eino's arm CAD (needed by `arm`): Eino's own SolidWorks files. Export the assembly's parts as STEP (one file per part, same names, `.step`) into `cad/reference/arm_eino_step/`; the originals go in `cad/reference/arm_eino/`. Both folders are git-ignored; only Eino may decide to commit them (`ALLOW_ARM_CAD=1 git commit`).

## Working rules
1. `git pull --rebase` before starting and again before pushing. Never force-push. If a rebase conflicts in a file you did not change, stop and ask the other person.
2. The repository is the project record: every decision, measured fact, test result or change lands in the documents it affects (`docs/records/PLAN.md`, `docs/records/OPEN_ITEMS.md`, `docs/PARTS.md`, `docs/USE_SETUP.md`, this file's Current state) **in the same commit**, plus one dated line in `docs/records/LOG.md`: `- YYYY-MM-DD · Who · what and why`. A new engineering problem and its fix also get a section in `docs/ENGINEERING.md` and a "Design note" comment at the code that solves it.
3. Enforced: the pre-commit hook (`.githooks/`, installed by setup) refuses a commit without a new LOG line, with contact details, keys or tokens, with files over 10 MB, or with Eino's arm CAD. Never use `--no-verify`.
4. Stage files by name (`git add path/to/file`), never `git add -A` or `.`.
5. No contact details (emails, phone numbers, addresses), order or tracking numbers, passwords, keys or tokens in the repo. Commit with your GitHub no-reply email (`git config user.email <id>+<user>@users.noreply.github.com`).
6. `docs/records/OPEN_ITEMS.md` is append-only: items move to Resolved, never disappear.
7. Physical steps are ticked only when physically done; CAD or a simulation is never physical proof.
8. Every source file starts with a short header: what it is, `SPDX-License-Identifier: MIT`, the authors.

## Project rules
- Only data the PC can read is shown (2026-11-14): no sensors on the mic.
- Build order (2026-11-14): display unit, mounting interface MI-1 and desk foot first, made physical; the adapter for Eino's arm after. MI-1 dimensions never change once printed.
- This project stands alone: nothing here depends on other projects.
- Buying (2026-11-14): only sellers with a physical shop, or at least 300 Trustpilot reviews and a real online presence; compare the delivered total to Finland (shipping, VAT, customs, stock) in `docs/PARTS.md`. Every order gets a delivery record (`docs/records/DELIVERY.md` shows the format).
- Build for the real users (2026-11-15): features only for tools Kalev, Eino and the assessors use and understand; cut features are parked in `docs/records/OPEN_ITEMS.md` (OBS = MD-001), never deleted.
- Spatial layout first (2026-11-15): `docs/USE_SETUP.md` holds who and what is where in real use. Check every claim about seeing, reading, reaching, glare, noise or privacy against it by tracing the actual line. The webcam sees the back of the display, so the back of the case must look tidy.
- Printing at JHC (LUT/LAB): open Mon–Fri 8:30–18:00; printers need a staff introduction first; booked in the university calendar with the printer as attendee and the booker's university email as the only event title. Printer 2 is a Prusa MK3S with a 0.4 nozzle since 2026-12-03: slice with `cad/slicing/mk3s_04_petg_SPEED.ini`. Bookings outside Mon–Fri 08:30–18:00 are declined automatically; a long print is booked as the day's last slot and runs undisturbed overnight.
- The board STEP and assemblies stay out of git (size).
