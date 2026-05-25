# SandBox

这是一个 Game Jam 尚未开始前准备使用的 Godot 项目仓库。

当前还没有 Game Jam 题目、正式玩法、资源体系、已实现的 UI 流程或发布配置。仓库主要用于提前准备 Godot 工程基础文件、示例场景，以及开赛后可能会参考的项目组织文档。

在 Game Jam 正式开始前，不在这里预设具体游戏主题、核心机制或美术方向。

## 当前状态

- Godot 工程已初始化。
- 默认运行场景为 `res://scenes/simple_mcp_scene.tscn`。
- 当前场景只包含基础 `Node2D`、`Camera2D`、`Label` 和 `ColorRect`，用于确认项目可以正常打开和运行，不代表正式游戏内容。
- `docs/` 目录中保留了游戏开发流程和工程治理相关文档，并已补齐预启动阶段的文档骨架与通用功能设计，后续可按项目复杂度选择参考。
- 暂未建立正式的 gameplay、资源导入、存档、设置、测试或构建发布流程。

## 项目结构

```text
.
+-- project.godot
+-- AGENTS.md
+-- scenes/
|   +-- simple_mcp_scene.tscn
+-- addons/
|   +-- README.md
+-- game/
|   +-- README.md
+-- assets/
|   +-- README.md
|   +-- third_party/
|       +-- sources.md
|       +-- licenses/
|           +-- README.md
+-- docs/
|   +-- 单机规则型游戏开发框架_Godot轻量切片版.md
|   +-- 单机规则型游戏开发框架_Godot完整治理版.md
|   +-- README.md
|   +-- 00_PROJECT_BRIEF.md
|   +-- 01_GAME_DESIGN.md
|   +-- 02_BACKLOG.md
|   +-- 03_DEV_WORKFLOW.md
|   +-- 04_PROJECT_STRUCTURE.md
|   +-- 05_DEBUG_CONSOLE_DESIGN.md
|   +-- 06_FEATURE_DESIGN.md
|   +-- features/
|   |   +-- README.md
|   |   +-- F001-project-baseline.md
|   |   +-- F002-input-system.md
|   |   +-- F003-scene-flow.md
|   |   +-- F004-ui-system.md
|   |   +-- F005-pause-flow.md
|   |   +-- F006-config-management.md
|   |   +-- F007-audio-system.md
|   |   +-- F008-resource-organization.md
|   |   +-- F009-export-smoke.md
|   |   +-- TEMPLATE-feature-design.md
|   +-- tasks/
|       +-- README.md
|       +-- MVP_EXECUTION_ORDER.md
|       +-- TEMPLATE_MILESTONE.md
+-- icon.svg
+-- README.md
```

当前仓库采用 .NET/C# 轻量目录版：只保留入口场景、文档、插件占位、全局素材入口和未来玩法内容入口。更完整的 `autoload/`、`core/`、`ui/`、`resources/`、`tests/` 等结构暂不创建，等 Game Jam 题目和玩法边界明确后，再按 `docs/04_PROJECT_STRUCTURE.md` 的 C# 进阶版替换。

## 环境

- Godot：项目配置面向 Godot 4.x。
- 渲染方式：当前使用 `gl_compatibility`。
- 物理引擎：当前配置为 Jolt Physics。

如果本地 Godot 版本和项目配置不一致，优先通过 Godot 编辑器打开项目并查看导入或升级提示，不建议直接手改 `project.godot` 中不熟悉的配置项。

## 运行

1. 使用 Godot 打开本仓库目录。
2. 打开项目后运行主场景。
3. 如果需要手动打开场景，选择 `scenes/simple_mcp_scene.tscn`。

## 开发约定

- 开赛前保持项目结构简单，避免过早拆分大量目录。
- 当前轻量目录只作为 C# 项目承载入口，不预设正式玩法、UI、存档、测试或发布系统。
- Game Jam 题目公布后，再确定玩法规则、系统边界和任务记录方式。
- 玩法规则、系统边界和任务记录可优先写入 `docs/`。
- 新增场景、脚本、资源时，尽量保持命名清晰，避免使用临时文件名长期留在仓库中。
- Godot 生成缓存、导出包、本地构建产物和私人 IDE 配置不应提交。

## Game Jam 开始前可以准备的内容

开赛前可以准备通用系统和工程基础，但不应提前实现依赖题目或具体玩法的内容。

- 输入系统：整理键盘、手柄、鼠标输入映射，预留移动、确认、取消、暂停等通用动作。
- UI 系统：准备基础 UI 根节点、菜单层级、弹窗、按钮样式、字体配置和可复用控件。
- 音频系统：准备音乐、音效的播放入口，区分 BGM、SFX、UI 音效等总线或音量控制。
- 场景切换：准备主菜单、游戏场景、加载或过渡场景之间的切换方式。
- 暂停流程：准备暂停、恢复、返回主菜单、退出游戏等基础行为。
- 配置管理：准备音量、窗口模式、分辨率、语言等通用设置的读写方式。
- 资源组织：提前规划 `scenes/`、`game/`、`assets/`、`ui/`、`autoload/` 等目录，但等实际需要时再创建。
- 导出检查：确认目标平台、导出模板和基础 export preset 是否可用，避免最后阶段才处理环境问题。
- 文档入口：保持 `README.md` 和 `AGENTS.md` 更新，让后续开发能快速知道项目状态。

## Game Jam 开始后可补充内容

- 题目、限制条件和提交要求。
- 游戏概念、核心机制和最小可玩目标。
- 按 `docs/06_FEATURE_DESIGN.md` 的顺序推进工程基础、输入、场景切换、UI、暂停等通用系统。
- 正式主场景和基础玩法循环。
- 输入、暂停、设置、存档等基础系统。
- 资源目录结构和导入规范。
- 测试或手动验证流程。
- 构建、导出和发布说明。
