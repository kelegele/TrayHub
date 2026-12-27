# TrayHub

Windows 系统托盘快捷操作集线器：常驻通知区一个小图标，把常用系统操作聚在一处。

## 功能

- **深色 / 浅色模式切换**：写注册表 `AppsUseLightTheme` 并广播 `WM_SETTINGCHANGE`，系统即时换肤
- **RGB 灯效开关 + 定时调度**：按可配置时间窗自动开/关（默认 08:00–23:30，支持跨午夜与恒亮），手动切换优先、到下个窗口边界自动接管；提权执行委托给计划任务 `RGB_Lights_Off` / `RGB_Lights_On`（S4U+Highest、无触发器，由调度器按窗口跨越触发），运行时零脚本
- **全局设置**：开机自启（HKCU `Run` 键，拨动即生效）

**UI**：零第三方 UI 库，全部 GDI+ 自绘 —— 卡片式设置行、自绘托盘菜单（圆角、悬停内衬）、深浅色跟随系统；字号/间距/动效全部 token 化。设计规范见 [design.md](design.md)。

## 用法

运行 `src/TrayHub/bin/Release/net10.0-windows/win-x64/publish/TrayHub.exe`，托盘出现图标即可使用；右键菜单「退出」结束运行。

> 需要已安装 .NET 10 Desktop Runtime（发布为 framework-dependent 单文件，约 280 KB）。

**右键菜单**：

- 「深浅色切换」：显示当前模式，一键切换
- 「RGB 开关」：当前状态、立即开/关（约 5 秒）、「定时设置…」（时间窗可视化 + 冲突规则说明）
- 「设置」：开机自启开关
- 「退出」

**调试**：

- `TrayHub.exe --menu-preview`：钉住主菜单供截图审查（AutoClose=false，Esc 关闭）
- 运行日志：`%LOCALAPPDATA%\TrayHub\trace.log`
- UI 截图审查：`tools/shot_dialog.ps1`（两个对话框 × 深浅色）、`tools/shot_menu.ps1`（菜单 + 悬停态）

## 如何新增一个功能模块

托盘壳（`TrayContext`）只管图标容器、菜单容器、消息分发与「退出」，业务全部在功能模块里：

1. 新建类实现 `ITrayFeature`（`src/TrayHub/Features/ITrayFeature.cs`）：
   - `PopulateMenu(menu)` — 注册你的菜单项
   - `OnSystemSettingChanged(setting)` — 响应 `WM_SETTINGCHANGE` 广播
2. 在 `Program.cs` 的 `features` 数组里注册。

参考实现：`Features/ThemeFeature.cs`（主题）、`Features/RgbFeature.cs`（RGB 调度，有配套单元测试）。

## 原理

**主题切换**：写注册表 `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` 的 `AppsUseLightTheme` / `SystemUsesLightTheme`（深色=0，浅色=1），再广播 `WM_SETTINGCHANGE "ImmersiveColorSet"` 让系统立即换肤。

**RGB 调度**：状态以 `sc.exe query LightingService` 是否 RUNNING 为准；窗口跨越检测每 30s 一次，手动切换视为已对齐。计划任务注册工具：`tools/register_rgb_tasks.ps1`。

## 构建 / 发布

```bash
# 测试（44 用例）
dotnet test tests/TrayHub.Tests

# 调试运行
dotnet run --project src/TrayHub

# 发布：framework-dependent 单文件（约 280 KB，勿加 SelfContained=true）
dotnet publish src/TrayHub -c Release -p:PublishSingleFile=true -p:SelfContained=false
```

## 设计规范

`design.md` 是 UI 唯一视觉事实来源：色板（深/浅）、字体字号、几何、组件规格、动效常数。改 UI 先改 design.md 与 `UI/Palette.cs`，不要在组件里散落魔法值。

## 应用图标

`assets/icon.svg` 是手绘矢量母版（底板 + 托盘条 + 黄色上箭头，无文字）；`tools/build_icon.py` 按**同一组几何参数**逐尺寸重绘生成多尺寸 `assets/icon.ico`（16–256），经 csproj `ApplicationIcon` 嵌入 exe。改图标必须同时改 SVG 与脚本两处的参数。

```bash
F:/dev/miniconda3/python.exe tools/build_icon.py   # 需要 Pillow（开发期工具）
```
