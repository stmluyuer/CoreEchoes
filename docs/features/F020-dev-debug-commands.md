# F020 开发期控制台调试指令

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：O17 导出前人工复核、调参、截图 / GIF 准备和后续开发定位
- 主要层：Core / 规则、Runtime、输入、UI、工具、配置、测试、文档
- 权威风险：High。该功能会提供开发期可改状态指令，必须通过 Core / Runtime 调试入口裁定，不能让控制台直接修改 `CombatState` 或 UI 自行授予结果。
- 源文档：[../05_DEBUG_CONSOLE_DESIGN.md](../05_DEBUG_CONSOLE_DESIGN.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[F019-runtime-debug-console.md](./F019-runtime-debug-console.md)、[../tasks/O16-C-playtest-tuning-checklist.md](../tasks/O16-C-playtest-tuning-checklist.md)

## 当前状态

F019 已完成只读 Runtime 调试控制台：

- `RuntimeConsole` 已作为 Autoload 存在。
- 已支持 `status`、`combat`、`run`、`pkey`、`finale`、`events`、`logs` 等只读命令。
- 已有只读 `IRuntimeDebugProvider` / `CombatRuntimeDebugProvider`。
- 正式导出默认禁用控制台，首版固定 `AllowMutatingCommands = false`。

F020 在此基础上实现开发期可变指令。它不是正式作弊系统，不进入正式导出包默认能力；目标是减少人工复核时反复从头打 Run 的成本。

当前已完成 MVP：

- `dbg help` / `dbg status`、开发 / Debug 安全门和正式导出默认禁用边界。
- 默认检查点 `dbg snapshot save` / `dbg snapshot restore`。
- 状态构造：`dbg heat`、`dbg hp`、`dbg gold`、`dbg pkey touch`、`dbg pkey marks`、`dbg pkey echo`。
- 流程构造：`dbg combat win`、`dbg combat reset`、`dbg run next`、`dbg finale enter`。
- 内容和诊断辅助：`dbg reward generate`、`dbg shop open`、`dbg deck add`、`dbg enemy kill all`、`dbg dump combat|run|all`、`dbg screenshot`。
- 调试变更通过 `CombatDebugResolver` / Runtime 调试入口执行，并写入 `[debug mutation]` 日志。

## 目标

为开发 / Debug 运行中的 RuntimeConsole 增加一组带 `dbg` 前缀的调试指令，使开发者可以快速构造和复现关键状态：

- 保存 / 恢复当前调试检查点。
- 快速测试热值、生命、金币、印记、P 键触碰、商店、奖励、Boss / 试炼和结局链路。
- 快速推进战斗、下潜层级和终局入口。
- 保存截图或导出诊断文本，辅助 O17 导出前截图、GIF、数值压力和首局理解复核。
- 所有可改状态指令都走 Debug Runtime / Core 调试入口，留下日志和事件，不由 UI / 控制台直接改可变状态。

## 非目标

- 不在正式导出包中默认启用可变指令。
- 不做玩家可见作弊码、局外成长、存档修改器或正式调试菜单。
- 不执行系统命令，不读写任意本地路径，不开放 shell。
- 不绕过 Core / Runtime 直接修改 `CombatState`、Godot 节点、UI 文案或私有字段。
- 不改变正式玩法规则、卡牌效果、敌人 AI、商店价格、结局条件或 P 键代价。
- 不把验证专用快速通关能力暴露为非 `dbg` 前缀命令。
- 不新增第三方依赖。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 新增调试专用命令或受控测试入口，用于设置热值、生命、金币、印记、敌人状态、牌组等；不改变正式规则入口。 |
| Runtime | 新增 DebugCommandService / RuntimeDebugCommandAdapter，统一解析和转发可变指令，记录调试事件。 |
| Input | 继续复用 F019 的 `console` 输入动作，不新增玩家输入。 |
| UI / Presentation | RuntimeConsole 显示 `dbg` 帮助、确认提示、执行结果和调试日志；HUD 只根据快照刷新。 |
| 资源 / 配置 | 使用常量或开发期配置控制 `AllowMutatingCommands` 和 `ConsoleEnabledInExport`；截图 / dump 输出只进 ignored 或 `user://` 路径。 |
| 工具 / 文档 | 新增控制台可变指令文档、任务拆分、冒烟验证和任务日志。 |

## 用户流程或开发流程

```text
+ 运行 Editor / Debug 构建
+ 打开 RuntimeConsole
+ 输入 dbg help
+ 输入 dbg snapshot save
+ 输入 dbg heat 90 / dbg hp 5 / dbg pkey marks 3
+ 输入 combat / pkey / finale 查看只读摘要
+ 输入 dbg combat win / dbg run next / dbg finale enter
+ 保存截图或 dump
+ 如状态走偏，输入 dbg snapshot restore
```

正式导出包或未开启调试权限时：

```text
输入 dbg heat 90
-> 控制台输出 disabled: mutating debug commands are not available
-> Runtime / Core 状态不改变
```

## 指令分层

### 安全与帮助

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg help` | 显示可变指令列表、启用状态和风险提示。 | 必做 |
| `dbg status` | 显示 mutating enabled、debug provider、checkpoint 状态和最近调试变更。 | 必做 |
| `dbg confirm <on|off>` | 可选：高风险命令是否需要二次确认。 | 可延后 |

### 检查点

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg snapshot save [name]` | 保存当前调试检查点。 | 必做 |
| `dbg snapshot restore [name]` | 恢复检查点。 | 必做 |
| `dbg snapshot clear [name|all]` | 清理检查点。 | 建议 |

实现约束：

- 检查点必须通过 Runtime / Core 提供的深拷贝或重建入口保存，不能保存对可变 `CombatState` 的裸引用。
- 首版可只保留 1 个默认检查点；多命名检查点可延后。

### 状态调试

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg heat <0-100>` | 设置热值，用于测试热值 UI、死亡入口和 P 键诱惑。 | 必做 |
| `dbg hp <0-max>` | 设置玩家 HP，用于测试低血、死亡入口和回复反馈。 | 必做 |
| `dbg gold <0-999>` | 设置金币，用于测试商店购买 / 升级 / 删除。 | 必做 |
| `dbg pkey touch` | 发起一次 P 键触碰请求；默认仍走确认 / 规则流程。 | 必做 |
| `dbg pkey marks <0-9>` | 设置地心印记数量，用于 Boss 回收测试。 | 必做 |
| `dbg pkey echo <0-9>` | 设置克制回响数量，用于真结局路线复核。 | 建议 |

### 流程调试

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg combat win` | 快速胜利当前战斗并进入正式奖励链路。 | 必做 |
| `dbg combat reset [seed]` | 重开当前战斗或当前 Run 战斗。 | 必做 |
| `dbg run next` | 完成当前遭遇后进入下一层，尽量复用正式流程。 | 必做 |
| `dbg run goto <1-9>` | 跳到指定层并启动对应遭遇。 | 建议 |
| `dbg finale enter` | 从地心入口进入终局，路线仍由印记 / 回响决定。 | 必做 |
| `dbg ending <true|incomplete|death>` | 快速进入指定结局展示状态。 | 建议 |

### 内容调试

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg reward generate [seed]` | 生成战斗奖励候选。 | 必做 |
| `dbg shop open [seed]` | 开启商店并生成商品。 | 必做 |
| `dbg deck add <card_id>` | 向长期牌组加入一张卡。 | 建议 |
| `dbg deck remove <instance_id>` | 从长期牌组删除一张卡，受最小牌组保护。 | 可延后 |
| `dbg deck upgrade <instance_id>` | 升级指定牌。 | 可延后 |
| `dbg hand add <card_id>` | 向当前手牌加入测试卡。 | 可延后 |
| `dbg hand draw <count>` | 抽指定数量牌。 | 可延后 |
| `dbg enemy kill <enemy_id|all>` | 击败敌人，用于验证奖励 / Boss 结束。 | 建议 |
| `dbg enemy damage <enemy_id> <amount>` | 对敌人造成调试伤害。 | 可延后 |
| `dbg enemy freeze <enemy_id> <stacks>` | 设置敌人冻结层数。 | 可延后 |

### 导出辅助

| 指令 | 作用 | 首版 |
|---|---|---|
| `dbg screenshot <name>` | 保存当前视口截图到 ignored 截图目录或 `user://`。 | 建议 |
| `dbg dump combat` | 输出当前战斗诊断文本。 | 建议 |
| `dbg dump run` | 输出当前 Run / P 键 / 终局诊断文本。 | 建议 |
| `dbg dump all` | 输出完整诊断摘要，不包含敏感路径或账号。 | 建议 |
| `dbg resolution <640x360|1280x720|1920x1080>` | 切换窗口尺寸辅助布局复核。 | 可延后 |
| `dbg locale <zh|en>` | 切换语言辅助本地化检查。 | 可延后 |
| `dbg audio mute <on|off>` | 临时静音辅助录屏。 | 可延后 |

## 边界约束

- 所有可变指令必须以 `dbg` 前缀开头；现有 `combat`、`run`、`pkey`、`finale` 等命令保持只读。
- `RuntimeConsole` 只负责解析文本、打印结果和调用 DebugCommandService，不直接操作 Core 状态。
- DebugCommandService 只能调用 Runtime 暴露的调试专用方法或 Core 调试命令；禁止反射、私有字段修改或直接持有可变状态。
- Core 调试入口必须集中命名，例如 `CombatDebugCommand` / `CombatDebugResolver`，并与正式 `CombatResolver` 边界清晰。
- 每次调试变更必须写入日志，格式包含命令、是否接受、状态摘要和原因。
- 高风险指令需要清晰输出 `[debug mutation]`，避免和真实游玩日志混淆。
- 正式导出包默认禁用 `dbg` 指令；即使只读控制台因开发开关打开，也不能默认启用可变指令。
- 文件输出仅允许 ignored 截图目录或 `user://`，不能写项目正式资源目录，不能包含密钥、证书、账号、平台凭据或用户私有路径。

## 数据与配置

| 字段 | 默认值 | 范围 / 值 | 所属层 | 说明 |
|---|---:|---|---|---|
| `AllowMutatingCommands` | false | false / true | Debug | 正式导出默认 false；Editor / Debug 可显式开启。 |
| `RequireDebugCommandConfirmation` | true | false / true | Debug | 对 `ending`、`run goto`、`snapshot restore` 等高风险命令要求确认。 |
| `MaxDebugCheckpoints` | 1 | 1-5 | Debug | 首版建议 1，后续可扩展命名检查点。 |
| `DebugDumpDirectory` | `user://debug` | `user://` 或 ignored 目录 | Debug | 诊断文本输出目录。 |
| `ScreenshotDirectory` | `res://screenshots` | ignored 目录或 `user://` | Debug | 截图输出目录，不能提交。 |

## 验收标准

1. Given 正式导出或未启用可变指令，When 输入 `dbg heat 90`，Then 控制台显示禁用提示且快照不变。
2. Given Debug 运行且可变指令已启用，When 输入 `dbg help`，Then 能看到安全提示和所有首版指令。
3. Given 当前 Run 已启动，When 输入 `dbg snapshot save` 后执行 `dbg heat 90` 再执行 `dbg snapshot restore`，Then 热值回到保存前状态。
4. Given 当前战斗中，When 输入 `dbg heat 100`，Then 状态通过 Core / Runtime 调试入口进入热值死亡入口，HUD 和 `combat` 输出一致。
5. Given 当前战斗中，When 输入 `dbg hp 5`，Then HUD 出现低生命反馈且 `player` 输出 HP 5。
6. Given 当前商店或准备进入商店，When 输入 `dbg gold 200` 和 `dbg shop open`，Then 商店购买 / 升级 / 删除可被手动复核。
7. Given 当前未触碰 P 键，When 输入 `dbg pkey marks 3` 后执行 `pkey`，Then 印记数量为 3，Boss 路线可被复核。
8. Given 当前普通战斗中，When 输入 `dbg combat win`，Then 通过正式奖励链路进入奖励状态，不直接跳过奖励 UI。
9. Given 当前遭遇完成，When 输入 `dbg run next`，Then 进入下一层且 Run 快照层级更新。
10. Given 当前在第 9 层地心入口，When 输入 `dbg finale enter`，Then 进入由当前印记 / 回响决定的 Boss 或试炼路线。
11. Given 当前需要截图，When 输入 `dbg screenshot smoke_shop`，Then ignored 或 `user://` 目录生成截图且不会进入正式资源提交范围。
12. Given 输入非法参数，如 `dbg heat 999` 或 `dbg run goto 99`，Then 控制台输出参数错误，状态不改变。
13. Given 执行任意可变指令，When 查看 `logs`，Then 能看到 `[debug mutation]` 记录。
14. Given 静态检查控制台代码，When 搜索调试命令实现，Then 不存在反射修改、直接写 `CombatState` 私有字段或 UI 裁定规则结果。

## 验证方式

- Core / Debug 规则测试：覆盖热值、HP、金币、印记、敌人击败、奖励生成、检查点保存 / 恢复和非法参数。
- Godot 控制台冒烟：扩展 `res://tests/debug/runtime_console_smoke_validation.tscn`，覆盖 `dbg help`、禁用态、启用态、状态变化和日志。
- Battle HUD 冒烟：运行 `res://tests/combat/battle_hud_smoke_validation.tscn`，确认调试变更后 HUD 刷新稳定。
- 完整 Run 冒烟：运行 `res://tests/combat/run_flow_smoke_validation.tscn` 或新增调试流程冒烟，覆盖 `dbg combat win`、`dbg run next`、`dbg finale enter`。
- 导出前手动检查：正式导出包中确认 `dbg` 指令不可用，或显示明确禁用状态。
- 文档检查：确认 F020、M18、Backlog、功能索引、任务索引和任务日志一致。

## 开放问题

- 首版只保留一个默认检查点；多命名检查点继续延后。
- `dbg ending <type>`、`dbg run goto <1-9>`、细粒度 `dbg hand` / `dbg enemy damage` / `dbg enemy freeze` 继续延后。
- `AllowMutatingCommands` 当前由 Editor / Debug build 判断，正式导出保持默认禁用；暂不进入玩家配置。
- 首版已包含 `dbg deck add` 和 `dbg enemy kill all`，但不扩展为完整内容编辑器。

## 实现交接提示

1. 先读本文件、[F019-runtime-debug-console.md](./F019-runtime-debug-console.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md) 和 [../tasks/M18-dev-debug-commands.md](../tasks/M18-dev-debug-commands.md)。
2. 先做安全门和 `dbg help`，再做任何可变状态命令。
3. 对会改变生命、热值、金币、印记、卡牌、奖励、敌人、Boss、试炼或结局的命令，先补 Core / Debug 测试，再接 RuntimeConsole。
4. 控制台只发调试请求，不直接修改状态。
5. 每完成一组命令，运行最窄验证，并记录任务日志。
