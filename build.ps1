# Builds Simple Sticky on Windows: tests, portable single-file exe,
# portable zip, (if Inno Setup 6 is installed) the per-user installer,
# and (if the Windows SDK is installed) the Microsoft Store MSIX package.
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

& "$PSScriptRoot\tools\generate-icon.ps1"

dotnet test tests\SimpleSticky.Core.Tests -c Release
if ($LASTEXITCODE -ne 0) { throw "Tests failed" }

if (Test-Path publish) { Remove-Item publish -Recurse -Force }
dotnet publish src\SimpleSticky -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -o publish
if ($LASTEXITCODE -ne 0) { throw "Publish failed" }

if (Test-Path artifacts) { Remove-Item artifacts -Recurse -Force }
New-Item -ItemType Directory artifacts | Out-Null
Compress-Archive -Path publish\SimpleSticky.exe `
    -DestinationPath artifacts\SimpleSticky-portable.zip -Force

$iscc = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if ($iscc) {
    & $iscc installer\SimpleSticky.iss
    if ($LASTEXITCODE -ne 0) { throw "Installer build failed" }
} else {
    Write-Warning "Inno Setup 6 not found - skipping installer. Portable zip is ready."
}

# Microsoft Store package (needs the Windows SDK for makeappx).
try {
    & "$PSScriptRoot\tools\build-msix.ps1"
} catch {
    Write-Warning "MSIX build skipped: $_"
}

Write-Host "Done. Artifacts:"
Get-ChildItem artifacts | ForEach-Object { Write-Host "  $($_.FullName)" }
