$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
# 与真实 app 一致的 DPI 初始化，保证 Config.Dpi 自动跟随屏幕
[System.Windows.Forms.Application]::SetHighDpiMode([System.Windows.Forms.HighDpiMode]::PerMonitorV2) | Out-Null

$asm = [System.Reflection.Assembly]::LoadFrom('F:\dev\TrayHub\src\TrayHub\bin\Debug\net10.0-windows\TrayHub.dll')
$dlg = New-Object TrayHub.Features.RgbScheduleDialog(480, 1410)
Write-Output ("Config.Dpi = " + [AntdUI.Config]::Dpi + " | IsDark = " + [AntdUI.Config]::IsDark)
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
