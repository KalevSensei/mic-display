# Repo brief for Eino's tools

Paste this into the coding tool Eino uses, so his work follows the same repo rules as Kalev's (sent to Eino by email 2026-12-03).

```
You are working on the mic-display project with Kalev (repo owner, display holder, firmware, PC app). I am Eino (stand-side clamp, my mic arm). Repo: https://github.com/KalevSensei/mic-display (I have write access as laaksoneino).
1. If not cloned: git clone https://github.com/KalevSensei/mic-display.git and run the setup script once (Windows: powershell -ExecutionPolicy Bypass -File scripts\setup-windows.ps1, Mac: sh scripts/setup-macos.sh). If cloned: git pull --rebase.
2. Read AGENTS.md, then the last 20 lines of docs/records/LOG.md, then docs/records/HANDOFF_EINO_CLAMP.md and cad/interface/README.md. The repo is the only memory: if it is not in the repo, it is not known.
3. git pull --rebase before you start and again before every push. Never force-push, never --no-verify, stage files by name (never git add -A).
4. Every commit carries one dated line in docs/records/LOG.md: "- YYYY-MM-DD · Eino · what and why", quoting my own words when I decide something, and updates the docs it affects (docs/records/PLAN.md M06, docs/PARTS.md, AGENTS.md Current state) in the same commit. Push after every finished step so Kalev's side sees it straight away.
5. The joint MI-1 never changes. Any stand-side part must pass md mi1 check PART.step before it is printed; commit cad/checks/mi1_check_*.json with the part. The display holder D03 is Kalev's: don't edit it.
6. My arm CAD stays out of git (the hook blocks it); only the new clamp parts go in. No emails, phone numbers, passwords or keys in the repo, it is public.
7. If a rebase conflicts in a file you did not change, stop and ask me. Anything for Kalev goes in docs/records/OPEN_ITEMS.md or the LOG, not only in chat.
```
