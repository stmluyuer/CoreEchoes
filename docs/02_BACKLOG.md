# Backlog

本文档记录《地心回响》当前阶段、候选任务、优先级和阻塞。玩法事实进入 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)，功能边界进入 [docs/features/](./features/)，执行顺序进入 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)。

## 当前阶段

- 阶段：O16-D 卡牌奖励预览与构筑分叉已完成，进入 O17 导出准备前的手打复核。
- 游戏目标：《地心回响》21 天 Game Jam 短流程卡牌构筑地下探索。
- 当前框架：[单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)。
- 当前原则：先用最小可运行链路跑通“打牌、压热值、忍住不要碰 P 键”，再扩内容和表现。

## 优先级定义

| 优先级 | 含义 |
|---|---|
| P0 | 必须支撑最小可玩闭环或终局主题回收 |
| P1 | Jam 版重要体验、调试、导出或内容完整性 |
| P2 | 可选扩展，时间不足时延后 |

## 已完成基础设施

| 系统 | 状态 | 文档 |
|---|---|---|
| 工程基础与文档基线 | Done | [F001](./features/F001-project-baseline.md) |
| 输入系统 | Done | [F002](./features/F002-input-system.md) |
| 场景切换 | Done | [F003](./features/F003-scene-flow.md) |
| UI 系统 | Done | [F004](./features/F004-ui-system.md) |
| 暂停流程 | Done | [F005](./features/F005-pause-flow.md) |
| 配置管理 | Done | [F006](./features/F006-config-management.md) |
| 音频系统 | Done | [F007](./features/F007-audio-system.md) |
| 资源组织 | Done | [F008](./features/F008-resource-organization.md) |
| 多语言切换 | Done | [F010](./features/F010-localization.md) |
| 主菜单选项入口 | Done | [F011](./features/F011-main-menu-options.md) |
| 导出检查 | Done | [F009](./features/F009-export-smoke.md) |

## P0：首个可玩闭环

| 顺序 | 功能 | 状态 | 说明 |
|---|---|---|---|
| O09 | [F012 卡牌战斗核心](./features/F012-card-combat-core.md) | Done | 最小 Core 战斗、Runtime、验证场景、点击兜底和基础拖拽出牌已完成 |
| O10 | [F013 热值与生存压力](./features/F013-heat-survival-pressure.md) | Done | 热值范围、阶段惩罚、层间升温、死亡入口和最小验证场景展示已完成 |
| O11 | [F014 P 键诱惑、地心印记与克制回响](./features/F014-p-key-mark-restraint.md) | Done | Core 诱惑状态、战斗 / 商店 / 死亡规则、克制回响、Runtime / 输入 / 场景冒烟已完成 |
| O12 | [F015 商店、奖励与牌组成长](./features/F015-shop-rewards-deck-growth.md) | Done | Core 奖励 / 商店 / 牌组成长、Runtime 快照和最小验证场景已完成 |
| O13 | [F016 下潜结构、事件与敌人内容](./features/F016-dive-events-enemies.md) | Done | 9 层固定线性推进、3 个事件、4 种普通敌人与 1 个精英已完成 |
| O14 | [F017 终局 Boss、真结局试炼与结局](./features/F017-boss-trial-endings.md) | Done | Core 终局路线、地心之影、印记强化、暗黑卡回收、真结局试炼、3 个结局和 Runtime 快照已完成 |
| O15 | [F018 战斗 UI、低语反馈与表现](./features/F018-battle-ui-whisper-feedback.md) | Done | 正式 HUD、手牌请求、P 键低语、边缘反馈、奖励 / 商店 / 终局状态入口和冒烟验证已完成 |
| O16-A | [正式战斗入口接入](./tasks/M16-polish-playtest-content-cut.md) | Done | 主菜单开始游戏进入 `res://scenes/combat_scene.tscn`，挂接 Battle HUD 与 CombatRuntime 默认战斗 |
| O16-B | [完整可通关 Run 流程](./tasks/M16-polish-playtest-content-cut.md) | Done | 正式 HUD 已能串联战斗、奖励、事件、商店、继续下潜、Boss / 试炼、结局和返回主菜单；完整 Run 冒烟覆盖两条终局路线 |
| O16-C | [人工通关调参、修 Bug 和内容压缩](./tasks/O16-C-playtest-tuning-checklist.md) | Done | 自动回归和三档截图收口已完成；修复结局阶段保留战斗控件的误导；真实手打一局仍需 O17 前人工复核 |
| O16-D | [F021 卡牌奖励预览与构筑分叉](./features/F021-card-reward-preview-archetypes.md) | Done | 战斗结束三选一奖励显示费用、目标、效果和标签；奖励池卡牌补齐可执行效果，候选尽量按主流派拉开差异 |

## P1：体验收口

- 人工通关调参：已有 [O16-C 检查清单](./tasks/O16-C-playtest-tuning-checklist.md)；O17 导出前仍建议用正式 HUD 手打一局，重点确认 F021 后的奖励预览是否足够清楚、每局构筑是否开始出现分叉，并记录过难 / 过长 / 不清楚节点。
- 最终 Windows Desktop 导出包复查和提交材料准备。
- 卡牌、敌人、事件和 Boss 的数值调参。
- 战斗 UI 适配 1920x1080 和 640x360。
- 关键音效、美术占位、P 键发光与跳动反馈。
- 新手第一层引导和首局可理解性检查。
- Jam 页面素材、截图和 GIF 准备。
- [F019 运行时调试控制台适配](./features/F019-runtime-debug-console.md)：Done。当前可以在开发 / Debug 运行中查看战斗、Run、P 键、终局、事件和日志；首版保持只读，不改权威状态。
- [F020 开发期控制台调试指令](./features/F020-dev-debug-commands.md)：Done。当前可以在开发 / Debug 运行中用 `dbg` 指令快速构造热值、生命、金币、P 键、奖励、商店、Run 和终局状态，正式导出默认禁用。

## P2：暂缓

- 完整污染卡牌系统。
- 更多卡牌、敌人、精英和事件链。
- 复杂地图路线分支。
- 角色外观多阶段变化。
- 动态音乐分层。
- 完整存档、局外成长和长期内容管线。
- 自动化发布和 CI。
- 账号、联网、排行榜、云存档或任何联网功能。

## 当前推荐下一任务

```text
O17 前人工手打复核，然后进行 Windows Desktop 导出、启动冒烟和提交材料
```

理由：O16-C 已完成自动回归、三档截图检查、提交前体验清单和关键 P1 UI 收口；O16-D 已针对手打反馈补齐奖励可读性和构筑分叉；O17-A F019 调试控制台和 O17-B F020 开发期调试指令均已完成。下一步应先用当前版本手打一局确认奖励选择是否“看得懂、有分叉”，再导出 Windows Desktop 包并完成启动、主菜单和正式流程入口复核。

F009 导出检查已完成；后续正式提交前只保留最终导出包、提交材料和平台要求复查。

## 阻塞与风险

- 完整 Run 自动冒烟已覆盖流程连通性，但真实手打节奏、数值压力、奖励选择乐趣和首局可理解性仍需要按 O16-C / O16-D 目标在 O17 导出前人工复核。
- 正式 HUD 已有 MVP 版本；正式美术、正式音效、完整本地化、Boss / 试炼节奏、终局长演出和通关手感仍需 O16 / O17 收口。
- Boss 数值、试炼热值、结局文本和通关节奏仍需 O16 调参和人工通关检查。
- F012 卡牌数据仍为 Core 代码内常量；后续内容扩展时需要评估是否迁移到数据资源。
- 赛事提交平台、压缩格式、目标平台和截止时区仍需以官方页面为准。
- Godot 显示工程名、Windows 导出默认文件名、C# assembly 和工程文件名已统一为 `CoreEchoes`。
- 正式美术、音效和字体授权需要按 [F008](./features/F008-resource-organization.md) 继续记录。

## 状态维护规则

- 玩法规则一律进入 `01_GAME_DESIGN.md`。
- 具体功能边界进入 `docs/features/Fxxx-*.md`。
- 具体功能状态进入 `06_FEATURE_DESIGN.md`。
- 执行顺序进入 `docs/tasks/MVP_EXECUTION_ORDER.md`。
- 当前文件只维护阶段、优先级、候选项、阻塞和当前推荐下一步。
