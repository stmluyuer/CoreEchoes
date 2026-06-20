# M16 / O16-B 完整可通关 Run 流程

## 里程碑目标

把 F012-F018 已完成的独立规则和界面切片串成一条从主菜单开始、经过 9 层线性下潜、抵达 Boss 或真结局试炼并返回主菜单的完整可通关 Run 流程；随后完成最小回归、布局检查和收口记录，为后续 O16-C 人工通关调参和 O17 最终导出留下稳定入口。

## 当前状态

- 状态：已完成
- 已完成：O16-A 已将主菜单开始游戏接到正式 `combat_scene.tscn` 和 Battle HUD；O16-B 已完成完整 Run 编排、正式 HUD 流程按钮、两条终局路线冒烟和文档日志收口。
- 当前切片：O16-B 完整 Run 流程。
- 缺口：真实手打 15-25 分钟节奏、最终数值调参、正式导出和提交材料仍归后续 O16-C / O17。

## 前置条件

- F012-F018 已完成并保留 Core / Runtime / UI 权威边界。
- 玩法事实以 `docs/01_GAME_DESIGN.md` 为准。
- 继续复用 9 层固定脚本，不扩展随机地图或新内容池。
- O16-A 的正式战斗入口作为本任务起点。

## 输入文档

- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/tasks/M13-dive-events-enemies.md`
- `docs/tasks/M14-boss-trial-endings.md`
- `docs/tasks/M15-battle-ui-whisper-feedback.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 是 | 只补完整流程需要的状态保护或拒绝原因；不改玩法数值和结局条件。 |
| Runtime | 是 | 新增整局编排入口，串联现有战斗、奖励、事件、商店、下潜和终局请求。 |
| 输入 | 是 | 键盘 P 根据战斗、商店、死亡和试炼上下文发送正确请求。 |
| 场景 | 是 | 正式战斗场景持有完整 Run Runtime，并支持结局后返回主菜单。 |
| UI / Presentation | 是 | Battle HUD 增加奖励、事件、商店、继续下潜、试炼和结局操作入口。 |
| 资源 / 配置 | 否 | 继续使用现有占位资源，不新增生产依赖或未授权素材。 |
| 工具 / 文档 | 是 | 增加完整 Run 自动验证、更新任务状态和任务日志。 |

## 权威边界

```text
玩家点击卡牌 / 流程按钮 / 键盘 P
-> Battle HUD 发送意图
-> Run Runtime 编排当前步骤
-> CombatRuntime 转发给 Core
-> Core 裁定战斗、奖励、事件、商店、死亡、Boss、试炼和结局
-> HUD 展示快照并提供下一组合法动作
```

- Runtime 可以决定何时进入下一场景步骤，但不能复制伤害、热值、奖励、印记、Boss 或结局公式。
- UI 可以根据只读快照显示操作入口，但不能直接改写 Core 状态。
- 自动冒烟可以使用明确标注的验证入口快速结束战斗；正式玩家入口不能依赖验证按钮。

## 任务切片

### T16.1 完整 Run 编排与 TDD

- 增加整局 Runtime 编排层。
- 战斗胜利后生成奖励，领取或跳过后才能继续。
- 进入新层时结算层间热值并启动对应战斗、事件或商店。
- 覆盖全程克制路线和触碰它路线的确定性集成测试。

### T16.2 正式 HUD 流程操作

- 奖励候选、跳过和继续下潜。
- 三类事件的合法选项。
- 商店购买、升级、删除、离店和键盘 P 馈赠选择。
- 终局入口、试炼推进、死亡拒绝和结局返回。

### T16.3 正式场景完整 Run 冒烟

- 从 `combat_scene.tscn` 启动完整 Run Runtime。
- 自动验证 9 层推进、奖励、事件、商店、Boss / 试炼和结局展示。
- 保留主菜单返回入口，并验证新开一局状态重置。

### T16.4 布局和内容压缩检查

- 复跑 Core、构建和相关 Godot 冒烟。
- 检查 1920x1080、1280x720、640x360 下流程按钮可用且不遮挡核心信息。
- 不新增卡牌、敌人或事件；记录仍需人工判断的 15-25 分钟节奏风险。

### T16.5 文档、日志和提交收口

- 更新 Backlog、执行顺序、任务索引、README 和本文件。
- 创建结构化任务日志并记录真实验证证据。
- 自检后按功能范围创建中文本地提交，不推送。

## 验收标准

1. Given 玩家从主菜单开始，When 完成当前战斗、奖励、事件和商店操作，Then 可以沿 9 层固定脚本继续下潜且状态跨层保留。
2. Given 玩家全程没有触碰它，When 抵达地心入口并坚持 5 个试炼回合，Then 显示真结局并可返回主菜单。
3. Given 玩家至少触碰它一次，When 抵达地心入口并击败地心之影，Then 显示残缺真相结局并可返回主菜单。
4. Given 玩家进入死亡选择，When 按 P 或拒绝它，Then 分别由 Core 执行复活或死亡结局，HUD 不直接改状态。
5. Given 玩家开始新一局，When 正式场景重新初始化，Then 上一局金币、牌组、印记、热值、层数和结局不会残留。
6. Given 三档目标分辨率，When 流程操作面板出现，Then 关键状态、手牌、P 键和主要流程按钮保持可读可操作。

## 验证方式

- `dotnet run --project tests/core/CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`
- Godot 运行完整 Run 冒烟场景。
- Godot 运行既有 Battle HUD 和战斗规则冒烟场景。
- `git diff --check`
- 人工目检 1920x1080、1280x720、640x360 截图；15-25 分钟真实通关时长保留为人工体验检查。

## 不允许顺手做的内容

- 不新增卡牌、敌人、事件、地图分支、存档、联网或局外成长。
- 不重写 F012-F018 已有规则和数值。
- 不引入新生产依赖、未授权美术音效或最终导出包。
- 不把奖励、商店、死亡、Boss、试炼或结局裁定写进 UI。

## 完成记录

T16.1-T16.5 已完成。

完成内容：

- 新增 `RunFlowRuntime`，将现有 CombatRuntime / Core 规则串联为完整 9 层 Run 流程。
- 战斗胜利后通过正式流程生成奖励，领取或跳过后才能继续下潜。
- 非战斗层会清空上一场战斗敌人和手牌，避免商店 / 事件残留战斗画面。
- 正式 HUD 增加奖励、事件、商店、继续下潜、终局入口、试炼推进、死亡拒绝和结局返回动作。
- 键盘 P 根据上下文处理战斗确认、死亡复活、试炼失败和商店馈赠选择；鼠标仍不能直接触碰它。
- 新增完整 Run 冒烟，覆盖全程克制真结局路线和触碰它后的 Boss 残缺真相路线。

验证命令：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 通过。
- `dotnet build --no-restore CoreEchoes.csproj` 通过。
- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn` 通过，`screenshots/run_flow_smoke_result.txt = PASSED`。
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn` 通过，`screenshots/battle_hud_smoke_result.txt = PASSED`。
- Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn` 通过并刷新两档战斗验证截图。
- Godot MCP 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn` 打印 `[SceneFlowSmokeValidation] Passed.`。

手动检查：

- 已目检 `screenshots/run_flow_shop_1920x1080.png`、`screenshots/run_flow_shop_640x360.png`、`screenshots/run_flow_ending_1920x1080.png`、`screenshots/run_flow_ending_640x360.png`；商店和结局阶段主要流程按钮可见，旧战斗残留已清除。

剩余风险：

- 当前完整 Run 冒烟使用验证入口快速结束战斗，证明流程可通而非真实手打平衡已完成。
- 一局 15-25 分钟节奏、Boss / 试炼压力、首局可理解性和正式美术音效仍需后续 O16-C / O17 前人工通关检查。

Git commit 状态和中文 commit 信息：待提交；提交信息建议为 `完成完整Run流程`。
