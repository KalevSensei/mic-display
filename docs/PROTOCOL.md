# Protocol between the PC and the display

Mic Stand Audio Display · Kalev Soininen, Eino Laakso · LAB University of Applied Sciences, 2026 · CC BY 4.0

Version 2 (2026-11-15; current as of firmware 0.4.1, 2026-12-09). One USB cable; the board shows up on the PC as a USB serial port. 115200 baud, plain text,
one message per line, ending in `\n` (a `\r` before it is ignored). Fields are separated by commas, so no field
may contain a comma (senders replace commas in device names with spaces). `-` in a field means "unknown or not
available". Lines the receiver does not know are ignored, so either side can be newer than the other.

Who talks:
- **PC side**: the Windows PC app (`pcapp/`, `md app`, built 2026-11-19, MD-002), which answers every line below,
  or the companion page (`companion/index.html`, Chrome or Edge, also on a Mac), which answers what a browser can.
  Only one of them can hold the display's USB port at a time: whichever opens it first; the other cannot connect
  (the PC app's tray tooltip then says the port is busy and it connects by itself once the page lets go).
- **Board**: `firmware/mic_display/` (all parsing and drawing in `ui.h`).

Version 1 had only the `S` line. It is unchanged, so a version-1 page still drives a version-2 board.

## PC to board

| Line | Meaning | When |
|---|---|---|
| `S,<level>,<peak>,<clip>,0,<rate>,<name>` | `level`: RMS level in dBFS × 10 (the level ring and number, with the page's VU ballistics). `peak`: highest sample peak since the previous `S` line, dBFS × 10 (the board holds it as its Peak hold setting says). `clip`: 1 while clipping (held for 1 s by the sender). Fourth field reserved, always 0 (was the recording status, parked as MD-001). `rate`: sample rate in Hz. `name`: input device name, up to 22 characters. | 20 per second while measuring |
| `L,<short>,<session>,<talk>,<sessiontime>` | `short`: short-term loudness, LUFS × 10 (3 s window, K-weighted; the face shows it). `session`: integrated loudness of the session, LUFS × 10 (400 ms blocks, gated at −70 LUFS and −10 LU, as ITU-R BS.1770). `talk`: seconds the level was above the silence floor (−55 dBFS) this session. `sessiontime`: seconds measured this session. `-` until known. | 4 per second while measuring |
| `T,<unix>,<offset>` | Clock: Unix time in seconds and the PC's UTC offset in minutes (Finland: 120 in winter, 180 in summer). The board keeps time between lines. | on connect, on the first `C,hello` from a board, and every minute |
| `H,<client>,<version>` | Who is talking: `Companion page` or `PC app`, and the protocol version (2). Shown under About. | on connect and every 2 s |
| `P,<mute>,<vol>,<index>,<count>,<name1>,…` | The PC's microphone side. `mute`: 1 muted, 0 live. `vol`: Windows input volume 0–100. `index`: which of the listed inputs is in use (0-based). `count`: how many names follow (up to 8, each up to 31 characters). | on connect, every 2 s, and right after any change |
| `O,<mute>,<vol>,<index>,<count>,<name1>,…` | The PC's sound output, same fields: output mute, Windows master volume 0–100, which output device (speakers, headphones) plays. | same as `P` (PC app only) |

Since 0.4.0 the board uses `P` only for the face: `mute` = 1 shows "Muted". The rest of `P` and all of `O` fed the
settings app of firmware 0.3.x, which is gone (one face, no touch menu); the PC sides still send them. In 0.3.x a
setting on the display was live only while its field arrived in the last 6 s and was not `-`; otherwise it was
greyed with the line "Needs the PC app". The companion page sends `P,-,-,<index>,<count>,<names>`: a browser
cannot read or set Windows mute or volume, but it can choose which input it measures, so on a 0.3.x display
**Input device** worked with the page alone and the other five PC settings waited for the PC app. The page sends no
`O` line.

The PC app sends all of it from Windows Core Audio: `P` and `O` carry the Windows default recording and playback
device (Windows' "default device" role), their mute and volume, and every active device sorted by name (the
hardware's own name, e.g. `Yeti Stereo Microphone`, or Windows' full name, e.g. `Speakers (Realtek(R) Audio)`, when two
devices share the hardware). It re-reads Windows 4 times a second, so a change made in Windows reaches the display
within 0.25 s (measured 0.08–0.5 s, 2026-11-19), and measures `S` and `L` from every sample of the default
recording device (`L` per ITU-R BS.1770 at the device's own rate, the channels mixed to mono as the page does).

## Board to PC

All board lines start with `C,`. Since firmware 0.4.0 the display has one face and no touch menu, so the board
sends only `C,hello`, `C,face`, `C,authors` and `C,perf`. The other lines below came from the 0.3.x settings app;
they stay documented, and the PC app still carries them out, so an older board or a test tool that sends them keeps
working. (In 0.3.x the board changed its own screen at once and took the PC's next `P`/`O` line as confirmation.)

| Line | Meaning | Sent | Companion page | PC app (MD-002) |
|---|---|---|---|---|
| `C,hello,<firmware>` | The board is here, firmware version (now `0.4.1`). | at start-up, when the `S` stream starts, every 5 s | answers with `H`, `P`, `T` | same, plus `O` |
| `C,face,<id>` | The face on screen. Since 0.4.0 there is one face and the id is always `main` (0.3.x had eight faces and a frequency-band `F` line for one of them; both are gone). | with every hello | ignore (the page always draws the one face) | ignore |
| `C,authors,<names>` | Who made the firmware: `Kalev Soininen & Eino Laakso` (new in 0.4.0). | once at start-up | ignore | ignore |
| `C,peakhold,<s>` (0.3.x settings app; not sent since 0.4.0) | The board's Peak hold setting: 0 (off: momentary peak), 1 or 3 s. | with every hello and on change | uses the same hold on its own preview | ignore |
| `C,reset` (0.3.x settings app; not sent since 0.4.0) | The user cleared peak and clip count on the display. | on the Reset tap | clears its own peak and clip count | ignore |
| `C,mic,<index>` (0.3.x settings app; not sent since 0.4.0) | Use input `<index>` from the last `P` list. | Input device ‹ › | switches the input it measures | sets the Windows default recording device (default and multimedia roles, and communications too unless the user had set a different communications device on purpose, as Windows' Sound panel does) and measures the new one |
| `C,mute,<0/1>` (0.3.x settings app; not sent since 0.4.0) | Mute or unmute the microphone. | Mic mute tap | not possible in a browser: no answer | Windows microphone mute |
| `C,vol,<0-100>` (0.3.x settings app; not sent since 0.4.0) | Windows input volume. | Input volume ring or − + (at most 10 per second while dragging, and the final value) | no answer | sets it |
| `C,out,<index>` (0.3.x settings app; not sent since 0.4.0) | Use output `<index>` from the last `O` list. | Output device ‹ › | no answer | sets the Windows default playback device (same roles as `C,mic`) |
| `C,outvol,<0-100>` (0.3.x settings app; not sent since 0.4.0) | Windows master volume. | PC volume ring or − + | no answer | sets it |
| `C,outmute,<0/1>` (0.3.x settings app; not sent since 0.4.0) | Mute or unmute the PC's sound. | Output mute tap | no answer | sets it |
| `C,pc,<in mute>,<in vol>,<in index>,<in count>,<out mute>,<out vol>,<out index>,<out count>,<live>,<client>` (0.3.x settings app; not sent since 0.4.0) | What the board holds for the six PC settings, i.e. what its settings screens show (new in 0.3.1): the `P`/`O` values it took (−1 = unknown), `live` = how many of the six settings are live (not greyed), `client` = the `H` name it shows under About (`-` when none in the last 6 s). For checking the link end to end. | with every hello and within 0.1 s of any change | ignore | logs it (`md app --console --debug`) |
| `C,perf,<render_ms>,<push_ms>,<fps>,<rows>` | How fast the screen runs, averaged over the last 5 s (new in 0.3.0): `render_ms` = time core 1 spends easing and drawing one frame (all 8 screen bands, hashing included), `push_ms` = time core 0 spends sending one frame's changed rows over QSPI (both run at once, so a frame takes about the larger of the two), `fps` = frames drawn per second (up to 60 while something moves, 2 at rest), `rows` = screen rows sent per frame (of 466). Decimals with a point. `C,perf,-,-,0.0,0` when no frame was drawn (screen asleep). | every 5 s | shows it under Now > Display speed | ignore |

Example, the PC app and a board with firmware 0.3.1, which still had the settings app (measured on Kalev's laptop 2026-11-19; a 0.4.0 board sends only the hello, face, authors and perf lines) (→ to the board, ← from it):
```
→ H,PC app,2
→ P,0,65,1,2,Camo,AMD Audio Device
→ O,0,70,0,1,Realtek(R) Audio
→ T,1795087920,120
← C,hello,0.3.1
← C,face,talk
← C,peakhold,1
← C,pc,0,65,1,2,0,70,0,1,6,PC app       (all six PC settings live, About says "PC app")
→ S,-515,-454,0,0,48000,AMD Audio Device
→ L,-493,-490,2,3
← C,mute,1             (the user tapped Mic mute; the app mutes the Windows microphone)
→ P,1,65,1,2,Camo,AMD Audio Device
← C,pc,1,65,1,2,0,70,0,1,6,PC app
```

Example, the page and a 0.3.x board after connecting:
```
← C,hello,0.3.0
← C,face,dial
← C,peakhold,1
→ H,Companion page,2
→ P,-,-,0,2,Yeti Stereo Microphone,Webcam C920
→ T,1794750720,120
→ S,-142,-38,0,0,48000,Yeti Stereo Microphone
→ L,-184,-201,1694,2712
← C,perf,7.8,9.6,58.2,212   (every 5 s; example numbers, not measured)
← C,mic,1              (the user picked the webcam on the display)
→ P,-,-,1,2,Yeti Stereo Microphone,Webcam C920
```

## Settings stored on the board

Firmware 0.3.x saved Brightness, Screen sleep, Peak hold and the face shown in the board's flash (NVS namespace
`micdisp`), set from its settings app. Since 0.4.0 there is no settings app: the display's options (orientation USB-C
down, brightness, sleep, peak hold) are fixed in the firmware. PC settings live on the PC; the board only shows
what the PC last reported.
