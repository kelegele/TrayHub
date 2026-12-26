$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$asm = [System.Reflection.Assembly]::LoadFrom('F:\dev\TrayHub\src\TrayHub\bin\Debug\net10.0-windows\TrayHub.dll')
$dlg = New-Object TrayHub.Features.RgbScheduleDialog(480, 1410)
Write-Output ("ctor picker values: on=" + $dlg.OnMinutes + " off=" + $dlg.OffMinutes)
$dlg.Show()
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 900
[System.Windows.Forms.Application]::DoEvents()

$bmp = New-Object System.Drawing.Bitmap($dlg.Width, $dlg.Height)
$dlg.DrawToBitmap($bmp, (New-Object System.Drawing.Rectangle(0, 0, $dlg.Width, $dlg.Height)))
$out = 'F:\dev\TrayHub\docs\dialog_preview.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()

Write-Output ("picker text on screen: " + $dlg.Controls[1].Text + " / " + $dlg.Controls[3].Text)
$dlg.Close()
$dlg.Dispose()
Write-Output "saved: $out"
