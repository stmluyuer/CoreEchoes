# SandBox

这是一个 Game Jam 尚未开始前准备使用的 Godot 项目仓库。

当前还没有 Game Jam 题目、正式玩法、正式资源体系或完整发布配置。仓库主要用于提前准备 Godot 工程基础文件、通用菜单 / HUD / 暂停流程、基础导出检查入口，以及开赛后可能会参考的项目组织文档。

在 Game Jam 正式开始前，不在这里预设具体游戏主题、核心机制或美术方向。

## 当前状态

- Godot 工程已初始化。
- 默认运行场景为 `res://scenes/main_menu.tscn`。
- 主菜单可以进入 `res://scenes/game_scene.tscn`，游戏占位场景可以通过按钮返回主菜单；游戏场景当前带有背景图、可移动占位角色、HUD 和暂停菜单，只作为通用流程与表现验证，不代表正式游戏内容。
- 当前已配置 1920x1080 设计分辨率、最小窗口 640x360，以及 `canvas_items` / `expand` 拉伸策略；主菜单、HUD 和暂停菜单按锚点与容器做基础分辨率自适应。
- `scenes/mcp_complex_validation_scene.tscn` 是额外的 MCP 临时验证场景，同样不代表正式游戏内容。
- `docs/` 目录中保留了游戏开发流程和工程治理相关文档，并已补齐预启动阶段的文档骨架与通用功能设计，后续可按项目复杂度选择参考。
- O00 / F001 工程基础与文档基线、O01 / F002 输入系统、O02 / F003 场景切换、O03 / F004 UI 系统、O04 / F005 暂停流程、O05 / F006 配置管理、O05a / F010 多语言切换、O05b / F011 主菜单选项入口、O06 / F007 音频系统和 O07 / F008 资源组织已完成；下一项候选是收口 O08 / F009 Windows Desktop 导出预设与本地导出冒烟。
- 暂未建立正式的 gameplay、存档、完整设置 UI 内容、完整测试框架、构建发布流水线或正式资源体系。

## 项目结构

```text
.
+-- project.godot
+-- export_presets.cfg
+-- default_bus_layout.tres
+-- SandBox.csproj
+-- SandBox.sln
+-- global.json
+-- AGENTS.md
+-- scenes/
|   +-- simple_mcp_scene.tscn
|   +-- mcp_complex_validation_scene.tscn
|   +-- main_menu.tscn
|   +-- game_scene.tscn
+-- addons/
|   +-- README.md
+-- game/
|   +-- README.md
|   +-- runtime/
|   |   +-- SceneRoute.cs
|   |   +-- SceneRouter.cs
|   |   +-- GameSceneController.cs
|   +-- input/
|   |   +-- InputActions.cs
|   |   +-- InputDebugAdapter.cs
|   +-- config/
|   |   +-- UserSettings.cs
|   |   +-- UserSettingsStore.cs
|   +-- localization/
|   |   +-- LocalizationKeys.cs
|   |   +-- LocalizationService.cs
|   +-- audio/
|       +-- AudioManager.cs
+-- ui/
|   +-- 9DC6F7B87411BDE1A5012D31CC4D349C.png
|   +-- IMG_1463.PNG
|   +-- IMG_1465.PNG
|   +-- common/
|   |   +-- GameButton.cs
|   |   +-- default_theme.tres
|   +-- hud/
|   |   +-- HUD.cs
|   |   +-- hud.tscn
|   +-- menus/
|       +-- MainMenu.cs
|       +-- PauseMenu.cs
|       +-- pause_menu.tscn
|   +-- theme/
|       +-- textures/
|           +-- rpg_panel_box_atlas.tres
|           +-- rpg_panel_box_style.tres
+-- assets/
|   +-- README.md
|   +-- ui/
|   |   +-- rpg_ui_pack/
|   +-- localization/
|   |   +-- ui.csv
|   +-- audio/
|   |   +-- music/
|   |   +-- sfx/
|   +-- third_party/
|       +-- sources.md
|       +-- licenses/
|           +-- README.md
|           +-- franuka_rpg_ui_pack_license.txt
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
|   +-- COLLABORATION.md
|   +-- GAME_JAM_EVENT.md
|   +-- 团队协作表模板.xlsx
|   +-- 项目.xlsx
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
|   |   +-- F010-localization.md
|   |   +-- F011-main-menu-options.md
|   |   +-- TEMPLATE-feature-design.md
|   +-- tasks/
|       +-- README.md
|       +-- MVP_EXECUTION_ORDER.md
|       +-- TEMPLATE_MILESTONE.md
|       +-- TEMPLATE_WORK_HANDOFF.md
|       +-- TEMPLATE_TASK_LOG.json
|       +-- logs/
|           +-- README.md
+-- tests/
|   +-- audio/
|       +-- AudioSmokeValidation.cs
|       +-- audio_smoke_validation.tscn
|   +-- input/
|       +-- InputSmokeValidation.cs
|       +-- input_smoke_validation.tscn
|   +-- config/
|       +-- ConfigSmokeValidation.cs
|       +-- config_smoke_validation.tscn
|   +-- localization/
|       +-- LocalizationSmokeValidation.cs
|       +-- localization_smoke_validation.tscn
|   +-- pause_flow/
|       +-- PauseFlowSmokeValidation.cs
|       +-- pause_flow_smoke_validation.tscn
|   +-- resolution/
|       +-- ResolutionSmokeValidation.cs
|       +-- resolution_smoke_validation.tscn
|   +-- scene_flow/
|       +-- SceneFlowSmokeValidation.cs
|       +-- scene_flow_smoke_validation.tscn
|   +-- ui/
|       +-- UiSmokeValidation.cs
|       +-- ui_smoke_validation.tscn
|       +-- MainMenuOptionsSmokeValidation.cs
|       +-- main_menu_options_smoke_validation.tscn
+-- .agents/
|   +-- skills/
|       +-- game-dev-orchestrator/
|       +-- game-feature-doc-writer/
|       +-- game-task-log-manager/
+-- icon.svg
+-- README.md
```

当前仓库采用 .NET/C# 轻量目录版：只保留入口场景、文档、插件占位、全局素材入口、通用输入 / 配置 / 本地化入口、轻量 UI 骨架和最小验证入口。更完整的 `autoload/`、`core/`、`resources/` 等结构暂不创建，等 Game Jam 题目和玩法边界明确后，再按 `docs/04_PROJECT_STRUCTURE.md` 的 C# 进阶版替换。

## 环境

- Godot：项目配置面向 Godot 4.x。
- 当前仓库不提交本地 `tools/` 目录；如需命令行验证，可使用本机 Godot 安装、Godot MCP，或在本地临时放置被 `.gitignore` 忽略的 `tools/godot` 与 `tools/dotnet/`。
- 渲染方式：当前使用 `gl_compatibility`。
- 物理引擎：当前配置为 Jolt Physics。
- 导出预设：当前已有 `Windows Desktop` preset，输出路径为 `Build/SandBox.zip`；尚未完成正式导出和导出包启动冒烟。

如果本地 Godot 版本和项目配置不一致，优先通过 Godot 编辑器打开项目并查看导入或升级提示，不建议直接手改 `project.godot` 中不熟悉的配置项。

## 运行

1. 使用 Godot 打开本仓库目录。
2. 打开项目后运行主场景。
3. 如果需要手动打开场景，选择 `scenes/main_menu.tscn`；输入验证场景仍可单独打开 `scenes/simple_mcp_scene.tscn`。

服务器或无图形界面环境可以使用 headless 模式运行默认场景。因为当前工程使用 Godot .NET / C#，如果本地临时放置了 `tools/dotnet/`，需要把它加入 `DOTNET_ROOT` 和 `PATH`：

```bash
env GODOT_SILENCE_ROOT_WARNING=1 \
  DOTNET_ROOT=/root/sandbox/tools/dotnet \
  PATH=/root/sandbox/tools/dotnet:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin \
  XDG_DATA_HOME=/root/sandbox/.godot-xdg/data \
  XDG_CONFIG_HOME=/root/sandbox/.godot-xdg/config \
  XDG_CACHE_HOME=/root/sandbox/.godot-xdg/cache \
  tools/godot --headless --path /root/sandbox res://scenes/main_menu.tscn --quit-after 3
```

其中 `XDG_*` 目录指向仓库内 `.godot-xdg/`，用于避免服务器或受限沙箱环境下 Godot 尝试写入 `/root/.local/share` 失败。

服务器环境需要截图时，优先参考 [docs/03_DEV_WORKFLOW.md](./docs/03_DEV_WORKFLOW.md) 的“服务器截图验证”流程：用 Xvfb + Mesa 软件渲染启动 Godot，再由 Godot Viewport 直接保存 PNG。截图输出放在已忽略的 `screenshots/`，不要作为正式资源提交。

## 开发约定

- 开赛前保持项目结构简单，避免过早拆分大量目录。
- 当前轻量目录只作为 C# 项目承载入口，不预设正式玩法、UI、存档、测试或发布系统。
- Game Jam 题目公布后，再确定玩法规则、系统边界和任务记录方式。
- 玩法规则、系统边界和任务记录可优先写入 `docs/`。
- 新增场景、脚本、资源时，尽量保持命名清晰，避免使用临时文件名长期留在仓库中。
- Godot 生成缓存、导出包、本地构建产物和私人 IDE 配置不应提交。

## Skills 用法

`.agents/skills/` 保存本项目给 AI 协作者使用的本地技能说明。它们用于规范开发流程、文档写法和交付记录，不替代 `README.md`、`docs/` 或 `project.godot` 中的项目事实。

- `game-dev-orchestrator`：用于 Godot 任务编排、下一步任务推进、架构边界检查、实现切片、验证选择和交付整理。遇到“继续下一个任务”“实现某个功能”“检查边界”这类请求时优先使用。
- `game-feature-doc-writer`：用于新功能设计、`docs/features/Fxxx-*.md` 编写或审查、验收标准、影响层和权威边界说明。涉及正式玩法、UI 流程、输入、资源、存档、网络或调试系统前，先用它把功能范围写清楚。
- `game-task-log-manager`：用于任务日志、验证记录、变更摘要和交付报告。只有值得追踪的工作切片才需要在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新结构化任务日志；当前尚未建立自动生成工具，若创建日志则需说明生成物状态。

使用原则：

1. 每次任务先按 `docs/03_DEV_WORKFLOW.md` 的“AI 上下文读取顺序”读取最少必要文档。
2. 只启用和当前任务直接相关的 skill，避免把通用模板当作项目规则。
3. 玩法事实以 `docs/01_GAME_DESIGN.md` 为准；阶段、优先级和阻塞以 `docs/02_BACKLOG.md` 与 `docs/tasks/` 为准。
4. 修改代码、场景、资源或配置后，交付时必须记录实际运行过的验证；没有运行 Godot 时说明原因。
5. 任务日志按 `docs/03_DEV_WORKFLOW.md` 的风险分级创建；小型问答、typo、文案和轻量文档整理不强制给出日志路径。

## Game Jam 开始前可以准备的内容

开赛前可以准备通用系统和工程基础，但不应提前实现依赖题目或具体玩法的内容。

- 输入系统：整理键盘、手柄、鼠标输入映射，预留移动、确认、取消、暂停等通用动作；当前已完成键盘基础映射、Debug 输入适配和输入冒烟验证。
- UI 系统：准备基础 UI 根节点、菜单层级、弹窗、按钮样式、字体配置和可复用控件。
- 音频系统：已准备 Master / BGM / SFX / UI 总线、最小 `AudioManager`、主菜单音量滑杆和自制占位测试音频；正式音乐、音效和播放器池等题目明确后再接入。
- 场景切换：准备主菜单、游戏场景、加载或过渡场景之间的切换方式。
- 暂停流程：当前已由游戏场景 Runtime 边界统一处理暂停、恢复和返回主菜单前清理暂停状态。
- 配置管理：当前已提供 `user://settings.json` 的默认字段、JSON 校验、读写入口和冒烟验证；语言偏好已由主菜单选项的设置页接入。
- 多语言切换：当前已提供中英文 UI 翻译表、`TranslationServer` 接入和设置页语言切换；Godot 导入后的 `.translation` 资源用于运行时加载，后续正式文本按功能需要再扩展。
- 资源组织：提前规划 `scenes/`、`game/`、`assets/`、`ui/`、`autoload/` 等目录，但等实际需要时再创建。
- 导出检查：当前已有 Windows Desktop 基础 preset；后续仍需确认导出模板、目标平台、输出目录忽略规则和导出包启动冒烟。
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
