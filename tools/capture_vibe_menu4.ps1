$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class Mouse2 {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, UIntPtr e);
  [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr e);
  public static void RightClick(int x, int y) {
    SetCursorPos(x, y); System.Threading.Thread.Sleep(150);
    mouse_event(0x0008, 0, 0, 0, UIntPtr.Zero); System.Threading.Thread.Sleep(60);
    mouse_event(0x0010, 0, 0, 0, UIntPtr.Zero);
  }
  public static void PressEsc() { keybd_event(0x1B, 0, 0, UIntPtr.Zero); keybd_event(0x1B, 0, 2, UIntPtr.Zero); }
}
'@

$root = [System.Windows.Automation.AutomationElement]::RootElement
$cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ClassNameProperty, 'Shell_TrayWnd')
$tray = $root.FindFirst([System.Windows.Automation.TreeScope]::Children, $cond)
$btnCond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)
$btns = $tray.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
$bx = 0; $by = 0
foreach ($b in $btns) {
  if ($b.Current.Name -like 'Vibe Usage Vibe Usage*') {
    $r2 = $b.Current.BoundingRectangle
    $bx = [int]($r2.X + $r2.Width / 2); $by = [int]($r2.Y + $r2.Height / 2)
    break
  }
}
if ($bx -eq 0) { throw 'vibe icon not found' }
Write-Output "icon: $bx,$by"

$before = New-Object System.Drawing.Bitmap(520, 460)
$g0 = [System.Drawing.Graphics]::FromImage($before)
$cx = [Math]::Max(0, $bx - 260); $cy = [Math]::Max(0, $by - 310)
$g0.CopyFromScreen($cx, $cy, 0, 0, (New-Object System.Drawing.Size(520, 460)))
$g0.Dispose()
$before.Save('F:\dev\TrayHub\docs\_vibe_before.png')

[Mouse2]::RightClick($bx, $by)
Start-Sleep -Milliseconds 1200
[Mouse2]::RightClick($bx, $by)
Start-Sleep -Milliseconds 1200
# 鼠标挪进菜单（tooltip 消失 + 展示真实 hover 态）
[Mouse2]::SetCursorPos($bx + 60, $by - 155)
Start-Sleep -Milliseconds 400

$bmp = New-Object System.Drawing.Bitmap(520, 460)
$gr = [System.Drawing.Graphics]::FromImage($bmp)
$gr.CopyFromScreen($cx, $cy, 0, 0, (New-Object System.Drawing.Size(520, 460)))
$gr.Dispose()
$out = 'F:\dev\TrayHub\docs\_vibe_after.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
[Mouse2]::PressEsc()
Write-Output "saved before/after"
