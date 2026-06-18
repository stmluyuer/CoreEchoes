# AGENTS.md

## 项目状态

这是一个 Godot 4.x / C# 项目仓库，游戏名为《地心回响》/ `CoreEchoes`。当前 Godot 显示工程名和 Windows 导出默认文件名已同步为 `CoreEchoes`，C# assembly 和 `.csproj` / `.sln` 文件名已改为 `CoreEchoes`。

《地心回响》是一款 21 天 Game Jam 规模的地下探索卡牌构筑小游戏。核心体验是：

- 打牌。
- 压热值。
- 忍住不要碰那个暗红色 P 键。

当前已有主菜单、游戏占位场景、HUD、暂停流程、配置读写入口、本地化、音频系统、主菜单选项入口和轻量冒烟验证。正式卡牌战斗、热值规则、P 键馈赠、商店、事件、Boss、结局和正式战斗 UI 尚未实现。

默认主场景：

- `res://scenes/main_menu.tscn`

当前主菜单和 `res://scenes/game_scene.tscn` 仍用于确认通用场景切换、UI、暂停、配置和音频等工程基础可以运行，不代表《地心回响》的正式战斗内容。

## 先读索引

进入项目后优先阅读：

1. `README.md`
2. `project.godot`
3. `docs/README.md`
4. `docs/` 下与当前任务直接相关的文档

玩法规则优先读 `docs/01_GAME_DESIGN.md`。完整策划原文是 `docs/《地心回响》策划简案.md`。`docs/forme/` 是本地忽略的草稿区，不作为正式状态源。

## 现有目录

- `project.godot`：Godot 工程配置，当前显示工程名为 `CoreEchoes`，C# assembly name 已改为 `CoreEchoes`。
- `scenes/`：主菜单、游戏占位场景和临时验证场景。
- `addons/`：Godot 插件入口，目前没有正式插件。
- `game/`：当前包含通用 runtime、input、config、localization 和 audio 入口；正式玩法目录按 F012 起逐步创建。
- `ui/`：主菜单、HUD、暂停菜单、通用按钮、Theme 和后续战斗 UI 入口。
- `tests/`：输入、配置、场景、UI、暂停、分辨率、本地化和音频的轻量冒烟验证。
- `assets/`：全局共享素材入口，目前包含占位 UI 素材、本地化资源、占位音频和第三方素材来源/授权记录。
- `docs/`：项目开发框架、玩法事实、功能文档和执行顺序。
- `.agents/skills/`：本地 agent 技能说明。
- `icon.svg`：Godot 默认项目图标。

## 文档索引

- `README.md`：项目当前状态、运行方式和目录说明。
- `docs/README.md`：项目文档索引。
- `docs/00_PROJECT_BRIEF.md`：项目定位、当前阶段、技术基线、Jam 版范围和非目标。
- `docs/01_GAME_DESIGN.md`：《地心回响》玩法事实源。
- `docs/02_BACKLOG.md`：当前阶段、优先级、候选任务和阻塞。
- `docs/03_DEV_WORKFLOW.md`：开发工作流、架构边界、验证方式和 Git 约定。
- `docs/04_PROJECT_STRUCTURE.md`：当前 .NET/C# 轻量目录和正式玩法目录演进。
- `docs/05_DEBUG_CONSOLE_DESIGN.md`：Debug 面板、日志、战斗快照和运行时状态设计。
- `docs/06_FEATURE_DESIGN.md`：功能设计索引。
- `docs/《地心回响》策划简案.md`：策划案原文。
- `docs/features/`：工程基础和 F012 起正式玩法功能文档。
- `docs/tasks/`：任务目录、MVP 执行顺序和里程碑模板。
- `docs/单机规则型游戏开发框架_Godot轻量切片版.md`：轻量级开发流程参考。
- `docs/单机规则型游戏开发框架_Godot完整治理版.md`：更完整的工程治理参考。

这两份框架参考文档不等同于当前项目事实。执行具体开发任务时，应以 `README.md`、`docs/README.md`、`01_GAME_DESIGN.md`、`02_BACKLOG.md`、`06_FEATURE_DESIGN.md` 和 `tasks/MVP_EXECUTION_ORDER.md` 为准。

## 协作约定

- 读取 Markdown 文档时优先显式使用 UTF-8 编码，例如 PowerShell 使用 `Get-Content -Raw -Encoding UTF8`，避免中文内容乱码。
- AI 编写或修改 C# 代码时，注释风格参考 `docs/TEMPLATE_CSHARP_COMMENT_STYLE.md`：使用简洁中文说明类、公开属性/方法、关键状态变量和复杂流程的职责与原因；必要时使用 XML 文档注释；避免无意义逐行翻译代码。
- 新增正式玩法前，先确认对应 Fxxx 功能文档和验收标准。
- 涉及生命、热值、行动点、卡牌、金币、奖励、地心印记、克制回响、死亡、Boss 强化、试炼或结局时，优先进入 Core / Simulation，不把规则写进 UI 或场景脚本。
- 新增功能前，先说明会影响哪些层：规则、Runtime、输入、场景、UI、资源、工具或文档。
- 小型文案、typo、单点 UI 调整和不改变系统边界的文档整理不强制功能文档。
- 小型问答、调研、typo、文案和轻量文档整理不强制任务日志或 commit 判断；代码、场景、资源、配置和工具改动按 `docs/03_DEV_WORKFLOW.md` 的风险分级决定是否记录任务日志。
- 每次只专注当前会话明确要求的工作切片；即使工作区存在其他未提交改动，也不要分析、修复、暂存或提交无关文件，除非它们直接阻塞当前任务或用户明确要求处理。
- 完成复杂/非轻量任务并通过必要验证后，默认创建 Git commit；如果用户明确要求不提交，则不提交。
- 提交前先检查工作区，只纳入当前任务相关改动；如果工作区包含任务开始前已有内容、用户已有改动或多个独立主题，按功能和来源分段 commit，避免把旧内容和本次改动混在同一个提交里。
- Git 提交信息必须使用中文，保持和 `docs/03_DEV_WORKFLOW.md` 的 Git 约定一致。
- 不要把临时验证场景、缓存、导出包、本地构建产物提交为正式内容。
- 不要重写用户已有改动，除非用户明确要求。

## 验证建议

- 文档类改动：检查 Markdown 内容是否清晰、路径是否真实存在。
- Godot 场景或配置改动：优先用 Godot 打开项目并运行相关场景。
- Core 玩法规则改动：优先补充快速规则测试，再接入 Godot 场景或 UI。
- 战斗 UI / 表现改动：除自动冒烟外，保留人工检查点，确认文字、手牌、状态栏和 P 键提示不重叠。
