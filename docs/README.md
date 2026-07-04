# 《地心回响》文档索引

本目录记录当前 Godot .NET 项目的设计源、功能文档、执行顺序和协作流程。项目已经从 Game Jam 赛前通用模板切换为《地心回响》的正式开发基线。

## 先看哪份

日常开发只从这里选 1-3 份，不需要通读整个 `docs/`：

| 你要做什么 | 先看 |
|---|---|
| 判断当前阶段、阻塞、推荐下一步 | [02_BACKLOG.md](./02_BACKLOG.md) |
| 判断执行顺序或是否已收口 | [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) |
| 查某个功能状态 | [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md) |
| 查玩法规则、数值、核心循环 | [01_GAME_DESIGN.md](./01_GAME_DESIGN.md) |
| 查协作、验证、Git、日志规则 | [03_DEV_WORKFLOW.md](./03_DEV_WORKFLOW.md) |
| 查目录职责 | [04_PROJECT_STRUCTURE.md](./04_PROJECT_STRUCTURE.md) |

`docs/tasks/logs/` 和已完成的 `docs/tasks/Mxx*.md` 主要是历史证据或归档产物，不作为日常入口。旧的 AI changelog JSON / HTML 生成物已删除，不再维护。

状态源约定：

- 玩法事实以 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md) 为准。
- 完整策划原文保留在 [《地心回响》策划简案.md](./%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md)。
- 功能状态以 [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md) 为准。
- 执行顺序和下一步以 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准。
- 当前阶段、优先级和阻塞以 [02_BACKLOG.md](./02_BACKLOG.md) 为准。
- `docs/forme/` 是本地忽略的草稿区，不作为正式状态源。

当前 F001-F011 是已完成或已有的工程基础设施；F009 导出检查已收口；F012 起进入《地心回响》正式玩法功能。

## 当前源文档

- [00_PROJECT_BRIEF.md](./00_PROJECT_BRIEF.md)：项目定位、当前阶段、技术基线、Jam 版范围和非目标。
- [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)：《地心回响》玩法事实源，包含核心循环、数值、卡牌、P 键、印记、敌人、Boss、试炼和结局。
- [02_BACKLOG.md](./02_BACKLOG.md)：当前阶段、优先级、候选任务、阻塞和推荐下一步。
- [03_DEV_WORKFLOW.md](./03_DEV_WORKFLOW.md)：开发工作流、架构边界、验证方式、Git 约定和任务日志规则。
- [04_PROJECT_STRUCTURE.md](./04_PROJECT_STRUCTURE.md)：当前 C# 轻量目录、正式玩法目录演进和命名约定。
- [05_DEBUG_CONSOLE_DESIGN.md](./05_DEBUG_CONSOLE_DESIGN.md)：Debug 面板、战斗快照、日志和运行时状态设计。
- [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md)：功能设计索引。
- [《地心回响》策划简案.md](./%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md)：21 天 Game Jam 内容量适配版策划原文。
- [GAME_JAM_EVENT.md](./GAME_JAM_EVENT.md)：赛事流程、参赛作品要求和当前项目约束。
- [COLLABORATION.md](./COLLABORATION.md)：团队在线协作文档与仓库正式文档的同步边界。
- [TEMPLATE_CSHARP_COMMENT_STYLE.md](./TEMPLATE_CSHARP_COMMENT_STYLE.md)：C# 注释风格模板，供 AI 和协作者编写代码时参考。
- [research/STS2-card-design-extraction.md](./research/STS2-card-design-extraction.md)：本地 STS2 卡牌模型、卡池统计和 CoreEchoes 卡牌改造参考。
- [production/](./production/)：美术、音效、程序和关卡制作需求分配表。
- [单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)：当前优先采用的项目框架参考。

## 功能与任务

- [features/README.md](./features/README.md)：功能文档目录说明和新增功能步骤。
- [features/F001-project-baseline.md](./features/F001-project-baseline.md)：工程基础与文档基线。
- [features/F002-input-system.md](./features/F002-input-system.md)：输入系统。
- [features/F003-scene-flow.md](./features/F003-scene-flow.md)：场景切换。
- [features/F004-ui-system.md](./features/F004-ui-system.md)：UI 系统。
- [features/F005-pause-flow.md](./features/F005-pause-flow.md)：暂停流程。
- [features/F006-config-management.md](./features/F006-config-management.md)：配置管理。
- [features/F007-audio-system.md](./features/F007-audio-system.md)：音频系统。
- [features/F008-resource-organization.md](./features/F008-resource-organization.md)：资源组织。
- [features/F009-export-smoke.md](./features/F009-export-smoke.md)：导出检查。
- [features/F010-localization.md](./features/F010-localization.md)：多语言切换。
- [features/F011-main-menu-options.md](./features/F011-main-menu-options.md)：主菜单选项入口。
- [features/F012-card-combat-core.md](./features/F012-card-combat-core.md)：卡牌战斗核心。
- [features/F013-heat-survival-pressure.md](./features/F013-heat-survival-pressure.md)：热值与生存压力。
- [features/F014-p-key-mark-restraint.md](./features/F014-p-key-mark-restraint.md)：P 键诱惑、地心印记与克制回响。
- [features/F015-shop-rewards-deck-growth.md](./features/F015-shop-rewards-deck-growth.md)：商店、奖励与牌组成长。
- [features/F016-dive-events-enemies.md](./features/F016-dive-events-enemies.md)：下潜结构、事件与敌人内容。
- [features/F017-boss-trial-endings.md](./features/F017-boss-trial-endings.md)：终局 Boss、真结局试炼与结局。
- [features/F018-battle-ui-whisper-feedback.md](./features/F018-battle-ui-whisper-feedback.md)：战斗 UI、低语反馈与表现。
- [features/F019-runtime-debug-console.md](./features/F019-runtime-debug-console.md)：运行时调试控制台适配。
- [features/F020-dev-debug-commands.md](./features/F020-dev-debug-commands.md)：开发期控制台调试指令。
- [features/F021-card-reward-preview-archetypes.md](./features/F021-card-reward-preview-archetypes.md)：卡牌奖励预览与构筑分叉。
- [features/F022-deck-preview-card-details.md](./features/F022-deck-preview-card-details.md)：卡组预览与卡牌详情。
- [features/F023-gameplay-config-migration.md](./features/F023-gameplay-config-migration.md)：游戏配置与资源映射迁移，已完成玩法数据、表现资源映射和校验入口收口。
- [features/F024-scene-authored-static-objects.md](./features/F024-scene-authored-static-objects.md)：场景静态对象节点化。
- [features/TEMPLATE-feature-design.md](./features/TEMPLATE-feature-design.md)：后续功能文档模板。
- [tasks/README.md](./tasks/README.md)：任务目录说明。
- [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)：MVP 执行顺序。
- [tasks/M17-runtime-debug-console.md](./tasks/M17-runtime-debug-console.md)：F019 运行时调试控制台适配的里程碑任务拆分。
- [tasks/M18-dev-debug-commands.md](./tasks/M18-dev-debug-commands.md)：F020 开发期控制台调试指令的里程碑任务拆分。
- [tasks/TEMPLATE_MILESTONE.md](./tasks/TEMPLATE_MILESTONE.md)：后续拆分具体里程碑时使用的模板。
- [tasks/TEMPLATE_WORK_HANDOFF.md](./tasks/TEMPLATE_WORK_HANDOFF.md)：重型流程或多人交接时使用的工作内容提交模板。
- [tasks/TEMPLATE_TASK_LOG.json](./tasks/TEMPLATE_TASK_LOG.json)：结构化任务日志模板。
- [tasks/logs/](./tasks/logs/)：按年月存放 `game-task-log-manager` 产出的任务日志源文件。
- [production/README.md](./production/README.md)：制作需求目录说明。
- [production/ART_TASKS.md](./production/ART_TASKS.md)：美术资源需求和 3 位美术的初始分工。
- [production/CARD_UI_STYLE_GUIDE.md](./production/CARD_UI_STYLE_GUIDE.md)：卡牌 UI 视觉结构、卡框分层、绿幕切图和 Godot 落地规范。
- [production/ENEMY_ART_STYLE_GUIDE.md](./production/ENEMY_ART_STYLE_GUIDE.md)：敌人和 Boss 的“地心矿晶硬边风”、AI 生成锚点和无背景交付规范。
- [production/AUDIO_TASKS.md](./production/AUDIO_TASKS.md)：音效 / BGM 需求和 1 位音效的初始分工。
- [production/PROGRAM_TASKS.md](./production/PROGRAM_TASKS.md)：程序需求和 2 位程序的初始分工。
- [production/LEVEL_PLAN.md](./production/LEVEL_PLAN.md)：阶段、关卡、机制和可砍内容规划。

## 本地参考资料

- `STS2/sts2_decompiled/` 是本地反编译研究资料，不是项目源码或依赖；使用时只提炼交互结构、数据组织和场景组织思路，不复制代码、素材、命名、场景文件或专有视觉资源。
- 当前已确认的参考结论：STS2 的卡牌等开发期内容主要是 C# 模型类型 + `ModelDb` + 卡池代码组织，文本和美术再由本地化 / Godot 资源补齐；战斗房间会实例化新的 `combat_room.tscn` 子场景并替换 run 容器中的当前 room，但不是整局切换 Godot 主场景。
- 详细卡牌提取见 [research/STS2-card-design-extraction.md](./research/STS2-card-design-extraction.md)；它是设计参考，不是新的功能状态源。

## 文档约定

- 功能文档描述“做什么、为什么、边界、验收和交付提示”。
- 任务文档描述“先后顺序、切片、验证和阻塞条件”。
- 玩法事实只进入 `01_GAME_DESIGN.md`。
- 阶段、优先级和阻塞进入 `02_BACKLOG.md`。
- 目录职责和命名进入 `04_PROJECT_STRUCTURE.md`。
- 多人脑暴、需求收集和进度流转可先放在线协作文档；确认后的项目事实再同步到仓库 Markdown。
- 美术、音效、程序和关卡制作需求进入 `docs/production/`，不替代玩法事实源或功能文档。
- UI、View、Presenter 只负责请求和展示，不直接裁定生命值、热值、地心印记、克制回响、卡牌效果、奖励、死亡、Boss 强化或结局。
- 当功能进入实现阶段，优先按最小可运行切片推进，并保留手动冒烟或自动验证记录。
- 每次工作完成后都要给出交付说明；是否使用 `game-task-log-manager` 在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新任务日志，按 [03_DEV_WORKFLOW.md](./03_DEV_WORKFLOW.md) 的风险分级决定。
