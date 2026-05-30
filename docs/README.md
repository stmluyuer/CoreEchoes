# SandBox 文档索引

本目录记录当前 Godot .NET 项目的开发框架、功能设计和执行顺序。项目仍处于 Game Jam 正式开始前的预备阶段，文档以“轻量切片”为准：先准备工程基础和通用系统入口，等题目明确后再跑通首个可玩闭环，并逐步把确认下来的规则收进 Core。

当前 O00 / F001 工程基础与文档基线、O01 / F002 输入系统、O02 / F003 场景切换、O03 / F004 UI 系统、O04 / F005 暂停流程、O05 / F006 配置管理和 F010 多语言切换已完成；下一项候选是 O06 / F007 音频系统，同时仍需收口 O08 / F009 导出检查文档。项目仍不预设正式玩法。

## 当前源文档

- [00_PROJECT_BRIEF.md](./00_PROJECT_BRIEF.md)：项目定位、当前阶段、技术基线、允许准备和不做范围。
- [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)：未来玩法规则源；当前只保留结构，不预设正式玩法。
- [02_BACKLOG.md](./02_BACKLOG.md)：当前阶段、优先级、候选通用系统和阻塞。
- [03_DEV_WORKFLOW.md](./03_DEV_WORKFLOW.md)：开发工作流、架构边界、验证方式和 Git 约定。
- [04_PROJECT_STRUCTURE.md](./04_PROJECT_STRUCTURE.md)：当前 C# 轻量目录、后续推荐结构和命名约定。
- [05_DEBUG_CONSOLE_DESIGN.md](./05_DEBUG_CONSOLE_DESIGN.md)：Debug 面板、日志和运行时快照的轻量设计。
- [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md)：功能设计索引。
- [单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)：当前优先采用的项目框架。
- [单机规则型游戏开发框架_Godot完整治理版.md](./单机规则型游戏开发框架_Godot完整治理版.md)：当规则、存档、调试和内容规模变复杂后再参考升级。

## 功能与任务

- [features/README.md](./features/README.md)：功能文档目录说明和新增功能步骤。
- [features/F001-project-baseline.md](./features/F001-project-baseline.md)：P0 工程基础与文档基线，已完成。
- [features/F002-input-system.md](./features/F002-input-system.md)：P0 输入系统。
- [features/F003-scene-flow.md](./features/F003-scene-flow.md)：P0 场景切换。
- [features/F004-ui-system.md](./features/F004-ui-system.md)：P0 UI 系统。
- [features/F005-pause-flow.md](./features/F005-pause-flow.md)：P0 暂停流程。
- [features/F006-config-management.md](./features/F006-config-management.md)：P1 配置管理。
- [features/F007-audio-system.md](./features/F007-audio-system.md)：P1 音频系统。
- [features/F008-resource-organization.md](./features/F008-resource-organization.md)：P1 资源组织。
- [features/F009-export-smoke.md](./features/F009-export-smoke.md)：P1 导出检查。
- [features/F010-localization.md](./features/F010-localization.md)：P1 多语言切换。
- [features/TEMPLATE-feature-design.md](./features/TEMPLATE-feature-design.md)：后续功能文档模板。
- [tasks/README.md](./tasks/README.md)：任务目录说明。
- [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)：MVP 执行顺序。
- [tasks/TEMPLATE_MILESTONE.md](./tasks/TEMPLATE_MILESTONE.md)：后续拆分具体里程碑时使用的模板。
- [tasks/TEMPLATE_WORK_HANDOFF.md](./tasks/TEMPLATE_WORK_HANDOFF.md)：每次工作完成后的工作内容提交模板。
- [tasks/TEMPLATE_TASK_LOG.json](./tasks/TEMPLATE_TASK_LOG.json)：每次文件变更后的结构化任务日志模板。
- [tasks/logs/](./tasks/logs/)：按年月存放 `game-task-log-manager` 产出的任务日志源文件。

## 文档约定

- 功能文档描述“做什么、为什么、边界、验收和交付提示”。
- 任务文档描述“先后顺序、切片、验证和阻塞条件”。
- 玩法事实只进入 `01_GAME_DESIGN.md`；当前题目未定时不要写正式规则。
- 阶段、优先级和阻塞进入 `02_BACKLOG.md`。
- 目录职责和命名进入 `04_PROJECT_STRUCTURE.md`。
- UI、View、Presenter 只负责请求和展示，不直接裁定血量、资源、背包、任务、胜负等 Core 规则。
- 当功能进入实现阶段，优先按最小可运行切片推进，并保留手动冒烟验证记录。
- 每次工作完成后都要提交工作内容说明，并使用 `game-task-log-manager` 在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新任务日志；记录至少覆盖改动文件、验证结果、任务日志状态、Git 状态、剩余风险和下一步。
