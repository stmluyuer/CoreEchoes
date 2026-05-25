# Game Dev Project Template

这是一个面向 Godot 4 的可复用游戏项目模板；默认写法偏向“核心规则层 + Godot 场景适配层 + 表现层”的结构。联机项目可以直接套用 Host / Server 权威边界，单机项目也可以把本地运行时视为权威执行者。

## 快速使用

1. 把本目录下的 `AGENTS.md`、`docs/`、`tools/` 复制到新项目根目录。
2. 全局替换占位符：
   - `[PROJECT_NAME]`
   - `[GAME_ONE_LINE]`
   - `[TARGET_PLATFORM]`
   - `[TEAM_SIZE]`
   - `[AUTHORITY_MODEL]`
3. 先填写 `docs/00_PROJECT_BRIEF.md`、`docs/01_GAME_DESIGN.md` 和 `docs/02_BACKLOG.md`。
4. 按 `docs/03_DEV_WORKFLOW.md` 建立代码目录、测试命令、Git 规则和任务日志流程。
5. 运行工具链检查模板生成物：

```powershell
python tools/update_feature_docs.py
python tools/update_task_logs.py
```

## 模板内容

| 路径 | 用途 |
|---|---|
| `AGENTS.md` | 给 AI / Codex / Cursor / Claude 的最小启动规则 |
| `docs/README.md` | 文档中心、权威信息边界和读取顺序 |
| `docs/00_PROJECT_BRIEF.md` | 项目定位、平台、团队、MVP 范围和非目标 |
| `docs/01_GAME_DESIGN.md` | 核心体验、循环、规则、输入、UI 和验收 |
| `docs/02_BACKLOG.md` | 阶段、里程碑、优先级、阻塞和下一任务 |
| `docs/03_DEV_WORKFLOW.md` | 架构边界、TDD、测试、Git、日志和验证流程 |
| `docs/04_PROJECT_STRUCTURE.md` | 推荐目录结构和各目录职责 |
| `docs/05_DEBUG_CONSOLE_DESIGN.md` | 游戏内调试控制台和结构化日志模板 |
| `docs/06_FEATURE_DESIGN.md` | 功能设计入口和可视化看板说明 |
| `docs/features/` | 单功能设计文档、模板和生成看板 |
| `docs/tasks/` | 里程碑任务、执行顺序、任务日志和生成变更记录 |
| `tools/` | 任务日志、功能看板、Core 边界检查和 Godot headless/export 工具 |

## 工作流概要

```text
项目简报 -> GDD -> Backlog -> 功能设计 -> 里程碑任务 -> TDD/实现 -> 验证 -> 任务日志 -> 本地 commit
```

复杂任务先查成熟方案或官方最佳实践，再写最小计划。核心规则优先放在不依赖 Godot 节点/场景树的层里测试；Godot 层只做输入、同步、状态映射和表现。每次修改代码、测试、工具、配置或流程规则后，新增单条任务日志并运行 `python tools/update_task_logs.py`。

## 工具链

任务日志：

```powershell
python tools/new_task_log.py --title "任务标题" --actor "codex" --slug "short-slug"
python tools/update_task_logs.py
```

功能设计看板：

```powershell
python tools/update_feature_docs.py
```

Core 边界检查：

```powershell
powershell -ExecutionPolicy Bypass -File tools/check_core_boundaries.ps1 -CorePath "Game/Core"
```

Godot 项目可用性检查：

```powershell
powershell -ExecutionPolicy Bypass -File tools/check_godot_project_available.ps1 -ProjectPath "."
```

Godot Windows 导出包装脚本：

```powershell
powershell -ExecutionPolicy Bypass -File tools/export_godot_windows.ps1 -GodotExe "C:\Path\To\Godot.exe" -ProjectPath "." -Preset "Windows Desktop" -OutputPath "build\Windows\[PROJECT_NAME].exe"
```

## 设计依据

本模板保留“活文档、中心化信息源、短启动文件、按需读取源文档”的方式。Godot 官方项目组织建议把导入素材放在项目目录内并配合版本控制；Godot 项目应提交 `project.godot`、源码、场景、资源和必要导入元数据，忽略 `.godot/`、导出包、构建产物和本地缓存。常见 GDD 模板都把 GDD 定义为随项目演进的 living document。因此模板避免一个超长总文档，改用简短入口和按主题拆分的源文件。

