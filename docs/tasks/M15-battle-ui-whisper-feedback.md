# M15 / F018 战斗 UI、低语反馈与表现

## 里程碑目标

交付《地心回响》的正式第一人称战斗表现入口：玩家能在正式战斗 HUD 中看懂生命、护盾、热值、行动点、手牌、敌人意图、P 键诱惑、地心印记、克制回响、下潜状态和终局状态，并通过 UI 发送打牌、结束回合和键盘 P 请求。

本里程碑不新增玩法规则。Core / Runtime 已在 F012-F017 提供战斗、热值、P 键、商店、下潜、Boss、试炼和结局快照；F018 只负责展示、请求、低语、音频和视觉反馈。

## 当前状态

- 状态：已完成
- 已完成：M15 全量任务拆分和 T15.1-T15.6 已完成；正式 HUD、手牌请求、P 键低语、边缘反馈、音频请求、奖励 / 商店 / 终局状态入口、文档和任务日志均已收口。
- 缺口：无阻塞缺口；正式美术、正式音效素材、完整本地化、通关节奏和导出前体验 polish 进入 O16 / O17。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F018 不改写生命、热值、行动点、卡牌、奖励、地心印记、克制回响、Boss 强化、试炼或结局规则。
- 已确认 P 键图标可悬停提示，但鼠标点击不能触发馈赠；键盘 P 只能发送请求，结果由 Runtime / Core 裁定。
- 已确认第一版低语文本使用中文文案，同时在代码中集中保留可迁移到本地化表的 key。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/06_FEATURE_DESIGN.md`
- `docs/features/F018-battle-ui-whisper-feedback.md`
- `docs/tasks/MVP_EXECUTION_ORDER.md`
- `docs/tasks/M14-boss-trial-endings.md`
- `game/combat/CombatRuntime.cs`
- `game/combat/CombatValidationController.cs`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 否 | 不新增或修改规则，只消费 Runtime 快照和 Core 事件。 |
| Runtime | 是 | 复用 `CombatRuntime` 请求和快照；必要时只补表现层需要的只读映射，不写规则。 |
| 输入 | 是 | 使用现有 `temptation` / `p_pressed` 输入；HUD 区分键盘 P 和鼠标悬停 / 点击。 |
| 场景 | 是 | 新增正式战斗 HUD 场景和最小 UI 冒烟场景。 |
| UI / Presentation | 是 | 第一人称 HUD、手牌、敌人意图、P 键图标、低语、边缘反馈和反馈文本。 |
| 资源 / 配置 | 是 | 首版复用现有 Theme、占位形状和中文低语文案；正式素材和授权后续补。 |
| 工具 / 文档 | 是 | 补充 M15 任务拆分、UI 冒烟、分辨率截图、任务日志和收口记录。 |

## 权威边界

```text
玩家点击卡牌 / 结束回合 / 键盘 P
-> Battle HUD 发送 UI 请求
-> CombatRuntime 转发给 Core
-> Core 裁定卡牌、热值、P 键、Boss、试炼和结局
-> Runtime 发布只读 CombatSnapshot / Core 事件
-> Battle HUD 展示状态、反馈、低语、音效和边缘表现
```

- UI 可以根据快照选择显示样式、低语和危险表现。
- UI 不能直接改变 `CombatState`、生命值、热值、印记、回响、Boss 状态、试炼进度或结局。
- 鼠标点击 P 键图标不能调用 Runtime 的 P 键请求。
- 键盘 P、确认和取消只表达意图；是否成功、是否加印记、是否进入 Boss 记录由 Core 决定。
- 低语、音效和动画只能表现已知状态或事件，不能暗示未发生的规则结果。

## 任务切片

### T15.1 正式战斗 HUD 骨架

目标：建立第一版正式战斗 HUD 场景，让玩家能在非验证面板中看见核心战斗状态和 P 键诱惑入口。

范围：

- 新增 `ui/combat/` 正式 HUD 场景和脚本。
- 顶部资源栏显示生命、护盾、热值、层数、金币和暂停占位。
- 中场显示第一人称地下战斗区、1-3 个敌人、敌人生命和意图。
- 底部显示行动点、抽牌堆、手牌、弃牌堆和结束回合。
- 右下显示独立暗红 P 键图标、键盘 P 提示、地心印记 / 克制回响显示。
- 初版低语文本使用中文文案，并集中保留本地化 key。
- 新增最小 UI 冒烟场景，验证 HUD 可实例化、快照可刷新、鼠标点击 P 不触发、键盘 P 触发请求。

验收：

1. Given 战斗开始，When HUD 接收 `CombatSnapshot`，Then 显示生命、护盾、热值、行动点、手牌、敌人生命和敌人意图。
2. Given 玩家从未触碰它，When HUD 刷新，Then P 键图标存在但不显示地心印记数量。
3. Given 玩家获得克制回响，When HUD 刷新，Then HUD 显示克制回响数量。
4. Given 鼠标点击 P 键图标，When HUD 处理输入，Then 不触发 Runtime P 键请求。
5. Given 玩家按键盘 P，When HUD 处理输入，Then HUD 发送 P 键请求并展示 Core 返回的确认或反馈。
6. Given 1920x1080、1280x720 和 640x360，When HUD 打开，Then 顶部资源栏、底部手牌、结束回合和右下 P 键不重叠。

验证：

- Godot 运行新增战斗 HUD 冒烟场景。
- `dotnet build --no-restore CoreEchoes.csproj`
- 视口截图或人工目检 1920x1080、1280x720、640x360。

### T15.2 手牌、出牌和回合请求链路

目标：让正式 HUD 能发送基础战斗请求，而不是只展示状态。

范围：

- 手牌卡片支持点击兜底打出。
- 需要敌方目标的卡牌支持释放到敌人区域，或第一版点击默认首个可用敌人。
- 结束回合按钮调用 Runtime。
- Core 拒绝时显示拒绝原因，不自行改状态。
- 保留后续拖拽表现和卡牌动画扩展点。

验收：

1. Given 玩家点击可打出的伤害牌，When Runtime 接受请求，Then HUD 刷新 AP 和敌人生命。
2. Given 玩家 AP 不足或目标非法，When Runtime 拒绝请求，Then HUD 显示拒绝反馈且状态不被 UI 改写。
3. Given 玩家点击结束回合，When Core 结算，Then HUD 刷新回合、热值和敌人行动结果。

验证：

- 战斗 HUD 冒烟覆盖点击出牌、结束回合和拒绝反馈。
- Core 测试作为规则回归。

### T15.3 P 键低语与危险反馈

目标：让 P 键从普通按钮变成主题诱惑表现。

范围：

- 根据 Runtime 快照展示安全、危险、高危、濒死状态。
- 高热值、低生命、死亡入口、已有印记和商店不足金币可触发低语候选。
- 低语文本第一版中文常量集中管理，保留迁移到本地化 key 的字段。
- P 键危险状态使用暗红发光、跳动或边框反馈。
- 首次战斗 P 键确认、取消和触碰结果有明确反馈。

验收：

1. Given 热值高于 70，When HUD 刷新，Then P 键进入危险表现并显示低语。
2. Given 生命低于 30%，When HUD 刷新，Then HUD 显示濒危低语或暗红提示。
3. Given 等待 P 键确认，When HUD 刷新，Then 显示确认 / 取消提示。
4. Given Core 返回 `PKeyTouched` 或 `HeartMarkChanged`，When HUD 处理事件，Then 显示触碰反馈。

验证：

- UI 冒烟覆盖高热值、死亡入口、确认和取消。
- 人工检查低语不遮挡手牌和敌人意图。

### T15.4 第一人称边缘反馈与音频接入

目标：补足低生命、高热值、印记和克制路线的第一人称表现。

范围：

- 低生命暗红边缘脉冲。
- 高热值热浪 / 暗红边缘压迫感占位。
- 地心印记在 P 键周围或卡牌边缘出现暗红裂纹占位。
- 克制回响使用冷蓝反馈。
- 音效播放通过 `AudioManager`，UI 不根据音效修改状态。
- 无正式音频素材时使用占位或记录资源债务，不引入未授权资源。

验收：

1. Given 玩家低生命，When HUD 刷新，Then 屏幕边缘出现暗红反馈。
2. Given 玩家高热值，When HUD 刷新，Then 屏幕边缘出现热值压迫反馈。
3. Given 玩家有地心印记，When HUD 刷新，Then P 键或卡牌边缘出现印记反馈。
4. Given 玩家有克制回响，When HUD 刷新，Then 出现冷蓝路线反馈。

验证：

- 分辨率截图检查边缘反馈不遮挡关键文本。
- 音频接入时运行音频冒烟或手动确认总线无错误。

### T15.5 终局、商店和结算表现入口

目标：把 F015-F017 已有状态以正式 HUD / 弹层方式展示出来，减少验证面板依赖。

范围：

- 战斗奖励、商店状态、下潜层级和当前遭遇显示进入正式 HUD 或轻量弹层。
- Finale 快照显示 Boss / 试炼 / 结局状态。
- 结局第一版可使用短文本占位，不做长演出。
- 正式商店 UI 若超出时间，可保留为后续 O16 债务，但需要 HUD 明确提示当前状态。

验收：

1. Given 战斗胜利且奖励可用，When HUD 刷新，Then 显示奖励入口。
2. Given 商店访问中，When HUD 刷新，Then 显示商店状态和 P 键诱惑入口。
3. Given 进入 Boss 或试炼，When HUD 刷新，Then 显示终局路线、Boss / 试炼进度和结局结果。

验证：

- 战斗 HUD 冒烟覆盖奖励、商店和终局状态。
- 人工检查最终 Boss / 试炼信息可读。

### T15.6 分辨率、资源债务、文档和收口

目标：完成 F018 状态收口，并给 O16 调参 / 通关测试留下清晰入口。

范围：

- 1920x1080、1280x720、640x360 截图或人工目检记录。
- 更新 F018、功能索引、Backlog、执行顺序、README 和本任务文件状态。
- 创建 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录未完成的正式美术、音效、本地化、动效和调参债务。

验收：

1. Given F018 切片完成，When 查看文档，Then F018 / O15 / M15 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 进入 O16，When 查看 M15 收口记录，Then 能知道调参、通关测试和导出前还要检查什么。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- `dotnet run --project tests/core/CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`
- Godot 运行战斗 HUD 冒烟场景和必要的既有战斗冒烟场景。

## 执行结果

T15.1-T15.6 已完成。

完成约定：

- 低语文本第一版使用中文文本，并集中预留本地化 key。
- 正式 HUD 使用 `Control` 根节点，作为战斗场景 CanvasLayer / Overlay 的内容挂载；首版测试直接实例化 HUD 场景。
- P 键图标鼠标点击只显示提示或反馈，不调用 Runtime 的 P 键请求。
- 键盘 P 调用 Runtime 的 P 键请求，并通过快照 / 事件刷新 UI。
- 手牌点击可以向 Runtime 请求出牌；目标牌首版选择首个可用敌人，Core 拒绝时显示拒绝原因。
- 高热值、低生命、印记和克制回响通过低语、边缘色和 P 键危险样式反馈。
- 奖励、商店、Boss、试炼和结局状态进入正式 HUD 的流程状态面板。

## 验证总计划

- 文档：检查 M15、任务索引、执行顺序和 F018 状态一致。
- Core：复跑既有规则测试，确认 F018 没改规则。
- Runtime：确认 HUD 只使用 `CombatRuntime` 请求和 `CombatSnapshot`。
- Godot：运行新增战斗 HUD 冒烟场景。
- UI 手动：检查 1920x1080、1280x720、640x360 下顶部资源栏、敌人区、手牌、结束回合和 P 键互不遮挡。
- 回归：必要时运行既有 `combat_scene_smoke_validation.tscn`，确认验证面板仍可作为规则检查入口。

## 不允许顺手做的内容

- 不改写 Core 规则、Runtime 结算结果或已有战斗数值。
- 不制作完整主角立绘、复杂动画系统、动态音乐分层或长结局演出。
- 不引入新第三方 UI 库、音频库、联网功能、存档系统或发布流程。
- 不把 P 键馈赠、商店购买、奖励、Boss 强化、试炼和结局写进 UI。
- 不提交未授权美术、音效或导出包。

## 完成记录

- 当前已完成任务拆分和 T15.1-T15.6 实现。
- 改动文件：`docs/tasks/M15-battle-ui-whisper-feedback.md`、`docs/tasks/README.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/06_FEATURE_DESIGN.md`、`docs/features/F018-battle-ui-whisper-feedback.md`、`docs/02_BACKLOG.md`、`README.md`、`game/localization/LocalizationKeys.cs`、`ui/combat/BattleHud.cs`、`ui/combat/battle_hud.tscn`、`tests/combat/BattleHudSmokeValidation.cs`、`tests/combat/battle_hud_smoke_validation.tscn`、`docs/tasks/logs/2026/06/2026-06-20-m15-f018-battle-hud-skeleton.json`、`docs/tasks/logs/2026/06/2026-06-20-m15-f018-battle-ui-complete.json`。
- 验证命令：`dotnet build --no-restore CoreEchoes.csproj` 通过；`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn` 通过并刷新三档 HUD 截图；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 刷新既有战斗验证截图。
- 手动检查：已目检 `screenshots/battle_hud_640x360.png`，新增流程状态面板、顶部资源栏、中场敌人、底部手牌、结束回合和右下 P 键没有明显重叠。
- 剩余风险：正式美术、正式音效素材、完整本地化、拖拽手感 polish、终局长演出和最终通关节奏仍需 O16 / O17 收口。
- Git commit 状态和中文 commit 信息：待提交；提交信息建议为 `完成战斗UI低语表现`。
