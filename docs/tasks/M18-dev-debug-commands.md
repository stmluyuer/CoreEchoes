# M18 / F020 开发期控制台调试指令

## 里程碑目标

在 F019 只读 RuntimeConsole 的基础上，新增一组仅 Editor / Debug 可用的 `dbg` 可变状态指令，辅助 O17 导出前人工复核、调参、截图和后续开发定位。所有指令必须通过 Runtime / Core 调试入口改变状态，不允许控制台或 UI 直接修改权威状态。

## 当前状态

- 状态：Done
- 已完成：F019 只读控制台、Runtime provider、日志 / 事件缓冲和控制台冒烟验证；F020 `dbg` 可变指令、安全门、默认检查点、Core / Runtime 调试入口、状态 / 流程 / 内容 / 诊断辅助命令、Core 测试和 Godot 冒烟验证。
- 缺口：多命名检查点、`dbg ending`、`dbg run goto`、细粒度 deck / hand / enemy 指令、resolution / locale / audio 辅助仍按可延后项处理。

## 前置条件

- 已阅读 `docs/README.md`。
- 已阅读 `docs/03_DEV_WORKFLOW.md`。
- 已阅读 `docs/features/F019-runtime-debug-console.md` 和 `docs/features/F020-dev-debug-commands.md`。
- 已确认本任务不改变正式玩法规则，只新增开发期调试入口。
- 已确认正式导出默认禁用可变指令。
- 已确认所有会改变生命、热值、金币、印记、卡牌、奖励、敌人、Boss、试炼或结局的调试命令都必须经过 Core / Runtime 调试入口。

## 输入文档和代码

- `docs/features/F019-runtime-debug-console.md`
- `docs/features/F020-dev-debug-commands.md`
- `docs/05_DEBUG_CONSOLE_DESIGN.md`
- `game/debug/RuntimeConsole.cs`
- `game/debug/CombatRuntimeDebugProvider.cs`
- `game/combat/CombatRuntime.cs`
- `game/combat/RunFlowRuntime.cs`
- `core/combat/CombatResolver.cs`
- `core/combat/CombatState.cs`
- `core/combat/RunState.cs`
- `core/combat/RunProgressionState.cs`
- `core/combat/HeartTemptationState.cs`
- `ui/combat/BattleHud.cs`
- `tests/core/Program.cs`
- `tests/debug/RuntimeConsoleSmokeValidation.cs`
- `tests/combat/BattleHudSmokeValidation.cs`
- `tests/combat/RunFlowSmokeValidation.cs`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 新增调试专用命令和受控状态设置入口，不改变正式规则。 |
| Runtime | 是 | 新增 DebugCommandService / RuntimeDebugCommandAdapter，统一执行 `dbg` 指令。 |
| 输入 | 否 | 继续复用 `console` 输入动作。 |
| 场景 | 是 | 扩展或新增控制台调试冒烟验证场景。 |
| UI / Presentation | 是 | RuntimeConsole 新增 `dbg` 指令输出、错误提示、确认提示和日志记录；HUD 只根据快照刷新。 |
| 资源 / 配置 | 是 | 增加开发期启用常量或配置；截图 / dump 目录必须 ignored 或 `user://`。 |
| 工具 / 文档 | 是 | 更新 F020、M18、任务日志和验证记录。 |

## 权威边界

```text
RuntimeConsole 输入 dbg 指令
-> DebugCommandService 解析和检查安全门
-> RuntimeDebugCommandAdapter 转发
-> Core Debug Resolver / Runtime 调试入口裁定状态变化
-> Runtime 发布快照和调试事件
-> HUD / Console 只读展示
```

- 控制台不能直接写 `CombatState`、`RunState`、`RunProgressionState` 或 `HeartTemptationState`。
- UI / HUD 不能通过 `dbg` 指令自行裁定生命、热值、金币、印记、奖励、Boss、试炼或结局。
- Debug Resolver 可以改变状态，但必须集中、可测、仅开发期使用，并在日志中标记 `[debug mutation]`。
- 正式导出默认不允许可变指令。

## 任务切片

### T18.1 安全门和 `dbg` 命令架构

目标：建立 `dbg` 命名空间、安全开关、统一执行结果和错误格式。

范围：

- 新增 `DebugCommandService` 或等价命令层。
- `dbg help`、`dbg status` 可用。
- `AllowMutatingCommands` 默认 false；Editor / Debug 可显式开启。
- 未启用时，所有可变命令返回禁用提示且不改状态。
- 所有 `dbg` 执行写入日志。

验收：

1. Given 未启用可变指令，When 执行 `dbg heat 90`，Then 输出禁用提示且快照不变。
2. Given Debug 运行，When 执行 `dbg help`，Then 输出首版指令列表和风险提示。
3. Given 执行未知 `dbg` 子命令，When 解析失败，Then 输出可读错误并保持输入焦点。
4. Given 检查命令列表，When 执行普通 `help`，Then 可区分只读命令和 `dbg` 可变命令。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- 控制台冒烟覆盖禁用态、`dbg help` 和未知子命令。

### T18.2 检查点保存与恢复

目标：支持快速保存 / 恢复当前调试状态，降低手动复核成本。

范围：

- `dbg snapshot save [name]`
- `dbg snapshot restore [name]`
- `dbg snapshot clear [name|all]`
- 首版可以只支持一个默认检查点。
- 检查点必须深拷贝或通过 Runtime 重建，不能保存可变状态引用。

验收：

1. Given 当前 Run 已启动，When 执行 `dbg snapshot save`，Then 控制台记录 checkpoint saved。
2. Given 保存后执行 `dbg heat 90`，When 执行 `dbg snapshot restore`，Then 热值恢复到保存时状态。
3. Given 未保存检查点，When 执行 `dbg snapshot restore`，Then 输出明确错误且状态不变。
4. Given 多次保存，When 超过容量，Then 按设计覆盖默认检查点或拒绝新增。

验证：

- Core / Runtime 调试测试覆盖保存 / 恢复。
- 控制台冒烟覆盖 save / mutate / restore。

### T18.3 状态调试指令

目标：实现 O17 人工复核最常用的状态构造指令。

范围：

- `dbg heat <0-100>`
- `dbg hp <0-max>`
- `dbg gold <0-999>`
- `dbg pkey touch`
- `dbg pkey marks <0-9>`
- 建议：`dbg pkey echo <0-9>`

验收：

1. Given Debug 指令启用，When 执行 `dbg heat 90`，Then `combat` 输出热值 90，HUD 热值显示同步。
2. Given 执行 `dbg heat 100`，When Core 判定死亡入口，Then HUD 和 `combat` 输出死亡待处理状态。
3. Given 执行 `dbg hp 5`，Then `player` 输出 HP 5，HUD 低血反馈可见。
4. Given 执行 `dbg gold 200`，Then `shop` 输出金币 200，商店购买可复核。
5. Given 执行 `dbg pkey marks 3`，Then `pkey` 输出 marks 3，终局 Boss 路线可复核。
6. Given 输入非法参数，When 执行 `dbg hp -1` 或 `dbg heat 999`，Then 输出参数错误且状态不变。

验证：

- Core 调试测试覆盖合法 / 非法状态设置。
- Battle HUD 冒烟或控制台冒烟覆盖 HUD / 快照同步。

### T18.4 流程调试指令

目标：快速抵达奖励、商店、下潜和终局节点。

范围：

- `dbg combat win`
- `dbg combat reset [seed]`
- `dbg run next`
- `dbg run goto <1-9>`（可延后）
- `dbg finale enter`
- `dbg ending <true|incomplete|death>`（建议但可延后）

验收：

1. Given 当前普通战斗中，When 执行 `dbg combat win`，Then 进入正式奖励链路，不直接跳过奖励 UI。
2. Given 当前战斗已变化，When 执行 `dbg combat reset 16`，Then 重开可复现战斗。
3. Given 当前遭遇已完成，When 执行 `dbg run next`，Then 层数推进且启动下一遭遇。
4. Given 当前未完成遭遇，When 执行 `dbg run next`，Then 按设计拒绝或先完成调试遭遇，并输出清晰原因。
5. Given 当前在地心入口，When 执行 `dbg finale enter`，Then 按印记 / 回响进入 Boss 或试炼路线。
6. Given 执行 `dbg ending true`，Then 结局 UI 可见，且日志标记为 debug mutation。

验证：

- Core / Runtime 调试测试覆盖战斗胜利、Run 推进和终局入口。
- 完整 Run 调试冒烟覆盖 `combat win -> reward -> run next -> finale enter`。

### T18.5 内容调试指令

目标：提供适量内容层调试能力，辅助牌组、敌人和商店复核，但不扩大为完整编辑器。

范围：

- 必做：`dbg reward generate [seed]`、`dbg shop open [seed]`
- 建议：`dbg deck add <card_id>`、`dbg enemy kill <enemy_id|all>`
- 可延后：`dbg deck remove`、`dbg deck upgrade`、`dbg hand add`、`dbg hand draw`、`dbg enemy damage`、`dbg enemy freeze`

验收：

1. Given 战斗胜利或调试状态，When 执行 `dbg reward generate`，Then 奖励候选可见。
2. Given 当前需要商店测试，When 执行 `dbg shop open`，Then 商店状态激活且商品可见。
3. Given 执行 `dbg deck add heart_claw`，Then 牌组数量增加并可在 `shop` / `cards` 相关输出中观察。
4. Given 执行 `dbg enemy kill all`，Then 战斗进入胜利或终局结算路径。
5. Given 输入不存在的 card_id 或 enemy_id，Then 输出错误且状态不变。

验证：

- Core 调试测试覆盖卡牌 ID、敌人 ID、奖励和商店生成边界。
- Godot 冒烟覆盖 reward / shop 输出。

### T18.6 截图与诊断导出

目标：让控制台服务 O17 截图、GIF 和问题定位。

范围：

- `dbg screenshot <name>`
- `dbg dump combat`
- `dbg dump run`
- `dbg dump all`
- 可延后：`dbg resolution <size>`、`dbg locale <zh|en>`、`dbg audio mute <on|off>`

验收：

1. Given 执行 `dbg screenshot shop_state`，Then ignored 截图目录或 `user://` 下生成图片。
2. Given 执行 `dbg dump all`，Then 输出当前诊断文本且不包含敏感路径、密钥、证书、账号或平台凭据。
3. Given 文件名包含非法字符，Then 输出参数错误或安全清洗后的文件名。
4. Given 正式导出默认禁用，When 执行导出辅助指令，Then 不写文件。

验证：

- Godot 冒烟或手动检查截图 / dump 输出路径。
- 静态检查敏感字段过滤和 `.gitignore` 覆盖。

### T18.7 验证、文档和收口

目标：完成 F020 实现状态、验证证据和任务日志。

范围：

- 更新 `docs/features/F020-dev-debug-commands.md` 状态。
- 更新 `docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/README.md` 和 `docs/tasks/MVP_EXECUTION_ORDER.md`。
- 按风险创建任务日志。
- 记录验证命令、手动检查和剩余风险。
- 如用户要求提交，使用中文 commit 信息；不自动 push。

验收：

1. Given F020 完成，When 查看功能索引和任务索引，Then 状态一致。
2. Given 验证已运行，When 查看任务日志，Then 有命令、结果和未验证原因。
3. Given 后续协作者接手，When 阅读 M18，Then 能知道可先实现哪些指令、哪些可延后。

验证：

- Markdown 路径和链接检查。
- `git diff --check`
- `dotnet build --no-restore CoreEchoes.csproj`
- Core 调试测试、控制台冒烟、Battle HUD 冒烟、完整 Run 冒烟。

## 最小可交付顺序

如果时间紧张，按这个顺序裁剪：

1. 必做：T18.1 安全门和 `dbg help`。
2. 必做：T18.2 默认检查点 save / restore。
3. 必做：T18.3 的 `dbg heat`、`dbg hp`、`dbg gold`、`dbg pkey touch`、`dbg pkey marks`。
4. 必做：T18.4 的 `dbg combat win`、`dbg combat reset`、`dbg run next`、`dbg finale enter`。
5. 建议：T18.5 的 `dbg reward generate`、`dbg shop open`、`dbg enemy kill all`。
6. 建议：T18.6 的 `dbg screenshot`、`dbg dump all`。
7. 可延后：多命名检查点、`dbg ending`、`dbg run goto`、deck / hand / enemy 细粒度指令、resolution / locale / audio 辅助指令。

## 不允许顺手做的内容

- 不在正式导出包默认启用可变指令。
- 不新增正式玩法规则、卡牌、敌人、事件、Boss、试炼、结局或经济数值。
- 不把 UI / RuntimeConsole 变成权威状态裁定者。
- 不通过反射、私有字段或裸引用修改 Core 状态。
- 不提交截图、dump、Godot 缓存、导出包或诊断输出文件。
- 不引入新第三方库。
- 不处理本里程碑外的美术、音效、文本、本地化或导出材料。

## 完成记录

已完成 F020 MVP 实现：

- 新增 `CombatDebugResolver`，集中处理调试状态设置、检查点深拷贝、战斗胜利和牌组添加。
- `CombatRuntime` / `RunFlowRuntime` 暴露调试专用入口；`RuntimeConsole` 通过 `IRuntimeDebugCommandTarget` 转发，不直接修改 Core 状态。
- `RuntimeConsole` 新增 `dbg` 命名空间，支持安全门、默认检查点、热值 / 生命 / 金币 / P 键、战斗胜利、重置战斗、下潜推进、终局入口、奖励、商店、牌组添加、击败敌人、dump 和截图辅助。
- 可变指令在 Editor / Debug build 可用，正式导出默认禁用；每次可变指令写入 `[debug mutation]` 日志。
- 已补充 Core / Runtime 测试和控制台冒烟验证。

已验证：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`
- Godot MCP 运行 `res://tests/debug/runtime_console_smoke_validation.tscn`
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`
- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn`
- `git diff --check` 无 whitespace 错误，仅有既有/工作区行尾提示。

建议后续提交信息：

```text
实现开发期控制台调试指令
```
