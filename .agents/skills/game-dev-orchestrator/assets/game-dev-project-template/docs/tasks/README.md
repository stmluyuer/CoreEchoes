# docs/tasks/README.md

这里是 MVP 与后续版本的里程碑任务目录。任务文件只写阶段执行，不重复完整玩法规则。

## 任务索引

| 顺序 | 文件 | 目标 |
|---:|---|---|
| M00 | `M00_SETUP_WORKFLOW.md` | 仓库、文档、Git、目录与架构守门 |
| M01 | `M01_CORE_AND_TESTS.md` | Core 规则模型和测试基础 |
| M02 | `M02_ENGINE_VERTICAL_SLICE.md` | 引擎内最小可玩切片 |
| M03 | `M03_GAMEPLAY_LOOP.md` | 核心玩法循环补齐 |
| M04 | `M04_UI_FEEDBACK.md` | UI、反馈、调试与可玩性 |
| M05 | `M05_BUILD_QA_RELEASE.md` | 构建、QA、试玩记录 |

## 执行原则

1. 先完成 M00 的文档、工具、目录和守门检查。
2. Core 规则使用 Given / When / Then 叙述式 TDD，再接引擎。
3. 网络层只同步输入、状态和事件。
4. Client / UI 不得裁定结果。
5. 每个阶段完成后自动新增或修改 `docs/tasks/logs/YYYY/MM/*.json`，再运行 `python tools/update_task_logs.py`。

## 与功能文档的边界

- `docs/features/Fxxx-*.md` 是功能设计源，负责目标、体验、配置、权限、分层边界和验收。
- `docs/tasks/Mxx*.md` 是执行路线源，负责顺序、前置条件、验证、提交点和任务日志。
- Feature 变更后不默认新增里程碑；只有改变主线顺序、阶段目标或跨多个任务的大范围交付时，才更新或新增 Mxx。

## 任务状态标记

建议使用：

```text
未开始
进行中
在正式 *Tests 的 Red 测试中写入 Given / When / Then
测试中
已完成
阻塞
暂缓
```

## 维护规则

- 如果任务过细，可以合并回 `MVP_EXECUTION_ORDER.md`。
- 如果任务范围变化，先更新 `02_BACKLOG.md`，再更新对应任务文件。
- 不要在任务文件中复制完整玩法设定；玩法设定只维护在 `01_GAME_DESIGN.md`。
- `ai-change-log.json`、`AI_CHANGELOG.html` 是生成物，不手写维护。

