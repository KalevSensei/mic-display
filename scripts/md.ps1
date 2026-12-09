# Mic Stand Audio Display · Windows wrapper for scripts/md.py.
# Authors: Kalev Soininen, Eino Laakso
# LAB University of Applied Sciences · Engineering Curiosity · 2026
# SPDX-License-Identifier: MIT
# Engineering notes: docs/ENGINEERING.md
#
# Windows wrapper: runs scripts/md.py with the project's Python. Usage: scripts\md.ps1 <command>
$home_ = if ($env:MD_HOME) { $env:MD_HOME } else { Join-Path $env:LOCALAPPDATA 'mic-display' }
$py = Join-Path $home_ 'venv\Scripts\python.exe'
if (-not (Test-Path $py)) { Write-Error 'Project Python missing: run scripts\setup-windows.ps1 first'; exit 1 }
& $py -I (Join-Path $PSScriptRoot 'md.py') @args
exit $LASTEXITCODE
