# 项目交接

## 当前目标与用户决定

- TrayHub = 托盘集线器：深浅色切换 + RGB 开关/时间窗自动调度，**单项目**（原 rgb-scheduler 已并入并删除）
- RGB 冲突策略（用户已确认方向）：手动开关优先，到下一个时间窗边界自动接管；规则文案已内嵌定时设置对话框
- 定时窗口可配置：托盘 RGB 子菜单 →「定时设置…」对话框，存 `%LOCALAPPDATA%\TrayHub\settings.json`；支持跨午夜窗口；相等＝恒亮
- 用户要求：UI 改动必须截图自查后再交付（tools/shot_dialog.ps1）；提示文案用 ℹ 而非 ✓/emoji 方块

## 当前任务、状态和记录入口

- 已提交：HEAD=2c7879f（57f8b99 启用 project-handoff + 2c7879f 受管块；再前 de894fc/be49a8d/85e7b55）；工作区有 RgbScheduleDialog UI 修复待提交
- 2026-12-27 会话：新增一级「设置」独立分组（GlobalSettingsFeature + GlobalSettingsDialog）：开机自启开关（HKCU Run，拨动即生效），已发布且用户确认正常运行；已提交推送
- 时间窗：默认 08:00–23:30 亮；2026-12-27 00:5x 处于灭窗口，灯为黑属正常
- 计划任务：RGB_Lights_Off/On（S4U+Highest、无触发器、多动作内联，SD 授予用户 SID 供非提权触发）；RGB_Boot_State 已废弃删除
- OpenRGB 检测器白名单已裁剪（889→2，冷启动 2.8s）；白名单工具 tools/whitelist_detectors.ps1，备份在 `%APPDATA%\OpenRGB\OpenRGB.json.bak`
- 运行记录：`docs/execution/agent-runs/`（project-handoff 自动记录）；应用日志 `%LOCALAPPDATA%\TrayHub\trace.log`；调度日志已随脚本删除，以 trace.log 为准
- 截图自查脚本：`pwsh -STA -NoProfile -File tools/shot_dialog.ps1` → `docs/dialog_preview.png`

## 未完成事项与下一步

- [ ] 用户目测确认修复后的定时对话框（截图已过自查，另待决：是否跟随深色主题——AntdUI 已实现跟随）
- [ ] 修复后 RgbScheduleDialog 变更未提交，待用户确认后提交
- [ ] 明早 08:00 首次真实自动亮灯验证（TrayHub 需在运行；已配 HKCU Run 自启）
- [ ] RGB_Boot_State 换成 TrayHub 启动自查后，尚未在真实重启场景验证
- [x] 远程已配置并推送：github.com/kelegele/TrayHub（gh 创建，clash 7892 代理）；后应用户要求改 **public**，HANDOVER/docs/superpowers 已出库+gitignore+filter-repo 清历史强推（本地文件保留）；发布 Release v1.0.0（资产 TrayHub-v1.0.0-win64.exe 3.9MB 框架依赖，需 .NET 10 Desktop Runtime）
- [ ] project-handoff 的自动记录存在 UnicodeDecodeError 噪音（agent_hook.py 记录路径，疑似 GBK 控制台），功能不受影响；有闲可修
