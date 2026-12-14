<#
.SYNOPSIS
  Generates the PNG tile/logo assets referenced by packaging/AppxManifest.xml.
  Drawn programmatically (same sticky motif as the app icon) so no binary
  assets need to live in the repository.
#>
param(
    [string]$OutputDir = (Join-Path $PSScriptRoot '..\packaging\Assets')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

function New-StickyImage {
    param([int]$Width, [int]$Height, [string]$OutFile, [bool]$Background)

    $bmp = New-Object System.Drawing.Bitmap($Width, $Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)

    if ($Background) {
        $bg = New-Object System.Drawing.SolidBrush(
            [System.Drawing.Color]::FromArgb(255, 38, 38, 42))
        $g.FillRectangle($bg, 0, 0, $Width, $Height)
        $bg.Dispose()
    }

    # Centered sticky note, sized relative to the smaller dimension.
    $size = [Math]::Min($Width, $Height) * 0.72
    $x = ($Width - $size) / 2
    $y = ($Height - $size) / 2
    $radius = $size * 0.10
    $header = $size * 0.22

    $shape = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $radius * 2
    $shape.AddArc($x, $y, $d, $d, 180, 90)
    $shape.AddArc($x + $size - $d, $y, $d, $d, 270, 90)
    $shape.AddArc($x + $size - $d, $y + $size - $d, $d, $d, 0, 90)
    $shape.AddArc($x, $y + $size - $d, $d, $d, 90, 90)
    $shape.CloseFigure()

    $body = New-Object System.Drawing.SolidBrush(
        [System.Drawing.Color]::FromArgb(255, 255, 243, 176))
    $g.FillPath($body, $shape)
    $body.Dispose()

    $clip = $g.Clip
    $g.SetClip($shape)
    $head = New-Object System.Drawing.SolidBrush(
        [System.Drawing.Color]::FromArgb(255, 247, 220, 111))
    $g.FillRectangle($head, $x, $y, $size, $header)
    $head.Dispose()

    $line = New-Object System.Drawing.SolidBrush(
        [System.Drawing.Color]::FromArgb(90, 120, 100, 40))
    foreach ($i in 0..2) {
        $ly = $y + $header + $size * 0.14 + $i * $size * 0.17
        $lw = $size * (0.68 - $i * 0.14)
        $g.FillRectangle($line, $x + $size * 0.16, $ly, $lw, $size * 0.055)
    }
    $line.Dispose()
    $g.Clip = $clip

    $bmp.Save($OutFile, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $bmp.Dispose()
    $shape.Dispose()
    Write-Host "Created $OutFile"
}

# Tiles get the dark background so the yellow sticky stands out in Start;
# the small logo stays transparent for taskbar/settings surfaces.
New-StickyImage 50 50   (Join-Path $OutputDir 'StoreLogo.png')        $false
New-StickyImage 44 44   (Join-Path $OutputDir 'Square44x44Logo.png')  $false
New-StickyImage 71 71   (Join-Path $OutputDir 'Square71x71Logo.png')  $true
New-StickyImage 150 150 (Join-Path $OutputDir 'Square150x150Logo.png') $true
New-StickyImage 310 310 (Join-Path $OutputDir 'Square310x310Logo.png') $true
New-StickyImage 310 150 (Join-Path $OutputDir 'Wide310x150Logo.png')  $true
