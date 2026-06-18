# M09 / F012 卡牌战斗核心

## 里程碑目标

交付《地心回响》的首个可验证战斗核心切片：玩家能在一场普通战斗中抽牌、出牌、消耗行动点、获得护盾、施加冻结、结束回合，并通过 Core 判定胜利或失败。

第一阶段目标是规则链路和最小可运行接入，不追求正式战斗 UI、美术、音效或完整卡牌内容量。

## 当前状态

- 状态：已完成
- 已完成：F012 功能文档已收口为 Done；玩法事实、权威边界和首批卡牌范围已确认；T09.1 已建立纯 Core 初始化模型和最小验证测试；T09.2 已实现出牌命令、拒绝原因、基础卡牌效果和事件；T09.3 已实现回合推进、热岩虫敌人行动、护盾清除时机和胜负判定刷新；T09.4 已实现 Runtime 最小接入、请求转发和状态快照；T09.5 已新增最小战斗验证场景、手牌按钮、卡牌占位立绘、状态展示、拒绝反馈和场景冒烟入口；T09.6 已实现基础版拖拽出牌、非法释放反馈和点击兜底；T09.7 已同步文档和任务日志；T09 收口验证已通过 Godot 冒烟和截图目检。
- 剩余债务：当前战斗 UI 仍是 F012 最小验证场景，不是 F018 正式战斗 HUD；卡牌数据仍为 Core 代码内常量；热值规则、P 键、商店、事件、Boss 和结局由后续功能接入。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认目录演进以 `docs/04_PROJECT_STRUCTURE.md` 为准。
- 已确认 F012 不实现 F013 热值阶段惩罚、F014 P 键馈赠、商店、事件、Boss 或结局。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/features/F012-card-combat-core.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 新增战斗状态、牌堆、手牌、弃牌、行动点、卡牌效果、敌人状态、胜负判定。 |
| Runtime | 是 | 后续接入战斗开始、出牌请求、结束回合、敌人行动和状态分发。 |
| 输入 | 是 | 后续把“打出卡牌”“选择目标”“结束回合”转换为请求或命令。 |
| 场景 | 是 | 后续新增或接入最小战斗验证场景。 |
| UI / Presentation | 是 | 后续展示生命、护盾、行动点、手牌、敌人生命和意图；只发送请求。 |
| 资源 / 配置 | 否 | 首切片优先使用 Core 内稳定常量；暂不新增正式卡牌资源。 |
| 工具 / 文档 | 是 | 新增 Core 规则测试、验证记录和必要任务日志。 |

## 权威边界

```text
玩家输入 / UI 按钮
-> Runtime 或输入适配器生成战斗请求
-> Core 校验请求并裁定状态变化
-> Runtime 分发状态和事件
-> UI / 场景只展示结果与拒绝原因
```

- Core 裁定抽牌、出牌、行动点、伤害、护盾、冻结、敌人行动和胜负。
- Runtime 只调度流程和转发命令，不重复实现卡牌效果。
- UI、场景脚本、按钮和 HUD 不直接修改生命、护盾、行动点、牌堆、冻结或胜负。
- F013 接入前，冰系卡牌的降热效果只保留为事件或待接入记录，不在 F012 中实现热值规则。

## 任务切片

### T09.1 Core 战斗数据模型与初始化

目标：建立不依赖 Godot 的最小战斗状态和初始战斗创建流程。

范围：

- 创建 `core/` 与 `tests/core/` 中 F012 需要的最小文件。
- 定义 `CombatState`、玩家状态、敌人状态、牌堆区域、阶段、战斗结果。
- 定义首批 4 张初始卡牌的稳定 ID、费用、目标类型和效果标识。
- 支持玩家 60 最大生命、3 行动点、10 张初始牌组、初始抽 5 张。
- 使用可控随机或确定性洗牌入口，方便测试。

验收：

1. Given 初始战斗开始，When Core 创建战斗状态，Then 玩家拥有 60 最大生命值、3 行动点和 10 张初始牌组。
2. Given 初始战斗开始，When Core 抽起手牌，Then 手牌不超过 5 张，抽牌堆、手牌和弃牌堆总数保持一致。
3. Given Core 数据模型，When 编译测试工程，Then Core 不引用 Godot `Node`、`Control`、`Resource`、`PackedScene`、`AudioStream` 或 `Texture2D`。

验证：

- Core 初始化规则测试。
- 编译或最小测试命令。

### T09.2 出牌命令、拒绝原因与基础卡牌效果

目标：让 Core 能校验并结算首批 4 张卡牌。

范围：

- 定义 `CombatCommand` / 出牌请求、目标选择和 `CombatResult` / 拒绝原因。
- 实现卡牌在手牌中、行动点足够、目标合法、战斗未结束等校验。
- 实现冰刃、冰盾、冰之呼吸、水波流的 F012 范围效果。
- 支持卡牌结算后进入弃牌堆。
- 产出伤害、护盾、抽牌、冻结、行动点变化、待接入降热等事件。

验收：

1. Given 玩家手中有冰刃且行动点足够，When 对合法敌人打出冰刃，Then 行动点减少 1，敌人生命减少 6，冰刃进入弃牌堆。
2. Given 玩家手中有冰盾且行动点足够，When 打出冰盾，Then 玩家护盾增加 8，行动点减少 1。
3. Given 玩家手中有冰之呼吸，When 打出冰之呼吸，Then 行动点不减少，并抽 1 张牌。
4. Given 玩家手中有水波流且目标合法，When 打出水波流，Then 目标生命减少 4，并获得 1 层冻结。
5. Given 行动点不足或目标非法，When 尝试出牌，Then Core 拒绝命令，状态不改变，并返回明确拒绝原因。

验证：

- Core 出牌规则测试。
- 状态不变性测试或关键字段快照断言。

### T09.3 回合推进、敌人行动与胜负判定

目标：完成一场普通战斗的最小闭环。

范围：

- 实现玩家结束回合、弃手牌、敌人行动、下一玩家回合开始。
- 固定第一版护盾清除时机：玩家回合开始时清空上一回合护盾。
- 支持至少 1 种普通敌人，首版可使用热岩虫的 F012 范围行为。
- Core 给出敌人意图，UI 后续只显示。
- 实现所有敌人生命小于等于 0 时胜利，玩家生命小于等于 0 时失败占位。

验收：

1. Given 玩家结束回合，When 敌人行动结算完成，Then 进入下一玩家回合，行动点恢复为 3，并按规则抽牌。
2. Given 玩家有上一回合护盾，When 新玩家回合开始，Then 旧护盾按 F012 约定清空。
3. Given 所有敌人生命值小于等于 0，When 战斗状态刷新，Then Core 标记战斗胜利。
4. Given 玩家生命值小于等于 0，When 战斗状态刷新，Then Core 标记战斗失败或死亡流程待处理。

验证：

- Core 回合与胜负规则测试。
- 一场固定种子战斗的脚本化规则冒烟。

### T09.4 Runtime 最小接入

目标：把 Godot 侧请求接到 Core，但不做正式表现。

范围：

- 在 `game/runtime/` 或 `game/combat/` 中增加最小战斗运行时接入。
- 支持开始一场默认普通战斗。
- 支持出牌请求、结束回合请求和状态快照分发。
- 保证 Runtime 不重复实现卡牌效果或胜负规则。
- 保留 F013 / F014 后续接入点，但不实现对应规则。

验收：

1. Given Runtime 开始默认战斗，When 请求状态快照，Then 可读取玩家生命、护盾、行动点、手牌、敌人生命和敌人意图。
2. Given UI 或测试发出出牌请求，When Runtime 转发给 Core，Then 返回 Core 结算后的状态和事件。
3. Given Core 拒绝请求，When Runtime 收到结果，Then 拒绝原因可被 UI 显示，不被 Runtime 改写为另一套规则。

验证：

- Runtime 适配测试或最小脚本冒烟。
- Core 规则测试仍全部通过。

### T09.5 最小战斗场景与 UI 冒烟

目标：提供可手动验证的一场战斗入口，确认玩家能看到并请求 Core 战斗。

范围：

- 新增或接入最小战斗验证场景。
- 显示玩家生命、护盾、行动点、手牌按钮、敌人生命和敌人意图。
- 支持点击或确认方式请求打出卡牌、结束回合。
- 显示 Core 返回的拒绝反馈。
- 不制作正式战斗 HUD、低语、P 键表现、音效或动画，这些留给 F018。

验收：

1. Given 打开最小战斗场景，When 场景启动，Then 可见玩家状态、手牌和一个敌人。
2. Given 点击可用手牌，When 目标合法且行动点足够，Then UI 展示 Core 结算后的行动点、生命、护盾或冻结变化。
3. Given 行动点不足或目标非法，When 尝试出牌，Then UI 显示 Core 拒绝反馈。
4. Given 玩家结束回合，When 敌人行动完成，Then UI 刷新到下一玩家回合。

验证：

- Godot 打开项目并运行最小战斗场景。
- 人工检查 1920x1080 和 640x360 下手牌、行动点、敌人状态和反馈不重叠。

### T09.6 基础版拖拽打出

目标：把 T09.5 的点击式手牌验证 UI 升级为基础拖拽打出，让玩家能拖动手牌到敌人目标区域释放，并由 Runtime 转发给 Core 结算。

范围：

- 在现有最小战斗验证场景基础上实现，不接入主菜单或正式战斗流程。
- 可拆出 `CardView`、`EnemyView` 或等价 UI 组件，用于承载拖拽、回弹和目标命中检测。
- 支持玩家按住手牌拖动，卡牌跟随鼠标或触点移动。
- 支持拖到合法敌人目标区域释放后调用 `CombatRuntime.PlayCard(cardInstanceId, targetEnemyId)`。
- 支持无目标卡释放到出牌区域或保持点击打出兜底，具体以实现时最小可验证方案为准。
- Core 拒绝命令时，UI 显示拒绝原因并让卡牌回到手牌区域。
- Core 接受命令时，UI 按 Runtime 快照刷新手牌、行动点、敌人生命和反馈。
- 可保留点击打牌作为调试兜底，但拖拽路径必须可用。

边界：

- 不修改 Core 出牌规则、卡牌效果、行动点、伤害、冻结、敌人行动或胜负裁定。
- 不让 UI 根据拖拽结果直接扣血、扣行动点、移除手牌或判定胜负。
- UI 可以做行动点不足、目标缺失或可拖拽状态的视觉预览，但最终接受或拒绝必须来自 Core。
- 不追求《杀戮尖塔》级完整手感；扇形手牌、箭头曲线、动画队列、音效和正式 HUD 留给 F018。

验收：

1. Given 玩家手中有需要敌方目标的卡牌，When 将卡牌拖到敌人区域并释放，Then Runtime 调用 Core 出牌请求，UI 展示结算后的行动点、敌人生命、弃牌和事件反馈。
2. Given 玩家将卡牌拖到非目标区域释放，When Core 未收到合法出牌请求或返回拒绝，Then 卡牌回到手牌区域，并显示可理解反馈。
3. Given 玩家拖动无目标卡或自我目标卡，When 按实现约定释放到出牌区域或使用兜底点击，Then Runtime 仍通过 Core 结算，不由 UI 直接改状态。
4. Given Core 返回行动点不足、目标非法或战斗已结束，When UI 收到拒绝原因，Then 不改写规则结果，只显示拒绝反馈并恢复卡牌表现。
5. Given 1920x1080 和 640x360 视口，When 进行基础拖拽，Then 手牌、目标区域和反馈文本不发生明显重叠或不可操作。

验证：

- C# 构建通过。
- Core 规则测试仍全部通过，确认拖拽 UI 没有改变规则行为。
- Godot 最小战斗场景冒烟：启动、拖拽出牌、非法释放、结束回合。
- 人工检查 1920x1080 和 640x360 下拖拽路径、回弹、目标高亮或等价反馈可见。

### T09.7 收口、文档和交付记录

目标：把 F012 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F012、功能索引、Backlog 或执行顺序状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Godot 冒烟、人工检查和未验证项。
- 标记临时债务，例如卡牌数据仍为 Core 常量、战斗 UI 仍是最小验证版。

验收：

1. Given F012 切片完成，When 交付，Then 文档状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有临时实现，When 后续推进 F013 / F018，Then 能从交付记录知道接入点和债务。

验证：

- Markdown 路径与链接检查。
- `git diff --check`。
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

优先从 T09.1 开始。该切片只创建纯 Core 数据模型和初始化测试，不接 UI，不接场景，不实现热值、P 键、商店或 Boss。

建议交给实现者的任务提示：

```text
Task: T09.1 Core 战斗数据模型与初始化

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/04_PROJECT_STRUCTURE.md
- docs/features/F012-card-combat-core.md
- docs/tasks/M09-card-combat-core.md

Authority boundary:
- UI / 输入只请求。
- Core 裁定战斗初始化、牌堆、手牌、行动点和状态。
- Runtime 后续同步和分发。
- UI 后续展示，不修改规则状态。

Scope:
- Do: 创建最小 Core 战斗状态、卡牌定义、初始牌组和初始化测试。
- Do not: 接入 Godot 场景、正式 UI、热值阶段、P 键、商店、事件、Boss 或结局。

Validation:
- 运行最小 Core 测试或当前项目可用的等价 .NET 测试命令。
- 检查 Core 不引用 Godot 类型。

Handoff:
- 更新任务日志（若文件变更达到项目日志规则）。
- 报告改动文件、验证证据、阻塞和下一步 T09.2。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖初始化、出牌、拒绝原因、抽弃牌、冻结、敌人行动和胜负。
- Runtime：验证请求转发、状态快照和拒绝原因传递。
- Godot：运行最小战斗场景或后续正式战斗入口，覆盖点击或拖拽出牌路径。
- UI 手动：检查 1920x1080 和 640x360 下基础状态、手牌、敌人信息、拖拽路径和拒绝反馈不重叠。
- 回归：确认主菜单、暂停、配置、本地化、音频等基础设施未被破坏。

## 不允许顺手做的内容

- 不实现 F013 热值阶段惩罚、热值死亡选择或层间升温。
- 不实现 F014 P 键馈赠、地心印记、克制回响或 Boss 强化记录。
- 不实现商店、事件、奖励、下潜层级、Boss、结局或存档。
- 不制作正式卡牌美术、动画、音效或低语表现。
- 不新增生产依赖或外部服务。
- 不把规则写进 UI、场景脚本、按钮回调或音频反馈。
- 不在 T09.6 追求正式手牌扇形、曲线箭头、完整动画队列或音效手感。
- 不为 F015-F018 提前创建空目录。

## 完成记录

- T09.1 改动文件：`core/combat/CardCatalog.cs`、`core/combat/CombatState.cs`、`core/combat/CombatStarter.cs`、`tests/core/CoreEchoes.CoreTests.csproj`、`tests/core/Program.cs`、`CoreEchoes.csproj`。
- T09.1 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T09.1 手动检查：确认 Core 文件未引用 Godot 命名空间，主项目通过 `.csproj` 排除 `.godot` 临时生成代码和纯 .NET Core 测试 runner。
- T09.1 剩余风险：卡牌数据仍为 Core 代码内常量；本切片尚未实现出牌命令、基础卡牌效果、回合推进、Runtime 接入或战斗 UI。
- T09.2 改动文件：`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`core/combat/CombatState.cs`、`tests/core/Program.cs`。
- T09.2 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T09.2 手动检查：确认出牌、行动点、伤害、护盾、抽牌、冻结和拒绝原因仍由 Core 裁定；UI、Runtime 和场景未接入也未重复规则。
- T09.2 剩余风险：本切片尚未实现回合推进、敌人行动和胜负判定刷新；降热效果只以 `PendingHeatChange` 事件记录，等待 F013 热值系统接入。
- T09.3 改动文件：`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`tests/core/Program.cs`。
- T09.3 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T09.3 手动检查：确认结束回合、弃手牌、敌人攻击、下一玩家回合开始、护盾清除和胜负刷新仍由 Core 裁定；UI、Runtime 和场景未接入也未重复规则。
- T09.3 剩余风险：当前敌人 AI 是热岩虫固定单体攻击；弃牌重洗暂为确定性顺序回收；尚未接 Runtime、输入或可视化场景。
- T09.4 改动文件：`game/combat/CombatRuntime.cs`、`tests/core/CoreEchoes.CoreTests.csproj`、`tests/core/Program.cs`。
- T09.4 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build CoreEchoes.csproj` 通过。
- T09.4 手动检查：确认 Runtime 只转发出牌和结束回合请求，状态快照只映射 Core 状态，不重复实现卡牌效果、敌人行动或胜负规则。
- T09.4 剩余风险：Runtime 仍未挂到 Godot 场景、主菜单或可视化 UI；下一步 T09.5 才能通过场景手动验证。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `接入卡牌战斗最小运行时`。
- T09.5 改动文件：`game/combat/CombatValidationController.cs`、`scenes/combat_validation_scene.tscn`、`tests/combat/CombatSceneSmokeValidation.cs`、`tests/combat/combat_scene_smoke_validation.tscn`。
- T09.5 验证命令：`dotnet build CoreEchoes.csproj` 通过；`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`git diff --check` 未发现空白错误，仅提示既有 `CoreEchoes.csproj` CRLF/LF 归一化警告。
- T09.5 Godot 验证状态：`res://tests/combat/combat_scene_smoke_validation.tscn` 通过，Godot 输出 `[CombatSceneSmokeValidation] Passed.`，errors 为空；直接运行 `res://scenes/combat_validation_scene.tscn` 无脚本错误或资源错误；已查看 `screenshots/combat_validation_1920x1080.png` 和 `screenshots/combat_validation_640x360.png`，确认不再空屏，基础状态、手牌卡图、敌人状态和反馈可见。
- T09.5 手动检查：确认最小 UI 只调用 `CombatRuntime.StartDefaultCombat`、`PlayCard` 和 `EndTurn` 并展示快照/事件/拒绝原因，不在场景脚本内裁定伤害、行动点、抽弃牌、敌人行动或胜负。
- T09.5 剩余风险：验证场景尚未接入主菜单或开始游戏；UI 只是 F012 验证版，不是 F018 正式战斗 HUD；热值、P 键、低语、音效和动画仍未接入；640x360 下内容可见但较紧凑，正式战斗 UI 仍需 F018 重新设计。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `添加卡牌战斗最小验证场景`。
- T09.6 改动文件：`game/combat/CombatValidationController.cs`、`tests/combat/CombatSceneSmokeValidation.cs`。
- T09.6 验证命令：`dotnet build CoreEchoes.csproj` 通过；`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`git diff --check` 通过。
- T09.6 Godot 验证状态：未运行。当前环境未找到 `godot`、`godot4`、`godot.console`、`godot4.console` 或项目内 `tools/godot` 可执行文件，无法命令行运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- T09.6 手动检查：确认拖拽 UI 只调用 `CombatRuntime.PlayCard`，接受、拒绝、伤害、行动点、手牌刷新和胜负仍由 Core / Runtime 链路裁定；点击出牌保留为调试兜底；非法释放只显示取消反馈，不直接改状态。
- T09.6 剩余风险：基础拖拽路径尚未在 Godot 实际窗口中人工验证；拖拽手感、目标高亮、小屏布局和截图仍需补查。
- T09.7 改动文件：`docs/features/F012-card-combat-core.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M09-card-combat-core.md`、`docs/tasks/logs/2026/06/2026-06-18-f012-drag-play-closeout.json`。
- T09.7 验证命令：`git diff --check` 通过；文档路径和状态口径已人工检查。
- T09.7 状态说明：当时 F012 同步为 `In Progress` / `验证中`，未标记 Done；后续收口验证已在本记录追加。
- T09 收口验证改动文件：`tests/combat/CombatSceneSmokeValidation.cs`、`docs/features/F012-card-combat-core.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M09-card-combat-core.md`、`docs/tasks/README.md`、`README.md`、`docs/tasks/logs/2026/06/2026-06-18-f012-drag-play-closeout.json`。
- T09 收口验证命令：`dotnet build CoreEchoes.csproj` 通过；`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 通过；`git diff --check` 通过。
- T09 Godot 验证状态：Godot MCP 使用 `4.6.3.stable.mono.official.7d41c59c4` 运行最小战斗冒烟，日志输出 `[CombatSceneSmokeValidation] Passed.`，并保存 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`。
- T09 手动检查：已查看 1920x1080 和 640x360 截图，确认基础状态、手牌、敌人信息、反馈文本和结束回合按钮可见；自动冒烟覆盖拖拽成功、非法释放、点击兜底和结束回合。
- T09 状态说明：F012 / M09 / O09 已收口为 Done；下一步进入 O10 / F013 热值与生存压力。
- Git commit 状态和中文 commit 信息：未提交；如需提交，建议信息为 `实现卡牌拖拽出牌验证`。
