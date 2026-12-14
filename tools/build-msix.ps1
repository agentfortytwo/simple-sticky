<#
.SYNOPSIS
  Builds the Microsoft Store MSIX package for Simple Sticky.

.DESCRIPTION
  Publishes the app self-contained (folder layout, not single-file, so the
  package compresses well and starts fast), generates tile assets, fills the
  package manifest and packs everything with makeappx from the Windows SDK.

  The package is intentionally left UNSIGNED: Partner Center re-signs MSIX
  packages with a Microsoft certificate after certification, so no code
  signing certificate is needed for the Store.

  Identity values come from store/store-identity.json when present
  (copy store/store-identity.example.json and fill in the values from
  Partner Center > Product management > Product identity). Without it,
  placeholder identity values are used and the package is only good for
  local experimentation, not for Store upload.

.PARAMETER Version
  Four-part package version. The last part must be 0 (reserved by the Store).
#>
param(
    [string]$Version = '0.1.0.0',
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$artifacts = Join-Path $root 'artifacts'
$staging = Join-Path $artifacts 'msix-staging'

# --- Identity -------------------------------------------------------------
$identity = @{
    identityName         = 'agentfortytwo.SimpleSticky'
    publisher            = 'CN=agentfortytwo'
    publisherDisplayName = 'agentfortytwo'
}
$identityFile = Join-Path $root 'store\store-identity.json'
if (Test-Path $identityFile) {
    $fromFile = Get-Content $identityFile -Raw | ConvertFrom-Json
    $identity.identityName = $fromFile.identityName
    $identity.publisher = $fromFile.publisher
    $identity.publisherDisplayName = $fromFile.publisherDisplayName
} else {
    Write-Warning 'store/store-identity.json not found - using placeholder identity. Fill in the Partner Center values before uploading to the Store.'
}

# --- Publish --------------------------------------------------------------
if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null

dotnet publish (Join-Path $root 'src\SimpleSticky\SimpleSticky.csproj') `
    -c $Configuration -r win-x64 --self-contained true `
    -p:PublishSingleFile=false -p:DebugType=none `
    -o $staging
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }

Get-ChildItem $staging -Filter '*.pdb' -Recurse | Remove-Item -Force

# --- Assets + manifest ------------------------------------------------------
& (Join-Path $PSScriptRoot 'generate-store-assets.ps1') `
    -OutputDir (Join-Path $staging 'Assets')

$manifest = Get-Content (Join-Path $root 'packaging\AppxManifest.xml') -Raw
$manifest = $manifest `
    -replace '__IDENTITY_NAME__', $identity.identityName `
    -replace '__PUBLISHER_DISPLAY_NAME__', $identity.publisherDisplayName `
    -replace '__PUBLISHER__', $identity.publisher `
    -replace '__VERSION__', $Version
Set-Content (Join-Path $staging 'AppxManifest.xml') $manifest -Encoding UTF8

# --- Pack -------------------------------------------------------------------
$makeappx = Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin' `
    -Recurse -Filter 'makeappx.exe' -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -match '\\x64\\' } |
    Sort-Object FullName -Descending |
    Select-Object -First 1
if (-not $makeappx) {
    throw 'makeappx.exe not found. Install the Windows 10/11 SDK.'
}

$msix = Join-Path $artifacts "SimpleSticky_${Version}_x64.msix"
& $makeappx.FullName pack /d $staging /p $msix /o
if ($LASTEXITCODE -ne 0) { throw 'makeappx pack failed' }

Remove-Item $staging -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "MSIX package: $msix"
Write-Host 'Unsigned on purpose - Partner Center re-signs it for the Store.'
