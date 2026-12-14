# Generates Assets\app.ico (a yellow sticky) so no binary icon has to live in git.
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$size = 256
$bitmap = New-Object System.Drawing.Bitmap($size, $size)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::Transparent)

function New-RoundedRect([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $r * 2
    $path.AddArc($x, $y, $d, $d, 180, 90)
    $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    return $path
}

$body = New-RoundedRect 24 24 208 208 40
$bodyBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 243, 166))
$graphics.FillPath($bodyBrush, $body)

$headerBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 232, 115))
$graphics.SetClip($body)
$graphics.FillRectangle($headerBrush, 24, 24, 208, 56)
$graphics.ResetClip()

$pen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(90, 80, 40), 14)
$pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawLine($pen, 64, 128, 192, 128)
$graphics.DrawLine($pen, 64, 172, 160, 172)

$pngStream = New-Object System.IO.MemoryStream
$bitmap.Save($pngStream, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $pngStream.ToArray()

# Wrap the PNG in a minimal ICO container (supported since Windows Vista).
$outDir = Join-Path $PSScriptRoot "..\src\SimpleSticky\Assets"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$icoPath = Join-Path $outDir "app.ico"
$stream = [System.IO.File]::Create($icoPath)
$writer = New-Object System.IO.BinaryWriter($stream)
$writer.Write([UInt16]0)      # reserved
$writer.Write([UInt16]1)      # type: icon
$writer.Write([UInt16]1)      # image count
$writer.Write([Byte]0)        # width 256
$writer.Write([Byte]0)        # height 256
$writer.Write([Byte]0)        # palette
$writer.Write([Byte]0)        # reserved
$writer.Write([UInt16]1)      # color planes
$writer.Write([UInt16]32)     # bits per pixel
$writer.Write([UInt32]$pngBytes.Length)
$writer.Write([UInt32]22)     # offset of PNG data
$writer.Write($pngBytes)
$writer.Dispose()
$stream.Dispose()
$graphics.Dispose()
$bitmap.Dispose()

Write-Host "Wrote $icoPath"
