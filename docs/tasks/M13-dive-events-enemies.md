# M13 / F016 下潜结构、事件与敌人内容

## 里程碑目标

交付《地心回响》的第五段核心闭环：把已完成的战斗、热值、P 键、奖励和商店放进固定线性下潜流程，让一局可以按层推进，遇到普通战斗、事件、精英、商店和终局入口。

本里程碑优先完成 Core 规则、Runtime 请求和最小验证场景展示；最终 Boss、真结局试炼、结局展示、正式战斗 HUD、低语音画表现和复杂地图路线留给 F017 / F018 或调参阶段。

## 当前状态

- 状态：已完成
- 已完成：T13.1-T13.7 已完成；Core、Runtime、最小验证场景、Core 测试、Godot 冒烟、文档和任务日志均已收口。
- 缺口：最终 Boss、真结局试炼、结局展示和正式战斗 HUD 留给 F017 / F018。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F016 不实现 F017 的最终 Boss、真结局试炼、Boss 强化实战或结局展示。
- 已确认 F016 不制作 F018 的正式战斗 HUD、低语、音效、动画或正式美术表现。
- 已确认下潜层级、事件收益 / 代价、敌人行为、区域热度和终局路线判断必须由 Core / Runtime 链路裁定，UI 只发送意图和展示结果。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/features/F016-dive-events-enemies.md`
- `docs/tasks/M09-card-combat-core.md`
- `docs/tasks/M10-heat-survival-pressure.md`
- `docs/tasks/M11-p-key-mark-restraint.md`
- `docs/tasks/M12-shop-rewards-deck-growth.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 固定下潜状态、区域、遭遇表、事件选项、敌人定义、敌人特殊行为、区域热度和终局路线判断。 |
| Runtime | 是 | 转发开始一局、继续下潜、进入遭遇、事件选择、战斗结束接续和商店接续请求，并发布 Run 快照。 |
| 输入 | 是 | 复用确认、取消、鼠标选择和 `temptation` P 键意图；事件选项和继续下潜不新增复杂输入系统。 |
| 场景 | 是 | 扩展最小验证场景或新增 Run 验证场景，用于观察层数、区域、遭遇、事件和继续下潜。 |
| UI / Presentation | 是 | 第一版只做可验证的层级、区域、事件选项、敌人和反馈文本展示，不裁定规则。 |
| 资源 / 配置 | 是 | 首版可继续使用 Core 代码内固定表；后续若迁移敌人、事件或区域到资源，需要单独记录。 |
| 工具 / 文档 | 是 | 补充 Core 规则测试、Godot 冒烟、任务日志和收口文档。 |

## 权威边界

```text
UI / 验证场景选择继续下潜或事件选项
-> Runtime 转发 Run / Event / Encounter 请求
-> Core 校验当前层级、遭遇状态、事件条件、敌人行为和终局路线
-> Core 结算生命、热值、金币、牌组、印记、克制回响和遭遇完成状态
-> Runtime 发布只读 Run / Combat / Progression 快照
-> UI / 场景只展示层数、区域、遭遇、事件选项、敌人意图和反馈
```

- Core 裁定当前层、区域、遭遇类型、是否允许继续下潜、事件选项是否合法。
- Core 裁定事件中的生命、热值、金币、牌组、地心印记、克制回响和 Boss 回收记录变化。
- Core 裁定敌人生命、意图、攻击、加热、破盾、冻结延迟和手牌费用变化。
- Runtime 只保存流程上下文、转发请求和映射快照，不能重复实现层级表、事件收益、敌人特殊规则或路线判断。
- UI、按钮、场景脚本、音频和动画不能直接改写生命、热值、金币、牌组、地心印记、克制回响、敌人行为或终局路线。

## 推荐固定层级脚本

首版采用 9 层固定表，和 F016 功能文档保持一致，后续可在调参阶段扩到 10 层。

| 层 | 区域 | 遭遇 |
|---:|---|---|
| 1 | 浅层矿洞 | 普通战斗：热岩虫 |
| 2 | 浅层矿洞 | 普通战斗：矿洞蝠 |
| 3 | 浅层矿洞 | 事件：裂开的补给箱 |
| 4 | 赤热洞穴 | 普通战斗：裂石傀儡 |
| 5 | 赤热洞穴 | 商店 |
| 6 | 赤热洞穴 | 事件：被困的探险者 |
| 7 | 赤热洞穴 | 精英：黑冰守卫 |
| 8 | 地心核心 | 商店 |
| 9 | 地心核心 | 终局入口：Boss 或试炼 |

## 任务切片

### T13.1 Core 固定下潜流程模型

目标：建立 F016 所需的最小 Run 状态，让一局拥有层数、区域、遭遇类型、遭遇完成状态和终局路线判断。

范围：

- 增加纯 C# Run 状态、区域枚举、遭遇类型、固定 encounter script 和当前遭遇快照。
- 支持开始一局、读取当前层、完成当前遭遇、继续下潜和拒绝非法继续。
- 第一版固定 9 层，不做随机地图、路线分支或节点选择。
- 终局入口只产出路线判断结果：触碰过它进入 Boss，从未触碰它进入试炼；不实现 Boss 或试炼内容。

验收：

1. Given 新局开始，When Core 初始化 Run，Then 当前层为 1，区域为浅层矿洞，遭遇为热岩虫普通战斗。
2. Given 当前遭遇未完成，When 请求继续下潜，Then Core 拒绝，层数和遭遇不变。
3. Given 当前遭遇已完成，When 请求继续下潜，Then 层数递增，并按固定表进入下一遭遇。
4. Given 玩家抵达第 9 层，When 判断终局路线，Then 从未触碰它进入试炼，触碰过它进入 Boss。

验证：

- Core Run 初始化、固定层级推进、非法继续、遭遇完成和终局路线测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`

### T13.2 Run 与战斗 / 奖励 / 商店接续

目标：把 F012-F015 的战斗、奖励和商店能力接到下潜流程中，让遭遇完成后能进入下一层。

范围：

- 普通战斗 / 精英战开始时根据当前遭遇生成对应敌人组合。
- 战斗胜利后标记当前战斗遭遇完成，并进入奖励领取或商店接续状态。
- 商店层复用 F015 商店访问、购买、升级、删除、P 键馈赠和离店克制收益。
- 接入区域 / 层间热值压力：进入新层或开始新战斗时使用 F013 已有热值入口，不在 UI 中直接改热值。

验收：

1. Given 当前层是普通战斗，When Runtime 开始遭遇，Then 生成当前层指定敌人。
2. Given 战斗胜利，When Core / Runtime 结算接续，Then 当前遭遇标记完成，并能进入奖励或继续下潜流程。
3. Given 当前层是商店，When 玩家离店，Then 商店遭遇标记完成，并按 F014 / F015 规则处理克制回响或 P 键馈赠。
4. Given 玩家进入更深区域，When 应用区域热值压力，Then 热值变化由 Core 事件记录。

验证：

- Core / Runtime 战斗胜利接续、奖励接续、商店离店和层间热值测试。
- 现有 F012-F015 回归测试保持通过。

### T13.3 Core 事件规则：裂开的补给箱

目标：实现第一个事件，用它验证事件选项、条件校验、收益 / 代价和 P 键触碰链路。

范围：

- 小心打开：获得 20 金币，热值 +10。
- 用冰系卡冷却后打开：需要长期牌组至少 1 张冰系卡；获得 25 金币，热值 -5。
- 触碰它：获得 60 金币，地心印记 +1，并记录事件触碰来源。
- 非当前事件、重复选择已完成事件、条件不满足时必须拒绝且状态不变。

验收：

1. Given 当前遭遇是裂开的补给箱，When 选择小心打开，Then 金币 +20，热值 +10，事件完成。
2. Given 牌组有冰系卡，When 选择冷却后打开，Then 金币 +25，热值 -5，事件完成。
3. Given 牌组没有冰系卡，When 选择冷却后打开，Then Core 拒绝，金币、热值和事件状态不变。
4. Given 玩家选择触碰它，When Core 结算，Then 金币 +60，地心印记 +1，并记录 Boss 回收来源。

验证：

- Core 事件选项成功、条件拒绝、重复拒绝和 P 键触碰记录测试。

### T13.4 Core 事件规则：被困的探险者与沉默祭坛

目标：补齐剩余两个事件，让事件系统覆盖失血换克制、离开、暗黑卡、删除卡和升级暗黑卡。

范围：

- 被困的探险者：尝试挖掘失去 8 点生命并获得 1 点克制回响；离开无事发生；触碰它获得一张暗黑卡牌并地心印记 +1。
- 沉默祭坛：无视祭坛获得 1 点克制回响；献上一张卡牌删除目标卡并热值 -10；触碰它获得一张升级暗黑卡牌并地心印记 +2。
- 献卡必须校验目标卡牌实例存在，并遵守 F015 的最小牌组保护。
- 触碰它必须复用或兼容 F014 / F015 的印记、暗黑卡和 Boss 回收记录。

验收：

1. Given 当前事件是被困的探险者，When 选择尝试挖掘，Then 生命 -8，克制回响 +1，事件完成。
2. Given 当前事件是被困的探险者，When 选择离开，Then 关键资源不变，事件完成。
3. Given 当前事件是被困的探险者，When 选择触碰它，Then 长期牌组增加暗黑卡，地心印记 +1。
4. Given 当前事件是沉默祭坛，When 选择无视祭坛，Then 克制回响 +1，事件完成。
5. Given 当前事件是沉默祭坛且目标卡可删除，When 选择献卡，Then 目标卡删除，热值 -10。
6. Given 当前事件是沉默祭坛，When 选择触碰它，Then 长期牌组增加升级暗黑卡，地心印记 +2。

验证：

- Core 两个事件的合法选项、非法选项、牌组保护、暗黑卡加入和印记记录测试。

### T13.5 敌人内容扩展与精英规则

目标：补齐 4 种普通敌人和 1 个精英敌人的首版规则，让固定下潜流程中的战斗不是同一个占位敌人。

范围：

- 热岩虫：低生命值，攻击时小幅增加玩家热值。
- 矿洞蝠：攻击较弱，但会降低玩家护盾。
- 裂石傀儡：生命值较高；受到冻结后下一次行动延迟。
- 灰烬祭司：玩家热值较高时造成额外伤害；可产出低语提示事件，但不制作正式低语表现。
- 黑冰守卫：精英；每 2 回合使一张手牌本回合费用 +1；玩家有地心印记时攻击力提高。

验收：

1. Given 热岩虫行动，When 结算攻击，Then 玩家受到伤害或热值增加，并产出 Core 事件。
2. Given 矿洞蝠行动，When 玩家有护盾，Then 护盾被降低，规则由 Core 记录。
3. Given 裂石傀儡被冻结，When 下一次敌人行动结算，Then 其行动被延迟或跳过一次。
4. Given 灰烬祭司行动且玩家热值高，When 结算攻击，Then 额外伤害被 Core 裁定，并可产出低语提示事件。
5. Given 黑冰守卫进入第 2 个敌方行动轮，When 结算精英能力，Then 一张手牌本回合费用 +1。
6. Given 玩家有地心印记，When 黑冰守卫攻击，Then 攻击力提高；没有印记时不提高。

验证：

- Core 敌人生成、敌人意图、热值、破盾、冻结延迟、高热额外伤害、费用变化和印记强化测试。
- F012 出牌、冻结、结束回合和胜负测试保持通过。

### T13.6 Runtime、快照与最小 Run 验证场景

目标：把下潜流程、事件和敌人内容暴露到 Godot 侧，并提供可手动 / 冒烟验证的最小界面。

范围：

- Runtime 增加开始 Run、读取当前层、开始当前遭遇、选择事件选项、完成接续和继续下潜请求。
- Runtime 快照暴露层数、区域、当前遭遇、遭遇完成状态、终局路线、事件选项、拒绝原因和最近事件。
- 优先复用现有最小战斗验证场景；如界面拥挤，可新增 `tests/run/` 验证场景。
- UI 第一版只需要展示层数、区域、遭遇描述、事件选项、敌人名称 / 意图、继续下潜按钮和反馈文本。

验收：

1. Given 打开最小验证场景，When 初始化 Run，Then 能看到第 1 层、浅层矿洞和热岩虫遭遇。
2. Given 完成当前遭遇，When 点击继续下潜，Then UI 通过 Runtime 快照显示下一层和新遭遇。
3. Given 进入事件层，When 选择事件选项，Then UI 显示 Core 结算后的资源变化和事件完成状态。
4. Given 进入商店层，When 离店，Then UI 允许继续下潜，并显示印记 / 回响变化。
5. Given 1920x1080 和 640x360 视口，When 查看验证界面，Then 层级、区域、事件选项、敌人信息和反馈文本不明显重叠。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot 运行现有战斗冒烟或新增 Run 冒烟场景。
- 人工检查 1920x1080 和 640x360 下 Run 验证界面不明显重叠。

### T13.7 收口、文档和交付记录

目标：把 F016 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F016、功能索引、Backlog、执行顺序、README 和本任务文件状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Runtime 测试、Godot 冒烟、截图或人工检查结果。
- 明确遗留给 F017 / F018 的内容：最终 Boss、Boss 强化实战、真结局试炼、结局展示、正式战斗 HUD、正式低语音效和表现。

验收：

1. Given F016 切片完成，When 查看文档，Then F016 / O13 / M13 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有后续债务，When 推进 F017 / F018，Then 能从交付记录知道接入点和限制。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

T13.1-T13.7 已完成。下一步进入 O14 / F017 终局 Boss、真结局试炼与结局。

建议交给实现者的任务提示：

```text
Task: O13 / F016 下潜结构、事件与敌人内容 - T13.1 Core 固定下潜流程模型

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/features/F016-dive-events-enemies.md
- docs/tasks/MVP_EXECUTION_ORDER.md
- docs/tasks/M13-dive-events-enemies.md
- docs/tasks/M12-shop-rewards-deck-growth.md

Authority boundary:
- Core 裁定层级推进、区域、遭遇类型、遭遇完成状态和终局路线。
- Runtime 后续只转发下潜、事件和遭遇请求并发布快照。
- UI 后续只展示下潜状态、事件选项和遭遇结果，不修改规则状态。

Scope:
- Do: 实现 9 层固定 encounter script、当前层 / 区域 / 遭遇状态、完成遭遇、继续下潜和终局路线判断。
- Do not: 实现事件具体收益、完整敌人特殊行为、F017 Boss / 结局或 F018 正式 HUD。

Validation:
- 运行 tests/core 的最小规则测试。
- 运行主项目构建。
- 检查 Core 不引用 Godot 类型。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖固定层级推进、区域、遭遇状态、事件选项、敌人行为、区域热值、终局路线和非法请求状态不变。
- Runtime：验证 Run 请求转发、快照映射、事件 / 战斗 / 商店接续、拒绝原因和 Core 事件传递。
- Godot：运行最小战斗或 Run 验证场景，覆盖开始一局、继续下潜、事件选择、商店离店、精英层和终局入口展示。
- UI 手动：检查 1920x1080 和 640x360 下层级、区域、遭遇、事件选项、敌人信息、资源状态和反馈文本不重叠。
- 回归：确认 F012 出牌、拖拽、结束回合，F013 热值和死亡入口，F014 P 键确认、复活、商店馈赠和离店克制，F015 奖励、购买、升级、删除和暗黑卡加入未被破坏。

## 不允许顺手做的内容

- 不实现 F017 最终 Boss、Boss 强化实战、真结局试炼或结局展示。
- 不制作 F018 正式战斗 HUD、正式商店美术、低语、心跳音效、动画或正式美术表现。
- 不做随机地图、大型路线选择、复杂事件链、多个精英或超过 Jam 版范围的敌人池。
- 不新增生产依赖、外部服务、存档系统、联网功能或发布流程。
- 不把层级推进、事件收益、敌人行为、热值变化、金币、牌组变化、印记、回响或终局路线写进 UI、场景脚本、按钮回调或音频反馈。
- 不把事件正式文本本地化策略临时硬编码为最终事实；若要进入 CSV 或正式文本资源，先和 F018 文本策略对齐。

## 完成记录

- 当前已完成任务拆分和 T13.1-T13.7 实现。
- 改动文件：`core/combat/RunState.cs`、`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`core/combat/CombatStarter.cs`、`core/combat/CombatState.cs`、`core/combat/HeartTemptationState.cs`、`game/combat/CombatRuntime.cs`、`game/combat/CombatValidationController.cs`、`tests/core/Program.cs`、`tests/combat/CombatSceneSmokeValidation.cs`、`README.md`、`docs/02_BACKLOG.md`、`docs/06_FEATURE_DESIGN.md`、`docs/features/F016-dive-events-enemies.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/README.md`、`docs/tasks/M13-dive-events-enemies.md`、`docs/tasks/logs/2026/06/2026-06-20-m13-f016-dive-events-enemies.json`。
- 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build --no-restore CoreEchoes.csproj` 通过；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 并刷新 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`；`git diff --check` 通过。
- 手动检查：截图文件已生成；本轮图片查看工具因 Windows 沙箱助手启动失败无法打开截图目检，已在任务日志记录。Markdown 状态、路径和任务顺序已同步。
- 剩余风险：敌人数值为首版保守值，仍需调参；事件正式文本和本地化策略仍待 F018；Boss / 试炼 / 结局尚未实现。
- Git commit 状态和中文 commit 信息：准备提交；提交信息建议为 `完成下潜事件敌人内容`。
