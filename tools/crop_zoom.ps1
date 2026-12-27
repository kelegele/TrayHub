param([string]$InPath, [string]$OutPath, [int]$X, [int]$Y, [int]$W, [int]$H, [int]$Factor = 6)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$img = [System.Drawing.Image]::FromFile($InPath)
$rect = New-Object System.Drawing.Rectangle($X, $Y, $W, $H)
$crop = $img.Clone($rect, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$img.Dispose()
$w = $W * $Factor
$h = $H * $Factor
$big = New-Object System.Drawing.Bitmap($w, $h)
$gr = [System.Drawing.Graphics]::FromImage($big)
$gr.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$gr.DrawImage($crop, 0, 0, $w, $h)
$gr.Dispose()
$crop.Dispose()
$big.Save($OutPath, [System.Drawing.Imaging.ImageFormat]::Png)
$big.Dispose()
Write-Output "saved: $OutPath"
