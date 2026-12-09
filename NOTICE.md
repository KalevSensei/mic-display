# Third-party material

Our own work is open source under `LICENSE`: MIT for the software, CC BY 4.0 for CAD models, drawings and documents, © 2026 Kalev Soininen and Eino Laakso. The items below are not ours and keep their own licences.

## Included in this repository

| What | Where | Licence |
|---|---|---|
| Inter 4.1 typeface (Rasmus Andersson) | `firmware/tools/fonts/` (rendered into `firmware/mic_display/fonts.h`) | SIL Open Font License 1.1, `firmware/tools/fonts/OFL.txt` |
| Print profile values flattened from Prusa Research's PrusaSlicer vendor bundle (Original Prusa MK4S HF0.4 and MK3S 0.4, 0.20mm SPEED, Prusament PETG) | `cad/slicing/mk4s_hf04_petg_SPEED.ini`, `cad/slicing/mk3s_04_petg_SPEED.ini` | PrusaSlicer's licence (AGPL-3.0) |

## Used, not included

Installed by the setup scripts from their own sources, under their own licences:

| What | Used for | Licence |
|---|---|---|
| Arduino core for the ESP32 (Espressif) 3.3.10 | firmware build | LGPL-2.1 |
| GFX Library for Arduino 1.6.4 (moononournation), Waveshare's copy | screen driver (CO5300 over QSPI) | BSD |
| SensorLib 0.3.1 (Lewis He), Waveshare's copy | touch driver (CST9217) | MIT |
| Waveshare ESP32-S3-Touch-AMOLED-1.75 demos | pin numbers and start-up order, read as reference | see Waveshare's repository |
| CadQuery 2.8 and OCP (Open CASCADE) | CAD as code | Apache-2.0 (Open CASCADE Technology: LGPL-2.1) |
| PrusaSlicer 2.9.7 | slicing | AGPL-3.0 |
| pyserial, sounddevice (PortAudio), comtypes, pystray, numpy, scipy, Pillow, ziglang | PC app, previews | their own (BSD, MIT, PSF-style), see `env/` for versions |
| Inter web font (Google Fonts) | companion page typeface | SIL Open Font License 1.1 |

Waveshare's board model and Eino's own arm CAD are not in the repository.

## Reference only (no code copied)

- The Windows default-device switch in `pcapp/core_audio.py` follows the public IPolicyConfig interface as documented by EarTrumpet (MIT), credited in the file.
- The K-weighting filter coefficients in `pcapp/mic_display_app.py` follow ITU-R BS.1770 as implemented in libebur128 (MIT), credited in the code.
- The civil-date conversion in `firmware/mic_display/ui.h` is Howard Hinnant's public-domain algorithm.
