param([string]$InPath, [int]$Factor = 3)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$img = [System.Drawing.Image]::FromFile($InPath)
$w = $img.Width * $Factor
$h = $img.Height * $Factor
$crop = New-Object System.Drawing.Bitmap($w, $h)
$gr = [System.Drawing.Graphics]::FromImage($crop)
$gr.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$gr.DrawImage($img, 0, 0, $w, $h)
$gr.Dispose()
$img.Dispose()
$out = $InPath -replace '\.png$', '_zoom.png'
$crop.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$crop.Dispose()
Write-Output "saved: $out"
