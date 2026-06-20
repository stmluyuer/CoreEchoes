# F019 运行时调试控制台适配

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：O17 导出前调试、人工复核和后续开发辅助
- 主要层：Runtime、输入、UI、工具、配置、测试、文档
- 权威风险：Medium。控制台会读取并展示权威 Runtime 快照，后续若加入可改状态命令会有绕过规则风险；F019 首版只允许只读诊断和开发期日志。
- 源文档：[../05_DEBUG_CONSOLE_DESIGN.md](../05_DEBUG_CONSOLE_DESIGN.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[F018-battle-ui-whisper-feedback.md](./F018-battle-ui-whisper-feedback.md)

## 当前状态

仓库当前已有 `game/debug/RuntimeConsole.cs`，并通过 `project.godot` 注册为 Autoload。F019 已完成首版项目适配，具备：

- `console` 输入动作切换显示，`cancel` / `exit` 可关闭，打开时抓取输入焦点。
- `CanvasLayer` 终端风格 UI，按视口尺寸适配 640x360 等小窗口。
- `help`、`clear`、`echo`、`version`、`exit` 基础命令。
- `status`、`combat`、`player`、`cards`、`enemies`、`run`、`reward`、`shop`、`pkey`、`finale` 项目只读诊断命令。
- 固定容量日志缓冲、事件缓冲、`events [count]`、`logs [level] [count]` 和命令历史。
- `BattleHud` / `CombatValidationController` 显式注册 `CombatRuntimeDebugProvider`；无活跃 provider 时显示空状态。
- 正式导出默认禁用控制台，高频 `trace` 默认关闭，首版固定 `AllowMutatingCommands = false`。
- `res://tests/debug/runtime_console_smoke_validation.tscn` 控制台冒烟验证。

## 目标

把现有运行时控制台优化为《地心回响》开发期诊断入口，让开发者在主菜单、正式 Battle HUD、验证场景和导出前人工复核中快速查看当前 Runtime 状态、最近事件和关键规则快照。

首版目标是“看得见、查得到、不越权”：

- 看得见当前场景、暂停状态、控制台可见状态和活跃诊断来源。
- 查得到当前 `CombatSnapshot`、`RunSnapshot`、`RunProgressionSnapshot`、`TemptationSnapshot` 和 `FinaleSnapshot` 的摘要。
- 查得到最近命令、最近 Core / Runtime 事件和控制台日志。
- 不通过控制台直接修改生命、热值、金币、牌组、P 键、印记、Boss、试炼或结局。
- 不在正式导出中默认开启高频日志或敏感诊断输出。

## 非目标

- 不做正式遥测、远程日志、账号系统、联网调试或崩溃上报。
- 不做完整 shell，不执行系统命令，不读写任意本地路径。
- 不做会改变权威状态的作弊命令，例如加血、降热、加金币、跳层、生成奖励、直接进结局。
- 不替代 `BattleHud`、验证场景或 Core 测试。
- 不把玩法规则、数值公式、奖励裁定、P 键收益、Boss 强化或结局判断写进控制台。
- 不引入新生产依赖。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 不改规则。控制台只能读取 Runtime 暴露的只读快照和事件摘要。 |
| Runtime | 增加可注册的调试快照来源，读取 `CombatRuntime` / `RunFlowRuntime` 当前快照和最近事件。 |
| Input | 继续复用 `InputActions.Console`；处理与暂停、Battle HUD、P 键确认和文本输入的焦点边界。 |
| UI / Presentation | 优化控制台布局、命令输入、输出滚动、历史命令、空状态和错误提示。 |
| 工具 / Debug | 新增只读命令、日志缓冲、事件浏览和开发期诊断输出。 |
| 配置 / 导出 | 明确开发构建和正式导出中的启用策略；不持久保存敏感内容。 |
| 测试 | 增加命令解析、只读边界、输入焦点和场景冒烟验证。 |
| 文档 | 更新功能索引、任务拆分和调试设计文档。 |

## 用户流程或开发流程

```text
运行主菜单 / Battle HUD / 验证场景
-> 按 console 输入动作打开 RuntimeConsole
-> 输入 status / combat / run / pkey / finale / events / logs
-> 控制台读取当前注册的只读诊断来源
-> 输出摘要、空状态或明确错误
-> 按 exit、Esc 或 console 输入动作关闭
-> 游戏主流程继续
```

控制台打开时应接管文本输入焦点；关闭后释放焦点，避免影响手牌、暂停菜单、P 键确认和流程按钮。

## 设计概览

### 运行时发现与注册

`RuntimeConsole` 仍保留为全局 Autoload，但不直接持有战斗流程规则。活跃场景或 HUD 通过轻量诊断接口注册只读来源：

```text
BattleHud / CombatValidationController
-> RegisterDebugProvider(provider)
-> RuntimeConsole commands
-> provider.GetSnapshotSummary()
```

建议第一版使用显式注册，而不是扫描复杂节点树：

- `BattleHud` 在 `AttachRunFlowRuntime` 后注册当前 `RunFlowRuntime` / `CombatRuntime` 诊断来源。
- 旧验证场景的 `CombatValidationController` 可按需要注册同类来源。
- 场景退出或 HUD 释放时取消注册，避免控制台读到旧 Runtime。
- 没有活跃来源时，控制台显示“无活跃 Runtime 快照”，不报错。

### 命令分层

| 命令组 | 命令 | 说明 |
|---|---|---|
| System | `help`、`clear`、`version`、`exit` | 当前已有命令，保留并统一格式。 |
| Runtime | `status` | 显示场景、暂停、活跃 provider、最近命令和日志数量。 |
| Combat | `combat`、`player`、`cards`、`enemies` | 显示回合、阶段、结果、生命、护盾、热值、行动点、牌堆、手牌和敌人意图。 |
| Run | `run`、`shop`、`reward` | 显示层数、区域、遭遇、金币、牌组数量、奖励和商店状态。 |
| PKey | `pkey` | 显示触碰次数、地心印记、克制回响、确认上下文、死亡复活和 Boss 回收记录。 |
| Finale | `finale` | 显示终局阶段、路线、Boss 血量 / 能力、试炼轮数和结局类型。 |
| Events / Logs | `events`、`logs` | 显示最近 Core / Runtime 事件和控制台日志，支持可选数量参数。 |

所有命令首版都只读。未来若需要 `debug kill_enemy`、`debug add_gold` 等可改状态命令，必须另建功能文档或更新本功能，并默认只允许开发构建使用。

### 输出格式

控制台输出以短摘要优先，避免每次打印整棵状态树：

```text
dev@coreechoes:~$ combat
turn 3 | phase PlayerTurn | outcome InProgress | heat 62 High
player HP 42/60 | block 8 | AP 1/3
piles draw 5 | hand 4 | discard 7
enemy heat_rock_worm HP 18/42 | intent attack 8
```

复杂列表默认显示前几项，并提示可用参数：

```text
events 10
logs warn 20
```

### 日志与事件

控制台维护固定容量日志缓冲，默认只记录 `info`、`warn`、`error`，`trace` 默认关闭。

建议日志字段：

| 字段 | 说明 |
|---|---|
| time | 本地运行时相对时间或 Godot tick。 |
| level | `trace`、`info`、`warn`、`error`。 |
| category | `console`、`runtime`、`combat`、`run`、`pkey`、`ui`。 |
| message | 面向开发者的短文本。 |

Core / Runtime 事件不直接存 Core 可变对象，只存事件类型、来源、目标、数值和摘要。

### 导出与开关策略

第一版不需要把开关写入用户设置。建议实现时采用以下策略：

- 编辑器和开发运行默认可用。
- 正式导出包默认隐藏或禁用，除非显式打开开发诊断开关。
- 高频 `trace` 默认关闭。
- 日志导出功能若实现，只允许写入 Godot `user://` 下的开发诊断文件，并过滤私有路径、账号、密钥、证书和平台凭据。

## 边界约束

- 控制台只能读取快照、命令记录、日志和事件摘要。
- 控制台不能直接引用或修改 `CombatState` 可变对象。
- 控制台不能调用会改变规则结果的 Runtime 方法，例如 `PlayCard`、`EndTurn`、`TouchPKeyInShop`、`AdvanceTrialRound` 或验证专用快速通关入口。
- 控制台可以显示 `CombatRuntimeResult.Events` 的摘要，但不能根据事件反向改状态。
- 控制台打开时可消费文本输入和 console / cancel 输入；不应吞掉关闭后的战斗输入。
- 控制台在无活跃 provider、Runtime 尚未启动或快照为空时必须显示空状态。

## 数据与配置

| 字段 | 默认值 | 范围 / 值 | 所属层 | 说明 |
|---|---:|---|---|---|
| `MaxLogEntries` | 200 | 50-1000 | Debug | 固定容量日志缓冲，超出后丢弃最旧记录。 |
| `TraceEnabled` | false | true / false | Debug | 高频输入 / tick 细节，默认关闭。 |
| `ConsoleEnabledInExport` | false | true / false | 导出 / Debug | 正式导出中默认不显示控制台。 |
| `AllowMutatingCommands` | false | false | Debug | F019 首版固定为 false，不提供配置入口。 |
| `DefaultEventsCount` | 10 | 1-50 | Debug | `events` 默认显示数量。 |
| `DefaultLogsCount` | 20 | 1-100 | Debug | `logs` 默认显示数量。 |

这些字段第一版可先作为常量；只有确实需要运行时可调时，再评估进入配置系统。

## UI / UX

- 控制台仍使用终端风格，但需要适配 1920x1080、1280x720 和 640x360。
- 640x360 下允许面板贴边或缩小字号，但输入行、最近输出和关闭方式必须可用。
- 命令输入支持上 / 下方向键浏览历史，历史不跨会话持久化。
- 输出区支持自动滚动；执行 `clear` 后保留欢迎行或显示空状态均可，但行为要稳定。
- 未知命令、无 provider、参数非法和命令异常都要输出明确错误，不抛到 Godot 控制台导致流程中断。
- 控制台显示时应盖在 HUD 上方；关闭后 HUD 焦点和暂停流程不应卡住。

## 验收标准

1. Given 项目运行在主菜单或战斗场景，When 按 `console` 输入动作，Then 控制台打开并获得输入焦点。
2. Given 控制台已打开，When 输入 `exit`、按 `cancel` 或再次按 `console`，Then 控制台关闭并释放输入焦点。
3. Given 没有活跃 Runtime provider，When 输入 `combat`、`run`、`pkey` 或 `finale`，Then 控制台显示空状态，不报错。
4. Given Battle HUD 已启动完整 Run，When 输入 `combat`，Then 输出当前回合、阶段、结果、热值、生命、行动点、牌堆和敌人意图摘要。
5. Given Battle HUD 已启动完整 Run，When 输入 `run`，Then 输出层数、区域、遭遇类型、当前遭遇完成状态和终局路线。
6. Given 玩家触碰过 P 键或获得克制回响，When 输入 `pkey`，Then 输出触碰次数、印记、回响、确认上下文、死亡复活和 Boss 回收摘要。
7. Given 已进入 Boss、试炼或结局，When 输入 `finale`，Then 输出终局阶段、路线、Boss / 试炼状态和结局类型。
8. Given Core / Runtime 产生事件，When 输入 `events`，Then 控制台显示最近事件摘要，并按数量参数限制输出。
9. Given 控制台记录日志，When 输入 `logs warn 20`，Then 只显示最近不超过 20 条 warn / error 级别日志。
10. Given 输入未知命令或非法参数，When 执行命令，Then 输出可读错误，游戏流程不中断。
11. Given 控制台打开，When 文本输入、连续回车、方向键历史和清屏操作发生，Then 输入框不丢焦点。
12. Given 控制台关闭，When 玩家使用手牌、P 键、暂停或流程按钮，Then 不受控制台残留输入状态影响。
13. Given 1920x1080、1280x720 和 640x360 视口，When 打开控制台，Then 输入行和主要输出不溢出屏幕。
14. Given 正式导出包未启用开发诊断，When 按 `console` 输入动作，Then 控制台不打开或显示明确禁用状态。
15. Given F019 首版完成，When 检查代码路径，Then 控制台没有调用任何会改变 `CombatState` / `RunFlowRuntime` 权威状态的方法。

## 验证方式

- 文档检查：确认 F019、任务拆分、功能索引、Backlog 和执行顺序链接一致。
- 构建检查：运行 `dotnet build --no-restore CoreEchoes.csproj`。
- 输入冒烟：复跑 `res://tests/input/input_smoke_validation.tscn`，确认 `console` 动作仍存在。
- 控制台冒烟：新增或扩展 Godot 场景验证，覆盖打开 / 关闭、连续输入、未知命令、空 provider 和基础命令。
- Battle HUD 冒烟：运行 `res://tests/combat/battle_hud_smoke_validation.tscn`，确认控制台打开和关闭不破坏 HUD 输入。
- 完整 Run 冒烟：运行 `res://tests/combat/run_flow_smoke_validation.tscn`，确认 `combat`、`run`、`pkey`、`finale` 可读取当前快照。
- 手动检查：在 1920x1080、1280x720、640x360 下打开控制台，确认输出、输入行和 HUD 不出现不可恢复焦点问题。

## 开放问题

- 正式导出包隐藏诊断开关暂未进入首版；当前正式导出默认禁用控制台。
- 日志文件导出暂未进入首版；当前仅提供内存日志和事件缓冲。
- 命令解析仍在 `RuntimeConsole` 内部；若后续命令继续增多，再评估提取为纯 C# 可单测类。

## 实现交接提示

1. 先读本文件、`docs/05_DEBUG_CONSOLE_DESIGN.md` 和 `game/debug/RuntimeConsole.cs`。
2. 第一切片只重构命令注册、只读 provider 和空状态，不接可改状态命令。
3. 诊断来源优先从 `BattleHud.AttachRunFlowRuntime` / `CombatValidationController` 显式注册，不扫描整棵场景树。
4. 所有 `CombatSnapshot`、`RunSnapshot`、`TemptationSnapshot`、`FinaleSnapshot` 输出都做摘要格式化，不暴露可变 Core 状态。
5. 完成后至少运行构建、输入冒烟和新增控制台冒烟；如果 Godot 无法运行，交付时明确说明阻塞。
