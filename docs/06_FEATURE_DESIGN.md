# 功能设计索引

本索引跟踪当前项目的功能文档。状态值暂定为：

- `Draft`：设计草案，可用于实现准备，但仍允许根据首个切片调整。
- `Ready`：边界、验收和切片足够清晰，可以直接进入实现。
- `In Progress`：正在实现。
- `Done`：已实现并通过对应验证。

本文件是功能状态的权威索引；`README.md`、`docs/README.md` 和 `02_BACKLOG.md` 只写摘要或下一步，不重复维护完整验收记录。执行顺序仍以 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准。

## 已完成或已有基础设施

| ID | 功能 | 状态 | 优先级 | 说明 |
|---|---|---|---|---|
| F001 | [工程基础与文档基线](./features/F001-project-baseline.md) | Done | P0 | 文档入口、当前状态、目录职责、Backlog 和任务入口。 |
| F002 | [输入系统](./features/F002-input-system.md) | Done | P0 | 通用 InputMap、输入请求和命令转换边界。 |
| F003 | [场景切换](./features/F003-scene-flow.md) | Done | P0 | 主菜单、游戏占位场景和最小返回边界。 |
| F004 | [UI 系统](./features/F004-ui-system.md) | Done | P0 | 主菜单、HUD、暂停菜单、弹窗、Toast 和 Theme 的轻量骨架。 |
| F005 | [暂停流程](./features/F005-pause-flow.md) | Done | P0 | 暂停、恢复和返回主菜单前清理暂停状态。 |
| F006 | [配置管理](./features/F006-config-management.md) | Done | P1 | `user://settings.json` 读写、默认值、校验和冒烟验证。 |
| F007 | [音频系统](./features/F007-audio-system.md) | Done | P1 | BGM / SFX / UI 总线、`AudioManager`、配置音量应用和冒烟验证。 |
| F008 | [资源组织](./features/F008-resource-organization.md) | Done | P1 | 目录、命名、第三方资源和导入约定。 |
| F009 | [导出检查](./features/F009-export-smoke.md) | Done | P1 | Windows Desktop 基础 preset、导出检查和本地冒烟准备已收口。 |
| F010 | [多语言切换](./features/F010-localization.md) | Done | P1 | 基于配置管理的中英文切换和基础 UI 文案本地化。 |
| F011 | [主菜单选项入口](./features/F011-main-menu-options.md) | Done | P1 | 主菜单选项面板、音量、显示、语言和占位分类入口。 |

## 正式玩法功能

| ID | 功能 | 状态 | 优先级 | 实现顺序 | 说明 |
|---|---|---|---|---|---|
| F012 | [卡牌战斗核心](./features/F012-card-combat-core.md) | Done | P0 | O09 | 最小 Core 战斗、Runtime、验证场景、点击兜底和基础拖拽出牌已完成，并通过 Core 测试与 Godot 冒烟。 |
| F013 | [热值与生存压力](./features/F013-heat-survival-pressure.md) | Done | P0 | O10 | 热值范围、层间升温、回合升温、阶段惩罚、死亡入口和最小验证场景展示已完成。 |
| F014 | [P 键诱惑、地心印记与克制回响](./features/F014-p-key-mark-restraint.md) | Done | P0 | O11 | Core 规则、Runtime 转发、`temptation` 输入、最小验证场景和 Godot 冒烟已完成。 |
| F015 | [商店、奖励与牌组成长](./features/F015-shop-rewards-deck-growth.md) | Done | P0 | O12 | Core 奖励 / 商店 / 牌组成长、Runtime 快照和最小验证场景已完成。 |
| F016 | [下潜结构、事件与敌人内容](./features/F016-dive-events-enemies.md) | Done | P0 | O13 | 9 层固定线性推进、3 个事件、4 种普通敌人、1 个精英、Runtime 快照和验证场景已完成。 |
| F017 | [终局 Boss、真结局试炼与结局](./features/F017-boss-trial-endings.md) | Done | P0 | O14 | Core 终局路线、地心之影、印记强化、暗黑卡回收、地心回生、真结局试炼、3 个结局、Runtime 快照和验证场景已完成。 |
| F018 | [战斗 UI、低语反馈与表现](./features/F018-battle-ui-whisper-feedback.md) | Done | P1 | O15 | 正式 HUD、手牌请求、P 键低语、印记/回响显示、边缘反馈、音频请求、奖励 / 商店 / 终局状态入口和冒烟验证已完成。 |
| F021 | [卡牌奖励预览与构筑分叉](./features/F021-card-reward-preview-archetypes.md) | Done | P1 | O16-D | 战斗奖励按钮改为简易卡牌预览，候选暴露效果 / 费用 / 标签，首批可获得卡补齐可执行效果，并让三选一尽量呈现不同主流派。 |
| F022 | [卡组预览与卡牌详情](./features/F022-deck-preview-card-details.md) | Done | P1 | O16-E | 已实现只读卡组 / 抽牌堆 / 弃牌堆预览、动态卡牌网格、排序、第二层详情、升级预览、输入阻断、三档截图 smoke 和本地化文案；抽牌堆使用稳定展示顺序，不暴露未来抽牌顺序。 |
| F023 | [游戏配置与资源映射迁移](./features/F023-gameplay-config-migration.md) | Done | P1 | O18-A | 玩法数据、表现资源映射和校验入口已迁移到 JSON / manifest；已移除已迁移域的代码内硬编码兜底。 |
| F024 | [场景静态对象节点化](./features/F024-scene-authored-static-objects.md) | Done | P1 | O18-B | Battle HUD 固定结构、DeckPreviewOverlay 固定结构、手牌卡模板和敌人表现卡模板已迁入 `.tscn`；动态内容仍来自 Runtime 快照，工具面板不纳入本轮收口。 |
| F025 | [独立结束回合交互组件](./features/F025-independent-end-turn-control.md) | Done | P1 | 已实现 | 采用外围响应式布局、右下锚定 Dock 和独立场景组件；保留原生 Button 输入语义，组件只发出意图，Runtime / Core 继续裁定回合。 |

## 调试与导出辅助

| ID | 功能 | 状态 | 优先级 | 实现顺序 | 说明 |
|---|---|---|---|---|---|
| F019 | [运行时调试控制台适配](./features/F019-runtime-debug-console.md) | Done | P1 | O17-A | 已基于 `RuntimeConsole` 接入只读 Runtime provider、Combat / Run / P 键 / 终局快照命令、事件 / 日志缓冲、命令历史、焦点处理和正式导出默认禁用边界。 |
| F020 | [开发期控制台调试指令](./features/F020-dev-debug-commands.md) | Done | P1 | O17-B | 已实现无 `dbg` 前缀的可变状态指令、安全门、默认检查点、状态 / 流程 / 内容 / 截图 / dump 辅助命令、Core / Runtime 调试入口和验证；仅开发 / Debug 可用，不进入正式导出默认能力。 |

## 功能文档边界

- 玩法事实进入 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)。
- F012-F024 只描述各功能的目标、非目标、影响层、权威风险、验收标准和实现提示。
- 不把完整策划案复制进每个功能文档。
- 不因为新增功能文档自动创建代码目录；目录按实现切片实际需要创建。
- 功能状态更新后，同步 [02_BACKLOG.md](./02_BACKLOG.md) 和 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 的摘要。
