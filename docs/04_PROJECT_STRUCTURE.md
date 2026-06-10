# 项目结构

本文档记录 SandBox 当前目录、职责和后续演进规则。项目仍是早期 Godot .NET 模板，当前采用 C# 轻量目录版：只创建能帮助后续归位的入口目录，正式玩法、UI、存档、测试和发布结构等到真实需求出现后再创建。

## 当前结构

```text
.
+-- project.godot
+-- export_presets.cfg
+-- SandBox.csproj
+-- SandBox.sln
+-- global.json
+-- icon.svg
+-- README.md
+-- AGENTS.md
+-- .editorconfig
+-- .gitignore
+-- addons/
|   +-- README.md
+-- game/
|   +-- README.md
|   +-- runtime/
|   |   +-- SceneRoute.cs
|   |   +-- SceneRouter.cs
|   |   +-- GameSceneController.cs
|   +-- config/
|   |   +-- UserSettings.cs
|   |   +-- UserSettingsStore.cs
|   +-- localization/
|   |   +-- LocalizationKeys.cs
|   |   +-- LocalizationService.cs
|   +-- input/
|       +-- InputActions.cs
|       +-- InputDebugAdapter.cs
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
|   +-- third_party/
|       +-- sources.md
|       +-- licenses/
|           +-- README.md
|           +-- franuka_rpg_ui_pack_license.txt
+-- assetstemp/                # 本地忽略的临时素材收件箱
|   +-- .gdignore
+-- scenes/
|   +-- simple_mcp_scene.tscn
|   +-- mcp_complex_validation_scene.tscn
|   +-- main_menu.tscn
|   +-- game_scene.tscn
+-- docs/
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
|   +-- tasks/
|   +-- 单机规则型游戏开发框架_Godot轻量切片版.md
|   +-- 单机规则型游戏开发框架_Godot完整治理版.md
+-- tests/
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
```

当前已有 F002 输入系统所需的通用 C# 脚本，并已补充 `SandBox.csproj`、`SandBox.sln` 和 `global.json`。这些属于源码配置，应随输入系统提交；`.godot/` 下缓存继续忽略。

## 当前目录职责

| 路径 | 职责 | 说明 |
|---|---|---|
| `project.godot` | Godot 工程配置 | 当前启用 .NET 项目 assembly name `SandBox` |
| `export_presets.cfg` | Godot 导出预设 | 当前有 Windows Desktop 基础 preset；提交前必须检查敏感字段，导出包不提交 |
| `scenes/` | 入口或组合场景 | 当前有主菜单、游戏占位场景、默认运行验证场景和一个 MCP 临时验证场景 |
| `addons/` | Godot 插件入口 | 当前没有正式插件，确认需要时再加入具体插件 |
| `game/` | 正式玩法内容入口 | 当前包含通用输入适配、最小场景路由入口、用户配置入口和本地化入口，不预设 `player/`、`enemies/`、`levels/` 等子目录 |
| `game/runtime/` | 运行时调度入口 | 当前包含最小 `SceneRouter` 和游戏场景控制器；不承载 Core 规则 |
| `game/input/` | 通用输入映射常量和输入适配 | 只表达请求或命令，不直接裁定玩法状态 |
| `game/config/` | 用户偏好配置入口 | 当前包含 `UserSettings` 和 `UserSettingsStore`；只处理 `user://settings.json`，不处理 gameplay 存档 |
| `game/localization/` | 本地化接入入口 | 当前包含 UI 文案 key 和 `TranslationServer` 注册 / locale 应用逻辑；不承载正式剧情文本规则 |
| `ui/` | UI 控制和当前表现入口 | 当前包含主菜单脚本、HUD、暂停菜单、通用按钮、默认 Theme、面板样式资源，以及当前游戏占位场景引用的临时 PNG 表现素材；只负责展示和发起请求 |
| `assets/` | 全局共享素材入口 | 当前包含 F004 UI 占位图集、像素字体、F010 UI 翻译 CSV、第三方素材来源和授权记录；Godot 导入生成的 `.translation` 属于导入产物 |
| `assets/localization/` | 本地化资源 | 当前保存 UTF-8 UI 翻译 CSV；新增文案时同步冒烟验证 |
| `assets/third_party/` | 第三方共享素材记录 | 进入正式仓库前必须记录来源和授权 |
| `assetstemp/` | 本地临时素材收件箱 | 已被 `.gitignore` 忽略，用于直接放入下载或解压素材，等待 AI 协助筛选、改名、归档到正式位置 |
| `docs/` | 项目文档 | 当前事实源和流程入口 |
| `docs/features/` | 功能设计 | 描述功能目标、边界和验收 |
| `docs/tasks/` | 执行顺序 | 描述任务顺序、切片和验证 |
| `tests/input/` | 输入系统冒烟验证 | 当前用于验证通用 InputMap 和输入适配请求日志 |
| `tests/config/` | 配置管理冒烟验证 | 当前用于验证默认用户偏好、JSON 校验、损坏文件回退和 `user://settings.json` 路径契约 |
| `tests/localization/` | 本地化冒烟验证 | 当前用于验证翻译注册、locale 应用、中英文 key 和语言切换逻辑 |
| `tests/pause_flow/` | 暂停流程冒烟验证 | 当前用于验证 Runtime 暂停状态、暂停菜单显示和 Modal 取消优先级 |
| `tests/resolution/` | 分辨率适配冒烟验证 | 当前用于验证全局拉伸配置和关键 UI 锚点布局 |
| `tests/scene_flow/` | 场景切换冒烟验证 | 当前用于验证场景路由路径、PackedScene 加载和关键按钮节点 |
| `tests/ui/` | UI 系统冒烟验证 | 当前用于验证 HUD、弹窗、暂停菜单、主菜单选项面板和占位 UI 资源路径 |
| `.agents/` | 本地 agent 技能和协作材料 | 不等同于游戏运行内容 |
| `icon.svg` | Godot 默认图标 | 暂无正式品牌含义 |
| `Build/` | 本地导出输出目录 | 当前由 Windows Desktop preset 指向；不作为正式源码或资源提交，后续需确认 `.gitignore` 在大小写敏感环境中覆盖该路径 |

## 当前轻量版

当前轻量版只保留这些入口：

```text
addons/
assets/
  ui/
    rpg_ui_pack/
  localization/
  third_party/
    licenses/
game/
  runtime/
  input/
  config/
  localization/
ui/
  common/
  hud/
  menus/
  theme/
scenes/
docs/
tests/
  input/
  config/
  localization/
  pause_flow/
  resolution/
  scene_flow/
  ui/
    main_menu_options_smoke_validation.tscn
```

轻量版规则：

- 不为尚未确定的玩法创建空目录。
- 不提前创建 `autoload/`、`core/` 或 `resources/`。
- 当前只保留已被 F002 使用的 `game/input/`、已被 F003 / F005 使用的 `game/runtime/`、已被 F006 使用的 `game/config/`、已被 F010 使用的 `game/localization/` 与 `assets/localization/`、已被 F004 / F005 使用的 `ui/common/`、`ui/hud/`、`ui/menus/`、`ui/theme/`、`assets/ui/rpg_ui_pack/` 和输入、配置、本地化、场景、UI、暂停、分辨率适配验证目录；其他目录等真实功能需要时再创建。
- 首个 C# 脚本已出现，`SandBox.csproj`、`SandBox.sln` 和 `global.json` 应作为源码配置保留。
- 新资源进入正式仓库前，先确认是全局共享素材、UI / 表现占位素材，还是某个玩法对象的私有素材。
- 当前 `ui/` 顶层 PNG 是游戏占位场景的临时表现验证素材；若后续继续使用，需要改为稳定命名、确认来源 / 授权并按 F008 规则归档。
- 临时下载、参考图、未筛选素材可以先放在本地 `assetstemp/`，不直接视为正式 `assets/` 内容。

## 临时素材整理流程

`assetstemp/` 是本地忽略目录，用来承接临时下载、解压包、参考图和待筛选素材。它不是正式资源目录，不应提交到仓库；其中的 `.gdignore` 用于避免 Godot 把临时素材当作项目资源扫描。

正式采用素材时，先从 `assetstemp/` 中筛选实际会用到的文件，再按用途迁移：

- 全局共享字体、贴图、音频、shader 或材质进入 `assets/` 下对应目录。
- 只服务某个玩法对象的私有素材贴近 `game/` 下对应对象目录。
- 第三方素材进入正式仓库前，必须在 `assets/third_party/sources.md` 记录来源和授权；需要保留许可证全文时放入 `assets/third_party/licenses/`。
- 迁移后的 Godot 资源文件优先改为 `snake_case`，并删除误导入产生的临时 `.import` 或缓存文件。

## C# 与轻量框架 scripts 映射

参考文档中的 `scripts/` 示例偏向 GDScript 项目。本项目采用 Godot .NET / C#，不额外创建 `scripts/` 目录；当真实功能出现时，按下面的关系落位：

| 轻量框架概念 | 本项目 C# 目录 |
|---|---|
| `scripts/core` | `core/` |
| `scripts/runtime` | `game/runtime/` |
| `scripts/input` | `game/input/` |
| `scripts/config` | `game/config/` |
| `scripts/localization` | `game/localization/` |
| `scripts/presentation` | `game/presentation/` |
| `scripts/debugging` | `game/debugging/` |
| `scripts/ui` | `ui/` |

这些目录仍遵守轻量版规则：只在对应功能开始实现时创建，不提前铺空目录。

## 进阶版目标结构

当 Game Jam 题目、核心玩法和内容边界明确后，可以把轻量版逐步替换为下面的 C# 进阶结构。不要一次性创建所有目录，按实际实现顺序推进：

```text
res://
├── project.godot
├── SandBox.csproj
├── SandBox.sln
├── .editorconfig
├── .gitignore
├── Directory.Build.props
│
├── addons/
│
├── autoload/
│   ├── Game.cs
│   ├── SceneLoader.cs
│   ├── AudioManager.cs
│   ├── SaveManager.cs
│   └── EventBus.cs
│
├── core/
│   ├── Constants.cs
│   ├── extensions/
│   │   ├── NodeExtensions.cs
│   │   └── VectorExtensions.cs
│   ├── interfaces/
│   │   ├── IDamageable.cs
│   │   └── IInteractable.cs
│   ├── state_machine/
│   │   ├── State.cs
│   │   └── StateMachine.cs
│   └── utilities/
│       ├── MathUtil.cs
│       └── RandomUtil.cs
│
├── game/
│   ├── player/
│   │   ├── player.tscn
│   │   ├── Player.cs
│   │   ├── PlayerStats.cs
│   │   ├── PlayerStateMachine.cs
│   │   └── assets/
│   ├── enemies/
│   │   ├── slime/
│   │   │   ├── slime.tscn
│   │   │   ├── Slime.cs
│   │   │   ├── SlimeAI.cs
│   │   │   └── assets/
│   │   └── bat/
│   │       ├── bat.tscn
│   │       ├── Bat.cs
│   │       └── assets/
│   ├── items/
│   │   ├── coin/
│   │   │   ├── coin.tscn
│   │   │   └── Coin.cs
│   │   ├── potion/
│   │   │   ├── potion.tscn
│   │   │   └── Potion.cs
│   │   └── data/
│   │       ├── ItemData.cs
│   │       ├── coin_data.tres
│   │       └── potion_data.tres
│   ├── levels/
│   │   ├── level_01/
│   │   │   ├── level_01.tscn
│   │   │   └── Level01.cs
│   │   └── test_room/
│   │       ├── test_room.tscn
│   │       └── TestRoom.cs
│   └── systems/
│       ├── combat/
│       │   ├── Damage.cs
│       │   ├── Hitbox.cs
│       │   └── Hurtbox.cs
│       ├── inventory/
│       │   ├── Inventory.cs
│       │   ├── InventorySlot.cs
│       │   └── InventoryItem.cs
│       └── dialogue/
│           ├── DialogueRunner.cs
│           ├── DialogueLine.cs
│           └── DialogueResource.cs
│
├── ui/
│   ├── hud/
│   │   ├── hud.tscn
│   │   └── HUD.cs
│   ├── menus/
│   │   ├── main_menu.tscn
│   │   ├── MainMenu.cs
│   │   ├── pause_menu.tscn
│   │   └── PauseMenu.cs
│   └── common/
│       ├── GameButton.cs
│       └── default_theme.tres
│
├── scenes/
│   ├── boot.tscn
│   ├── Boot.cs
│   ├── main.tscn
│   └── loading_screen.tscn
│
├── assets/
│   ├── audio/
│   │   ├── music/
│   │   └── sfx/
│   ├── fonts/
│   ├── shaders/
│   ├── materials/
│   ├── textures/
│   └── third_party/
│       ├── licenses/
│       └── sources.md
│
├── resources/
│   ├── characters/
│   ├── items/
│   ├── abilities/
│   ├── dialogue/
│   └── balance/
│
└── tests/
    ├── combat_test.tscn
    ├── CombatTest.cs
    └── InventoryTest.cs
```

进阶版取舍：

- `autoload/` 只放真正需要跨场景常驻的服务，避免所有系统都依赖全局单例。
- `core/` 放与具体玩法对象无关的基础 C# 类型、接口、扩展和纯规则工具；不要让这里依赖具体场景。
- `game/` 按玩法对象和内容聚合，场景、脚本、私有素材尽量放在一起。
- `ui/` 只处理展示、输入请求和菜单流程，不裁定血量、奖励、背包、任务或胜负。
- `assets/` 放全局共享素材；对象私有素材贴近 `game/` 下对应目录。
- `resources/` 放跨系统共享的数据资源；对象私有 `.tres` 可留在对象目录。
- `tests/` 可先放调试场景，后续再接入单元测试或自动化验证。
- `Directory.Build.props` 只在需要统一 nullable、implicit usings、warning level 或 analyzer 规则时创建。

## 目录边界

| 目录 | 可以放 | 不应放 |
|---|---|---|
| `autoload/` | 跨场景常驻服务入口 | 具体玩法规则、临时状态、对象私有逻辑 |
| `core/` | 基础接口、扩展方法、状态机、纯规则工具 | 具体场景脚本、UI 脚本、资源导入逻辑 |
| `game/` | 玩家、敌人、道具、关卡和玩法系统 | 全局插件、导出产物、未授权素材 |
| `ui/` | 菜单、HUD、弹窗、Toast、Debug Panel | 裁定道具、奖励、任务、胜负 |
| `assets/` | 全局共享素材、字体、shader、公共音频 | 单个对象私有素材、未记录来源的第三方素材 |
| `resources/` | 跨系统共享 `.tres` / `.res` 数据资源 | 只服务单个对象的私有数据 |
| `assets/third_party/` | 第三方资源 | 未记录来源和授权的素材 |
| `tests/` | 调试场景、测试脚本、自动化验证 | 正式关卡或正式玩法入口 |

## 命名约定

- Godot 目录、场景和资源文件优先使用 `snake_case`，例如 `main_menu.tscn`、`default_theme.tres`。
- C# 类型、`.cs` 文件和 Godot 节点名优先使用 `PascalCase`，例如 `Player.cs`、`PlayerStats.cs`。
- C# 接口使用 `I` 前缀，例如 `IDamageable`。
- 私有字段按 C# 常见风格使用 `_camelCase`。
- 第三方插件或资源优先集中在 `addons/` 或 `assets/third_party/`，并记录来源。

## 生成物与本地文件

不应提交：

```text
.godot/
exports/
build/
dist/
bin/
obj/
*.tmp
*.log
```

`.csproj`、`.sln`、`.editorconfig` 和必要的 `Directory.Build.props` 应作为源码配置提交。当前 `export_presets.cfg` 已保存 Windows Desktop 基础 preset；提交前必须检查是否包含证书、密钥、账号、平台签名路径或个人绝对路径。

## 结构调整规则

- 只在真实功能需要时创建目录。
- 跨层移动前先更新本文档和 `03_DEV_WORKFLOW.md`。
- 如果玩法规模变大，再考虑从“按职责分层”升级为“按功能包组织 + 层边界检查”。
- 不把 Godot 示例场景、导入缓存或本地构建产物当作正式内容。
