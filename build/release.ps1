<#
.SYNOPSIS
    Builds Valheim:Legolas in Release and packages it for Nexus Mods.

.DESCRIPTION
    Produces dist\Legolas-<version>.zip with the layout:
        Legolas/Legolas.dll
        Legolas/README.txt
        Legolas/LICENSE.txt
    Vortex (Valheim extension) installs the folder containing the DLL into BepInEx\plugins\Legolas.
    Manual install: extract the Legolas folder into BepInEx\plugins.

    The archive intentionally has no BepInEx/plugins prefix: the Vortex Valheim extension
    treats such archives as a BepInEx pack.

.PARAMETER ValheimDir
    Valheim installation folder (for game/BepInEx references). Optional.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File build\release.ps1
#>
param(
    [string]$ValheimDir
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $repoRoot 'src\Legolas'
$project = Join-Path $projectDir 'Legolas.csproj'
$distDir = Join-Path $repoRoot 'dist'

# --- Version consistency check ------------------------------------------------
[xml]$csproj = Get-Content $project
$csprojVersion = ($csproj.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1).Version

$pluginSource = Get-Content (Join-Path $projectDir 'LegolasPlugin.cs') -Raw
if ($pluginSource -notmatch 'ModVersion\s*=\s*"([^"]+)"') {
    throw 'ModVersion constant not found in LegolasPlugin.cs'
}
$pluginVersion = $Matches[1]

if ($csprojVersion -ne $pluginVersion) {
    throw "Version mismatch: Legolas.csproj has $csprojVersion, LegolasPlugin.cs has $pluginVersion"
}
$version = $csprojVersion
Write-Host "Version: $version"

# --- Build --------------------------------------------------------------------
$buildArgs = @('build', $project, '-c', 'Release', '-nologo', '-p:DeployToGame=false')
if ($ValheimDir) { $buildArgs += "-p:ValheimDir=$ValheimDir" }

& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

$dll = Join-Path $projectDir 'bin\Release\Legolas.dll'
if (-not (Test-Path $dll)) { throw "Build output not found: $dll" }

# --- Package ------------------------------------------------------------------
New-Item -ItemType Directory -Force $distDir | Out-Null
$zipPath = Join-Path $distDir "Legolas-$version.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

# Entry names are written with forward slashes explicitly (Compress-Archive in
# Windows PowerShell 5.1 may write backslashes, which some tools mishandle).
$entries = [ordered]@{
    'Legolas/Legolas.dll' = $dll
    'Legolas/README.txt'  = Join-Path $repoRoot 'build\README.txt'
    'Legolas/LICENSE.txt' = Join-Path $repoRoot 'LICENSE'
}

$zip = [System.IO.Compression.ZipFile]::Open($zipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($name in $entries.Keys) {
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $zip, $entries[$name], $name, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
}
finally {
    $zip.Dispose()
}

$hash = (Get-FileHash $dll -Algorithm SHA256).Hash
Write-Host ''
Write-Host "Release package: $zipPath"
Write-Host "Legolas.dll SHA256: $hash"
