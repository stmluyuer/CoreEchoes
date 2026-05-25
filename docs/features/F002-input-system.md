# F002 输入系统

## 元数据

- 状态：Draft
- 优先级：P0
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：Input、Runtime Adapter、文档
- 权威风险：Medium。输入若直接改 View 或状态，会破坏轻量框架边界。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)

## 目标

准备 Godot 输入映射和输入到请求 / 命令的转换边界，让正式玩法出现后可以快速接入移动、确认、取消、暂停等通用动作。

## 非目标

- 不定义具体玩法动作，如攻击、采集、建造、背包使用。
- 不实现完整手柄适配矩阵。
- 不让输入脚本直接修改权威状态。

## 建议动作

```text
move_left
move_right
move_up
move_down
confirm
cancel
pause
```

玩法动作应在题目明确后再补，如 `interact`、`attack`、`use_item`。

## 边界

```text
Godot Input / UI Button
-> Input Adapter
-> Runtime Request 或 InputCommand
-> Runtime / Core 裁定
```

输入层只表达意图，不移动 PlayerView，不扣血，不加资源，不判定胜负。

## 验收标准

1. Given 玩家按下通用输入，When Input Adapter 读取动作，Then 只生成请求或命令。
2. Given Core 尚未存在，When 输入触发，Then 可以通过 Debug 或日志看到请求，不直接改状态。
3. Given 后续新增玩法动作，When 更新 InputMap，Then 不需要改 UI 或 Core 的职责边界。

## 验证方式

- Godot 编辑器检查 InputMap。
- 运行场景后手动确认确认、取消、暂停能被捕获。
- 后续补边界扫描，确认输入适配层不直接改 Core 状态。
