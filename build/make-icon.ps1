# Questify 앱 아이콘(.ico) 생성 스크립트
# 사용법: powershell -ExecutionPolicy Bypass -File build\make-icon.ps1
# 결과: Questify\Assets\Questify.ico (16~256px PNG 묶음)

Add-Type -AssemblyName System.Drawing

$outDir = Join-Path $PSScriptRoot "..\Questify\Assets"
New-Item -ItemType Directory -Force $outDir | Out-Null
$outPath = Join-Path $outDir "Questify.ico"

function New-IconPng([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap $size, $size
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)

    # 어두운 둥근 사각형 배경
    $r = [float]($size * 0.22)
    $d = $r * 2
    $w = [float]($size - 1)
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc(0, 0, $d, $d, 180, 90)
    $path.AddArc($w - $d, 0, $d, $d, 270, 90)
    $path.AddArc($w - $d, $w - $d, $d, $d, 0, 90)
    $path.AddArc(0, $w - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    $bg = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 0x22, 0x22, 0x22))
    $g.FillPath($bg, $path)

    # 초록 원 + 흰 체크
    $m = [float]($size * 0.2)
    $c = [float]($size - 2 * $m)
    $green = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 0x4C, 0xAF, 0x50))
    $g.FillEllipse($green, $m, $m, $c, $c)

    $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), ([float][Math]::Max(1.5, $size * 0.075))
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $pts = @(
        (New-Object System.Drawing.PointF ([float]($size * 0.36)), ([float]($size * 0.51))),
        (New-Object System.Drawing.PointF ([float]($size * 0.46)), ([float]($size * 0.61))),
        (New-Object System.Drawing.PointF ([float]($size * 0.65)), ([float]($size * 0.41)))
    )
    $g.DrawLines($pen, [System.Drawing.PointF[]]$pts)

    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    return ,$ms.ToArray()
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$images = @()
foreach ($s in $sizes) { $images += ,(New-IconPng $s) }

$fs = [System.IO.File]::Create($outPath)
$bw = New-Object System.IO.BinaryWriter $fs
# ICONDIR
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $s = $sizes[$i]; $len = $images[$i].Length
    $dim = if ($s -ge 256) { 0 } else { $s }
    $bw.Write([byte]$dim); $bw.Write([byte]$dim); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([UInt16]1); $bw.Write([UInt16]32)
    $bw.Write([UInt32]$len); $bw.Write([UInt32]$offset)
    $offset += $len
}
foreach ($img in $images) { $bw.Write($img) }
$bw.Close()

Write-Host "Icon written: $outPath"
