# docs/README.md

这里是 `[PROJECT_NAME]` 的文档中心。

文档维护目标：

- 保持项目范围清晰。
- 保持玩法规则集中。
- 保持 Core / Godot Scene / Network / UI / Presentation 分层边界清晰。
- 让 AI 编码助手知道先看什么、改哪里、怎么测试、怎么提交。
- 降低 AI 初始上下文长度，避免重复规则造成遗漏、冲突或幻觉。

## AI 上下文策略

`AGENTS.md` 是最小启动索引，只保留项目不变量、硬边界和收尾要求；详细规则以本文档索引到的源文件为准。

AI 执行任务时应按需读取文档：

- 先读 `docs/README.md` 定位权威来源。
- 再读与当前任务直接相关的 1 到 3 个源文件。
- 不要一次性读取全部文档，也不要把玩法、Backlog、任务顺序和工作流规则互相复制。
- 如果文档之间出现冲突，先按“信息边界”找到唯一源文件，再以该源文件为准更新其他引用。

## 文档索引

| 文档 | 什么时候看 | 什么时候更新 |
|---|---|---|
| `00_PROJECT_BRIEF.md` | 确认项目目标、MVP、P0/P1/P2 | 范围、平台、团队、首版目标变化时 |
| `01_GAME_DESIGN.md` | 实现玩法规则前 | 玩法事实、数值、交互、胜负、AI 行为变化时 |
| `02_BACKLOG.md` | 安排阶段与任务优先级 | 任务状态、阻塞、阶段目标变化时 |
| `03_DEV_WORKFLOW.md` | 编码、测试、Git、架构边界前 | 架构、测试命令、目录约定、协作规则变化时 |
| `04_PROJECT_STRUCTURE.md` | 查看当前仓库目录结构 | 目录布局、可提交目录或忽略规则变化时 |
| `05_DEBUG_CONSOLE_DESIGN.md` | 设计游戏内调试控制台、结构化日志、Trace 时 | 调试能力、日志结构、接入点或验收变化时 |
| `06_FEATURE_DESIGN.md` | 查看功能设计入口和看板 | 新功能索引、维护规则或功能看板流程变化时 |
| `features/Fxxx-*.md` | 设计或实现某个具体功能前 | 该功能目标、边界、配置、流程、验收变化时 |
| `features/FEATURES.html` | 可视化查看功能状态 | 由 `tools/update_feature_docs.py` 生成，不手写 |
| `tasks/README.md` | 查看任务文件索引 | 新增或合并任务文件时 |
| `tasks/MVP_EXECUTION_ORDER.md` | 判断下一步做什么 | MVP 顺序或推荐下一任务变化时 |
| `tasks/Mxx*.md` | 执行具体里程碑 | 该里程碑范围、验收、测试策略变化时 |
| `tasks/logs/YYYY/MM/*.json` | 每次任务结束记录的唯一手写源 | 每完成一次可提交任务时 |
| `tasks/AI_CHANGELOG.html` | 查看生成后的可视化任务日志 | 由 `tools/update_task_logs.py` 生成，不手写 |

## 信息边界

### 范围与优先级

写在：

```text
docs/00_PROJECT_BRIEF.md
docs/02_BACKLOG.md
```

不要写进 GDD。

### 玩法规则

写在：

```text
docs/01_GAME_DESIGN.md
```

不要把完整玩法规则复制到 Backlog、任务文件或功能文档。

### 架构、分层、测试、Git

写在：

```text
docs/03_DEV_WORKFLOW.md
```

任务文件只引用它，不重复全文。

### 新增功能设计

入口写在：

```text
docs/06_FEATURE_DESIGN.md
docs/features/Fxxx-*.md
```

功能文档写“做什么、为什么、体验和设计边界”；任务文档写“什么时候做、按什么顺序做、怎么验证和提交”。

本地功能看板由以下命令刷新：

```powershell
python tools/update_feature_docs.py
```

### 任务执行顺序

写在：

```text
docs/tasks/MVP_EXECUTION_ORDER.md
docs/tasks/Mxx*.md
```

不要写进 GDD。

## 当前架构关键词

```text
Pure Rules Core
Input Command
State Snapshot
Game Event
Godot Adapter
Presentation
Narrative TDD
Smoke Tests
```

## 文档维护规则

1. 只维护一套活跃文档入口。
2. 不同时维护重复的 PRD / GDD / Backlog / Task 内容。
3. 玩法规则只维护在 `01_GAME_DESIGN.md` 或明确的规则子文档。
4. 核心规则任务必须走 Given / When / Then 叙述式 TDD。
5. 网络任务优先做可运行冒烟测试。
6. 表现任务必须保留人工试玩验证点。
7. 每完成一个可提交任务，新增或更新 `docs/tasks/logs/YYYY/MM/*.json`，再运行 `python tools/update_task_logs.py`。

