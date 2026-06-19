# M12 / F015 商店、奖励与牌组成长

## 里程碑目标

交付《地心回响》的第四段核心闭环：战斗胜利后能获得金币和卡牌奖励，玩家可以在固定简化商店中购买普通卡、升级或删除牌组卡牌，并在离店时通过“触碰它”或“忍住不碰”形成地心印记 / 克制回响的长期成长差异。

本里程碑优先完成 Core 规则、Runtime 请求和最小验证场景展示；复杂随机卡池、正式商店美术、完整下潜结构、事件内容、Boss 回收战、正式战斗 HUD 和低语音画表现留给 F016 / F017 / F018 或调参阶段。

## 当前状态

- 状态：已完成
- 已完成：T12.1-T12.8 已完成；Core、Runtime、最小验证场景、Core 测试、Godot 冒烟、文档和任务日志均已收口。
- 缺口：正式下潜结构、正式事件和敌人内容留给 F016；Boss / 结局留给 F017；正式战斗 HUD、低语、音效和正式商店 UI 留给 F018。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已确认玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 已确认开发边界和任务日志规则以 `docs/03_DEV_WORKFLOW.md` 为准。
- 已确认 F015 不实现 F016 的 8-10 层完整下潜结构、3 个事件、普通敌人 / 精英内容。
- 已确认 F015 不实现 F017 的最终 Boss、真结局试炼或结局判定。
- 已确认 F015 不制作 F018 正式战斗 HUD、低语、音效、动画或正式美术表现。
- 已确认金币、奖励、牌组增删改、暗黑卡加入、地心印记和克制回响必须由 Core / Runtime 链路裁定，UI 只发送意图和展示结果。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/features/F012-card-combat-core.md`
- `docs/features/F013-heat-survival-pressure.md`
- `docs/features/F014-p-key-mark-restraint.md`
- `docs/features/F015-shop-rewards-deck-growth.md`
- `docs/tasks/M09-card-combat-core.md`
- `docs/tasks/M10-heat-survival-pressure.md`
- `docs/tasks/M11-p-key-mark-restraint.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 新增金币、战斗奖励、牌组长期状态、商店商品、购买、升级、删除、暗黑卡加入和回响卡池解锁。 |
| Runtime | 是 | 转发奖励选择、商店购买 / 升级 / 删除 / 离店 / P 键馈赠请求，并发布奖励、商店、金币和牌组快照。 |
| 输入 | 是 | 复用确认、取消、鼠标选择和 `temptation` P 键意图；不新增复杂输入系统。 |
| 场景 | 是 | 扩展最小验证场景或新增商店验证场景，用于观察奖励、购买、升级、删除和离店结果。 |
| UI / Presentation | 是 | 第一版只做可验证的简化奖励 / 商店面板、价格和反馈文本，不裁定规则。 |
| 资源 / 配置 | 是 | 首版可继续使用 Core 代码内常量；后续若迁移卡牌定义、价格或权重到资源，需要单独记录。 |
| 工具 / 文档 | 是 | 补充 Core 规则测试、Godot 冒烟、任务日志和收口文档。 |

## 权威边界

```text
UI / 验证场景选择奖励或商店动作
-> Runtime 转发奖励 / 商店请求
-> Core 校验金币、候选、牌组、升级 / 删除合法性和 P 键上下文
-> Core 结算金币、牌组、印记、回响、生命、热值和 Boss 记录
-> Runtime 发布只读奖励 / 商店 / 战斗快照
-> UI / 场景只展示商品、价格、候选、拒绝原因和结果反馈
```

- Core 裁定金币是否足够、奖励是否可选择、商店商品是否存在、卡牌是否可购买、升级或删除。
- Core 裁定离店时是否获得克制回响；UI 不能根据按钮状态自行加回响。
- 商店 P 键馈赠复用 F014 的商店访问和馈赠入口；F015 负责把暗黑卡馈赠真正接入牌组。
- Runtime 只保存流程上下文、转发请求和映射快照，不能重复实现价格、金币扣减、牌组变更或印记公式。
- UI、按钮、场景脚本、音频和动画不能直接改写金币、牌组、生命、热值、地心印记、克制回响或 Boss 回收记录。

## 任务切片

### T12.1 Core 金币、牌组与卡牌实例成长模型

目标：建立 F015 所需的最小长期成长状态，让战斗牌堆之外存在可被奖励和商店修改的牌组与金币。

范围：

- 在 Core 中增加金币、长期牌组和卡牌实例成长状态；具体落点可按最小改动选择独立 Run / Deck 状态，或短期挂在当前验证用状态上，但必须保持纯 C#、不引用 Godot 类型。
- 牌组实例需要能区分同名卡的多张副本，并记录是否已升级。
- 金币变化通过统一入口结算，避免购买、奖励和事件各写一套扣加规则。
- 保留 F012 战斗牌堆的抽牌 / 手牌 / 弃牌职责，不把商店直接写进 `CombatPiles` 的 UI 展示路径。
- 暗黑卡和回响卡先以稳定 CardId / 分类进入模型；首版卡牌效果可只覆盖已有可战斗卡，未接效果的卡牌不得被普通战斗误用到崩溃。

验收：

1. Given 新局或默认验证状态，When 初始化成长模型，Then 金币为首版默认值，牌组包含初始牌组卡牌实例。
2. Given 获得金币，When Core 结算，Then 金币增加并产出金币变化事件。
3. Given 支付金币，When 金币足够，Then 金币减少；When 金币不足，Then Core 拒绝且金币不变。
4. Given 牌组中有多张同名卡，When 查询实例，Then 能用实例 ID 区分目标卡。
5. Given Core 数据模型，When 编译测试工程，Then Core 仍不引用 Godot `Node`、`Control`、`Resource`、`PackedScene`、`AudioStream` 或 `Texture2D`。

验证：

- Core 金币、牌组初始化、金币增减和实例查询测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`

### T12.2 战斗胜利奖励生成与卡牌奖励选择

目标：让战斗胜利后能获得金币，并从 3 张卡牌奖励候选中选择 1 张加入牌组。

范围：

- 增加战斗奖励生成规则：普通战斗首版可使用固定金币或小范围稳定随机，测试需可复现。
- 奖励候选为 3 张普通卡；当克制回响达到 2 时，回响卡牌可以进入候选池。
- 支持选择一张奖励卡加入长期牌组，也支持跳过奖励；若暂不做跳过，需要在 F015 文档或本任务记录中说明。
- Core 校验只能选择当前奖励候选，不能用任意 CardId 注入牌组。
- 奖励选择完成后标记奖励已领取，防止重复领取同一奖励。

验收：

1. Given 战斗胜利，When Core 生成奖励，Then 产出金币和 3 张卡牌奖励候选。
2. Given 玩家选择奖励候选之一，When Core 结算，Then 该卡加入长期牌组，奖励标记为已领取。
3. Given 玩家选择不在候选中的卡牌，When Core 处理请求，Then 请求被拒绝，金币和牌组不变。
4. Given 克制回响小于 2，When 生成奖励候选，Then 回响卡牌不进入候选池。
5. Given 克制回响达到 2，When 生成后续奖励候选，Then 回响卡牌可以进入候选池。

验证：

- Core 战斗奖励生成、选择、非法选择、重复领取和回响卡池解锁测试。
- 现有 F012 / F013 / F014 战斗、热值和 P 键测试保持通过。

### T12.3 Core 商店访问、商品生成与购买规则

目标：建立固定简化商店：3 张普通卡、升级服务、删除服务和 P 键馈赠入口。

范围：

- 商店访问开始时生成或刷新 3 张普通卡商品，首版可使用固定候选或可复现随机。
- 普通卡基础价格首版按 F015 建议使用统一 30 金币；若实现时调整，必须同步记录。
- 支持购买商品：金币足够时扣金币并加入牌组，商品标记为已售出或从本次商店移除。
- 金币不足、商品不存在、重复购买已售商品必须被 Core 拒绝且状态不变。
- 商店访问生命周期继续复用 F014 的 `BeginShopVisit` / `LeaveShop` 思路，避免离店克制回响和商品状态脱节。

验收：

1. Given 开始商店访问，When Core 生成商店，Then 可读取 3 张普通卡商品、价格和购买状态。
2. Given 玩家金币足够，When 购买商店普通卡，Then 金币减少，卡牌加入长期牌组，商品不可重复购买。
3. Given 玩家金币不足，When 购买商店普通卡，Then Core 拒绝请求，金币、牌组和商品状态不变。
4. Given 玩家请求不存在的商品，When Core 处理，Then 请求被拒绝且状态不变。
5. Given 商店中触碰它，When 选择非暗黑卡馈赠，Then 商品购买状态不被 UI 或 Runtime 顺手改写。

验证：

- Core 商店生成、购买、金币不足、非法商品和重复购买测试。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`

### T12.4 Core 删除卡牌规则

目标：支持商店中支付金币删除一张长期牌组卡牌，并限制会破坏最小可玩牌组的删除。

范围：

- 删除价格首版按 F015 建议使用统一 40 金币；若实现时调整，必须同步记录。
- Core 校验目标卡牌实例存在于长期牌组，且不是当前战斗手牌里的临时副本。
- 删除后该实例从长期牌组移除，后续战斗不再进入战斗牌堆。
- 首版需要设置最小牌组张数保护，避免删到无法继续战斗；具体阈值可在实现时按当前初始牌组安全值固定并写入测试。
- 金币不足、目标不存在、低于最小牌组张数时必须拒绝且状态不变。

验收：

1. Given 玩家金币足够且牌组张数安全，When 删除目标卡牌，Then 金币减少，目标实例从长期牌组移除。
2. Given 玩家金币不足，When 删除目标卡牌，Then Core 拒绝请求，金币和牌组不变。
3. Given 目标卡牌实例不存在，When 请求删除，Then Core 拒绝请求。
4. Given 删除后会低于最小牌组张数，When 请求删除，Then Core 拒绝请求。

验证：

- Core 删除成功、金币不足、目标不存在和最小牌组保护测试。

### T12.5 Core 升级卡牌规则

目标：支持商店中支付金币升级一张长期牌组卡牌，并为后续效果增强保留清晰边界。

范围：

- 升级价格首版按 F015 建议使用统一 50 金币；若实现时调整，必须同步记录。
- Core 校验目标卡牌实例存在、尚未升级、金币足够。
- 首版升级优先实现为长期牌组实例上的升级标记，并在快照 / UI 中可见；若本轮未补每张卡升级效果，不改变战斗效果，避免临时造一套未设计数值。
- 若实现者决定在本轮加入具体升级效果，必须先更新 F015 功能文档和对应验收，再补 Core 测试。
- 已升级卡、金币不足或目标不存在时必须拒绝且状态不变。

验收：

1. Given 玩家金币足够且目标卡未升级，When 升级目标卡牌，Then 金币减少，目标实例标记为已升级。
2. Given 目标卡已升级，When 再次升级，Then Core 拒绝请求，金币和牌组不变。
3. Given 玩家金币不足，When 升级目标卡牌，Then Core 拒绝请求。
4. Given 后续战斗快照，When 查看已升级卡实例，Then UI 可识别升级标记；若本轮未做升级效果，战斗数值保持原规则。

验证：

- Core 升级成功、重复升级、金币不足、目标不存在和快照标记测试。
- 若加入升级效果，补充对应出牌效果回归测试。

### T12.6 商店 P 键暗黑卡馈赠与离店克制收益接入牌组

目标：把 F014 已有的商店 P 键规则入口接到 F015 的长期牌组，让暗黑卡馈赠不再只是占位记录。

范围：

- 商店中选择暗黑卡馈赠时，Core 将 1 张暗黑卡加入长期牌组，并保留 F014 的地心印记 +1、Boss 回收记录和暗黑卡记录。
- 商店中选择回复生命或清空热值时，继续复用 F014 结算，不应改变商店商品和购买状态。
- 离店且本次商店未触碰它时，Core 增加 1 点克制回响，并影响后续奖励 / 商店候选的回响卡池解锁。
- 已触碰它后离店不增加克制回响。
- 商店暗红按钮仍不可鼠标点击；验证 UI 只能发送 P 键意图或调试等价请求。

验收：

1. Given 玩家在商店选择暗黑卡馈赠，When Core 结算，Then 地心印记 +1，长期牌组增加 1 张暗黑卡，并记录 Boss 回收。
2. Given 玩家在商店选择回复生命，When Core 结算，Then 生命回复 25、地心印记 +1，长期牌组不因该馈赠变化。
3. Given 玩家在商店选择清空热值，When Core 结算，Then 热值为 0、地心印记 +1，长期牌组不因该馈赠变化。
4. Given 玩家离店且本次未触碰它，When Core 结算，Then 克制回响 +1。
5. Given 玩家离店前已触碰它，When Core 结算，Then 本次不增加克制回响。

验证：

- Core 商店暗黑卡加入、回复、清热、离店克制和回响卡池解锁联动测试。
- F014 P 键诱惑相关测试保持通过。

### T12.7 Runtime、快照与最小商店验证场景

目标：把奖励和商店规则暴露到 Godot 侧，并提供可手动 / 冒烟验证的最小界面。

范围：

- 在 Runtime 中增加奖励生成、奖励选择、开始商店、购买、升级、删除、商店 P 键馈赠和离店请求。
- Runtime 快照暴露金币、长期牌组摘要、奖励候选、商店商品、价格、升级 / 删除状态、拒绝原因和最近事件。
- 优先复用现有最小战斗验证场景；如界面拥挤，可新增 `tests/shop/` 验证场景或 `game/shop/` 最小验证节点。
- UI 第一版只需要能展示金币、奖励候选、商店商品、升级 / 删除目标、P 键馈赠结果和离店结果。
- UI 不直接增减金币、增删卡牌、写印记、加回响或记录 Boss 强化。

验收：

1. Given 打开最小验证场景，When 触发战斗胜利奖励，Then 能看到金币变化和 3 张奖励候选。
2. Given 选择奖励候选，When Runtime 返回结果，Then UI 显示牌组数量或目标卡加入反馈。
3. Given 进入商店，When 购买普通卡、升级卡或删除卡，Then UI 通过 Runtime 快照显示金币和牌组变化。
4. Given 商店中按 P 并选择馈赠，When Core 结算，Then UI 显示印记、生命 / 热值 / 暗黑卡变化。
5. Given 1920x1080 和 640x360 视口，When 查看验证界面，Then 奖励候选、金币、商店商品、手牌 / 状态反馈不明显重叠。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot 运行现有战斗冒烟或新增商店冒烟场景。
- 人工检查 1920x1080 和 640x360 下奖励 / 商店验证界面不明显重叠。

### T12.8 收口、文档和交付记录

目标：把 F015 的实现状态、验证证据和剩余债务记录清楚。

范围：

- 根据实际完成情况更新 F015、功能索引、Backlog、执行顺序、README 和本任务文件状态。
- 创建或更新 `docs/tasks/logs/YYYY/MM/*.json` 任务日志。
- 记录 Core 测试、Runtime 测试、Godot 冒烟、截图或人工检查结果。
- 明确遗留给 F016 / F017 / F018 的内容：完整下潜结构、正式事件、敌人内容、Boss 回收战、结局路线、正式商店 UI、低语音效和战斗 HUD。

验收：

1. Given F015 切片完成，When 查看文档，Then F015 / O12 / M12 状态与实际实现一致。
2. Given 验证已运行，When 查看任务日志或交付说明，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 仍有后续债务，When 推进 F016 / F017 / F018，Then 能从交付记录知道接入点和限制。

验证：

- Markdown 路径与链接检查。
- `git diff --check`
- 必要时复跑 Core 测试和 Godot 冒烟。

## 第一执行切片

T12.1-T12.8 已完成。下一步进入 O13 / F016 下潜结构、事件与敌人内容。

建议交给实现者的任务提示：

```text
Task: O13 / F016 下潜结构、事件与敌人内容

Read first:
- docs/README.md
- docs/01_GAME_DESIGN.md
- docs/03_DEV_WORKFLOW.md
- docs/features/F016-dive-events-enemies.md
- docs/tasks/MVP_EXECUTION_ORDER.md
- docs/tasks/M12-shop-rewards-deck-growth.md

Authority boundary:
- Core 裁定层级推进、事件收益 / 代价、敌人内容和奖励 / 商店接续。
- Runtime 只转发下潜、事件和遭遇请求并发布快照。
- UI 后续只展示下潜状态、事件选项和遭遇结果，不修改规则状态。

Scope:
- Do: 设计并实现 F016 的最小线性下潜、事件和敌人内容切片。
- Do not: 实现 F017 Boss / 结局或 F018 正式 HUD。

Validation:
- 运行 tests/core 的最小规则测试。
- 运行主项目构建。
- 检查 Core 不引用 Godot 类型。

Handoff:
- 更新任务日志（Core 规则变更必须记录）。
- 报告改动文件、验证证据、阻塞和下一步 T12.2。
```

## 验证总计划

- 文档：检查 Markdown 结构、路径和项目事实一致。
- Core：覆盖金币、长期牌组、奖励生成、奖励选择、购买、升级、删除、P 键暗黑卡加入、离店克制、回响卡池解锁和非法请求状态不变。
- Runtime：验证请求转发、奖励 / 商店快照、金币 / 牌组快照、拒绝原因和事件传递。
- Godot：运行最小战斗或商店验证场景，覆盖奖励、购买、升级、删除、P 键馈赠和离店。
- UI 手动：检查 1920x1080 和 640x360 下金币、候选、商品、牌组摘要、热值 / 印记 / 回响和反馈文本不重叠。
- 回归：确认 F012 出牌、拖拽、结束回合，F013 热值和死亡入口，F014 P 键确认、复活、商店馈赠和离店克制入口未被破坏。

## 不允许顺手做的内容

- 不实现 F016 完整下潜层级、事件内容、敌人内容、区域热度分布或精英战。
- 不实现 F017 最终 Boss、Boss 强化实战、真结局试炼或结局展示。
- 不制作 F018 正式战斗 HUD、正式商店美术、低语、心跳音效、动画或正式美术表现。
- 不新增生产依赖、外部服务、存档系统、联网功能或发布流程。
- 不把金币、奖励、牌组变化、商店交易、暗黑卡加入、印记、回响或 Boss 记录写进 UI、场景脚本、按钮回调或音频反馈。
- 不为 F016-F018 提前创建空目录。
- 不把尚未设计的升级后卡牌数值临时硬编码为正式事实；若要做真实升级效果，先更新 F015 规则与测试预期。

## 完成记录

- 当前已完成任务拆分和 T12.1-T12.8 实现。
- 改动文件：`core/combat/CardCatalog.cs`、`core/combat/CombatCommand.cs`、`core/combat/CombatResolver.cs`、`core/combat/CombatState.cs`、`core/combat/RunProgressionState.cs`、`game/combat/CombatRuntime.cs`、`game/combat/CombatValidationController.cs`、`tests/core/Program.cs`、`tests/combat/CombatSceneSmokeValidation.cs`、`docs/features/F015-shop-rewards-deck-growth.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M12-shop-rewards-deck-growth.md`、`README.md`、`docs/tasks/logs/2026/06/2026-06-19-m12-f015-shop-rewards-deck-growth.json`。
- 验证命令：`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过；`dotnet build --no-restore CoreEchoes.csproj` 通过；Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 并刷新 `screenshots/combat_validation_1920x1080.png` 与 `screenshots/combat_validation_640x360.png`；`git diff --check` 通过。
- 手动检查：已查看 1920x1080 与 640x360 截图，确认新增 Progression 面板、奖励 / 商店状态、敌我信息和手牌区域可见，未明显重叠；验证场景仍只调用 Runtime，不直接裁定金币、牌组、奖励、商店、印记或回响。
- 剩余风险：升级首版只记录标记，不改变战斗效果；奖励 / 商店候选使用确定性首版生成；长期成长状态仍挂在 `CombatState.Progression` 上，F016 完整 Run 流程落地时可提升为独立一局状态；正式商店 UI 和正式战斗 HUD 仍待 F018。
- Git commit 状态和中文 commit 信息：准备提交；提交信息为 `完成商店奖励牌组成长`。
