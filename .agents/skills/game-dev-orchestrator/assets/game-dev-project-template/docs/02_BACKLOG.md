# 02_BACKLOG.md

本文档只记录阶段、任务、优先级、阻塞和下一步。不写完整玩法规则。

## 当前阶段

阶段：`[CURRENT_PHASE]`

当前框架：`[ARCHITECTURE_NAME]`

第一版目标：

```text
[MVP_GOAL]
```

## 里程碑总览

| 顺序 | 文件 | 目标 | 状态 |
|---:|---|---|---|
| M00 | `tasks/M00_SETUP_WORKFLOW.md` | 仓库、文档、Git、目录与架构守门 | 未开始 |
| M01 | `tasks/M01_CORE_AND_TESTS.md` | Core 规则骨架和测试基础 | 未开始 |
| M02 | `tasks/M02_GODOT_VERTICAL_SLICE.md` | Godot 内最小可玩切片 | 未开始 |
| M03 | `tasks/M03_GAMEPLAY_LOOP.md` | 核心循环补齐 | 未开始 |
| M04 | `tasks/M04_UI_FEEDBACK.md` | UI、反馈、调试和可玩性 | 未开始 |
| M05 | `tasks/M05_BUILD_QA_RELEASE.md` | 构建、QA、试玩记录 | 未开始 |

## P0 任务

### P0-A：框架与测试基础

- 创建 Core 规则目录。
- 创建测试目录。
- 建立 Core 不引用 Godot 场景 / 网络 / UI 的检查。
- 建立任务日志模板。
- 建立 Git 分支规则。

### P0-B：Core 对局 / 关卡模型

- `[CORE_MODEL_1]`
- `[CORE_MODEL_2]`
- `[CORE_MODEL_3]`

### P0-C：Godot 最小切片

- 场景或关卡入口。
- 玩家对象或主控对象。
- 输入到 Core Command 的映射。
- Core State 到表现层的映射。

### P0-D：核心玩法闭环

- `[LOOP_TASK_1]`
- `[LOOP_TASK_2]`
- `[LOOP_TASK_3]`

### P0-E：构建与冒烟

- 本地构建。
- 人工试玩清单。
- 自动化测试或最小冒烟测试。

## P1 任务

- `[P1_TASK_1]`
- `[P1_TASK_2]`
- `[P1_TASK_3]`

## P2 任务

- `[P2_TASK_1]`
- `[P2_TASK_2]`
- `[P2_TASK_3]`

## 当前推荐下一任务

```text
M00：仓库与 AI 工作流
```

理由：先固定文档、目录、测试和日志流程，后续 AI 才能稳定协作。

## 当前阻塞

- `[BLOCKER_OR_NONE]`

## 推荐默认值

- Godot 版本：`[GODOT_VERSION]`
- 测试框架：`[TEST_FRAMEWORK]`
- 构建目标：`[BUILD_TARGET]`

