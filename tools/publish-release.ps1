<#
 Empaqueta la build de Windows y, si hay GitHub CLI (gh) con sesion iniciada, crea la Release en GitHub.

 Uso (desde la raiz del repo, en PowerShell):
   .\tools\publish-release.ps1 -Version 0.1.0 -NoPublish   # solo crea el .zip
   .\tools\publish-release.ps1 -Version 0.1.0              # crea el .zip y la Release (tag v0.1.0)
   .\tools\publish-release.ps1 -Version 0.2.0 -Notes "Que cambia en esta version"

 Antes: en Unity, menu Cantina > Construir para Windows (sale Build OK) y hacer commit/push de los cambios.
#>
param(
    [Parameter(Mandatory = $true)][string]$Version,
    [string]$Notes = "",
    [switch]$NoPublish
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root "CantinaRoble\Builds\Windows"
if (-not (Test-Path (Join-Path $build "LaCantinaDelViejoRoble.exe"))) { throw "No hay build en $build. Construyela desde Unity (Cantina > Construir para Windows)." }

$name = "LaCantinaDelViejoRoble-v$Version-Windows"
$out = Join-Path $root "CantinaRoble\Builds\release"
$stage = Join-Path $out $name
$zip = Join-Path $out "$name.zip"
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $stage | Out-Null

# Copia la build sin la carpeta de copia de seguridad de simbolos (no se distribuye)
Get-ChildItem $build -Force | Where-Object { $_.Name -notlike "*BackUpThisFolder*" } | Copy-Item -Destination $stage -Recurse -Force
Copy-Item (Join-Path $root "LICENSE") $stage
Copy-Item (Join-Path $root "CREDITOS.md") $stage
Compress-Archive -Path $stage -DestinationPath $zip -CompressionLevel Optimal
$mb = [math]::Round((Get-Item $zip).Length / 1MB)
Write-Host "Zip listo: $zip ($mb MB)"

if ($NoPublish) { return }
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { throw "Falta GitHub CLI. Instalalo con: winget install GitHub.cli  y luego: gh auth login" }
if (-not $Notes) { $Notes = "Version $Version. Descomprime el .zip y abre LaCantinaDelViejoRoble.exe (Windows 64 bits)." }
gh release create "v$Version" $zip --title "La Cantina del Viejo Roble v$Version" --notes $Notes
Write-Host "Release publicada: v$Version"
