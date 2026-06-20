# M17 / F019 运行时调试控制台适配

## 里程碑目标

把当前已有的 `RuntimeConsole` 从基础命令壳升级为适配《地心回响》当前 Runtime / Battle HUD / 完整 Run 流程的开发期诊断工具。它应该能在不修改权威状态的前提下，查看当前战斗、下潜、P 键、商店、终局和最近事件，帮助 O17 导出前人工复核和后续开发定位问题。

## 当前状态

- 状态：Done
- 已有基础：`RuntimeConsole` 已作为 Autoload 存在，支持打开 / 关闭、基础命令和连续输入。
- 缺口：尚未接入项目 Runtime 快照、日志缓冲、事件查看、导出开关和控制台专属冒烟验证。
- 推荐执行时机：O17 导出前可作为可选调试增强；如果导出时间紧张，可以先做 T17.1-T17.3 的只读核心切片。

## 前置条件

- 已阅读 `README.md`、`project.godot`、`docs/README.md`。
- 已阅读 `docs/03_DEV_WORKFLOW.md`、`docs/05_DEBUG_CONSOLE_DESIGN.md` 和 `docs/features/F019-runtime-debug-console.md`。
- 已确认 F019 不新增或修改 Core 玩法规则。
- 已确认控制台首版不提供会改变状态的命令。
- 已确认正式导出默认不启用高频日志或敏感诊断输出。

## 输入文档和代码

- `docs/05_DEBUG_CONSOLE_DESIGN.md`
- `docs/features/F019-runtime-debug-console.md`
- `game/debug/RuntimeConsole.cs`
- `game/input/InputActions.cs`
- `game/combat/CombatRuntime.cs`
- `game/combat/RunFlowRuntime.cs`
- `ui/combat/BattleHud.cs`
- `game/combat/CombatValidationController.cs`
- `tests/input/InputSmokeValidation.cs`
- `tests/combat/BattleHudSmokeValidation.cs`
- `tests/combat/CombatSceneSmokeValidation.cs`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 否 | 不改 Core，不直接持有或修改 `CombatState`。 |
| Runtime | 是 | 增加只读诊断 provider、快照摘要和最近事件来源。 |
| 输入 | 是 | 保持 `console` 动作，处理控制台与 HUD / 暂停 / P 键确认的焦点边界。 |
| 场景 | 是 | 可能新增控制台冒烟验证场景，不改正式玩法场景结构。 |
| UI / Presentation | 是 | 优化控制台布局、命令历史、输出格式和错误反馈。 |
| 工具 / Debug | 是 | 新增命令、日志缓冲、事件查看和开发期启用策略。 |
| 配置 / 导出 | 是 | 明确正式导出默认禁用或隐藏控制台。 |
| 文档 | 是 | 更新 F019、任务索引、Backlog、执行顺序和收口记录。 |

## 权威边界

```text
控制台输入命令
-> RuntimeConsoleCommandRegistry 解析
-> 只读 DebugProvider 提供快照摘要 / 事件 / 日志
-> RuntimeConsole 打印文本
```

- 控制台可以读取 `CombatSnapshot`、`RunSnapshot`、`RunProgressionSnapshot`、`TemptationSnapshot`、`FinaleSnapshot`。
- 控制台不能调用 `PlayCard`、`EndTurn`、`TouchPKeyInShop`、`AdvanceTrialRound`、`CompleteCombatForValidation` 等会改变权威状态的方法。
- 控制台不能直接引用 `CombatState` 可变对象。
- 控制台日志不能包含真实密钥、证书、账号、平台凭据或用户私有路径。

## 任务切片

### T17.1 命令架构和只读 Provider

目标：把现有命令字典整理成可扩展的命令注册结构，并建立项目 Runtime 的只读诊断来源。

范围：

- 保留 `RuntimeConsole` Autoload 和当前 UI。
- 新增或整理命令注册、命令上下文、命令结果和参数错误格式。
- 定义只读 Debug Provider，能返回当前 provider 名称、场景 / Runtime 状态和可选 `CombatSnapshot`。
- `BattleHud` / `CombatValidationController` 通过显式注册把当前 Runtime 暴露给控制台。
- 无 provider 时所有项目命令返回空状态。

验收：

1. Given 无活跃 Runtime，When 执行 `status`，Then 输出场景和无 provider 状态。
2. Given Battle HUD 已注册 Runtime，When 执行 `status`，Then 输出活跃 provider 名称和当前快照可用状态。
3. Given 执行未知命令，When 命令解析失败，Then 输出可读错误并保持输入焦点。
4. Given 检查控制台代码，When 搜索 Runtime 调用，Then 不存在会改变权威状态的方法调用。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- 新增控制台命令解析或 Godot 冒烟验证。

### T17.2 战斗、Run、P 键和终局只读命令

目标：实现 F019 的核心项目适配命令，让控制台能读懂当前游戏状态。

范围：

- `combat`：回合、阶段、结果、热值、玩家生命 / 护盾 / AP、牌堆、敌人意图。
- `player`：玩家生命、护盾、行动点、死亡入口。
- `cards`：手牌、抽牌堆、弃牌堆、可选手牌列表。
- `enemies`：敌人生命、护盾、冻结、意图。
- `run`：层数、区域、遭遇类型、遭遇 ID、完成状态、终局路线。
- `reward` / `shop`：金币、牌组数量、奖励候选、商店商品和购买状态。
- `pkey`：触碰次数、印记、回响、确认上下文、死亡复活、Boss 回收记录。
- `finale`：Boss / 试炼 / 结局状态。

验收：

1. Given 当前处于战斗，When 执行 `combat`，Then 输出当前战斗摘要。
2. Given 当前处于商店，When 执行 `shop`，Then 输出金币、商店激活状态和商品摘要。
3. Given 玩家触碰过 P 键，When 执行 `pkey`，Then 输出印记、回响和 Boss 回收摘要。
4. Given 当前进入终局，When 执行 `finale`，Then 输出路线、Boss / 试炼和结局信息。

验证：

- 控制台冒烟覆盖空 provider 和 Battle HUD provider。
- Godot 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`。
- 必要时运行完整 Run 冒烟确认不同阶段命令输出。

### T17.3 事件与日志缓冲

目标：增加固定容量日志和最近事件查看，支撑定位 Runtime 请求、Core 事件和 UI 拒绝反馈。

范围：

- 新增固定容量日志缓冲，默认 200 条。
- 日志级别支持 `trace`、`info`、`warn`、`error`，`trace` 默认关闭。
- Runtime 结果事件写入事件缓冲，只记录类型、来源、目标、数值和摘要。
- `events [count]` 显示最近事件。
- `logs [level] [count]` 显示最近日志。
- 控制台命令执行、未知命令、provider 注册 / 取消注册写入日志。

验收：

1. Given 控制台执行命令，When 查看 `logs`，Then 能看到最近命令记录。
2. Given Core / Runtime 返回事件，When 查看 `events`，Then 能看到最近事件摘要。
3. Given 日志超过容量，When 继续写入，Then 丢弃最旧记录且不增长无限内存。
4. Given 执行 `logs warn 20`，When 存在 info / warn / error 日志，Then 只显示 warn 和 error，最多 20 条。

验证：

- 命令解析 / 日志缓冲单测或 Godot 冒烟。
- `dotnet build --no-restore CoreEchoes.csproj`

### T17.4 控制台 UI、焦点和分辨率适配

目标：让控制台在实际运行中更顺手，并且不破坏 Battle HUD、暂停流程和 P 键确认输入。

范围：

- 命令历史：上 / 下方向键切换历史，不跨会话保存。
- 输入焦点：打开时抓取，关闭时释放，连续回车不丢焦点。
- 输出滚动：新输出自动滚动到底部。
- 640x360 下适配面板尺寸、字号或边距。
- Esc / cancel 和 console 输入动作关闭逻辑稳定。
- 控制台打开时吞掉文本输入；关闭后不吞 HUD 输入。

验收：

1. Given 控制台打开，When 连续输入多条命令，Then 不需要重新点击输入框。
2. Given 已输入历史命令，When 按上 / 下方向键，Then 能在历史命令中切换。
3. Given 控制台关闭，When 玩家按 P、暂停或点击 HUD 按钮，Then 仍走原有流程。
4. Given 三档目标分辨率，When 打开控制台，Then 输入行可见且主要输出不溢出屏幕。

验证：

- 控制台冒烟场景。
- Battle HUD 冒烟。
- 分辨率截图或人工目检。

### T17.5 导出开关和安全检查

目标：确保控制台不会在正式导出中默认暴露高频日志、敏感内容或可误用入口。

范围：

- 增加开发期启用判断，正式导出默认不打开或显示禁用状态。
- 固定 `AllowMutatingCommands = false`，首版不提供配置入口。
- 日志和事件输出过滤敏感路径、密钥、证书、账号和平台凭据。
- 若实现诊断导出，只写 `user://`，并默认不提交导出文件。
- 复查 `export_presets.cfg` 和控制台输出不包含敏感字段。

验收：

1. Given 正式导出未开启开发诊断，When 按 console 输入动作，Then 控制台不打开或显示禁用状态。
2. Given 日志中包含疑似敏感字段，When 控制台输出或导出，Then 敏感内容被过滤或拒绝。
3. Given 检查控制台命令列表，When 执行 `help`，Then 不存在可改状态命令。

验证：

- 静态检查命令列表和敏感字段过滤。
- 导出前手动检查 `project.godot` / `export_presets.cfg`。

### T17.6 验证、文档和收口

目标：完成 F019 文档、任务状态和验证记录，给 O17 导出前复核留下清楚入口。

范围：

- 更新 `docs/features/F019-runtime-debug-console.md` 状态。
- 更新 `docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/README.md` 和 `docs/tasks/MVP_EXECUTION_ORDER.md`。
- 如代码、场景或配置已改，按风险创建任务日志。
- 记录验证命令、截图 / 手动检查和剩余风险。
- 如果形成完整切片，按项目约定创建中文本地 commit，不 push。

验收：

1. Given F019 实现完成，When 查看文档，Then 功能索引、任务索引和 Backlog 状态一致。
2. Given 验证已运行，When 查看交付记录，Then 能看到命令、结果、阻塞和剩余风险。
3. Given 后续协作者接手，When 阅读 M17，Then 能知道下一步该跑哪些验证、不能改哪些边界。

验证：

- Markdown 路径和链接检查。
- `git diff --check`
- `dotnet build --no-restore CoreEchoes.csproj`
- 控制台冒烟、输入冒烟、Battle HUD 冒烟和完整 Run 冒烟。

## 最小可交付顺序

如果时间紧张，按这个顺序裁剪：

1. 必做：T17.1 命令架构和只读 Provider。
2. 必做：T17.2 的 `status`、`combat`、`run`、`pkey`、`finale` 五个命令。
3. 建议：T17.3 的事件 / 日志缓冲。
4. 建议：T17.4 的命令历史和 640x360 适配。
5. 可延后：T17.5 的诊断文件导出；正式导出禁用策略不能延后。

## 不允许顺手做的内容

- 不新增或修改卡牌、敌人、事件、Boss、试炼、结局、金币、热值、P 键规则。
- 不通过控制台实现作弊、跳层、杀敌、加钱、回血或直接通关。
- 不把验证专用快速通关入口暴露给正式控制台命令。
- 不引入新第三方库。
- 不提交 Godot 缓存、截图、导出包、诊断导出文件或敏感配置。

## 完成记录

已完成 F019 首版实现和验证：

- 完成 T17.1：新增只读 `IRuntimeDebugProvider` / `CombatRuntimeDebugProvider`，Battle HUD 和 CombatValidationController 显式注册 / 取消注册当前 Runtime 快照来源。
- 完成 T17.2：实现 `status`、`combat`、`player`、`cards`、`enemies`、`run`、`reward`、`shop`、`pkey`、`finale` 只读命令。
- 完成 T17.3：新增固定容量日志 / 事件缓冲，支持 `events [count]` 和 `logs [level] [count]`。
- 完成 T17.4：支持命令历史、打开 / 关闭焦点处理、连续输入、自动滚动和 640x360 面板尺寸 / 字号适配。
- 完成 T17.5：正式导出默认禁用控制台，`trace` 默认关闭，首版固定不提供可改状态命令；敏感关键词输出会过滤。
- 完成 T17.6：新增 `res://tests/debug/runtime_console_smoke_validation.tscn`，同步功能索引、Backlog、任务索引、执行顺序和任务日志。

验证记录：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`：通过，输出 `[CoreTests] Passed.`
- `dotnet build --no-restore CoreEchoes.csproj`：通过，0 warning / 0 error。
- Godot MCP 运行 `res://tests/input/input_smoke_validation.tscn`：通过，输出 `[InputSmokeValidation] Passed. requests=20`。
- Godot MCP 运行 `res://tests/debug/runtime_console_smoke_validation.tscn`：通过，`screenshots/runtime_console_smoke_result.txt = PASSED`。
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`：通过，`screenshots/battle_hud_smoke_result.txt = PASSED`。
- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn`：通过，`screenshots/run_flow_smoke_result.txt = PASSED`。

剩余风险：

- 未在正式 Windows 导出包中实测禁用表现；该检查属于下一步 O17 导出冒烟。
- 日志文件导出、隐藏诊断开关和纯 C# 命令解析单测未进入首版。

建议提交信息：

```text
完成运行时调试控制台适配
```
