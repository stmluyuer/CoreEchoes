# AGENTS.md

给 AI / Codex / Claude / Cursor 的最小启动指令。详细规则不要复制到这里，按任务读取 `docs/` 中的源文件。

## 项目不变量

本项目是 Godot 4 游戏项目，默认采用“核心规则层与 Godot 场景表现层分离”的架构：

```text
玩家只能发出输入意图，权威运行时裁定结果，Core 只写规则，Godot 节点/场景层只做同步和表现。
```

如果项目是联机游戏，`[AUTHORITY_MODEL]` 必须明确谁能裁定命中、采集、伤害、死亡、胜负、经济和存档结果。如果项目是单机游戏，也要把“规则裁定”和“UI 表现”分开。

## 进入项目后先读

1. `docs/README.md`
2. 与本任务直接相关的文档：
   - 项目范围：`docs/00_PROJECT_BRIEF.md`
   - 玩法规则：`docs/01_GAME_DESIGN.md`
   - 阶段和阻塞：`docs/02_BACKLOG.md`
   - 架构、测试、Git、日志：`docs/03_DEV_WORKFLOW.md`
   - 当前结构：`docs/04_PROJECT_STRUCTURE.md`
   - 新功能设计：`docs/06_FEATURE_DESIGN.md`
   - 任务顺序：`docs/tasks/MVP_EXECUTION_ORDER.md`

如果用户说“继续做下一个任务”，必须先读：

```text
docs/tasks/MVP_EXECUTION_ORDER.md
docs/02_BACKLOG.md
docs/03_DEV_WORKFLOW.md
```

然后只读取当前里程碑对应的任务文件。

## 上下文使用规则

- `AGENTS.md` 只保存启动规则和硬边界；长流程、命令和细则以 `docs/` 为准。
- 不要一次性读取全部文档；按任务读取最相关的 1 到 3 个源文件。
- 如果文档之间冲突，先以 `docs/README.md` 的信息边界定位权威来源，再更新引用。
- 复杂任务先查成熟方案或官方最佳实践，优先复用可靠库和工具。

## 分层硬规则

### Core

`Game/Core/` 或等价目录只写纯规则，不得引用 Godot 节点、场景树、网络、UI、输入、音频、渲染或物理表现对象。

### Godot / Network / Presentation

Godot 场景层只负责输入采集、网络同步、状态映射、节点生命周期、动画、音效和 UI。不得在 UI、Node、Control、Autoload、MultiplayerSynchronizer、Controller 或 Presentation 中裁定核心结果。

## Core 规则开发

核心规则任务走叙述式 TDD：

```text
Red 行为测试 -> Green 最小实现 -> Refactor -> 测试 -> 本地 commit
```

Given / When / Then 行为注释写进正式测试文件，同时维护 Arrange / Act / Assert 和正式断言。Red 阶段禁止修改生产代码让测试提前通过。

## 变更收尾

修改代码、测试、场景、PackedScene、资源、`project.godot`、导出预设、工具脚本，或修改会影响流程/架构/任务规则的文档后，必须：

1. 运行对应验证命令。
2. 新增或更新 `docs/tasks/logs/YYYY/MM/*.json`。
3. 运行 `python tools/update_task_logs.py`。
4. 将源日志、生成的 `docs/tasks/ai-change-log.json`、`docs/tasks/AI_CHANGELOG.html` 和本次改动一起本地 commit。

只做本地 commit，不执行 push。

