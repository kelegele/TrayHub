# 项目交接

## 当前目标与用户决定

- TrayHub = 托盘集线器：深浅色切换 + RGB 开关/时间窗自动调度，**单项目**（原 rgb-scheduler 已并入并删除）
- RGB 冲突策略（用户已确认方向）：手动开关优先，到下一个时间窗边界自动接管；规则文案已内嵌定时设置对话框
- 定时窗口可配置：托盘 RGB 子菜单 →「定时设置…」对话框，存 `%LOCALAPPDATA%\TrayHub\settings.json`；支持跨午夜窗口；相等＝恒亮
- 用户要求：UI 改动必须截图自查后再交付（tools/shot_dialog.ps1）；提示文案用 ℹ 而非 ✓/emoji 方块

## 当前任务、状态和记录入口

- **进行中（本轮会话）**：UI 重构——vibe 式全自绘，规范见根目录 `design.md`。**P1 已完成 + 两轮 UI 审查修复完成**（2026-12-27 17:0x 已发布重启，含 --menu-preview 钉住预览模式）：基础设施 + 四个自绘控件 + TrayMenuRenderer；AntdUI 已移除；测试 44/44 绿。审查轮修复：①菜单激活背景矮（Margin 在 Bounds 外 → 改 Padding）②菜单文字左边距（Padding 左 14）③Hairline 10%→16% ④TimeField 子 MaskedTextBox DPI 缩放溢出父控件盖边框（LayoutEdit 钳制 + OnResize）⑤开关 Size 未随 DPI 缩放 ⑥菜单窗口 DWM 圆角（Opened/VisibleChanged/HandleCreated 三处重设）⑦两对话框改卡片式设置行（卡片渐变+圆角+发丝边，文案块与控件同轴垂直居中，行间发丝分隔）⑧静态文案改 OnPaint 直绘（Label 透明模拟有色块残留）⑨TimeField 改圆角凹槽风格 ⑪菜单行高与文字居中 + DPI 缩放终版方案：**菜单字体 10pt 基准 + 系统 DPI 缩放**（ApplyScaledFont：ToolStripDropDown 不随 PMv2 自动缩放恒 96 渲染→显示偏小，且已显示状态改字体不触重排，必须 Show 前设置；150% 屏实际 15pt，行高 ~43 物理=vibe 同级），水平 Padding(14,0,6,0)；**禁用垂直 Padding/Margin**（AutoSize 高度不含 Padding，撑高必贴顶；自绘文字又因每项独立裁剪只有首行渲染）
- **已发布 v1.0.1**（2026-12-28）：commit 086217e + tag v1.0.1 已推送，GH Release 含 TrayHub-v1.0.1-win64.exe（278KB，需 .NET 10 Desktop Runtime）；csproj 增 Version/AssemblyVersion/FileVersion=1.0.1；发布前 README/AGENTS.md 同步规则已入 AGENTS.md Build & Test
⑫字体层级修正（终版）：原正文 9pt 与辅助 12 逻辑 px 在 150% 屏渲染等大导致层级失效；且菜单 11pt 比对话框正文大——统一为逻辑像素规格并按 DPI 显式缩放：正文/行标题 14px（=菜单 11pt 同级）、辅助说明 12px、标题 14px Bold、数字/时间 15px（UiFont/SmallFont 均带 DeviceDpi 参数）；design.md §2 已同步。已抓 vibe 托盘菜单真机图对比（tools/capture_vibe_menu4.ps1 可复现）。截图证据：docs/preview_*.png 全套
- 待办：P2 = RgbScheduleDialog 加 SegmentedBar（时间窗分段可视化）+ TimeField 步进实战验证；P3 = 捆绑 JetBrains Mono（可选）。均未开工
- 已提交：HEAD=2c7879f；**工作区未提交**：UI 重构全套 + 旧 RgbScheduleDialog 修复（已被重构取代），待用户目测确认后一并提交
- 2026-12-27 会话：新增一级「设置」独立分组（GlobalSettingsFeature + GlobalSettingsDialog）：开机自启开关（HKCU Run，拨动即生效），已发布且用户确认正常运行；已提交推送
- 时间窗：默认 08:00–23:30 亮；2026-12-27 00:5x 处于灭窗口，灯为黑属正常
- 计划任务：RGB_Lights_Off/On（S4U+Highest、无触发器、多动作内联，SD 授予用户 SID 供非提权触发）；RGB_Boot_State 已废弃删除
- OpenRGB 检测器白名单已裁剪（889→2，冷启动 2.8s）；白名单工具 tools/whitelist_detectors.ps1，备份在 `%APPDATA%\OpenRGB\OpenRGB.json.bak`
- 运行记录：`docs/execution/agent-runs/`（project-handoff 自动记录）；应用日志 `%LOCALAPPDATA%\TrayHub\trace.log`；调度日志已随脚本删除，以 trace.log 为准
- 截图自查脚本：`pwsh -STA -NoProfile -File tools/shot_dialog.ps1`（两个对话框×深浅四态 → `docs/preview_*.png`）、`tools/shot_menu.ps1`（菜单 → `docs/preview_menu_dark.png`）

## 未完成事项与下一步

- [ ] 用户目测确认修复后的定时对话框（截图已过自查，另待决：是否跟随深色主题——AntdUI 已实现跟随）
- [ ] 修复后 RgbScheduleDialog 变更未提交，待用户确认后提交
- [ ] 明早 08:00 首次真实自动亮灯验证（TrayHub 需在运行；已配 HKCU Run 自启）
- [x] 2026-12-27 16:00 真实重启验证通过：HKCU Run 自启链路完整（Explorer 错峰启动项约在登录后 2 分钟拉起，PID 39424 存活，trace.log `mutex createdNew=True`、调度器对齐 window=ON）。注意 Win11 启动项是分批错峰拉起，排查时别在空档期误判「未启动」
- [x] 远程已配置并推送：github.com/kelegele/TrayHub（gh 创建，clash 7892 代理）；后应用户要求改 **public**，HANDOVER/docs/superpowers 已出库+gitignore+filter-repo 清历史强推（本地文件保留）；发布 Release v1.0.0（资产 TrayHub-v1.0.0-win64.exe 3.9MB 框架依赖，需 .NET 10 Desktop Runtime）
- [ ] project-handoff 的自动记录存在 UnicodeDecodeError 噪音（agent_hook.py 记录路径，疑似 GBK 控制台），功能不受影响；有闲可修
