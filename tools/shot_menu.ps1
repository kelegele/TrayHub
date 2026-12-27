$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::SetHighDpiMode([System.Windows.Forms.HighDpiMode]::PerMonitorV2) | Out-Null
$asm = [System.Reflection.Assembly]::LoadFrom('F:\dev\TrayHub\src\TrayHub\bin\Debug\net10.0-windows\TrayHub.dll')

# 用真实 TrayMenuRenderer 搭一个与 TrayContext.BuildMenu 同构的预览菜单
$renderer = New-Object TrayHub.UI.TrayMenuRenderer ([TrayHub.UI.Theme]::Current)
$menu = New-Object System.Windows.Forms.ContextMenuStrip
$menu.Renderer = $renderer
$menu.ShowImageMargin = $false
$menu.Font = New-Object System.Drawing.Font('Microsoft YaHei UI', 10, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Point)

$themeRoot = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '深浅色切换'
$themeStatus = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '当前：深色模式'
$themeStatus.Enabled = $false
$themeAction = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '切换为浅色模式'
[void]$themeRoot.DropDownItems.Add($themeStatus)
[void]$themeRoot.DropDownItems.Add($themeAction)

$rgbRoot = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList 'RGB 开关'
$rgbStatus = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '当前：RGB 已开启'
$rgbStatus.Enabled = $false
$rgbAction = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '关闭 RGB（约需 5 秒）'
$rgbSchedule = New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '定时设置…'
[void]$rgbRoot.DropDownItems.Add($rgbStatus)
[void]$rgbRoot.DropDownItems.Add($rgbAction)
[void]$rgbRoot.DropDownItems.Add($rgbSchedule)

[void]$menu.Items.Add($themeRoot)
[void]$menu.Items.Add($rgbRoot)
[void]$menu.Items.Add((New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '设置'))
[void]$menu.Items.Add((New-Object System.Windows.Forms.ToolStripSeparator))
[void]$menu.Items.Add((New-Object System.Windows.Forms.ToolStripMenuItem -ArgumentList '退出'))

function SpaceItems($items) {
  foreach ($it in $items) {
    if ($it -is [System.Windows.Forms.ToolStripMenuItem]) {
      $it.Padding = New-Object System.Windows.Forms.Padding(14, 0, 6, 0)
      if ($it.HasDropDownItems) { SpaceItems($it.DropDownItems) }
    }
  }
}
SpaceItems($menu.Items)

$menu.Show(120, 120)
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 400
[System.Windows.Forms.Application]::DoEvents()

# 展开第一个子菜单后截图
$themeRoot.ShowDropDown()
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 400
[System.Windows.Forms.Application]::DoEvents()

$b = $menu.Bounds
# 合并子菜单区域
$right = $themeRoot.DropDown.Bounds
$x = [Math]::Min($b.X, $right.X); $y = $b.Y
$w = [Math]::Max($b.Right, $right.Right) - $x + 8
$h = [Math]::Max($b.Bottom, $right.Bottom) - $y + 8
$bmp = New-Object System.Drawing.Bitmap($w, $h)
$gr = [System.Drawing.Graphics]::FromImage($bmp)
$gr.CopyFromScreen($x, $y, 0, 0, (New-Object System.Drawing.Size($w, $h)))
$gr.Dispose()
$out = 'F:\dev\TrayHub\docs\preview_menu_dark.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output "saved: $out"

# 悬停态：子菜单项激活（wash 高度验证）
$themeAction.Select()
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 300
[System.Windows.Forms.Application]::DoEvents()
$b = $menu.Bounds
$right = $themeRoot.DropDown.Bounds
$x = [Math]::Min($b.X, $right.X); $y = $b.Y
$w = [Math]::Max($b.Right, $right.Right) - $x + 8
$h = [Math]::Max($b.Bottom, $right.Bottom) - $y + 8
$bmp = New-Object System.Drawing.Bitmap($w, $h)
$gr = [System.Drawing.Graphics]::FromImage($bmp)
$gr.CopyFromScreen($x, $y, 0, 0, (New-Object System.Drawing.Size($w, $h)))
$gr.Dispose()
$out = 'F:\dev\TrayHub\docs\preview_menu_hover_submenu.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output "saved: $out"

# 悬停态：主菜单退出项（Danger 文字验证）
$themeRoot.HideDropDown()
$exitItem = $menu.Items | Where-Object { $_.Text -eq '退出' } | Select-Object -First 1
$exitItem.Select()
[System.Windows.Forms.Application]::DoEvents()
Start-Sleep -Milliseconds 300
[System.Windows.Forms.Application]::DoEvents()
$b = $menu.Bounds
$w2 = $b.Width + 4; $h2 = $b.Height + 4; $x2 = $b.X - 2; $y2 = $b.Y - 2
$bmp = New-Object System.Drawing.Bitmap($w2, $h2)
$gr = [System.Drawing.Graphics]::FromImage($bmp)
$gr.CopyFromScreen($x2, $y2, 0, 0, (New-Object System.Drawing.Size($w2, $h2)))
$gr.Dispose()
$out = 'F:\dev\TrayHub\docs\preview_menu_hover_exit.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output "saved: $out"
$menu.Close()
