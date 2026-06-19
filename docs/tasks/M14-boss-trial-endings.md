# M14 / F017 终局 Boss、真结局试炼与结局

## 里程碑目标

交付《地心回响》的终局闭环：抵达地心核心后，Core 根据本局是否触碰过它进入地心之影 Boss 或地心回响试炼，并由 Core 裁定 Boss 强化、试炼结果和 3 个结局。

本里程碑优先完成 Core 规则、Runtime 快照和最小验证场景展示；正式战斗 HUD、低语音画表现、结局长演出和最终调参留给 F018 或收尾阶段。

## 当前状态

- 状态：已完成
- 已完成：T14.1-T14.6 已完成；Core、Runtime、最小验证场景、Core 测试、Godot 冒烟、文档和任务日志均已收口。
- 缺口：正式战斗 HUD、低语反馈、终局音画演出、Boss 数值和试炼节奏调参留给 F018 / O16。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F017 的终局路线、Boss 强化、试炼和结局判定必须由 Core 裁定。
- 已确认 F017 不制作 F018 的正式第一人称战斗 HUD、正式低语音效、动画或最终美术表现。
- 已确认真结局试炼中按 P 的首版规则：允许玩家按下，但 Core 会让试炼失败并进入残缺真相结局。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/06_FEATURE_DESIGN.md`
- `docs/features/F014-p-key-mark-restraint.md`
- `docs/features/F016-dive-events-enemies.md`
- `docs/features/F017-boss-trial-endings.md`
- `docs/tasks/M13-dive-events-enemies.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 终局路线、Boss 状态、印记强化、暗黑卡回收、地心回生、试炼回合和结局判定。 |
| Runtime | 是 | 转发进入终局、开始 Boss、推进试炼、试炼中 P 键和结局确认请求，并发布终局快照。 |
| 输入 | 是 | 复用出牌、结束回合、拒绝死亡和 `temptation` P 键意图；结局确认只做导航意图。 |
| 场景 | 是 | 扩展最小验证场景展示 Boss / 试炼 / 结局状态，不做正式演出。 |
| UI / Presentation | 是 | 第一版只展示终局路线、Boss 能力摘要、试炼回合和结局文本占位，不裁定规则。 |
| 资源 / 配置 | 是 | 首版可使用 Core 常量和占位文案；正式本地化和音画表现留给 F018。 |
| 工具 / 文档 | 是 | 补充 Core 规则测试、Runtime 测试、Godot 冒烟、任务日志和收口文档。 |

## 权威边界

```text
UI / 验证场景请求进入地心核心、结束回合或按 P
-> Runtime 转发终局请求
-> Core 校验本局触碰记录、印记、暗黑卡、死亡复活和试炼状态
-> Core 结算 Boss 强化、热值压力、试炼回合、胜负和结局
-> Runtime 发布只读 Combat / Finale / Ending 快照
-> UI / 场景只展示路线、Boss 能力、低语占位、试炼进度和结局结果
```

- Core 裁定玩家进入 Boss 还是试炼。
- Core 裁定 Boss 最大生命、意图、印记强化、地心回生和暗黑卡回收能力。
- Core 裁定试炼回合、每回合升温、试炼中按 P 的失败结果和结局。
- Runtime 只保存当前状态、转发请求和映射快照，不重复实现 Boss / 试炼 / 结局规则。
- UI、按钮、场景脚本、音频和动画不能直接改写 Boss 强化、死亡、胜利、试炼或结局。

## 任务切片

### T14.1 Core 终局路线与结局模型

目标：建立 F017 所需的最小终局状态，让 Core 能明确表示 Boss 路线、试炼路线和结局结果。

范围：

- 增加纯 C# 终局状态、终局阶段、Boss / 试炼 / 结局枚举或记录。
- 抵达 `FinaleEntrance` 后，触碰过它进入 Boss，从未触碰它进入试炼。
- 死亡并拒绝触碰它时，Core 产出死亡结局。
- 首版不做 Boss 数值结算或试炼回合，只建立状态和可测试事件。

验收：

1. Given 当前层是终局入口且本局从未触碰它，When Core 进入终局，Then 选择地心回响试炼路线。
2. Given 当前层是终局入口且本局触碰过它，When Core 进入终局，Then 选择地心之影 Boss 路线。
3. Given 玩家死亡并拒绝触碰它，When Core 刷新结局，Then 进入死亡结局。
4. Given 当前层不是终局入口，When 请求进入终局，Then Core 拒绝且状态不变。

验证：

- Core 终局路线、非法入口和死亡结局测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`

### T14.2 Core Boss 生成与印记强化

目标：根据本局地心印记和回收记录生成地心之影首版 Boss。

范围：

- Boss 基础生命 120，战斗开始热值 40。
- 1 层印记：Boss 最大生命 +20。
- 2 层印记：玩家回合开始额外热值 +3。
- 3 层印记：Boss 获得高伤害单体攻击。
- 6+ 层印记：记录第二阶段或持续升温能力。
- 第一版可用结构化能力列表表达强化，避免把表现写进场景脚本。

验收：

1. Given 玩家有 1 层印记，When Boss 生成，Then Boss 最大生命为 140。
2. Given 玩家有 3 层印记，When Boss 生成，Then Boss 能力包含高伤害单体攻击。
3. Given 玩家有 6 层印记，When Boss 生成，Then Boss 能力包含第二阶段持续升温。
4. Given Boss 路线开始，When 战斗状态创建，Then 玩家热值为 40。

验证：

- Core Boss 生成、生命强化、能力列表和起始热值测试。

### T14.3 Core 暗黑卡回收与地心回生

目标：让 Boss 读取玩家获得过的暗黑卡和死亡复活记录，形成可验证的主题回收。

范围：

- 死亡复活记录给予 Boss 地心回生。
- 地心回生：Boss 第一次被击败时恢复 50% 最大生命，并继续战斗。
- 地心之爪或等价暗黑卡记录给予高伤害攻击。
- 黑血回流给予热值回血能力。
- 借来的寒冷给予清除冻结能力。
- 回响交易给予额外行动能力。
- 第一版至少实现地心回生和借来的寒冷清除冻结；其余能力可先作为结构化标记和事件。

验收：

1. Given 玩家曾通过它复活，When Boss 生成，Then Boss 能力包含地心回生。
2. Given Boss 拥有地心回生，When Boss 第一次死亡，Then Boss 回复 50% 最大生命且战斗继续。
3. Given Boss 拥有借来的寒冷回收能力且被冻结，When Boss 行动或回合开始，Then Boss 清除自身冻结。
4. Given 玩家获得过暗黑卡，When Boss 生成，Then Boss 能力列表包含对应回收能力。

验证：

- Core Boss 复活、暗黑卡回收记录和冻结清除测试。

### T14.4 Core 真结局试炼

目标：实现 5 回合地心回响试炼，让无印记路线拥有可完成或失败的规则闭环。

范围：

- 试炼没有 Boss。
- 每回合开始热值 +12。
- 坚持 5 回合且未触碰它进入真结局。
- 试炼中按 P 进入残缺真相结局。
- 死亡后拒绝触碰它进入死亡结局。
- 克制回响 4+ 的死亡保护如果当前状态已有足够入口，可作为首版一次性保护；若接入过重，记录为调参阶段债务。

验收：

1. Given 试炼开始，When 推进 1 回合，Then 热值 +12 且试炼回合数递增。
2. Given 玩家坚持 5 回合且未触碰它，When 试炼结算，Then 进入真结局。
3. Given 玩家在试炼中按 P，When Core 处理，Then 进入残缺真相结局。
4. Given 玩家在试炼中死亡并拒绝触碰它，When Core 刷新结局，Then 进入死亡结局。

验证：

- Core 试炼热值、回合推进、P 键失败、真结局和死亡结局测试。

### T14.5 Runtime、快照与最小终局验证场景

目标：把终局路线、Boss、试炼和结局状态暴露到 Godot 侧，并提供可冒烟验证的最小界面。

范围：

- Runtime 增加进入终局、推进试炼、试炼中 P 键、Boss 状态读取和结局读取请求。
- 快照暴露终局阶段、路线、Boss 能力摘要、试炼回合、试炼剩余回合和结局类型。
- 扩展现有最小战斗验证场景或新增终局验证区，展示 Boss / 试炼 / 结局状态。
- UI 第一版只展示状态和按钮，不做正式 HUD、低语音效或结局演出。

验收：

1. Given 最小验证场景抵达终局入口，When 从未触碰它，Then Runtime 快照显示试炼路线。
2. Given 最小验证场景抵达终局入口，When 已触碰它，Then Runtime 快照显示 Boss 路线和 Boss 能力摘要。
3. Given 试炼路线，When 推进 5 回合，Then Runtime 快照显示真结局。
4. Given Boss 路线，When 通过验证入口击败 Boss，Then Runtime 快照显示残缺真相结局。
5. Given 1920x1080 和 640x360 视口，When 查看验证界面，Then 终局状态文本和按钮不明显重叠。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 或新增终局冒烟场景。

### T14.6 收口、文档和交付记录

目标：把 F017 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F017、功能索引、Backlog、执行顺序、README 和本任务文件状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Runtime 测试、Godot 冒烟、截图或人工检查结果。
- 明确遗留给 F018 / O16 的内容：正式战斗 HUD、终局低语、音效、结局演出、数值调参和通关测试。

验收：

1. Given F017 切片完成，When 查看文档，Then F017 / O14 / M14 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有后续债务，When 推进 F018 / O16，Then 能从交付记录知道接入点和限制。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

T14.1-T14.6 已完成。下一步进入 O15 / F018 战斗 UI、低语反馈与表现。

建议交给实现者的任务提示：

```text
Task: O15 / F018 战斗 UI、低语反馈与表现 - 首个正式 HUD 切片

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/features/F018-battle-ui-whisper-feedback.md
- docs/tasks/MVP_EXECUTION_ORDER.md
- docs/tasks/M14-boss-trial-endings.md
- game/combat/CombatRuntime.cs
- game/combat/CombatValidationController.cs

Authority boundary:
- Core / Runtime 已提供 Combat、Temptation、Run、Finale 快照。
- UI 只展示生命、热值、行动点、手牌、敌人意图、P 键、印记、回响、Boss / 试炼 / 结局状态并发送请求。
- UI 不裁定卡牌、热值、P 键馈赠、Boss 强化、试炼或结局。

Scope:
- Do: 建立第一人称战斗 HUD 的状态展示和请求链路。
- Do not: 改写 F017 终局规则或新增复杂演出系统。

Validation:
- 运行 Core 测试、主项目构建和战斗 / UI 冒烟场景。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖终局路线、Boss 强化、暗黑卡回收、Boss 复活、试炼回合、试炼中 P 键、死亡结局、残缺真相结局和真结局。
- Runtime：验证终局请求转发、快照映射、拒绝原因和 Core 事件传递。
- Godot：运行最小战斗 / 终局验证场景，覆盖 Boss 路线、试炼路线和结局展示。
- UI 手动：检查 1920x1080 和 640x360 下终局验证信息不重叠。
- 回归：确认 F012 出牌和胜负、F013 热值和死亡入口、F014 P 键和复活、F015 商店 / 奖励、F016 下潜 / 事件 / 敌人未被破坏。

## 不允许顺手做的内容

- 不制作 F018 正式战斗 HUD、正式商店美术、低语、心跳音效、动画或正式美术表现。
- 不做多个 Boss、复杂多阶段演出、第四个完整坏结局或长剧情演出。
- 不做随机地图、大型路线选择、复杂事件链、更多敌人或超过 Jam 版范围的内容池。
- 不新增生产依赖、外部服务、存档系统、联网功能或发布流程。
- 不把终局路线、Boss 强化、试炼回合、死亡、胜利或结局写进 UI、场景脚本、按钮回调或音频反馈。

## 完成记录

- 当前已完成任务拆分和 T14.1-T14.6 实现。
- 改动文件：`core/combat/FinaleState.cs`、`core/combat/CombatState.cs`、`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`core/combat/CombatStarter.cs`、`core/combat/RunState.cs`、`game/combat/CombatRuntime.cs`、`game/combat/CombatValidationController.cs`、`tests/core/Program.cs`、`tests/combat/CombatSceneSmokeValidation.cs`、`README.md`、`docs/02_BACKLOG.md`、`docs/06_FEATURE_DESIGN.md`、`docs/features/F017-boss-trial-endings.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/README.md`、`docs/tasks/M14-boss-trial-endings.md`、`docs/tasks/logs/2026/06/2026-06-20-m14-f017-boss-trial-endings.json`。
- 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build --no-restore CoreEchoes.csproj` 通过；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 并刷新 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`。
- 手动检查：已目检刷新后的 1920x1080 与 640x360 截图；终局验证信息可见。敌人标题和 Boss 图仍沿用占位热岩虫资源，留给 F018 正式 HUD / 资源表现。
- 剩余风险：Boss 数值、Boss 特殊技能节奏、试炼热值节奏、结局文本本地化和正式表现仍需 F018 / O16 收口。
- Git commit 状态和中文 commit 信息：准备提交；提交信息建议为 `完成终局Boss试炼结局`。
