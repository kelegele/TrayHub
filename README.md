# TrayHub

Windows 系统托盘快捷操作集线器：常驻通知区一个小图标，把常用系统操作聚在一处。

**当前功能：深色 / 浅色模式切换**（第一个功能模块）

- 左键单击托盘图标：直接在深浅色之间切换，立即生效
- 右键菜单：「深色模式」「浅色模式」（当前项打勾）、「退出」
- 托盘图标随模式变化：浅色显示太阳 ☀️，深色显示月亮 🌙
- 在 Windows 设置里改主题时，托盘图标自动同步
- 单实例运行，重复启动自动退出

## 用法

运行 `src/TrayHub/bin/Release/net10.0-windows/win-x64/publish/TrayHub.exe`，托盘出现图标即可使用；「退出」结束运行。

> 需要已安装 .NET 10 Desktop Runtime（发布为 framework-dependent 单文件，约 218 KB）。

## 如何新增一个快捷功能

托盘壳（`TrayContext`）只管图标容器、菜单容器、消息分发与「退出」，业务全部在功能模块里：

1. 新建类实现 `ITrayFeature`（`src/TrayHub/Features/ITrayFeature.cs`）：
   - `PopulateMenu(menu)` — 注册你的菜单项
   - `OnLeftClick()` — 响应左键单击
   - `OnSystemSettingChanged(setting)` — 响应 `WM_SETTINGCHANGE` 广播
   - `CurrentIcon` / `IconChanged` — 提供托盘图标（当前左键与图标固定归属主题切换，多个功能时再另行约定）
2. 在 `Program.cs` 的 `features` 数组里注册。

参考实现：`Features/ThemeFeature.cs`（有配套单元测试）。

## 原理（主题切换）

写注册表 `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` 的 `AppsUseLightTheme` / `SystemUsesLightTheme`（深色=0，浅色=1），再广播 `WM_SETTINGCHANGE "ImmersiveColorSet"` 让系统立即换肤。

## 构建 / 发布

```bash
# 测试
dotnet test tests/TrayHub.Tests

# 调试运行
dotnet run --project src/TrayHub

# 发布：framework-dependent 单文件（本机用，约 218 KB）
dotnet publish src/TrayHub -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:SelfContained=false

# 发布：self-contained 分发版（对方无需装运行时，约 100+ MB）
dotnet publish src/TrayHub -c Release -r win-x64 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:SelfContained=true
```

## 应用图标

`assets/icon.svg` 是手绘矢量母版（底板 + 托盘条 + 黄色上箭头，无文字）；`tools/build_icon.py` 按**同一组几何参数**逐尺寸重绘生成多尺寸 `assets/icon.ico`（16–256），经 csproj `ApplicationIcon` 嵌入 exe。改图标必须同时改 SVG 与脚本两处的参数。

```bash
F:/dev/miniconda3/python.exe tools/build_icon.py   # 需要 Pillow（开发期工具）
```
