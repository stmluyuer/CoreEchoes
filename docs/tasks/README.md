# 任务目录

本目录记录 MVP 和后续阶段的执行顺序。当前项目尚未正式启动，因此只保留轻量任务入口，不拆出大量具体里程碑文件。

## 当前任务入口

- [MVP_EXECUTION_ORDER.md](./MVP_EXECUTION_ORDER.md)：当前推荐执行顺序。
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
- 代码、场景、资源或配置变更需要记录验证命令或手动检查结果；是否写入任务日志按 [docs/03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md) 的风险分级决定。
- 正式功能文档、流程文档、代码、场景、资源、配置、重型流程、多步里程碑、跨层架构调整、Core 规则、存档、导出、发布、第三方库、CI、回滚和热修复，建议或需要按风险使用 `game-task-log-manager` 在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新结构化日志。
- 只有形成完整可回退切片、用户要求提交或当前任务明确需要提交时，才判断是否本地 commit；默认不自动 commit，不自动 push。
- 小型工作可在最终交付中简化说明，不强制使用 [TEMPLATE_WORK_HANDOFF.md](./TEMPLATE_WORK_HANDOFF.md)。
- 当前尚未建立可复跑的自动生成工具；`ai-change-log.json` 和 `AI_CHANGELOG.html` 若存在，视为历史生成物或临时输出，不作为当前权威状态源。后续若恢复 AI changelog 生成流程，应先补工具说明、输入源、运行命令和生成物校验方式。
