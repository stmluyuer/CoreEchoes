# M10 / F013 热值与生存压力

## 里程碑目标

交付《地心回响》的第二段核心闭环：战斗状态拥有 0-100 热值，卡牌可以真正降热，进入新层和回合开始会升温，高热阶段会造成生存压力，并在热值达到 100 时进入明确的死亡入口。

本里程碑优先完成规则链路、Runtime 快照和最小验证场景展示；正式战斗 HUD、P 键馈赠、死亡复活选择、低语、音效和动画留给 F014 / F018。

## 当前状态

- 状态：Done
- 已完成：F013 功能文档已确认为 Done；M09 已完成最小战斗 Runtime 和验证场景；T10.1-T10.7 已完成，Core 热值规则、卡牌降热、回合热值压力、层间升温、Runtime 快照、死亡入口交接状态、最小验证场景展示和收口记录均已完成。
- 缺口：无；P 键死亡选择、区域热度分布和正式战斗 HUD 已明确移交给 F014 / F016 / F018。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F013 不实现 F014 的 P 键馈赠、地心印记、克制回响或死亡复活选择。
- 已确认热值伤害首版按普通伤害处理：先消耗格挡，剩余部分扣生命；若后续要改为穿透伤害，应先更新 F013 功能文档和测试预期。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/features/F012-card-combat-core.md`
- `docs/features/F013-heat-survival-pressure.md`
- `docs/tasks/M09-card-combat-core.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 新增热值状态、热值变化规则、阶段判断、回合开始热值惩罚、抽牌修正和死亡入口。 |
| Runtime | 是 | 暴露热值快照，转发层间升温或区域回合升温请求，不重复计算惩罚。 |
| 输入 | 否 | F013 不新增玩家输入；P 键输入由 F014 接入。 |
| 场景 | 是 | 扩展 F012 最小战斗验证场景或冒烟入口，用于观察热值、阶段和死亡入口。 |
| UI / Presentation | 是 | 仅展示热值、阶段、危险状态、事件反馈和死亡提示，不裁定热值结果。 |
| 资源 / 配置 | 否 | 首切片使用 Core 内常量，不新增正式资源或外部配置。 |
| 工具 / 文档 | 是 | 补充 Core 规则测试、Godot 冒烟和任务日志；完成后同步功能状态。 |

## 权威边界

```text
UI / 场景按钮 / 测试请求
-> Runtime 转发层间或回合上下文
-> Core 统一结算热值、伤害、抽牌修正和死亡入口
-> Runtime 发布只读快照与事件
-> UI / 场景只展示结果
```

- Core 裁定热值增减、夹取、阶段、阶段伤害、抽牌修正、生命变化和死亡入口。
- Runtime 可以持有当前区域热度或下潜层上下文，但不能在 Runtime 中手写热值惩罚。
- UI、场景脚本、按钮、拖拽表现和文本提示不直接修改热值、生命、格挡、抽牌数或战斗结果。
- F014 接入前，死亡入口只需要产出明确状态或事件，不能静默继续战斗。

## 任务切片

### T10.1 Core 热值模型、常量与夹取

目标：在不依赖 Godot 的 Core 战斗状态中建立热值基础规则。

范围：

- 在 `CombatState` 或相邻 Core 类型中增加热值字段，默认初始热值可先为 0。
- 定义热值常量：上限 100、层间 +8、中热 50、高热 75、中热伤害 2、高热伤害 4、高热抽牌惩罚 1。
- 定义热值阶段，例如低热 / 中热 / 高热 / 死亡阈值。
- 增加统一热值变更入口，所有热值增减都通过该入口夹取到 0-100。
- 增加热值变化事件和热值达到 100 的死亡入口事件或状态。

验收：

1. Given 当前热值为 95，When 增加 10 点热值，Then 热值被夹取为 100，并产出死亡入口事件或状态。
2. Given 当前热值为 3，When 降低 10 点热值，Then 热值被夹取为 0。
3. Given 当前热值为 49 / 50 / 75 / 100，When 查询阶段，Then 分别返回低热 / 中热 / 高热 / 死亡阈值对应状态。
4. Given Core 数据模型，When 编译测试工程，Then Core 仍不引用 Godot 类型。

验证：

- Core 热值模型测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build CoreEchoes.csproj`

### T10.2 卡牌降热接入

目标：把 F012 的 `PendingHeatChange` 占位事件升级为真实热值结算。

范围：

- 将冰刃、冰盾、冰之呼吸的降热效果接入统一热值规则。
- 用真实热值变化事件替换或兼容迁移 `PendingHeatChange`。
- 保证降热卡牌仍遵守 F012 的出牌校验、行动点、目标、抽牌和弃牌规则。
- 对拒绝出牌场景做状态不变性测试，确认被拒绝命令不会改变热值。

验收：

1. Given 玩家热值为 10，When 打出冰刃，Then 热值降低 3，并产出热值变化事件。
2. Given 玩家热值为 1，When 打出冰盾，Then 热值夹取到 0。
3. Given 玩家热值为 8，When 打出冰之呼吸，Then 热值降低 5，且仍抽 1 张牌。
4. Given 出牌命令被 Core 拒绝，When 查看状态快照，Then 热值、手牌、行动点和敌人状态都不改变。

验证：

- Core 出牌和热值联动测试。
- 现有 F012 出牌、回合和 Runtime 测试保持通过。

### T10.3 回合开始升温、阶段伤害与抽牌修正

目标：把回合开始的热值压力接入玩家回合入口。

范围：

- 在玩家回合开始时由 Core 结算区域热度 +0 至 +4；具体区域分布留给 F016，F013 先支持调用方传入数值或使用测试上下文。
- 按热值阶段结算伤害：50-74 每回合开始 2 点，75-99 每回合开始 4 点。
- 首版热值伤害按普通伤害处理，先扣格挡再扣生命。
- 高热阶段抽牌数 -1，基础抽牌从 5 变为 4，不能低于 0。
- 保持玩家回合开始的格挡清理、行动点恢复、抽牌和 `TurnStarted` 事件顺序可测试。

验收：

1. Given 当前热值为 60，When 玩家回合开始，Then 玩家受到 2 点热值伤害。
2. Given 当前热值为 80，When 玩家回合开始，Then 玩家受到 4 点热值伤害，并且本回合基础抽牌数减少 1。
3. Given 当前热值为 40，When 玩家回合开始，Then 不产生热值阶段伤害。
4. Given 玩家有足够格挡，When 热值阶段伤害结算，Then 先消耗格挡，剩余伤害再扣生命。
5. Given 区域热度为 4，When 玩家回合开始，Then 热值先按上下文增长并通过 Core 事件暴露。

验证：

- Core 回合开始热值规则测试。
- 固定种子战斗冒烟仍可通过。

### T10.4 层间升温与 Runtime 请求入口

目标：让 Runtime 能请求“进入新层”热值结算，但不实现完整下潜流程。

范围：

- 在 Core 提供进入新层热值结算入口，默认热值 +8。
- 在 `CombatRuntime` 增加最小转发方法或测试可调用入口，用于模拟层间升温。
- Runtime 快照暴露当前热值、热值阶段和死亡入口状态。
- 保证 Runtime 不重复实现 `+8`、夹取或死亡判断。

验收：

1. Given 玩家进入新层，When Runtime 请求层间热值结算，Then Core 将热值增加 8。
2. Given 当前热值为 96，When Runtime 请求层间热值结算，Then 热值夹取为 100，并暴露死亡入口事件或状态。
3. Given UI 请求状态快照，When 战斗已经启动，Then 快照包含热值和热值阶段。

验证：

- Runtime 适配测试。
- Core 规则测试仍全部通过。

### T10.5 热值死亡入口与 F014 交接状态

目标：热值达到 100 时让战斗进入明确的待处理终点，为 F014 死亡 P 键选择留钩子。

范围：

- 确定 F013 首版死亡入口的状态表达：可以复用 `CombatOutcome.Defeat`，也可以新增更明确的死亡待处理事件；实现时以最小改动和 F014 可接入为准。
- 热值达到 100 后，普通出牌、结束回合和继续抽牌不应照常推进。
- 事件或快照中需要能区分“热值触发死亡入口”和普通战斗失败来源，至少便于 UI 显示和 F014 接入。
- 不实现复活、不弹 P 键选择、不记录地心印记。

验收：

1. Given 热值达到 100，When 刷新战斗状态，Then Core 进入死亡入口，战斗不继续正常推进。
2. Given 已进入死亡入口，When 玩家尝试普通出牌或结束回合，Then Core 拒绝请求或保持完成状态。
3. Given F014 尚未接入，When Runtime 创建快照，Then UI 能看到明确死亡提示所需状态。

验证：

- Core 死亡入口测试。
- Runtime 快照测试。

### T10.6 最小战斗验证场景展示与冒烟

目标：在 F012 最小战斗验证场景中能观察热值变化、危险阶段和死亡入口。

范围：

- 扩展现有 `scenes/combat_validation_scene.tscn` / `CombatValidationController` 或新增测试场景，优先复用 F012 验证入口。
- 显示当前热值、热值阶段、危险文本和死亡入口提示。
- 打出降热卡后刷新显示。
- 支持测试或调试路径触发层间升温 / 回合升温，以便冒烟覆盖热值增长。
- UI 只读取 Runtime 快照和事件，不直接改热值或生命。

验收：

1. Given 打开最小战斗验证场景，When 场景启动，Then 可见玩家生命、行动点、手牌、敌人信息和热值。
2. Given 打出冰之呼吸，When Core 接受命令，Then UI 显示热值降低后的快照。
3. Given 热值进入中热或高热阶段，When UI 刷新，Then 阶段和危险提示可见。
4. Given 热值达到 100，When UI 刷新，Then 显示死亡入口提示，且不由 UI 裁定结果。
5. Given 1920x1080 和 640x360 视口，When 查看验证场景，Then 热值、手牌、敌人信息和反馈文本不明显重叠。

验证：

- `dotnet build CoreEchoes.csproj`
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 或 F013 新增等价冒烟场景。
- 人工检查 1920x1080 和 640x360 下热值显示不重叠。

### T10.7 收口、文档和交付记录

目标：把 F013 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F013、功能索引、Backlog、执行顺序和本任务文件状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Runtime 测试、Godot 冒烟、截图或人工检查结果。
- 明确遗留给 F014 / F016 / F018 的内容：P 键死亡选择、区域热度分布、正式战斗 HUD、低语和音效。

验收：

1. Given F013 切片完成，When 查看文档，Then F013 / O10 / M10 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有后续债务，When 推进 F014 / F016 / F018，Then 能从交付记录知道接入点。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

优先从 T10.1 开始。该切片只建立纯 Core 热值模型、夹取、阶段和死亡入口测试，不接 UI，不接 P 键，不接正式下潜流程。

建议交给实现者的任务提示：

```text
Task: T10.1 Core 热值模型、常量与夹取

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/features/F013-heat-survival-pressure.md
- docs/tasks/M10-heat-survival-pressure.md

Authority boundary:
- Core 裁定热值、阶段、夹取和死亡入口。
- Runtime 后续只转发上下文和发布快照。
- UI 后续只展示，不修改热值、生命或死亡状态。

Scope:
- Do: 增加热值字段、常量、统一 ChangeHeat 入口、阶段判断、死亡入口事件或状态和 Core 测试。
- Do not: 接入 P 键、复活、地心印记、克制回响、正式下潜流程、商店、事件、Boss 或正式战斗 HUD。

Validation:
- 运行 tests/core 的最小规则测试。
- 运行主项目构建。
- 检查 Core 不引用 Godot 类型。

Handoff:
- 更新任务日志（Core 规则变更必须记录）。
- 报告改动文件、验证证据、阻塞和下一步 T10.2。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖热值夹取、阶段判断、卡牌降热、层间升温、回合升温、阶段伤害、抽牌修正和死亡入口。
- Runtime：验证请求转发、热值快照、阶段快照和事件传递。
- Godot：运行最小战斗验证场景或冒烟入口，覆盖热值显示、降热卡、回合升温和死亡提示。
- UI 手动：检查 1920x1080 和 640x360 下热值、手牌、敌人信息和反馈文本不重叠。
- 回归：确认 F012 出牌、拖拽、结束回合和胜负链路未被破坏。

## 不允许顺手做的内容

- 不实现 F014 P 键馈赠、地心印记、克制回响、死亡复活选择或 Boss 强化记录。
- 不实现 F015 商店、奖励、购买、升级或删除卡牌。
- 不实现 F016 完整下潜层级、区域热度分布、事件或新敌人内容。
- 不实现 F017 最终 Boss、真结局试炼或结局。
- 不制作 F018 正式战斗 HUD、低语、音效、动画或正式美术表现。
- 不新增生产依赖、外部服务、存档系统或发布流程。
- 不把热值、伤害、抽牌修正或死亡判断写进 UI、场景脚本、按钮回调或音频反馈。
- 不为 F015-F018 提前创建空目录。

## 完成记录

- 当前已完成任务拆分；T10.1 Core 热值模型、常量与夹取已实现。
- 文档拆分改动文件：`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/README.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`。
- 验证命令：`git diff --check` 通过；`Select-String -Path docs\tasks\M10-heat-survival-pressure.md -Pattern "\s+$"` 无输出。
- 剩余风险：热值伤害首版按普通伤害打格挡；如果后续体验需要穿透伤害，应先更新 F013 功能文档和 T10 测试预期。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `拆分热值与生存压力任务`。
- T10.1 改动文件：`core/combat/CombatState.cs`、`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`core/combat/CombatStarter.cs`、`tests/core/Program.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-1-heat-core-model.json`。
- T10.1 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T10.1 手动检查：确认热值、阶段、夹取和热值死亡入口由 Core 裁定；Runtime / UI 尚未接入；未实现 P 键馈赠、死亡复活选择、地心印记、克制回响、商店、下潜结构或正式 HUD。
- T10.1 状态说明：默认战斗初始热值为 0；热值阶段支持 49 / 50 / 75 / 100 边界判断；`CombatResolver.ChangeHeat` 会产出 `HeatChanged`，并在热值达到 100 时进入 `Defeat` / `Complete`，同时产出 `HeatDeathTriggered` 和 `heat_death` 结束事件。后续 T10.5 仍需按死亡选择流程补足更明确的快照或待处理状态。
- T10.1 剩余风险：卡牌降热仍保留 `PendingHeatChange` 占位事件，尚未接入真实热值结算；层间升温、回合升温、阶段伤害、抽牌修正、Runtime 快照和 Godot 展示仍未实现。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `建立热值核心模型`。
- T10.2 改动文件：`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`tests/core/Program.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-2-card-heat-hookup.json`。
- T10.2 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T10.2 手动检查：确认冰刃、冰盾和冰之呼吸的降热都调用 `CombatResolver.ChangeHeat` 的统一夹取规则；出牌拒绝路径仍在前置校验阶段返回，不会修改热值、手牌、行动点或敌人状态；本切片未接入 Runtime 快照、UI、P 键、商店、下潜结构或正式 HUD。
- T10.2 状态说明：冰刃在热值 10 时降低到 7；冰盾在热值 1 时夹取到 0；冰之呼吸在热值 8 时降低到 3 且仍抽 1 张牌；三者产出 `HeatChanged`，不再产出 `PendingHeatChange`。
- T10.2 剩余风险：Runtime 快照尚未暴露热值，Godot 验证场景还看不到热值变化；回合开始升温、阶段伤害、抽牌修正和层间升温仍待后续 T10.3 / T10.4。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `接入卡牌降热结算`。
- T10.3 改动文件：`core/combat/CombatState.cs`、`core/combat/CombatResolver.cs`、`tests/core/Program.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-3-turn-heat-pressure.json`。
- T10.3 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T10.3 手动检查：确认回合开始升温、阶段伤害、格挡抵消、抽牌修正和死亡入口仍由 Core 裁定；Runtime 只沿用默认 `EndPlayerTurn(state)` 调用，不计算热值惩罚；本切片未接入 UI、P 键、商店、下潜结构或正式 HUD。
- T10.3 状态说明：`CombatResolver.EndPlayerTurn` 增加可选 `playerTurnHeatIncrease`，默认 0；回合开始升温夹取到 0-4，使用 `turn_start_heat` 事件来源；中热阶段造成 2 点普通伤害，高热阶段造成 4 点普通伤害并让基础抽牌从 5 降到 4；热值伤害使用 `heat_pressure` 事件来源并先扣格挡。
- T10.3 剩余风险：为了满足热值伤害先扣格挡的验收，下一玩家回合入口现在先结算升温和热值阶段伤害，再清理剩余格挡、恢复行动点和抽牌；如果后续体验需要严格先清空旧格挡，应同步调整 F013 文档和测试预期。Runtime 快照、层间升温和 Godot 热值展示仍待后续 T10.4 / T10.6。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `接入回合热值压力`。
- T10.4 改动文件：`core/combat/CombatResolver.cs`、`game/combat/CombatRuntime.cs`、`tests/core/Program.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-4-depth-runtime-heat.json`。
- T10.4 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T10.4 手动检查：确认层间 +8、夹取、阶段和热值死亡仍由 Core 的 `CombatResolver.ApplyDepthHeat` 裁定；`CombatRuntime.ApplyDepthHeat` 只转发请求并发布快照，不重复实现 `+8`、夹取或死亡判断；本切片未接入正式 UI、P 键、商店、下潜结构或 Godot 验证场景展示。
- T10.4 状态说明：`CombatResolver.ApplyDepthHeat` 使用 `CombatHeatRules.HeatOnDepthEnter` 和 `depth_enter_heat` 事件来源；`CombatRuntime` 快照新增 `Heat`、`HeatStage` 和 `IsHeatDeath`；Runtime 层间请求从热值 96 进入时会夹取到 100，并在快照中暴露 `Defeat`、`DeathThreshold` 和 `IsHeatDeath`。
- T10.4 剩余风险：`IsHeatDeath` 目前由 `Outcome == Defeat && HeatStage == DeathThreshold` 推导，足以支撑 F013 最小死亡提示，但 T10.5 仍需细化 F014 死亡选择所需的待处理状态或失败来源；Godot 验证场景还未展示热值。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `接入层间升温快照`。
- T10.5 改动文件：`core/combat/CombatState.cs`、`core/combat/CombatResolver.cs`、`game/combat/CombatRuntime.cs`、`tests/core/Program.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-5-death-handoff.json`。
- T10.5 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T10.5 手动检查：确认热值达到 100 和玩家生命归零都会由 Core 标记 `DeathReason` 和 `IsDeathPending`；普通出牌与结束回合在死亡入口后被拒绝；Runtime 只映射 Core 快照，不裁定死亡；本切片未实现 P 键复活、拒绝死亡、地心印记、克制回响、商店、下潜结构或正式 HUD。
- T10.5 状态说明：新增 `CombatDeathReason.None / PlayerHealthDepleted / HeatReachedMaximum`；`CombatState.IsDeathPending` 作为 F014 死亡选择接入点；`CombatRuntime` 快照新增 `DeathReason` 和 `IsDeathPending`，`IsHeatDeath` 改为基于 `DeathReason.HeatReachedMaximum`。
- T10.5 剩余风险：死亡入口仍沿用 `CombatOutcome.Defeat` / `CombatPhase.Complete` 表达战斗已停止，F014 需要在此基础上实现按 P 复活或拒绝死亡后的后续流程；Godot 验证场景还未展示死亡入口提示。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `细化死亡入口交接状态`。
- T10.6 改动文件：`game/combat/CombatRuntime.cs`、`game/combat/CombatValidationController.cs`、`tests/combat/CombatSceneSmokeValidation.cs`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-6-combat-heat-scene.json`。
- T10.6 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过；Godot 4.6.3 mono 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 并刷新 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`。
- T10.6 手动检查：确认验证场景显示热值、阶段、危险提示和死亡入口原因；层间升温、带 +4 区域热度的结束回合、冰之呼吸降热和热值 100 死亡提示都通过 Runtime/Core 刷新 UI；1920x1080 与 640x360 截图中热值、手牌和敌人信息未明显重叠。
- T10.6 状态说明：`CombatRuntime.EndTurn` 增加可选 `playerTurnHeatIncrease` 转发参数；`CombatValidationController` 新增热值信息带、层间升温按钮、带热度结束回合按钮和 smoke 辅助入口；`CombatSceneSmokeValidation` 覆盖热值初始显示、+8、冰之呼吸降热、中/高热提示、死亡入口提示和截图保存。
- T10.6 剩余风险：该场景仍是最小验证 UI，不是 F018 正式战斗 HUD；Godot MCP 未保留 smoke 控制台输出，但截图文件时间戳刷新到本轮运行，且截图保存发生在所有断言之后。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `展示热值验证场景`。
- T10.7 改动文件：`docs/features/F013-heat-survival-pressure.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`README.md`、`docs/tasks/M10-heat-survival-pressure.md`、`docs/tasks/logs/2026/06/2026-06-18-m10-t10-7-f013-closeout.json`。
- T10.7 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过；Godot 4.6.3 mono 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 的 T10.6 证据已记录；`git diff --check` 通过；任务日志 JSON 可解析。
- T10.7 手动检查：确认 F013 / O10 / M10 在功能文档、功能索引、Backlog、MVP 执行顺序和 README 中均标为 Done；当前推荐下一步已切换到 O11 / F014；遗留债务明确移交给 F014 / F016 / F018。
- T10.7 状态说明：F013 最小可验证切片已收口；后续不在 F013 中继续扩展 P 键、完整下潜或正式 HUD。
- T10.7 剩余风险：工作区仍有多项既有未提交改动，未自动 commit；Godot MCP 未保留 T10.6 smoke 退出后的控制台输出，但截图刷新和 smoke 断言顺序已作为证据记录。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `收口热值生存压力`。