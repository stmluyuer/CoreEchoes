# F025 独立结束回合交互组件

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：战斗 HUD 表现收口 / UI 可维护性改造
- 主要层：输入、场景、Presentation / UI、资源 / 配置、测试
- 权威风险：Medium。组件承载结束回合意图和关键状态反馈，但不得裁定回合、敌人行动、热值或战斗结果。
- 源文档：[F012 卡牌战斗核心](./F012-card-combat-core.md)、[F018 战斗 UI、低语反馈与表现](./F018-battle-ui-whisper-feedback.md)、[F023 游戏配置与资源映射迁移](./F023-gameplay-config-migration.md)、[F024 场景静态对象节点化](./F024-scene-authored-static-objects.md)

## 目标

把当前位于 `VBoxContainer` 中的原生结束回合按钮，改造成一个场景化、状态驱动、可自由构图的独立交互组件。组件应同时满足：

- 在 Godot 编辑器中可以直接调整右下区域的位置、尺寸、视觉层级和子节点构图。
- 保留原生 `Button` 的鼠标、键盘、焦点和无障碍语义，不为视觉自由重复实现整套基础输入。
- 支持出现、隐藏、悬停、按下、禁用和醒目提示等表现，而不会与 `HBoxContainer` / `VBoxContainer` 的自动布局争夺 `Position`。
- 使用右下锚点、安全边距和明确的占位区域适配多分辨率，不照搬外部项目的固定代码、素材、命名或专有视觉资源。
- 结束回合仍然只是一项玩家意图；`BattleHud` 转发请求，Runtime / Core 裁定回合结果，组件只展示最终状态和反馈。

本功能借鉴成熟卡牌游戏 HUD 的三个原则：高权重操作使用独立组件、动态表现由显式状态驱动、艺术化区域采用自由构图；具体实现保持《地心回响》现有 Godot / Runtime / Core 边界。

## 非目标

- 不修改结束回合、敌人行动、抽弃牌、行动点、热值、死亡、胜负或其他 Core 规则。
- 不让组件直接持有或调用 `CombatRuntime`、`RunFlowRuntime`、Core 状态或全局战斗单例。
- 不重做整个战斗 HUD，不移除适合规则排列的顶部栏、牌堆栏或其他 `Container`。
- 不把 P 键诱惑入口合并进结束回合组件；两者保持独立语义、独立输入和独立视觉区域。
- 不复制 STS2 的代码、素材、类名、节点名、动画参数或视觉造型。
- 首个切片不实现长按结束回合、多人准备图标、复杂 Shader、粒子系统或新的无障碍设置页。
- 不因本组件引入新的生产依赖、Autoload 或第三方 UI 库。

## 设计结论

采用“外围响应式布局 + 局部自由构图”的混合方案：

```text
BattleHud (Control)
├── BattleHudRoot (MarginContainer，现有响应式布局区域)
│   └── BattleHudColumns
│       └── BottomActionBar
│           └── BottomActionRow (HBoxContainer)
│               ├── PileColumn
│               └── HandFan
├── EndTurnDock (Control，根节点直属自由层，MouseFilter = Ignore)
│   └── EndTurnControl (独立 PackedScene，右下锚定)
│       ├── Visuals (Control，只承载表现 Tween)
│       │   ├── Glow (TextureRect)
│       │   ├── Frame (TextureRect / NinePatchRect)
│       │   └── LabelCenter (CenterContainer)
│       │       └── Label
│       ├── FocusRing (Control，可选表现节点)
│       └── InputButton (Button，铺满点击区域，背景透明)
├── PKeyDock (Control，根节点直属自由层，MouseFilter = Ignore)
│   └── PKeyCluster (VBoxContainer，只管理 P 键内部文字和按钮排列)
└── 其他 Overlay / 顶层 HUD 节点
```

### 为什么保留原生 Button

STS2 式完全自定义点击控件适合拥有统一输入框架的大型项目，但当前项目没有必要重建按钮基础设施。`InputButton` 继续使用 Godot 原生 `Button`，负责：

- 鼠标点击、键盘确认、焦点、禁用和基础可访问语义。
- 发出一次明确的 `Pressed` / `EndTurnRequested` 意图。
- 提供稳定且可测试的命中区域。

视觉节点与输入节点分离。`InputButton` 不承载按钮框贴图，`Visuals` 不处理规则请求。这样既获得艺术化自由，又避免失去原生控件的可靠输入行为。

### 为什么不再作为 VBoxContainer 子节点

`EndTurnControl` 需要直接操作自身或 `Visuals` 的位置、缩放和透明度。若它仍是 `VBoxContainer` 或 `MarginContainer` 管理链路中的子节点，容器会在重排时覆盖坐标或削弱编辑器拖拽手感。新方案将 `EndTurnDock` 放在 `BattleHud` 根 `Control` 直属自由层下：

- `EndTurnDock` 只定义全屏锚定层、安全边距和可用区域，不受 `Container` 自动布局管理。
- `EndTurnControl` 在 Dock 内自由布置。
- 规则排列的手牌和牌堆继续使用现有布局方式。
- P 键保留独立 Dock，避免结束回合按钮的状态或动画影响 P 键诱惑入口。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无规则变化；继续裁定结束回合、敌人行动、抽弃牌、热值与战斗结果。 |
| Runtime | 沿用现有结束回合请求和快照契约；不新增 UI 专用规则。 |
| Input | 原生 `Button` 发送结束回合意图；键盘 / 焦点入口继续走 Godot UI 输入，不绕过现有请求链路。 |
| 场景 / Engine Integration | 新增独立 `PackedScene` 组件；`battle_hud.tscn` 增加右下锚定 Dock，并把结束回合与 P 键高权重交互区移出 `BottomActionRow`。 |
| Presentation / UI | 新增状态映射、动画中断策略、可见性、禁用、强调、焦点和错误反馈。 |
| 资源 / 配置 | 结束回合框、发光层等资源继续通过表现 manifest 管理；场景持有节点结构和默认布局。 |
| 工具 / 文档 | 扩展 Battle HUD smoke 和三档截图检查；记录新节点路径和组件接口。 |

## 层与职责边界

| 层 / 对象 | 拥有 | 不得拥有 |
|---|---|---|
| Core | 回合是否合法、敌人行动、抽弃牌、行动点、热值、战斗胜负。 | Godot 节点、按钮状态、动画和资源。 |
| Runtime / RunFlowRuntime | 接收请求、调用 Core、返回快照、事件或拒绝原因。 | 按钮构图、Tween、颜色和发光规则。 |
| BattleHud | 把 Runtime 快照映射为展示输入；转发 `EndTurnRequested`；显示拒绝反馈。 | 自行结束回合或复制 Core 合法性公式。 |
| EndTurnControl | 展示显式表现状态；发出一次用户意图；播放局部动画。 | 访问 Runtime / Core、修改战斗状态、推断敌人行动或胜负。 |
| `.tscn` / manifest | 节点结构、锚点、默认尺寸、视觉资源映射。 | 生命、热值、回合或奖励等规则参数。 |

组件不得读取手牌并自行判断“是否还有可打出的牌”。若未来需要“无牌可出时高亮”，该布尔结果必须由现有可信快照、Presenter 映射或明确的展示输入提供；不能在组件内重新实现卡牌可用性规则。

## 组件接口

建议新增 `EndTurnControl.cs`，只暴露最小接口：

```text
signal / C# event EndTurnRequested

SetPresentationState(state)
SetLabel(text)
SetBlockedReason(optionalText)
SetVisualAssets(frame, glow)
```

建议展示状态：

| 状态 | 输入 | 表现 |
|---|---|---|
| `Hidden` | 禁止 | 移出安全区或淡出；完成后隐藏，但保持节点可复用。 |
| `Disabled` | 禁止 | 降低亮度；保持位置稳定；可显示 Runtime / HUD 提供的原因。 |
| `Ready` | 允许 | 正常框体、正常文字和稳定命中区域。 |
| `Emphasized` | 允许 | 在 `Ready` 基础上播放克制的呼吸 / 发光提示。 |

`Emphasized` 是表现状态，不代表规则合法性；只有上层明确传入时才启用。首版不增加独立 `Pending` 状态：当前请求链路同步返回结果，点击防重由按钮短暂禁用和同帧保护处理；若未来 Runtime 变为异步，再单独扩展请求中状态。

## 用户流程

```text
Runtime / Core 产生权威快照
-> BattleHud 映射为 Hidden / Disabled / Ready / Emphasized
-> EndTurnControl 更新输入与表现
-> 玩家通过鼠标或键盘触发 InputButton
-> EndTurnControl 发出 EndTurnRequested
-> BattleHud 调用现有结束回合请求入口
-> Runtime / Core 接受或拒绝
-> BattleHud 根据新快照 / 事件 / 拒绝原因刷新组件
```

一次按下最多发送一次请求。动画、悬停或焦点变化不能再次触发请求。

## 布局与分辨率策略

- `EndTurnDock` 使用右下锚点，不使用按整个视口同时缩放 X / Y 的裸比例坐标。
- Dock 的偏移表达“距右边和底边的安全边距”；组件的设计尺寸和点击热区由场景维护。
- 组件不得直接位于 `HBoxContainer` / `VBoxContainer` 下；局部文字居中可以继续使用 `CenterContainer`。
- `BottomActionRow` 只为牌堆和手牌保留布局空间，避免透明的结束回合区域遮挡手牌拖拽。
- `PKeyDock` 与 `EndTurnDock` 定义互不重叠的安全矩形；低分辨率下优先缩小装饰和间距，不缩小核心点击区域到不可用尺寸。
- 支持项目既有的 1920x1080、1280x720、640x360 三档检查；三档中按钮都必须完整显示、可点击、不遮挡手牌和 P 键。
- 若项目的 Stretch 设置已经统一缩放 HUD，组件不再叠加第二套全局缩放算法；只依赖锚点、偏移和现有 Stretch 行为。

## 动画与交互反馈

动画只修改组件自身或 `Visuals` 子节点，不修改外围 Dock：

- `Hidden -> Ready / Disabled`：从右下安全区外短距离进入并淡入。
- `Ready / Emphasized -> Hidden`：向右下短距离退出并淡出。
- Hover / Focus：`Visuals` 轻微上移或提亮，命中区域不移动。
- Pressed：`Visuals` 轻微下沉或缩放，`InputButton` 的矩形不变化。
- `Emphasized`：Glow 低频呼吸；状态离开后停止并复位。
- Disabled：中止 Hover / Press / Emphasized 动画，回到统一禁用表现。

每类动画最多保留一个 Tween 引用。新状态到来时先终止冲突 Tween，再从当前视觉值过渡，禁止多个无限 Tween 叠加。Smoke 可使用零时长 / 立即完成入口，避免测试依赖真实等待时间。

## 输入、焦点与遮挡

- `EndTurnDock.MouseFilter = Ignore`，只有 `InputButton` 接收鼠标，避免全屏 Control 吞掉手牌拖拽。
- 装饰性的 `Glow`、`Frame`、`Label` 和 `FocusRing` 使用 `MouseFilter = Ignore`。
- `InputButton` 点击区域覆盖可见框体，并保留合理的最小热区。
- Overlay、卡组预览、暂停和流程面板打开时，沿用 `BattleHud` 现有输入阻断结果设置组件为 `Disabled` 或 `Hidden`；组件不自行扫描其他 UI。
- 键盘 / 控制器焦点进入时播放与 Hover 一致的可见反馈；隐藏或禁用时不能保留幽灵焦点。
- 按钮文案继续来自 `LocalizationService`；文字变长时优先允许预留宽度和受控缩放，不裁切关键含义。

## 资源与配置

- 新增或复用的结束回合框、Glow 和可选 Focus 资源登记到 `assets/data/presentation/combat_art_manifest.json` 的 `ui` 映射，不在新组件中新增硬编码 `res://` 常量。
- `battle_hud.tscn` / `end_turn_control.tscn` 持有锚点、尺寸、节点层级、默认颜色和编辑器预览结构。
- `BattleHud` 或统一表现资源加载入口解析 manifest，并通过组件接口注入贴图。
- 必需资源缺失或类型错误时按 F023 现有策略明确失败；不静默生成临时按钮掩盖配置错误。
- 动画时长、位移和缩放首版作为组件内集中表现常量或导出属性，不进入玩法配置，不影响规则结果。

## 场景绑定与迁移策略

建议文件：

- `ui/combat/end_turn_control.tscn`
- `ui/combat/EndTurnControl.cs`
- `ui/combat/battle_hud.tscn`
- `ui/combat/BattleHud.cs`
- `tests/combat/BattleHudSmokeValidation.cs`

迁移必须是单向的：

1. 建立并单独验证 `EndTurnControl` 场景、节点绑定和展示状态。
2. 在 `battle_hud.tscn` 新增 `EndTurnDock` 并实例化组件。
3. `BattleHud` 改为绑定 `EndTurnControl`，订阅 `EndTurnRequested`，继续调用现有 `RequestEndTurn()`。
4. 从 `ActionColumn` 移除旧 `EndTurnButton`，同步清理旧路径、旧字段和只为旧按钮存在的 StyleBox 构建代码。
5. 将 P 键按钮和状态 Label 迁移到根节点直属 `PKeyDock/PKeyCluster`，使右侧高权重交互区都能自由拖拽定位；不要改写牌堆、手牌、奖励列表等仍适合 Container 的规则排列区域。

必需节点缺失时使用现有 `GetRequiredNode` / 明确错误策略停止 HUD 初始化，不回退创建一个旧原生按钮。

## 网络 / 同步

当前项目是单机规则型游戏，不新增 RPC、`MultiplayerAPI` 或同步行为。若未来加入多人，组件仍只能发送“本地玩家请求结束回合”的意图，并展示权威快照；不能发送或接受“回合已经结束”的客户端结果。

## 边界情况

- 战斗初始化失败或快照尚未就绪：组件保持 `Hidden` 或 `Disabled`，不允许请求。
- 战斗结束、敌方回合、奖励、商店、事件或终局界面：组件按 HUD 显式状态退出，不依赖自身猜测场景阶段。
- Overlay / 暂停开启期间：不能通过鼠标、键盘或残留焦点触发结束回合。
- 动画过程中状态快速切换：最终状态必须与最后一次 `SetPresentationState` 一致，且不残留无限 Tween。
- 连续双击或同帧重复输入：一次有效交互窗口最多转发一个请求。
- Runtime 拒绝请求：权威状态不变化，HUD 显示现有拒绝反馈，组件恢复与最新快照一致的状态。
- 本地化文本超长：不得溢出框体或覆盖 P 键 / 手牌；必要时降低字号到设定下限。
- 640x360：装饰 Glow 可以裁减，但可见框、文字和命中区域必须保留。
- 必需贴图或节点缺失：验证明确失败，不使用静默兜底掩盖问题。

## 验收标准

1. Given 在 Godot 编辑器打开 `battle_hud.tscn`，When 选中结束回合区域，Then `EndTurnControl` 位于独立右下 Dock 中，不是 `HBoxContainer` / `VBoxContainer` 的直接子节点，并可调整锚点和偏移。
2. Given `EndTurnControl` 单独实例化，When 切换 `Hidden`、`Disabled`、`Ready`、`Emphasized`，Then 可见性、输入可用性和最终视觉状态与输入一致，快速切换后没有残留 Tween。
3. Given 组件处于 `Ready`，When 玩家单击或通过焦点确认一次，Then 只发出一次 `EndTurnRequested`，并由 `BattleHud` 的现有请求入口转发给 Runtime。
4. Given 组件处于 `Hidden` 或 `Disabled`，When 玩家点击、按确认键或触发残留焦点，Then 不发送结束回合请求，Core / Runtime 状态不变化。
5. Given Runtime / Core 接受结束回合，When 新快照到达，Then 组件根据 HUD 映射更新状态；敌人行动、抽弃牌、行动点和热值仍只由 Core 结果决定。
6. Given Runtime 拒绝结束回合请求，When HUD 收到拒绝原因，Then 战斗状态不被 UI 修改，现有拒绝反馈可见，组件恢复到最新快照对应状态。
7. Given Hover、Pressed、Focus 或 Emphasized 动画播放，When 玩家拖拽手牌经过组件外区域，Then 全屏 Dock 和装饰节点不吞掉拖拽输入，只有可见按钮热区拦截点击。
8. Given 卡组预览、暂停或其他阻断 Overlay 打开，When 玩家点击结束回合位置或使用焦点确认，Then 不触发结束回合；Overlay 关闭并刷新状态后交互恢复。
9. Given 1920x1080、1280x720 和 640x360 三档视口，When 战斗 HUD 显示手牌、牌堆、结束回合按钮和 P 键，Then 四者无重叠、无裁切，结束回合按钮完整可点击。
10. Given 切换中英文或注入较长按钮文案，When 组件重新布局，Then 文字保持可读，不越过框体或遮挡相邻关键控件。
11. Given 检查组件依赖，When 审阅 `EndTurnControl.cs`，Then 它不引用 Combat Core、Runtime、`RunFlowRuntime` 或战斗全局单例，只暴露展示输入和用户意图。
12. Given manifest 缺少必需结束回合资源或场景缺少必需子节点，When 执行最小验证，Then 日志指出缺失键或节点路径，验证失败且不创建静默兜底按钮。

## 验证方式

- V2 Godot 接入（主验证）：运行 `res://tests/combat/battle_hud_smoke_validation.tscn` 或等价最小 smoke，覆盖组件绑定、四种展示状态、单次请求、禁用输入、Overlay 阻断和 Runtime 请求链路。
- V3 UI / 表现（追加验证）：检查 1920x1080、1280x720、640x360 三档截图和一次人工交互，确认右下锚定、P 键安全区、手牌拖拽、焦点、Hover / Press / 进入退出动画。
- 资源校验：沿用 `PresentationManifestValidator.ValidateDefaultManifests()` 检查新增 manifest key 和 `res://` 路径。
- 不默认运行 Core 全量测试；本功能不改规则。若实现触及 Runtime / Core 契约，再运行相关结束回合 Core 测试。

## 实现记录

- 新增 `ui/combat/end_turn_control.tscn` 和 `ui/combat/EndTurnControl.cs`，根节点为独立 `Control`，内部用 `Visuals` 做局部缩放 / 位移表现，用透明原生 `Button` 做命中和焦点输入。
- `battle_hud.tscn` 新增 `BattleHud/EndTurnDock/EndTurnControl` 与 `BattleHud/PKeyDock/PKeyCluster`；结束回合和 P 键均脱离 `BottomActionRow`，但两者仍保持独立语义、独立输入和独立视觉区域。
- `BattleHud.cs` 只把 `CombatSnapshot` 映射为 `Hidden / Disabled / Ready` 展示状态，并继续通过既有 `RequestEndTurn()` 转发意图；`EndTurnControl` 不引用 Runtime / Core。
- `assets/data/presentation/combat_art_manifest.json` 新增 `ui.end_turn_frame`，运行时由 `BattleHud` 注入贴图；组件场景只保留编辑器预览用默认贴图。
- `tests/combat/BattleHudSmokeValidation.cs` 增加 F025 smoke 断言，覆盖结束回合与 P 键 Dock 脱离所有外层 Container 管理链路、原生 Button 命中、暂停禁用、640x360 视口内布局、不互相覆盖，以及结束回合按钮不被实际手牌卡牌遮挡。
- 已验证：`dotnet build --no-restore CoreEchoes.csproj` 通过；Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn` 通过，`screenshots/battle_hud_smoke_result.txt = PASSED`；`git diff --check` 通过。

## 推荐实现切片

### Slice A：独立静态组件与状态接口

- 新建 `end_turn_control.tscn` 和 `EndTurnControl.cs`。
- 使用原生透明 `Button` 作为输入层，建立 `Hidden / Disabled / Ready / Emphasized` 状态。
- 添加组件级最小 smoke，不接入正式 HUD。

完成标志：组件可单独实例化、切换状态、只发出一次意图，且不依赖 Runtime / Core。

### Slice B：BattleHud 锚定接入与旧按钮迁移

- 新增 `EndTurnDock`，接入组件和现有 `RequestEndTurn()`。
- 新增 `PKeyDock`，迁移 P 键按钮和状态 Label。
- 从 `BottomActionRow` 移除旧右侧 `ActionColumn` 并清理旧绑定 / 样式代码。
- 保持 P 键、手牌、牌堆和所有规则行为不变。

完成标志：正式战斗入口能结束回合，Overlay 阻断和拒绝反馈保持有效。

### Slice C：表现、资源与多分辨率收口

- 接入 manifest 资源、进入退出、Hover / Press / Focus 和 Emphasized 表现。
- 扩展三档截图和手牌拖拽人工检查。
- 只根据实际截图调整 Dock 安全边距，不新增 Runtime 分辨率分支。

完成标志：三档布局通过，动画可中断，组件不遮挡 P 键或手牌。

## 开放问题

- 最终按钮框、Glow 和 Focus 资源可在 Slice C 根据现有美术确认；这不阻塞 Slice A / B 的结构实现。
- `Emphasized` 首版由“无可用卡牌”还是其他展示条件触发，需要在实现 Slice C 前确认现有快照是否已经提供可信输入；若没有，首版保留状态接口但不自动启用。
- 是否未来加入长按结束回合作为可访问选项，留作独立扩展，不纳入本功能首版验收。

## 实现交接提示

使用本功能文档实现时：

1. 先读本文件、F018、F023、F024，再检查 `ui/combat/battle_hud.tscn`、`ui/combat/BattleHud.cs` 和 `tests/combat/BattleHudSmokeValidation.cs` 的当前工作区内容，避免覆盖正在进行的 HUD / 美术修改。
2. 从 Slice A 开始，一次只实现一个可验证切片；不要直接把全部动效、资源和布局同时塞进 `BattleHud.cs`。
3. 保留原生 `Button` 作为输入层；自由构图发生在独立组件内部，规则排列区域继续合理使用 Container。
4. `EndTurnControl` 只发出意图，不直接调用 Runtime / Core；`BattleHud` 继续通过现有 `RequestEndTurn()` 转发。
5. 不复制本地 STS2 参考目录中的代码、素材、命名或专有视觉表现，只采用独立组件、状态驱动和自由构图的通用思想。
6. 首选 V2 Battle HUD smoke；跨布局和动效收口时再追加 V3 三档截图与人工交互检查。
7. 完成后报告改动文件、行为变化、验证结果、人工检查、剩余风险和下一切片；除非用户明确要求，不同步 backlog、里程碑、任务日志或 Git commit。
