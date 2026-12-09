# Mic Stand Audio Display · SolidWorks script: Eino's native arm assembly with our clamp and display, for presenting.
# Authors: Kalev Soininen, Eino Laakso
# LAB University of Applied Sciences · Engineering Curiosity · 2026
# SPDX-License-Identifier: MIT
# Engineering notes: docs/ENGINEERING.md
#
# Needs: SolidWorks running, cad/reference/arm_eino/A00_*.SLDASM (Eino's, never saved here), cad/solidworks/parts/*.SLDPRT
# (copies of cad/assembly/showcase/parts, from md_arm_showcase.py + sw_showcase.ps1) and cad/assembly/showcase/placements.json.
# Usage: powershell -ExecutionPolicy Bypass -File cad/source/solidworks/sw_professors.ps1 -Mode build   (then -Mode views / list)
param([string]$Mode = 'build', [double[]]$Eye = @(0.75, 0.45, -0.6))
$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '../../..')
$redist = 'C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist'
$refs = @((Join-Path $redist 'SolidWorks.Interop.sldworks.dll'), (Join-Path $redist 'SolidWorks.Interop.swconst.dll'))
$refs | % { [Reflection.Assembly]::LoadFrom($_) | Out-Null }
Add-Type -TypeDefinition (Get-Content -Raw (Join-Path $PSScriptRoot 'SwProfessors.cs')) -ReferencedAssemblies $refs
$pl =(Get-Content -Raw (Join-Path $root 'cad/assembly/showcase/placements.json') | ConvertFrom-Json) | ? { $_.file -notlike 'Eino_*' }
[SwProfessors]::PFiles = [string[]]($pl | % { $_.file })
[SwProfessors]::PM = [double[][]]($pl | % { ,[double[]]($_.m | % { $_ }) })
[SwProfessors]::Glass = [double[]]@(0.858285487135312, 0.506509218482273, -0.0824283577743535)   # W00 display-frame Z (glass normal) in A00 frame, placements.json
[SwProfessors]::FaceImage = [string](Join-Path $root 'docs/previews/settings/f1_live.png')
$a00 = Join-Path $root 'cad/reference/arm_eino/A00_Mikrofonivarsi_Yeti_2palkki_v2.SLDASM'
[SwProfessors]::Run($Mode, [string]$a00, [string](Join-Path $root 'cad/solidworks'), $Eye)
