$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
# 与真实 app 一致的 DPI 初始化
[System.Windows.Forms.Application]::SetHighDpiMode([System.Windows.Forms.HighDpiMode]::PerMonitorV2) | Out-Null

$asm = [System.Reflection.Assembly]::LoadFrom('F:\dev\TrayHub\src\TrayHub\bin\Debug\net10.0-windows\TrayHub.dll')

# 深浅两态 × 两个对话框（previewDark 参数只影响本次预览，不改真实主题）
$shots = @(
  @{ Type = 'TrayHub.Features.RgbScheduleDialog';   Args = @(480, 1410, $true);  Out = 'F:\dev\TrayHub\docs\preview_rgb_dark.png' },
  @{ Type = 'TrayHub.Features.RgbScheduleDialog';   Args = @(480, 1410, $false); Out = 'F:\dev\TrayHub\docs\preview_rgb_light.png' },
  @{ Type = 'TrayHub.Features.GlobalSettingsDialog'; Args = @($true);            Out = 'F:\dev\TrayHub\docs\preview_settings_dark.png' },
  @{ Type = 'TrayHub.Features.GlobalSettingsDialog'; Args = @($false);           Out = 'F:\dev\TrayHub\docs\preview_settings_light.png' }
)

foreach ($s in $shots) {
  $dlg = New-Object -TypeName $s.Type -ArgumentList $s.Args
  Write-Output ("{0} OnMinutes={1} OffMinutes={2}" -f $s.Type, $dlg.OnMinutes, $dlg.OffMinutes)
  $dlg.Show()
  [System.Windows.Forms.Application]::DoEvents()
  Start-Sleep -Milliseconds 400
  [System.Windows.Forms.Application]::DoEvents()

  $bmp = New-Object System.Drawing.Bitmap($dlg.Width, $dlg.Height)
  $dlg.DrawToBitmap($bmp, (New-Object System.Drawing.Rectangle(0, 0, $dlg.Width, $dlg.Height)))
  $bmp.Save($s.Out, [System.Drawing.Imaging.ImageFormat]::Png)
  $bmp.Dispose()
  $dlg.Close()
  $dlg.Dispose()
  Write-Output "saved: $($s.Out)"
}
