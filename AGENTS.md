# AGENTS.md — TrayHub

托盘集线器（.NET 10 WinForms 单实例托盘应用）：深浅色切换 + RGB 开关/定时自动化。

## Build & Test

- 测试：`dotnet test tests/TrayHub.Tests`（44 个用例：主题菜单结构、时间窗边界/跨午夜/恒亮、图标、Palette 钉值、Motion 缓动）
- 发布（框架依赖单文件，~280KB）：`dotnet publish src/TrayHub -c Release -p:PublishSingleFile=true -p:SelfContained=false`
- ⚠️ 勿加 `-r win-x64`，会产出 116MB 自包含包
- 发布前先 `Stop-Process -Name TrayHub`，否则输出文件被锁报 MSB4018
- **打 tag / 发 Release 前必须同步更新 README.md**（功能、用法、包体大小对照实际 UI），并跑一遍 `dotnet test`
- 运行日志：`%LOCALAPPDATA%\TrayHub\trace.log`

## 功能模块（Features/ITrayFeature 接缝）

- `ThemeFeature`：深浅色切换（注册表 + WM_SETTINGCHANGE 广播）
- `RgbFeature`：RGB 开关 + 时间窗自动调度

## RGB 子系统架构

- 时间窗：可配置（托盘 RGB 子菜单 →「定时设置…」，存 `%LOCALAPPDATA%\TrayHub\settings.json`；默认 08:00–23:30；支持跨午夜窗口如 22:00–06:00；两时间相等＝恒亮；含头不含尾）
- 启动即对齐时间窗（替代原开机任务 RGB_Boot_State），每 30s 检测窗口跨越；手动切换视为已对齐，不会被调度器立即改回
- 执行委托计划任务 RGB_Lights_Off / RGB_Lights_On（S4U+Highest、无触发器、多动作内联：sc.exe 控 LightingService + OpenRGB 写黑），运行时零脚本
- 非提权触发的前提：任务 SD 已授予用户 SID（`tools/register_rgb_tasks.ps1` 负责；重注册任务后必须重设，否则 UAC 过滤令牌下 Administrators 为 deny-only 会拒绝访问）
- OpenRGB 便携版：`scheduler/OpenRGB/`（gitignored，49MB 第三方二进制）；`--device "4070"` / `"B760M"` 按名字定位
- 检测器白名单：`tools/whitelist_detectors.ps1`（889→2 个，冷启动 3.2s→2.8s；OpenRGB 升级或配置重置后变慢就重跑，备份 `OpenRGB.json.bak` 在 `%APPDATA%\OpenRGB\`）
- TrayHub 自启：HKCU `...\CurrentVersion\Run` 键 `TrayHub` 指向 publish exe

## 坑

- `SynchronizationContext.Current` 在 Feature 构造函数里是 null（早于 WinForms 控件创建），UI marshal 到 `PopulateMenu` 里再捕获
- 后台线程做完事用 `_ui?.Post` 回 UI 刷状态；`sc query`/`schtasks` 每次进程冷启动都有数百 ms 开销，别放 UI 线程
- 集成测试无法覆盖托盘菜单点击，UI 行为靠 trace.log + 用户目测
- UI 改动交付前必须截图自查确认效果，勿凭代码推断视觉（可 `pwsh -STA` 加载程序集 `Show()` 后 `CopyFromScreen` 截屏，pwsh 7.6 可载 net10 程序集）
## 多 Agent 交接
- 开始时读取 HANDOVER.md 与对应任务记录，沿用原任务编号，登记负责人、目标和状态。
- 有进展、阻塞或用户新决定时更新任务记录；结束前补齐产物、证据、未完成项和下一步，在 HANDOVER.md 同步摘要和入口。
- 自动记录只反映会话状态。Agent 核对并填写业务结果；最终回复附记录路径，无法写入时标记「待同步」。
