# SPDX-License-Identifier: GPL-3.0-or-later
# Copyright (C) 2026 Pokekeep contributors
<#
.SYNOPSIS
  Compila el PKHeX.WinForms de Pokekeep (Hito 4): copia de PKHeX 26.12.02 + parches propios (carpeta parches\) + AutoLegalidad.Ui + Worker.
.DESCRIPTION
  La copia vive en <raiz>\fuentes\PKHeX-Pokekeep-h6 (la misma que usa construir-portable.ps1; rama pokekeep/26.12.02, mismo commit base que fuentes\PKHeX-oficial, que NO se toca; ADR 0016).
  Si no existe se crea con `git clone` local y se le aplican los parches con `git am`. Con -ExportarParches se regeneran parches\*.patch desde la rama.
  El Core se compila SIEMPRE con -p:SourceRevisionId=<commit fijado> (ADR 0003). Salida: <raiz>\compilacion\winforms-pokekeep\PKHeX.exe
  (el motor y el catalogo se localizan con POKEKEEP_WORKER / POKEKEEP_DB o en la carpeta Pokekeep junto al ejecutable; el empaquetado final es del Hito 6).
#>
param([switch]$ExportarParches, [string]$Salida, [string]$NombreCopia = 'PKHeX-Pokekeep-h6', [switch]$SoloCopia)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'entorno.ps1')
$base = '2a98ea6c4effad00c8db8100ebc4505e0fa2ae34'
$copia = Join-Path $Raiz (Join-Path 'fuentes' $NombreCopia)   # -NombreCopia: una copia propia por rama/worktree evita pisar los obj\ de otra sesion (Hito 6: 'PKHeX-Pokekeep-h6')
$parches = Join-Path $RepoRaiz 'parches'
if (-not $Salida) { $Salida = Join-Path $Raiz 'compilacion\winforms-pokekeep' }

if (-not (Test-Path (Join-Path $copia '.git'))) {
    Write-Host "Creando la copia de PKHeX con parches en $copia" -ForegroundColor Cyan
    & $Git config --global core.longpaths true
    & $Git clone --no-checkout --no-hardlinks (Join-Path $Raiz 'fuentes\PKHeX-oficial') $copia
    Push-Location $copia
    & $Git sparse-checkout init --cone
    & $Git sparse-checkout set PKHeX.Core PKHeX.Drawing PKHeX.Drawing.Misc PKHeX.Drawing.PokeSprite PKHeX.WinForms
    & $Git checkout -b pokekeep/hito-4 $base
    & $Git config user.name 'Pokekeep'
    & $Git config user.email 'pokekeep@invalid'
    if (Test-Path $parches) {
        $lista = Get-ChildItem $parches -Filter '*.patch' | Sort-Object Name
        if ($lista) { & $Git am --3way @($lista.FullName) }
    }
    Pop-Location
}

if ($ExportarParches) {
    Push-Location $copia
    New-Item -ItemType Directory -Force $parches | Out-Null
    Get-ChildItem $parches -Filter '*.patch' | Remove-Item
    & $Git format-patch "$base..HEAD" -o $parches
    Pop-Location
    Write-Host "Parches exportados a $parches" -ForegroundColor Green
}

if ($SoloCopia) { Write-Host "Copia lista: $copia" -ForegroundColor Green; return }

Write-Host '== Worker (Release) ==' -ForegroundColor Cyan
& $Dotnet build (Join-Path $RepoRaiz 'src\AutoLegalidad.Worker') -c Release -m:1 "-p:SourceRevisionId=$CoreRev"
if ($LASTEXITCODE -ne 0) { throw 'Fallo la compilacion del Worker.' }

Write-Host '== PKHeX.WinForms de Pokekeep (Release) ==' -ForegroundColor Cyan
$core = Join-Path $copia 'PKHeX.Core\PKHeX.Core.csproj'
& $Dotnet build (Join-Path $copia 'PKHeX.WinForms\PKHeX.WinForms.csproj') -c Release -m:1 "-p:SourceRevisionId=$CoreRev" "-p:PKHeXCoreProject=$core" "-p:PokekeepUiProject=$(Join-Path $RepoRaiz 'src\AutoLegalidad.Ui\AutoLegalidad.Ui.csproj')" -o $Salida
if ($LASTEXITCODE -ne 0) { throw 'Fallo la compilacion de PKHeX.WinForms.' }
# La salida se entrega limpia: probar-ui.ps1 y probar-ui-guardados.ps1 lanzan este PKHeX en su sitio y dejan aqui su carpeta de registros, y RegistroPkhexTests
# exige una copia sin ella (8-dic-2026: unas sesiones del 5-dic la hicieron fallar). No se borra: se archiva en Keep\_archivo.
$restos = Join-Path $Salida 'registros'
if (Test-Path $restos) {
    # Keep\ es la carpeta que tiene FAMILIA-KEEP.json, subiendo desde el repositorio (vale también desde un worktree de Pokekeep-trabajo\); si no aparece, compilacion\ (ignorada).
    $keep = Split-Path $Raiz -Parent
    while ($keep -and -not (Test-Path (Join-Path $keep 'FAMILIA-KEEP.json'))) { $keep = Split-Path $keep -Parent }
    $carpetaArchivo = if ($keep) { Join-Path $keep ("_archivo\{0}\Pokekeep" -f (Get-Date -Format 'yyyy-MM')) } else { Join-Path $Raiz 'compilacion\registros-archivados' }
    $archivo = Join-Path $carpetaArchivo ("registros-winforms-{0}" -f (Get-Date -Format 'yyyyMMdd-HHmmss'))
    New-Item -ItemType Directory -Force (Split-Path $archivo) | Out-Null
    Move-Item $restos $archivo
    Write-Host "Registros de ejecuciones anteriores archivados en $archivo" -ForegroundColor Yellow
}
Write-Host "Listo: $Salida\PKHeX.exe" -ForegroundColor Green
