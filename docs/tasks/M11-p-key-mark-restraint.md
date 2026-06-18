# M11 / F014 P 键诱惑、地心印记与克制回响

## 里程碑目标

交付《地心回响》的第三段核心闭环：玩家在战斗、商店和死亡流程中可以通过键盘 P 触碰它获得即时收益，同时 Core 记录地心印记、克制回响和 Boss 强化记录，让“忍住不要碰那个按键”成为可验证的规则系统。

本里程碑优先完成规则链路、Runtime 请求、输入映射和最小验证场景展示；正式商店交易、最终 Boss 回收战、真结局试炼、低语音画表现和正式战斗 HUD 留给 F015 / F017 / F018。

## 当前状态

- 状态：已完成
- 已完成：F014 功能文档已收口为 Done；F012 最小战斗 Core / Runtime / 验证场景已完成；F013 热值、阶段压力、死亡入口和 Runtime 快照已完成；T11.1-T11.7 已完成。
- 缺口：无；正式商店 UI、事件内容、Boss 回收战、结局路线和正式低语表现已明确移交给 F015 / F016 / F017 / F018。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F014 不实现 F015 正式商店 UI / 交易系统，不实现 F017 Boss 战斗和结局，不实现 F018 正式低语、音效和 HUD 表现。
- 已确认 P 键输入只是玩家意图；触碰是否有效、收益、代价和记录必须由 Core / Runtime 链路裁定。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/features/F012-card-combat-core.md`
- `docs/features/F013-heat-survival-pressure.md`
- `docs/features/F014-p-key-mark-restraint.md`
- `docs/tasks/M09-card-combat-core.md`
- `docs/tasks/M10-heat-survival-pressure.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 新增 P 键上下文、确认状态、馈赠效果、地心印记、克制回响、死亡复活和 Boss 强化记录。 |
| Runtime | 是 | 转发 P 键触碰、确认 / 取消、商店馈赠、死亡拒绝和克制回响请求，发布只读快照。 |
| 输入 | 是 | 新增或确认 `temptation` 输入动作，绑定键盘 P，不复用暂停或确认。 |
| 场景 | 是 | 扩展最小战斗验证场景，用于观察 P 键确认、馈赠、印记、回响和死亡复活。 |
| UI / Presentation | 是 | 只展示 P 键状态、确认提示、馈赠结果、印记 / 回响数量和拒绝原因，不裁定规则。 |
| 资源 / 配置 | 否 | 第一版使用代码内枚举、事件和调试文本，不新增正式资源。 |
| 工具 / 文档 | 是 | 补充 Core 规则测试、Godot 冒烟、任务日志和收口文档。 |

## 权威边界

```text
键盘 P / 验证 UI 请求
-> Runtime 按当前上下文转发触碰它的意图
-> Core 校验上下文、确认状态、死亡状态和馈赠选择
-> Core 结算生命、热值、抽牌、印记、回响和 Boss 记录
-> Runtime 发布快照与事件
-> UI / 场景只展示提示、结果和反馈
```

- Core 裁定 P 键是否可用、是否需要确认、触碰收益、地心印记、克制回响、死亡复活和 Boss 强化记录。
- Runtime 可以根据当前验证流程选择战斗、商店、死亡或事件上下文，但不能重复实现馈赠公式。
- UI、按钮、低语、音频和动画不能直接修改生命、热值、手牌、印记、回响、死亡或 Boss 记录。
- F014 的商店和事件入口只提供规则与测试钩子；正式商店内容、价格、购买、升级和删除由 F015 完成。

## 任务切片

### T11.1 Core 地心诱惑状态、事件与 Boss 记录模型

目标：建立不依赖 Godot 的 P 键长期状态，让后续战斗、商店、死亡和事件规则都能复用同一组记录。

范围：

- 在 Core 中增加地心诱惑相关状态，可挂在 `CombatState` 或可复用的运行状态对象上，具体以最小接入 F012 / F013 为准。
- 定义 `HasTouchedPKeyThisRun`、`PKeyTouchCount`、`HeartMarks`、`RestraintEcho`、`DeathRevivalUsed`、`PKeyFirstCombatConfirmSeen` 等状态或等价字段。
- 定义结构化 Boss 强化记录，至少覆盖战斗触碰、商店触碰、死亡回生和暗黑卡记录占位。
- 定义 P 键相关事件和拒绝原因，便于 Runtime / UI 显示。
- 保持 Core 不引用 Godot 类型。

验收：

1. Given 新战斗或新局状态，When 初始化，Then 地心印记、克制回响、触碰次数和 Boss 记录均为 0 或空。
2. Given Core 追加一次触碰记录，When 查询状态，Then `HasTouchedPKeyThisRun` 为 true，触碰次数增加，并可读取结构化 Boss 记录。
3. Given Core 数据模型，When 编译测试工程，Then Core 仍不引用 Godot `Node`、`Control`、`Resource`、`PackedScene`、`AudioStream` 或 `Texture2D`。

验证：

- Core 诱惑状态初始化和记录测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build CoreEchoes.csproj`

### T11.2 战斗中 P 键确认与馈赠结算

目标：让战斗中按 P 的规则进入 Core：第一次需要确认，确认后获得收益并留下代价。

范围：

- 增加战斗中触碰它的 Core 命令或方法。
- 第一次战斗触碰进入确认待处理状态，不立刻结算。
- 支持确认和取消确认；取消不改变生命、热值、手牌、印记或 Boss 记录。
- 确认后结算：热值 -35、生命 +15、抽 2 张牌、地心印记 +1、记录战斗触碰 Boss 强化。
- 后续战斗触碰是否继续需要确认按 F014 推荐处理：第一版只在第一次战斗触碰时确认，后续直接结算。
- 允许一场战斗多次触碰它，每次都加印记；若后续数值失控再限制。

验收：

1. Given 战斗中第一次按 P，When Core 处理请求，Then 进入确认待处理状态，而不是立刻结算。
2. Given 确认待处理，When 玩家取消，Then 玩家生命、热值、手牌、印记和 Boss 记录不改变。
3. Given 确认待处理，When 玩家确认，Then 热值降低 35、生命回复 15 但不超过最大生命、抽 2 张牌、地心印记 +1，并记录战斗触碰。
4. Given 已看过第一次确认，When 后续战斗中再次按 P，Then Core 可直接结算同一套收益和代价。

验证：

- Core 战斗 P 键确认、取消、结算和重复触碰测试。
- 现有 F012 / F013 出牌、回合、热值和死亡入口测试保持通过。

### T11.3 死亡时 P 键复活与拒绝死亡

目标：接上 F013 的 `IsDeathPending` / `DeathReason`，让死亡状态可以通过 P 键复活或拒绝触碰结束本局候选。

范围：

- 增加死亡状态下触碰它的 Core 命令或方法。
- 死亡触碰结算：生命恢复到最大生命 60%，热值变为 30，地心印记 +3，记录死亡回生 Boss 能力，标记 `DeathRevivalUsed`。
- 增加死亡拒绝命令或结果，用于进入死亡结局候选。
- 明确复活后的战斗状态如何继续：第一版优先恢复为玩家回合可继续行动，具体以最小安全实现为准，并用测试固定。
- 普通非死亡状态下请求死亡复活必须被拒绝。

验收：

1. Given 玩家因生命归零进入死亡待处理，When 按 P 复活，Then 生命为最大生命的 60%，热值为 30，地心印记 +3，`DeathRevivalUsed` 为 true，并记录【地心回生】。
2. Given 玩家因热值 100 进入死亡待处理，When 按 P 复活，Then 热值降到 30，死亡待处理解除，战斗可以继续。
3. Given 玩家死亡并拒绝触碰，When Core 处理拒绝，Then 本局结束或进入死亡结局候选状态，并且不增加印记。
4. Given 玩家未处于死亡待处理，When 请求死亡复活，Then Core 拒绝且状态不变。

验证：

- Core 死亡复活、拒绝死亡和非法复活测试。
- Runtime 快照测试在 T11.5 扩展。

### T11.4 商店 / 事件 P 键馈赠与克制回响规则入口

目标：在不实现正式商店 UI 的前提下，提供 F015 / F016 可复用的商店和事件规则入口。

范围：

- 定义商店 P 键馈赠枚举：获得暗黑卡、回复 25 生命、清空热值。
- 支持商店中选择馈赠后地心印记 +1，并记录商店触碰 Boss 强化。
- 支持离开商店且本次商店未触碰它时克制回响 +1。
- 支持事件拒绝地心帮助时克制回响 +1 的通用规则入口；事件具体内容由 F016 完成。
- 暗黑卡牌实际加入牌组可先记录事件或占位记录，正式牌组成长由 F015 接入。

验收：

1. Given 玩家在商店选择清空热值馈赠，When Core 结算，Then 热值为 0，地心印记 +1，并记录商店触碰。
2. Given 玩家在商店选择回复生命馈赠，When Core 结算，Then 生命回复 25 但不超过最大生命，地心印记 +1。
3. Given 玩家在商店选择暗黑卡馈赠，When Core 结算，Then 产出暗黑卡占位记录，地心印记 +1。
4. Given 玩家离开商店且本次商店未触碰它，When Core 结算离店，Then 克制回响 +1。
5. Given 玩家离开商店前已触碰它，When Core 结算离店，Then 本次不增加克制回响。

验证：

- Core 商店馈赠、离店克制回响和事件克制入口测试。
- 确认不新增正式商店 UI 或购买规则。

### T11.5 Runtime、输入映射与快照接入

目标：把 P 键相关规则通过 Runtime 暴露给 Godot 侧，并新增独立输入动作。

范围：

- 在 `project.godot` 中新增 `temptation` InputMap，绑定键盘 P。
- 在 `game/input/InputActions.cs` 增加对应常量。
- 在 `CombatRuntime` 或相邻运行时入口中增加战斗 P 键、确认、取消、死亡复活、死亡拒绝、商店馈赠和离店克制回响的最小转发方法。
- Runtime 快照暴露地心印记、克制回响、触碰次数、确认待处理、死亡复活使用状态和 Boss 记录摘要。
- Runtime 不重复实现任何馈赠数值或印记公式。

验收：

1. Given Godot 输入动作表，When 检查 `temptation`，Then 它绑定键盘 P 且不与 `pause` 复用。
2. Given Runtime 转发战斗 P 键请求，When Core 进入确认或结算，Then 快照暴露确认状态、印记和事件。
3. Given Runtime 转发死亡复活请求，When Core 接受，Then 快照暴露复活后的生命、热值、印记和死亡状态解除。
4. Given Core 拒绝 P 键请求，When Runtime 返回结果，Then 拒绝原因可被 UI 显示，不被 Runtime 改写。

验证：

- Runtime 适配测试。
- 输入冒烟或静态检查 `project.godot` / `InputActions.cs`。
- `dotnet build CoreEchoes.csproj`

### T11.6 最小验证场景展示与 Godot 冒烟

目标：扩展现有最小战斗验证场景，让开发者能看到 P 键确认、馈赠、印记、回响和死亡复活链路。

范围：

- 优先复用 `scenes/combat_validation_scene.tscn` 和 `tests/combat/combat_scene_smoke_validation.tscn`。
- 显示 P 键提示、地心印记、克制回响、触碰次数、确认状态和最近 P 键事件。
- 支持键盘 P 触发战斗触碰请求；确认 / 取消可用验证按钮或键盘确认 / 取消完成。
- 支持调试按钮触发死亡入口，再用 P 键复活或拒绝死亡。
- 支持调试按钮模拟商店清空热值馈赠和离店未触碰获得克制回响。
- UI 只调用 Runtime，不直接改生命、热值、手牌、印记、回响或死亡状态。

验收：

1. Given 打开最小战斗验证场景，When 场景启动，Then 可见 P 键提示、地心印记和克制回响状态。
2. Given 第一次按 P，When UI 收到 Runtime 快照，Then 显示确认待处理，状态未直接获得馈赠。
3. Given 确认触碰，When Core 结算，Then UI 显示生命、热值、手牌、印记和事件反馈变化。
4. Given 触发死亡入口，When 按 P 复活，Then UI 显示复活后的生命、热值、印记和死亡状态解除。
5. Given 1920x1080 和 640x360 视口，When 查看验证场景，Then P 键状态、热值、手牌和反馈文本不明显重叠。

验证：

- `dotnet build CoreEchoes.csproj`
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`
- 人工检查 1920x1080 和 640x360 下 P 键提示、确认提示、印记 / 回响显示和死亡提示不重叠。

### T11.7 收口、文档和交付记录

目标：把 F014 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F014、功能索引、Backlog、执行顺序、README 和本任务文件状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Runtime 测试、Godot 冒烟、截图或人工检查结果。
- 明确遗留给 F015 / F016 / F017 / F018 的内容：正式商店交易、事件内容、Boss 回收战、结局路线、低语音效和正式 HUD。

验收：

1. Given F014 切片完成，When 查看文档，Then F014 / O11 / M11 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有后续债务，When 推进 F015 / F017 / F018，Then 能从交付记录知道接入点和限制。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

T11.1-T11.7 已完成。下一步进入 O12 / F015 商店、奖励与牌组成长。

建议交给实现者的任务提示：

```text
Task: O12 / F015 商店、奖励与牌组成长

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/features/F015-shop-rewards-deck-growth.md
- docs/tasks/MVP_EXECUTION_ORDER.md

Authority boundary:
- Core 裁定金币、奖励、牌组变化、商店交易和商店 P 键收益。
- Runtime 只转发奖励 / 商店请求并发布快照。
- UI 只展示商品、奖励和结果，不直接修改金币、牌组、印记或回响。

Scope:
- Do: 设计并实现 F015 的最小可验证商店、奖励与牌组成长切片。
- Do not: 实现 F016 事件内容、F017 Boss / 结局或 F018 正式 HUD。

Validation:
- 运行 Core 规则测试。
- 运行主项目构建。
- 必要时扩展 Godot 验证场景或新增商店冒烟。

Handoff:
- 更新任务日志。
- 报告改动文件、验证证据、阻塞和下一步。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖初始化、确认待处理、取消确认、战斗馈赠、商店馈赠、死亡复活、拒绝死亡、克制回响和 Boss 记录。
- Runtime：验证请求转发、拒绝原因、P 键状态快照、死亡复活快照和商店 / 事件规则入口。
- 输入：确认 `temptation` 绑定键盘 P，不与 `pause`、`confirm` 或 `cancel` 冲突。
- Godot：运行最小战斗验证场景或冒烟入口，覆盖按 P、确认、取消、死亡复活、商店馈赠模拟和离店克制回响模拟。
- UI 手动：检查 1920x1080 和 640x360 下 P 键状态、印记 / 回响、热值、手牌和反馈文本不重叠。
- 回归：确认 F012 出牌、拖拽、结束回合、F013 热值和死亡入口链路未被破坏。

## 不允许顺手做的内容

- 不实现 F015 正式商店 UI、金币、购买、升级、删除或战斗奖励。
- 不实现 F016 完整下潜层级、事件内容、敌人内容或区域热度分布。
- 不实现 F017 最终 Boss 战斗、真结局试炼或结局展示。
- 不制作 F018 正式战斗 HUD、低语、心跳音效、动画或正式美术表现。
- 不新增生产依赖、外部服务、存档系统或发布流程。
- 不把 P 键收益、印记、回响、死亡复活、Boss 强化或结局判断写进 UI、场景脚本、按钮回调或音频反馈。
- 不为 F015-F018 提前创建空目录。

## 完成记录

- 当前已完成任务拆分。
- 文档拆分改动文件：`docs/tasks/M11-p-key-mark-restraint.md`、`docs/tasks/README.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`。
- 验证命令：`git diff --check -- docs\tasks\M11-p-key-mark-restraint.md docs\tasks\README.md docs\tasks\MVP_EXECUTION_ORDER.md` 通过；`Select-String -Path docs\tasks\M11-p-key-mark-restraint.md,docs\tasks\README.md,docs\tasks\MVP_EXECUTION_ORDER.md -Pattern "\s+$"` 无输出；已检查 `M11-p-key-mark-restraint.md` 标题和任务切片结构。
- 剩余风险：F014 首个代码切片尚未开始；商店 / 事件入口在 F014 只做规则钩子，正式玩法流程仍依赖 F015 / F016。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `拆分P键诱惑任务`。
- T11.1-T11.4 改动文件：`core/combat/HeartTemptationState.cs`、`core/combat/CombatState.cs`、`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`tests/core/Program.cs`、`docs/features/F014-p-key-mark-restraint.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M11-p-key-mark-restraint.md`、`docs/tasks/logs/2026/06/2026-06-18-m11-t11-1-4-core-temptation.json`。
- T11.1-T11.4 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T11.1-T11.4 手动检查：确认 P 键收益、地心印记、克制回响、死亡复活和 Boss 回收记录均由 Core 裁定；本切片未接入 Godot 输入、Runtime 转发、验证场景、正式商店 UI、Boss、结局或正式 HUD。
- T11.1-T11.4 状态说明：Core 已新增诱惑状态、战斗首次确认 / 取消 / 直接触碰、死亡复活 / 拒绝死亡、商店馈赠、离店克制回响和事件拒绝帮助入口；下一步进入 T11.5。
- T11.1-T11.4 剩余风险：当前诱惑状态暂挂在 `CombatState` 上以复用最小验证链路；后续完整 Run 流程落地时，可能需要把它提升为更独立的一局状态对象。商店暗黑卡和死亡暗黑卡目前只记录占位事件 / Boss 回收记录，正式牌组成长由 F015 接入。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `实现P键诱惑核心规则`。
- T11.5-T11.7 改动文件：`project.godot`、`game/input/InputActions.cs`、`game/combat/CombatRuntime.cs`、`game/combat/CombatValidationController.cs`、`tests/core/Program.cs`、`tests/combat/CombatSceneSmokeValidation.cs`、`docs/features/F014-p-key-mark-restraint.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M11-p-key-mark-restraint.md`、`README.md`、`docs/tasks/logs/2026/06/2026-06-18-m11-t11-5-7-runtime-scene-closeout.json`。
- T11.5-T11.7 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过；Godot MCP 运行 `res://tests/input/input_smoke_validation.tscn` 通过；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 通过并刷新 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`。
- T11.5-T11.7 手动检查：已查看 1920x1080 与 640x360 截图，确认 P 键状态、印记 / 回响、热值、敌我信息、手牌和反馈区域可见，未明显重叠；确认验证场景只调用 Runtime，不直接裁定 P 键收益、印记、回响、死亡复活或 Boss 记录。
- T11.5-T11.7 状态说明：F014 / O11 / M11 已收口为 Done；下一步进入 O12 / F015。
- T11.5-T11.7 剩余风险：Godot MCP 战斗冒烟退出后未保留控制台输出，但截图刷新发生在 smoke 脚本全部断言之后；正式商店交易、事件内容、Boss 回收战、结局路线和正式低语 / HUD 表现仍待后续功能。
- Git commit 状态和中文 commit 信息：准备提交；建议提交信息为 `完成P键诱惑与克制回响闭环`。
