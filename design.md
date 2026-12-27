# TrayHub UI 设计规范（design.md）

> 参照 vibe-usage-windows（WinUI 3 全自绘 + 纯数据 Palette）的工程方式：**不用第三方 UI 控件，一切自绘；所有视觉值收敛为 token；纯数据色板类 + 测试钉值**。
> 本规范自 2026-12-27 起生效，UI 改动以本文档为准；色板为提案值，截图评审后可调，调整必须改这里而不是散落在代码里。

## 0. 设计原则（沿 vibe 五条）

1. **Token 唯一来源**：颜色、圆角、间距、动效时长全部定义在 `UI/Palette.cs` / 本文档；组件代码禁止出现字面颜色。
2. **一个基色派生一切**：文字、边框、悬停全部 = 基色 × alpha 分数，不引入第二套灰。
3. **纯数据色板**：`Palette` 是无 WinForms 引用的静态数据类，深/浅各一个实例，测试钉住关键值；换主题 = 换实例 + 重建 UI。
4. **克制的语义色**：每个语义色只对应一个含义（亮灯绿、危险红、警告琥珀），不做装饰性用色。
5. **动效常数化**：时长与缓动写进 `UI/Motion.cs`，注释标明来源，测试可断言。

## 1. 色板（TrayHub 自己的）

品牌强调色选**靛紫**（indigo-violet）：与系统强调蓝区分（现有主按钮已刻意跟随系统蓝，自绘后用自有品牌色），同时呼应 RGB 灯效的产品主题。近黑/近白的中性色带一丝紫调，不用 vibe 的蓝灰调。

### Dark（系统深色时）

| Token | 值 | 用途 |
|---|---|---|
| `Panel` | `#121216` | 对话框/菜单底色 |
| `CardTop` / `CardBottom` | `#1C1C23` / `#17171D` | 卡片垂直渐变（细微浮起） |
| `CardHighlight` | white ×0.06 | 卡片顶边 1px 高光线 |
| `TextBase` | `#ECECF4` | 文字基色，以下全部派生 |
| `Text` | base ×1.00 | 主文字 |
| `TextStrong` | base ×0.86 | 强调文字 |
| `TextSecondary` | base ×0.62 | 次要文字 |
| `TextTertiary` | base ×0.50 | 辅助说明（ℹ 提示行） |
| `TextMuted` | base ×0.30 | 弱化数字/占位 |
| `Hairline` | base ×0.16 | 控件边框、卡片描边（近黑底上 10% 不可见，2026-12-27 调整） |
| `Separator` | base ×0.14 | 分隔线 |
| `HoverWash` | base ×0.06 | 悬停底 |
| `PressedWash` | base ×0.12 | 按下底 |
| `Accent` | `#8F82F5` | 品牌/选中/开关 on |
| `AccentPressed` | `#7A6EE0` | 主按钮按下 |
| `OnAccent` | `#FFFFFF` | accent 上的文字 |
| `LedOn` | `Accent` | 时间窗亮灯段 |
| `LedOff` | base ×0.13 | 时间窗灭灯段 |
| `Success` | `#4CC38A` | RGB 开（运行态点） |
| `Danger` | `#E5695E` | 危险/退出悬停 |
| `Warn` | `#E0A64E` | 警告琥珀（预留） |

### Light（系统浅色时）

| Token | 值 | 用途 |
|---|---|---|
| `Panel` | `#ECECF0` | 底色 |
| `CardTop` / `CardBottom` | `#F7F7FA` / `#F1F1F6` | 卡片渐变 |
| `TextBase` | `#1D1D26` | 基色（派生比例同 Dark） |
| `PanelEdge` | base ×0.12 | 窗体 1px 外描边（浅色桌面保边缘） |
| `Accent` | `#5F55D6` | 品牌色（加深保对比） |
| `AccentPressed` | `#4E44C2` | |
| `Success` | `#2E9E6B` | |
| `Danger` | `#B8453B` | |
| `Warn` | `#A8732B` | |

派生规则两模式一致：`Hairline` ×0.16、`Separator` ×0.14、`HoverWash` ×0.06、`PressedWash` ×0.12、`LedOff` ×0.13。

### alpha 工具

`Palette.WithAlpha(rgb, a)`，四舍五入到 byte（与 vibe 同款）；组件不直接 `Color.FromArgb`。

## 2. 字体与字号

| 场景 | 字体 | 字号（逻辑 px，×DPI/96 物理） | 颜色 |
|---|---|---|---|
| 窗体标题 | Microsoft YaHei UI | 14px Bold | TextStrong |
| 正文/卡片行标题 | Microsoft YaHei UI | 14px（与菜单 11pt 同级，150% 屏 21px） | Text |
| 辅助说明（ℹ 行/行说明） | Microsoft YaHei UI | 12px（比正文小 2px 拉开层级） | TextTertiary |
| **数字/时间** | **JetBrains Mono**（无则 Consolas） | 15px | Text |

> 2026-12-27 修正：此前正文 9pt 与辅助 12 逻辑 px 在 150% 屏渲染等大（均 18px 物理），层级失效；统一改逻辑像素规格并按 DPI 显式缩放。

- JetBrains Mono 为 OFL 许可，Phase 3 捆绑 `UI/Assets/Fonts/`；此前用 Consolas 兜底。
- 中文回退自动走 YaHei UI，无需处理。

## 3. 几何

- **窗体圆角**：交给 DWM（`DWMWA_WINDOW_CORNER_PREFERENCE = ROUND`，Win11 自动 ~8px），不自画窗体圆角。
- 卡片圆角 6px；按钮/输入框/菜单内浮层圆角 4px。
- 对话框内边距：左右 24、上 20、下 20；行高 44；行间距 12。
- 控件尺寸：主/幽灵按钮 **88×32**；开关 **44×24**（滑块 18）；时间输入 **84×32**（内嵌 MaskedTextBox 60×22；84 是实测 HH:mm 不裁字的宽度，2026-12-27 调整）；分段条高 **8px**、格间 2px。
- 菜单字体 **11pt**（点数物理恒定，150% 屏下字形 ~22px 与 vibe 真机一致；行高随字体自然增长至 ~29 逻辑）；文字水平内衬 Padding 14/6；**禁止用垂直 Padding/Margin 撑行高**（AutoSize 高度不含 Padding，文字会贴顶且无法居中）；**禁止按 DPI 缩放菜单字号**（点数已物理恒定，缩放会翻倍，2026-12-27 踩坑）。
- 最小命中区域 28px；所有布局经现有 `D()` 手动 DPI 缩放（PerMonitorV2 已开）。

## 4. 组件规格

### 4.1 DialogShell（无边框对话框基类）
- `FormBorderStyle.None` + CS_DROPSHADOW + DWM ROUND + `Panel` 底色 + 1px `Hairline` 外描边（OnPaint 画边）。
- 自绘标题行：左标题 13px Bold TextStrong，右关闭按钮（ghost ×，24×24，悬停 HoverWash，Danger 悬停态仅用于主窗退出）。
- Esc = 关闭/取消；Enter = 主按钮（沿用 AcceptButton/CancelButton 语义，按钮为自绘控件时手动响应 Keys）。
- 打开动画：见 §5。
- 跟随系统深浅色：构造时取 `Theme.Current`；WM_SETTINGCHANGE 到达时（features 已有回调链）重建界面。

### 4.2 按钮
| 变体 | 底 | 文字 | 悬停 | 按下 |
|---|---|---|---|---|
| Primary | Accent | OnAccent | Accent 提亮 8% | AccentPressed |
| Ghost | 透明 + Hairline 边 | TextStrong | HoverWash | PressedWash |

主按钮每对话框至多一个；确认在左、取消在右（Windows 惯例，沿现状），底边距 20、间距 10。

### 4.3 ToggleSwitch（开机自启用）
- 轨道 44×24 全圆角：off = base ×0.20，on = Accent；滑块 18 白圆 + 1px 黑 ×0.2 描边。
- 状态切换 150ms 直线滑动（Motion.Slide）；点击整轨命中。
- 左侧行文案：「开机自启」Text，下行 12px TextTertiary 一句话说明（改注册表 HKCU Run）。

### 4.4 SegmentedBar（RGB 时间窗可视化，本项目特色组件）
- 24h = **48 格**（每格 30min），格宽随对话框宽自适应，高 8，格间 2，圆角 2。
- 亮窗格 = `LedOn`（Accent），灭窗格 = `LedOff`；**含头不含尾**、跨午夜窗口首尾相接（与 RgbScheduleSettings 语义一致）、两时间相等 = 全亮。
- 上方左右两个 HH:mm（mono 15px）：亮灯时间左对齐、熄灯时间右对齐。
- 悬停显示 tooltip：`08:00 – 23:30 亮灯`（跨午夜：`22:00 – 06:00（跨午夜）`；恒亮：`恒亮`）。
- Phase 2 起支持点击/拖动改时间（15min 步进），Phase 1 只读可视化 + 双 TimeField 输入。

### 4.5 TimeField（HH:mm 输入）
- MaskedTextBox `00:00`（Mono 字体）+ 自绘边框：常态 Hairline，聚焦 Accent（2px），无效值（如 99:99 解析失败）Danger 边框 + 不提交。
- ↑/↓ = ±15min，hh/mm 段独立循环；粘贴/键入即时校验。
- 空值回退当前值，不弹错误框。

### 4.6 托盘菜单（TrayMenuRenderer）
- `ContextMenuStrip` 全 owner-draw：底 `Panel`，边 `Hairline`，项高 34。
- 悬停 = HoverWash 圆角 4 内衬；勾选/单选标记 = Accent（✓ 用 GDI 画线，不用 emoji 字符）；退出项悬停字色 Danger。
- 分隔线 = Separator 1px，左右留 8。
- 右侧子菜单指示 ▸ 用 GDI 三角，图标区保留现状（无图标则不占位）。
- RGB 运行态在菜单文字前画 6px 圆点：亮 = Success，灭 = base ×0.3。

### 4.7 提示文案
- 一律 ℹ 前缀 + TextTertiary 12px（项目既定规范：不用 ✓/emoji 方块）。

## 5. 动效（UI/Motion.cs，常数 + 纯函数可测试）

| 名称 | 值 | 用途 |
|---|---|---|
| `DialogOpen` | 180ms，cubic-bezier(0.22, 1, 0.36, 1) | 对话框淡入 + 上方 -4px 滑入 |
| `DialogClose` | 120ms，cubic-bezier(0.5, 0, 0.9, 0.4) | 淡出（不缩放） |
| `Slide` | 150ms，linear | 开关滑块 |
| `Easing.CubicBezier(p1,p2)` | 18 次二分迭代求 t（vibe 同款算法） | 缓动求值 |

实现约束：WinForms 下用 15ms Timer 驱动 `Opacity` 与 `Top` 偏移；动画期间屏蔽重复触发（generation 计数，vibe 同款）；系统"关闭动画"（SystemInformation.UIEffects）关闭时直接落终值。

## 6. 主题跟随

- `UI/Theme.cs`：`Palette Current` + `static bool SystemIsDark()`（读 `HKCU\...\Themes\Personalize\AppsUseLightTheme`，与 RegistryThemeSettings 同键）。
- 深浅色变化沿用现有 `OnSystemSettingChanged` 回调链 → 打开中的对话框重建布局（先关后开即可，生命周期毫秒级）。
- AntdUI `Config.IsDark` 随依赖一并移除。

## 7. 工程规范

- 目录：`src/TrayHub/UI/`（`Palette.cs`、`Theme.cs`、`Motion.cs`、`Controls/`、`TrayMenuRenderer.cs`）。
- `Palette.cs` **不得引用 WinForms/AntdUI**（保持纯数据可测试）；`Color` 允许用 `System.Drawing.Color` 的值类型吗？——不允许，Palette 输出 `uint ARGB`，仅 UI 层转 `Color`。
- 移除 `PackageReference AntdUI`；全库 grep 无 `AntdUI` 残留。
- 测试新增（tests/TrayHub.Tests）：
  1. Palette 钉值：两模式各断言 ≥6 个关键 token（Panel/Accent/Text 派生链/WithAlpha 舍入）；
  2. Motion：Easing 端点 f(0)=0、f(1)=1、单调；动画常数值断言；
  3. SegmentedBar 段计算：普通窗、跨午夜窗、恒亮、边界含头不含尾（00:00/24:00 归一化）。
- trace.log 照旧；不新增日志噪音。
- 交付前截图自查（AGENTS 规定）：`pwsh -STA tools/shot_dialog.ps1`，深、浅两态各一张，对照本规范逐条核对。

## 8. 实施阶段

| 阶段 | 内容 | 验收 |
|---|---|---|
| P1 | Palette/Theme/Motion 基础设施 + TrayMenuRenderer + 两个对话框重构为 DialogShell + 移除 AntdUI | `dotnet test` 全绿；截图深浅 ×2 对话框 + 菜单 |
| P2 | RgbScheduleDialog 加 SegmentedBar + TimeField 步进交互 | 跨午夜/恒亮三态截图；测试新增用例 |
| P3（可选） | 捆绑 JetBrains Mono；动画打磨 | 视觉复查 |

## 9. 明确不做

- 不做托盘弹出面板（点击图标弹窗）——保持右键菜单交互，避免与 Win11 托盘行为打架。
- 不引入 XAML/WebView；不回引任何 UI 库。
- 不改业务逻辑（RgbFeature 调度、注册表读写语义不变）。
