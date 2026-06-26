# 任务目录

本目录记录 MVP 和后续阶段的执行顺序。当前项目已确定为《地心回响》，任务顺序从通用工程基础转入正式玩法闭环。

## 日常入口

- 当前执行顺序和推荐下一步只看 [MVP_EXECUTION_ORDER.md](./MVP_EXECUTION_ORDER.md)。
- 已完成的 `Mxx*.md` / `Oxx*.md` 是历史任务档案，用来追溯当时的切片、验收和验证，不作为当前状态入口。
- [logs/](./logs/) 是结构化任务日志归档；需要查验证证据或交接记录时再看。
- 旧的 `ai-change-log.json` 和 `AI_CHANGELOG.html` 生成物已删除；当前不维护汇总生成物。

## 任务档案

- [MVP_EXECUTION_ORDER.md](./MVP_EXECUTION_ORDER.md)：当前推荐执行顺序。
- [M09-card-combat-core.md](./M09-card-combat-core.md)：F012 卡牌战斗核心的里程碑任务拆分。
- [M10-heat-survival-pressure.md](./M10-heat-survival-pressure.md)：F013 热值与生存压力的里程碑任务拆分。
- [M11-p-key-mark-restraint.md](./M11-p-key-mark-restraint.md)：F014 P 键诱惑、地心印记与克制回响的里程碑任务拆分。
- [M12-shop-rewards-deck-growth.md](./M12-shop-rewards-deck-growth.md)：F015 商店、奖励与牌组成长的里程碑任务拆分。
- [M13-dive-events-enemies.md](./M13-dive-events-enemies.md)：F016 下潜结构、事件与敌人内容的里程碑任务拆分。
- [M14-boss-trial-endings.md](./M14-boss-trial-endings.md)：F017 终局 Boss、真结局试炼与结局的里程碑任务拆分。
- [M15-battle-ui-whisper-feedback.md](./M15-battle-ui-whisper-feedback.md)：F018 战斗 UI、低语反馈与表现的里程碑任务拆分。
- [M16-polish-playtest-content-cut.md](./M16-polish-playtest-content-cut.md)：O16-B 完整可通关 Run 流程的里程碑任务拆分。
- [O16-C-playtest-tuning-checklist.md](./O16-C-playtest-tuning-checklist.md)：O16-C 人工通关调参、Bug 修复和提交前体验收口检查清单。
- [M17-runtime-debug-console.md](./M17-runtime-debug-console.md)：F019 运行时调试控制台适配的里程碑任务拆分。
- [M18-dev-debug-commands.md](./M18-dev-debug-commands.md)：F020 开发期控制台调试指令的里程碑任务拆分。
- [M19-deck-preview-card-details.md](./M19-deck-preview-card-details.md)：F022 卡组预览与卡牌详情的里程碑任务拆分。
- [TEMPLATE_MILESTONE.md](./TEMPLATE_MILESTONE.md)：后续新增具体里程碑时使用的模板。
- [TEMPLATE_WORK_HANDOFF.md](./TEMPLATE_WORK_HANDOFF.md)：重型流程或多人交接时使用的工作内容提交模板。
- [TEMPLATE_TASK_LOG.json](./TEMPLATE_TASK_LOG.json)：值得追踪的工作切片所使用的结构化任务日志模板。
- [logs/](./logs/)：按年份和月份存放 `game-task-log-manager` 产出的任务日志源文件。

## 与其他文档的边界

- `docs/00_PROJECT_BRIEF.md`：项目范围、阶段、非目标。
- `docs/01_GAME_DESIGN.md`：正式玩法事实。
- `docs/02_BACKLOG.md`：优先级、候选任务、阻塞。
- `docs/03_DEV_WORKFLOW.md`：架构、测试、Git、验证和日志规则。
- `docs/features/Fxxx-*.md`：功能目标、边界、验收和交接。
- `docs/tasks/Mxx*.md`：具体里程碑的执行步骤、前置条件和验证。

## 当前执行主线摘要

```text
已完成基础设施 F001-F011
-> F009 导出检查已收口
-> F012 卡牌战斗核心已完成（详见 [M09](./M09-card-combat-core.md)）
-> F013 热值与生存压力已完成（详见 [M10](./M10-heat-survival-pressure.md)）
-> F014 P 键诱惑、地心印记与克制回响（详见 [M11](./M11-p-key-mark-restraint.md)）
-> F015 商店、奖励与牌组成长已完成（详见 [M12](./M12-shop-rewards-deck-growth.md)）
-> F016 下潜结构、事件与敌人内容已完成（详见 [M13](./M13-dive-events-enemies.md)）
-> F017 终局 Boss、真结局试炼与结局已完成（详见 [M14](./M14-boss-trial-endings.md)）
-> F018 战斗 UI、低语反馈与表现已完成（详见 [M15](./M15-battle-ui-whisper-feedback.md)）
-> O16-B 完整可通关 Run 流程已完成（详见 [M16](./M16-polish-playtest-content-cut.md)）
-> O16-C 人工通关调参、修 Bug 和内容压缩已完成自动与人工复核（详见 [O16-C 检查清单](./O16-C-playtest-tuning-checklist.md)）
-> O17-A 运行时调试控制台适配已完成（详见 [M17](./M17-runtime-debug-console.md)）
-> O17-B 开发期控制台调试指令已完成（详见 [M18](./M18-dev-debug-commands.md)）
-> O17 Windows Desktop 导出和启动冒烟已完成
-> MVP / Jam 版主线收口完成；F022 只读卡组预览已完成（详见 [M19](./M19-deck-preview-card-details.md)）
-> F023 游戏配置与资源映射迁移已完成
-> F024 场景静态对象节点化已完成
```

## 任务文件何时拆分

保持 `MVP_EXECUTION_ORDER.md` 为主，直到出现以下情况再新增 `Mxx*.md`：

- 某个阶段需要多天或多个提交完成。
- 涉及 Core、Runtime、UI、资源、工具等多层协作。
- 有明确前置条件、阻塞或验收命令。
- 需要记录比执行顺序更详细的验证和交接。

## 状态标记

建议使用：

```text
未开始
草案
Ready
进行中
验证中
已完成
阻塞
暂缓
```

## 维护规则

- 不在任务文件中复制完整玩法规则。
- 不因为新增功能文档自动新增里程碑。
- 文档变更需要 Markdown、路径和链接检查；小型文案、typo 和说明整理不强制任务日志。
- 代码、场景、资源或配置变更需要记录验证命令或手动检查结果。
- 正式功能文档、流程文档、代码、场景、资源、配置、重型流程、多步里程碑、跨层架构调整、Core 规则、存档、导出、发布、第三方库、CI、回滚和热修复，建议或需要按风险使用 `game-task-log-manager` 在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新结构化日志。
- 只有形成完整可回退切片、用户要求提交或当前任务明确需要提交时，才判断是否本地 commit；默认不自动 commit，不自动 push。
- 当前尚未建立可复跑的自动生成工具；不维护 `ai-change-log.json` 或 `AI_CHANGELOG.html` 这类汇总生成物。
