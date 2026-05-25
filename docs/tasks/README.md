# 任务目录

本目录记录 MVP 和后续阶段的执行顺序。当前项目尚未正式启动，因此只保留轻量任务入口，不拆出大量具体里程碑文件。

## 当前任务入口

- [MVP_EXECUTION_ORDER.md](./MVP_EXECUTION_ORDER.md)：当前推荐执行顺序。
- [TEMPLATE_MILESTONE.md](./TEMPLATE_MILESTONE.md)：后续新增具体里程碑时使用的模板。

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
- 文档变更只需要 Markdown 和链接检查。
- 代码、场景、资源或配置变更需要记录验证命令或手动检查结果。
- 当前尚未建立 `docs/tasks/logs/`，任务日志工具引入前不强制写 JSON 日志。
