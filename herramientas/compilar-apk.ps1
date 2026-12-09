# SPDX-License-Identifier: GPL-3.0-or-later
# Copyright (C) 2026 Pokekeep contributors
<#
.SYNOPSIS
  Compila el APK de Pokekeep para Android (Fase 2). Release por defecto; arm64 (artefacto) o x86_64 (emulador). Usa el entorno aislado y la ruta corta (XARLP7000).
.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File herramientas\compilar-apk.ps1 -Rid android-x64 -Demo
.NOTES
  -Demo incluye una COPIA de un guardado de la coleccion publica RoC como asset (solo para comprobar el diseno en el emulador; nunca en el producto).
  -ArtifactsPath permite compilar con fuentes de solo lectura: restauracion, intermedios y binarios se escriben en esa carpeta.
  -Ligera (1.4.0, auditoría A-03/S-02, ADR 0110): la variante ligera, sin las vistas previas de Gen. 6 a 9 (manifest-vista3d.json y manifest-lgpe.json con sus
  paquetes). Esas vistas pasan a dibujarse con los sprites de PKHeX, como en un juego sin vistas propias. Todo lo demás es igual que en la completa.
#>
param([ValidateSet('android-arm64', 'android-x64')][string]$Rid = 'android-x64', [string]$Configuracion = 'Release', [switch]$Demo, [switch]$Pruebas, [switch]$SoloIdentidad, [switch]$Recompilar, [string]$Salida, [string]$ArtifactsPath,
      [switch]$Estricto,
      [string[]]$PropiedadesExtra,   # O-05 (dic-2026): propiedades MSBuild para experimentos (perfil AOT); nunca con -Estricto
      [switch]$ActualizarBloqueos,   # auditoría R-03: regenera los packages.android-arm64.lock.json (restaura sin modo bloqueado y no compila)   # auditoría T-06/R-04: en una release, sin Python o sin auditar-apk.ps1 se para en vez de avisar (lo pasa publicar.ps1)
      [switch]$Ligera)   # 1.4.0 (A-03): variante ligera, sin las vistas previas de Gen. 6-9
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'entorno-android.ps1')
. (Join-Path $PSScriptRoot 'lib-gate.ps1')
if (-not $script:AndroidListo) { throw 'Entorno Android incompleto.' }
$repo = $script:RepoRaiz
# Ruta corta por la union de entorno-android.ps1 (XARLP7000): el proyecto se compila a traves de ella.
# Una union por copia de trabajo (la principal conserva 'pkk-repo'; Pokekeep-f6 usa 'pkk-f6'): con un nombre unico las fases en paralelo compilarian el arbol de OTRA copia (F6, ADR 0060).
$nombreCopia = Split-Path $repo -Leaf
$corta = Join-Path $env:TEMP $(if ($nombreCopia -eq 'Pokekeep') { 'pkk-repo' } else { 'pkk-' + ($nombreCopia -replace '^Pokekeep-', '') })
if (-not (Test-Path $corta)) { New-Item -ItemType Junction -Path $corta -Target $repo | Out-Null }
# Nunca compilar en silencio el arbol de otra copia (F7): si la union existe y apunta a otro sitio, se para.
if ((Get-Item $corta).Target -and ((Get-Item $corta).Target | Select-Object -First 1).TrimEnd([char]92) -ne $repo.TrimEnd([char]92)) { throw "La union $corta apunta a otra copia ($((Get-Item $corta).Target)), no a $repo. Quitala (es solo un atajo de ruta) y vuelve a compilar." }
$csproj = Join-Path $corta $(if ($SoloIdentidad) { 'android\Pokekeep.Mobile.Engine\Pokekeep.Mobile.Engine.csproj' } else { 'android\Pokekeep.Mobile\Pokekeep.Mobile.csproj' })
$args2 = @('build', $csproj, '-c', $Configuracion, '-r', $Rid, '--self-contained', "-p:PokekeepRid=$Rid", '-p:PokekeepAndroid=true', '-p:TreatWarningsAsErrors=false', "-p:PathMap=$($corta.TrimEnd([char]92))$([char]92)=/pokekeep/", '-p:DebugType=none', '-p:DebugSymbols=false', '-p:Deterministic=true', '-p:SourceRevisionId=2a98ea6c4eff', '-p:AndroidPackageFormat=apk', '-p:EmbedAssembliesIntoApk=true',
    "-p:AndroidSdkDirectory=$script:AndroidSdkDirectory", "-p:JavaSdkDirectory=$script:JavaSdkDirectory", '-m:1', '-nr:false', '-p:UsedAvaloniaProducts=', '--nologo', '-v', 'q')
# Auditoría R-03: en una release la restauración no puede cambiar ninguna dependencia respecto a los bloqueos versionados.
if ($Estricto) {
    if ($Rid -ne 'android-arm64' -or $Demo -or $Pruebas) { throw '-Estricto es para el APK de producto arm64.' }
    $args2 += '-p:RestoreLockedMode=true'
}
if ($ActualizarBloqueos) {
    if ($Rid -ne 'android-arm64' -or $Demo -or $Pruebas) { throw '-ActualizarBloqueos es para el APK de producto arm64.' }
    # dotnet restore no admite --self-contained ni -c (MSB1001): van como propiedades, igual que los traduce dotnet build.
    $r = New-Object System.Collections.Generic.List[string]
    for ($i = 0; $i -lt $args2.Count; $i++) {
        if ($args2[$i] -eq '--self-contained') { continue }
        if ($args2[$i] -eq '-c') { $i++; continue }
        $r.Add($args2[$i])
    }
    $r[0] = 'restore'
    $args2 = @($r) + @('-p:SelfContained=true', "-p:Configuration=$Configuracion", '--force-evaluate')
    $old = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    & $script:DotnetAndroid @args2
    $codigo = $LASTEXITCODE; $ErrorActionPreference = $old
    if ($codigo -ne 0) { throw "La restauración para los bloqueos falló ($codigo)." }
    Write-Host 'Bloqueos de Android regenerados (packages.android-arm64.lock.json): revisa el diff y comitéalos.'
    return
}
if ($PropiedadesExtra) {
    if ($Estricto) { throw '-PropiedadesExtra es para experimentos: una release se compila sin propiedades sueltas.' }
    foreach ($p in $PropiedadesExtra) { if ($p -notmatch '^-p:[A-Za-z_][A-Za-z0-9_]*=') { throw "Propiedad no válida: $p (forma -p:Nombre=valor)" }; $args2 += $p }
}
if ($Ligera) {
    # Copia de sprites-juego sin los manifiestos de las vistas de Gen. 6-9 ni los paquetes que citan (se leen de los propios manifiestos: un paquete nuevo también sale).
    $origenSprites = Join-Path $repo 'datos\android\sprites-juego'
    $ligeraSprites = Join-Path $repo 'compilacion\sprites-juego-ligera'
    $fuera = @('manifest-vista3d.json', 'manifest-lgpe.json')
    $paquetesFuera = foreach ($m in $fuera) { (Get-Content (Join-Path $origenSprites $m) -Raw -Encoding UTF8 | ConvertFrom-Json).paquetes | ForEach-Object { $_.archivo } }
    if (@($paquetesFuera).Count -lt 9) { throw "La variante ligera esperaba al menos 9 paquetes de vistas de Gen. 6-9 y los manifiestos citan $(@($paquetesFuera).Count)." }
    if (Test-Path $ligeraSprites) { Get-ChildItem $ligeraSprites -File | Remove-Item -Force }
    New-Item -ItemType Directory -Force $ligeraSprites | Out-Null
    foreach ($f in Get-ChildItem $origenSprites -File | Where-Object { ($_.Name -like 'manifest*.json' -or $_.Extension -eq '.pkpack') -and $_.Name -notin $fuera -and $_.Name -notin $paquetesFuera }) {
        Copy-Item $f.FullName (Join-Path $ligeraSprites $f.Name)
    }
    $args2 += "-p:SpritesJuegoProducto=$($ligeraSprites.Replace($repo, $corta))\"
    Write-Host "Variante ligera: sin $(@($paquetesFuera).Count) paquetes de vistas de Gen. 6-9 ($($paquetesFuera -join ', '))."
}
if ($Demo) { $args2 += '-p:PokekeepDemo=true' }
if ($Pruebas) { $args2 += '-p:PokekeepPruebas=true' }
if ($Recompilar) { $args2 += '-t:Rebuild' }
if ($ArtifactsPath) {
    $ArtifactsPath = [IO.Path]::GetFullPath($ArtifactsPath)
    $args2 += @('--artifacts-path', $ArtifactsPath)
}
$motorPivot = $Configuracion.ToLowerInvariant()
if ($SoloIdentidad) { $motorPivot += '_' + $Rid }
$motorObj = if ($ArtifactsPath) { Join-Path $ArtifactsPath ("obj\Pokekeep.Mobile.Engine\" + $motorPivot) } else { Join-Path $repo 'android\Pokekeep.Mobile.Engine\obj' }
$old = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
& $script:DotnetAndroid @args2
$codigo = $LASTEXITCODE
$ErrorActionPreference = $old
if ($codigo -ne 0) { throw "La compilacion fallo (codigo $codigo)." }
if ($SoloIdentidad) {
    # Identidad de los cuatro binarios de ESTA compilacion (los que viajaran en el APK): la BD y la cache de Android se ligan a estos valores.
    $f = Get-ChildItem $motorObj -Recurse -Filter 'Identidad.g.cs' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $t = Get-Content $f.FullName -Raw
    $r = [ordered]@{}
    foreach ($k in 'Core', 'Engine', 'Adapter', 'Alm') { $r[$k] = [regex]::Match($t, "Pokekeep\.${k}Sha256\W+([0-9A-F]{64})").Groups[1].Value }
    $r | ConvertTo-Json -Compress
    return
}
# H13 (rework de pruebas, 24-oct-2026): el APK de ESTA compilacion, en su ruta exacta (configuracion + RID + nombre del paquete). Antes se cogia "el mas reciente de la carpeta", y bin\Release\net10.0-android\
# guarda a la vez android-arm64 y android-x64 de compilaciones anteriores: un APK residual de otro RID o de otra compilacion podia entregarse. Resolver-ApkExacto (lib-gate.ps1) falla si el esperado no esta.
$apk = if ($ArtifactsPath) { Resolver-ApkExacto (Join-Path $ArtifactsPath 'bin\Pokekeep.Mobile') $Rid $Configuracion -ConArtifactsPath } else { Resolver-ApkExacto (Join-Path $repo 'android\Pokekeep.Mobile\bin') $Rid $Configuracion }
# -r no sustituye RuntimeIdentifiers del csproj: el csproj lo toma de PokekeepRid (X26; nunca -p:RuntimeIdentifiers, que cambia la huella del Core).
# Esta guarda impide volver a entregar un APK con arquitecturas no solicitadas.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($apk.FullName)
try {
    $abis = @($zip.Entries | ForEach-Object { if ($_.FullName -match '^lib/([^/]+)/') { $Matches[1] } } | Sort-Object -Unique)
    $esperada = if ($Rid -eq 'android-arm64') { 'arm64-v8a' } else { 'x86_64' }
    if ($abis.Count -ne 1 -or $abis[0] -ne $esperada) { throw "APK con ABI incorrecta: solicitada $Rid ($esperada); encontradas $($abis -join ', ')." }
} finally { $zip.Dispose() }
# La identidad embebida del motor tiene que ser la de los datos de Android (datos\android\identidad.json, construir-bd-android.ps1). Si no, el APK sale pero el motor
# rechaza todo con "El motor no coincide con esta versión" (pasó en uso5). Se comprueba aquí, antes de entregar nada.
if (-not $SoloIdentidad) {
    $idDatos = Join-Path $repo 'datos\android\identidad.json'
    $idGen = Get-ChildItem $motorObj -Recurse -Filter 'Identidad.g.cs' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not (Test-Path $idDatos)) { throw "Falta ${idDatos}: no se puede comprobar que el motor del APK sea el de los datos." }
    if (-not $idGen) { throw 'No se encontro Identidad.g.cs del motor tras compilar.' }
    $esperado = Get-Content $idDatos -Raw -Encoding UTF8 | ConvertFrom-Json
    $texto = Get-Content $idGen.FullName -Raw
    foreach ($par in @(@('Core', 'CoreSha256'), @('Engine', 'EngineSha256'), @('Adapter', 'AdapterSha256'), @('Alm', 'AlmSha256'))) {
        $m = [regex]::Match($texto, "Pokekeep\.$($par[1])"", ""([0-9A-F]{64})""")
        if (-not $m.Success -or $m.Groups[1].Value -ne $esperado.($par[0])) { throw "APK con motor distinto de los datos: $($par[0]) del APK $($m.Groups[1].Value.Substring(0, [Math]::Min(12, $m.Groups[1].Value.Length))), de los datos $($esperado.($par[0]).Substring(0, 12)). Recompila sin propiedades globales que cambien el Core o reconstruye los datos (construir-bd-android.ps1)." }
    }
}
# R-014 (14-nov-2026): la 1.1.0 llevó datos\android\autolegalidad.sqlite del 23-oct (esquema 7, sin event_offer) y «Añadir evento» salía vacío.
# El catálogo que viaja en el APK tiene que estar en la última migración del código.
if (-not $SoloIdentidad -and -not $Demo -and -not $Pruebas) {
    $comprobador = Join-Path $PSScriptRoot 'comprobar-esquema-catalogo.py'
    $py = if ($env:POKEKEEP_PYTHON) { $env:POKEKEEP_PYTHON } else { (Get-Command python.exe -ErrorAction SilentlyContinue | Select-Object -First 1).Source }
    if ((Test-Path $comprobador) -and $py) {
        & $py $comprobador (Join-Path $repo 'datos\android\autolegalidad.sqlite')
        if ($LASTEXITCODE -ne 0) { throw 'El catálogo de Android no está en la última versión del esquema: herramientas\construir-bd-android.ps1.' }
    } elseif ($Estricto) { throw 'Sin Python o sin comprobar-esquema-catalogo.py: una release no se compila sin comprobar la versión del catálogo.' }
    else { Write-Host 'Sin Python o sin comprobar-esquema-catalogo.py: no se comprueba la versión del catálogo del APK.' -ForegroundColor Yellow }
}
# Auditoría R-00/R-02 (7-dic-2026): el APK de producto se firma con la clave oficial y el linaje de rotación v3 (firmar-apk.ps1), para que se
# instale encima de las versiones firmadas con la de depuración (1.1.0-1.3.3). Va a una subcarpeta: la salida del SDK no se toca.
if ($Rid -eq 'android-arm64' -and $Configuracion -eq 'Release' -and -not $Demo -and -not $Pruebas) {
    $linajeFirma = Join-Path $repo 'claves-firma\linaje-v3-depuracion-a-oficial.bin'
    if ((Test-Path (Join-Path $PSScriptRoot 'firmar-apk.ps1')) -and (Test-Path $linajeFirma)) {
        $firmada = Join-Path (Join-Path $apk.DirectoryName 'firmada-oficial') $apk.Name
        & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'firmar-apk.ps1') -Apk $apk.FullName -Salida $firmada
        if ($LASTEXITCODE -ne 0) { throw 'No se pudo firmar el APK con la clave oficial.' }
        $apk = Get-Item -LiteralPath $firmada
    } elseif ($Estricto) { throw 'Sin la clave oficial y su linaje (claves-firma\): una release no sale firmada con la de depuración.' }
    else { Write-Host 'Sin la clave oficial (claves-firma\): el APK queda firmado con la de depuración del SDK.' -ForegroundColor Yellow }
}
Write-Host "APK: $($apk.FullName) ($([math]::Round($apk.Length/1MB,1)) MB)"
# 1.4.0 (A-03): la ligera no puede llevar ningún paquete de vistas de Gen. 6-9 y tiene un presupuesto de 260 MB.
if ($Ligera) {
    $zipL = [IO.Compression.ZipFile]::OpenRead($apk.FullName)
    try { $sobran = @($zipL.Entries | Where-Object { $_.FullName -match '^assets/sprites-juego/' -and ([IO.Path]::GetFileName($_.FullName) -in $paquetesFuera -or [IO.Path]::GetFileName($_.FullName) -in $fuera) } | ForEach-Object FullName) }
    finally { $zipL.Dispose() }
    if ($sobran.Count -gt 0) { throw "La APK ligera lleva vistas de Gen. 6-9: $($sobran -join ', ')" }
    # El presupuesto lo comprueba medir-apk.py, que deja al lado el inventario por categorías (informe-tamano.json). Sin Python, aquí mismo.
    $medidor = Join-Path $PSScriptRoot 'medir-apk.py'
    $pyL = if ($env:POKEKEEP_PYTHON) { $env:POKEKEEP_PYTHON } else { (Get-Command python.exe -ErrorAction SilentlyContinue | Select-Object -First 1).Source }
    if ($pyL -and (Test-Path $medidor)) {
        & $pyL -I $medidor $apk.FullName --salida (Join-Path $apk.DirectoryName 'informe-tamano.json') --presupuesto-mb 260
        if ($LASTEXITCODE -ne 0) { throw 'La APK ligera no cabe en su presupuesto de 260 MB (medir-apk.py).' }
    } elseif ($Estricto) { throw 'Sin Python o sin medir-apk.py: una release no se compila sin medir la APK ligera.' }
    elseif ($apk.Length -gt 260MB) { throw "La APK ligera ocupa $([math]::Round($apk.Length/1MB,1)) MB y el presupuesto es de 260 MB." }
}
# X65/F13: ningún APK de producto arm64 Release se entrega sin auditar el
# artefacto firmado. Los APK de demostración/instrumentación no son producto.
if ($Rid -eq 'android-arm64' -and $Configuracion -eq 'Release' -and -not $Demo -and -not $Pruebas) {
    # La auditoria depende de KeepQA y de herramientas del autor: la exportacion publica no la lleva y el APK se compila sin ella.
    if (Test-Path (Join-Path $PSScriptRoot 'auditar-apk.ps1')) { & (Join-Path $PSScriptRoot 'auditar-apk.ps1') -Apk $apk.FullName -Sdk $script:AndroidSdkDirectory -Jdk $script:JavaSdkDirectory }
    elseif ($Estricto) { throw 'Sin auditar-apk.ps1: una release no sale sin auditar el APK.' }
    else { Write-Host 'Sin auditar-apk.ps1 en esta copia: el APK no se audita (gate F13 solo en el repositorio de trabajo).' -ForegroundColor Yellow }
}
if ($Salida) { New-Item -ItemType Directory -Force (Split-Path $Salida) | Out-Null; Copy-Item $apk.FullName $Salida -Force; Write-Host "Copiado a $Salida" }
