# 项目结构

本文档记录《地心回响》当前目录、职责和后续演进规则。仓库仍是 Godot .NET / C# 轻量目录版，正式玩法目录按 F012 起的实际实现切片逐步创建。

## 当前结构

```text
.
+-- project.godot
+-- export_presets.cfg
+-- default_bus_layout.tres
+-- CoreEchoes.csproj
+-- CoreEchoes.sln
+-- global.json
+-- README.md
+-- AGENTS.md
+-- addons/
+-- assets/
|   +-- README.md
|   +-- audio/
|   +-- localization/
|   +-- ui/
|   +-- third_party/
+-- game/
|   +-- README.md
|   +-- runtime/
|   +-- input/
|   +-- config/
|   +-- localization/
|   +-- audio/
+-- ui/
|   +-- common/
|   +-- hud/
|   +-- menus/
|   +-- theme/
+-- scenes/
|   +-- main_menu.tscn
|   +-- combat_scene.tscn
|   +-- game_scene.tscn
|   +-- mcp_complex_validation_scene.tscn
+-- docs/
|   +-- README.md
|   +-- 00_PROJECT_BRIEF.md
|   +-- 01_GAME_DESIGN.md
|   +-- 02_BACKLOG.md
|   +-- 03_DEV_WORKFLOW.md
|   +-- 04_PROJECT_STRUCTURE.md
|   +-- 05_DEBUG_CONSOLE_DESIGN.md
|   +-- 06_FEATURE_DESIGN.md
|   +-- 《地心回响》策划简案.md
|   +-- features/
|   +-- tasks/
|   +-- forme/
+-- tests/
|   +-- audio/
|   +-- config/
|   +-- input/
|   +-- localization/
|   +-- pause_flow/
|   +-- resolution/
|   +-- scene_flow/
|   +-- ui/
+-- scripts/
+-- icon.svg
```

## 当前目录职责

| 路径 | 职责 | 说明 |
|---|---|---|
| `project.godot` | Godot 工程配置 | 当前显示工程名和 assembly name 均为 `CoreEchoes`，默认主场景为 `res://scenes/main_menu.tscn` |
| `export_presets.cfg` | Godot 导出预设 | 当前有 Windows Desktop 基础 preset；提交前必须检查敏感字段 |
| `scenes/` | 入口或组合场景 | 当前包含主菜单、正式战斗场景、游戏占位场景和临时验证场景；默认开始游戏入口指向 `res://scenes/combat_scene.tscn` |
| `game/` | Godot 运行时和正式玩法接入口 | 当前已有 runtime、input、config、localization、audio、combat 等目录；后续 cards/run 等目录按需要创建 |
| `game/runtime/` | 运行时调度入口 | 当前包含 `SceneRouter` 和游戏占位场景控制器；正式开始游戏路由进入战斗场景 |
| `game/input/` | 通用输入映射常量和输入适配 | 后续补战斗意图和 P 键请求；只表达请求，不裁定玩法状态 |
| `game/config/` | 用户偏好配置入口 | 处理 `user://settings.json`，不处理 gameplay 存档 |
| `game/localization/` | 本地化接入入口 | 当前管理 UI 文案 key 和 `TranslationServer` 注册 / locale 应用 |
| `game/audio/` | 音频服务入口 | 当前包含 `AudioManager`，只播放反馈，不改 Core 状态 |
| `ui/` | UI 控制和表现入口 | 菜单、HUD、暂停、Theme、通用控件和后续战斗 UI |
| `assets/` | 全局共享素材入口 | 字体、UI 图集、本地化、通用音频和第三方来源记录 |
| `docs/` | 项目文档 | 当前事实源、功能设计、任务顺序、流程和策划案 |
| `docs/forme/` | 本地草稿区 | 已被 `.gitignore` 忽略，不作为正式状态源 |
| `docs/features/` | 功能设计 | 描述功能目标、边界、权威风险和验收 |
| `docs/tasks/` | 执行顺序和任务日志 | 描述实现顺序、切片、验证和任务记录 |
| `tests/` | 轻量冒烟验证 | 当前覆盖基础设施；正式玩法接入后补 Core 规则测试 |
| `scripts/` | 本地工具脚本 | 当前包含 Windows 导出辅助脚本 |
| `assetstemp/` | 本地临时素材收件箱 | 已忽略，用于下载、解压和筛选素材 |
| `Build/`、`exports/` | 本地导出输出 | 不作为正式源码或资源提交 |

## 正式玩法目录演进

不要一次性创建所有目录。按 F012-F018 的实现顺序逐步引入：

```text
core/
  combat/
  cards/
  run/
  enemies/
  boss/
  endings/
game/
  combat/
  cards/
  run/
  shop/
  events/
  enemies/
  boss/
  endings/
  presentation/
ui/
  combat/
tests/
  core/
  combat/
```

建议职责：

| 目录 | 可以放 | 不应放 |
|---|---|---|
| `core/` | 纯规则状态、命令、事件、Simulation、卡牌效果、热值、印记、结局判定 | Godot `Node`、`Control`、`Resource`、音频、动画、场景引用 |
| `game/combat/` | Godot 战斗场景节点、Runtime 接入、Presenter 接入 | 直接裁定伤害、死亡、奖励或结局 |
| `game/cards/` | 卡牌数据加载、Godot 资源接入、卡牌表现桥接 | 规则公式的唯一来源 |
| `game/run/` | 层级推进、战斗/事件/商店/Boss 流程接入 | 直接绕过 Core 改玩家状态 |
| `game/shop/` | 商店场景和购买/升级/删除请求接入 | 直接授予卡牌、金币或印记 |
| `game/events/` | 事件 UI/场景和选项请求接入 | 直接修改规则状态 |
| `game/enemies/` | 敌人表现、动画、意图显示、Godot 数据接入 | 直接裁定 AI 规则结果 |
| `game/boss/` | Boss 场景、表现和能力接入 | 重复实现印记强化公式 |
| `game/endings/` | 结局场景、文本和展示 | 直接判断结局条件 |
| `ui/combat/` | 战斗 HUD、手牌、P 键图标、低语、状态显示 | 直接改生命、热值、卡牌或奖励 |
| `tests/core/` | 纯规则测试 | 依赖 Godot 场景才能判断规则 |

## 当前轻量版规则

- 不为尚未实现的玩法创建空目录。
- `core/` 只在 F012 开始实现纯规则时创建。
- 新资源进入正式仓库前，先确认是全局共享素材、UI / 表现占位素材，还是某个玩法对象的私有素材。
- 当前 `ui/` 顶层 PNG 是游戏占位场景的临时表现验证素材；若后续继续使用，需要改为稳定命名、确认来源 / 授权并按 F008 规则归档。
- 临时下载、参考图、未筛选素材可以先放在本地 `assetstemp/`，不直接视为正式 `assets/` 内容。

## 临时素材整理流程

`assetstemp/` 是本地忽略目录，用来承接临时下载、解压包、参考图和待筛选素材。它不是正式资源目录，不应提交到仓库；其中的 `.gdignore` 用于避免 Godot 把临时素材当作项目资源扫描。

正式采用素材时，先从 `assetstemp/` 中筛选实际会用到的文件，再按用途迁移：

- 全局共享字体、贴图、音频、shader 或材质进入 `assets/` 下对应目录。
- 只服务某个玩法对象的私有素材贴近 `game/` 下对应对象目录。
- 第三方素材进入正式仓库前，必须在 `assets/third_party/sources.md` 记录来源和授权。
- Godot 资源文件优先改为 `snake_case`。

## 命名约定

- Godot 目录、场景和资源文件优先使用 `snake_case`，例如 `main_menu.tscn`、`battle_scene.tscn`、`ice_blade.tres`。
- C# 类型、`.cs` 文件和 Godot 节点名优先使用 `PascalCase`，例如 `CombatState.cs`、`HeatSystem.cs`。
- C# 接口使用 `I` 前缀，例如 `ICardEffect`。
- 私有字段按 C# 常见风格使用 `_camelCase`。
- 第三方插件或资源优先集中在 `addons/` 或 `assets/third_party/`，并记录来源。

## 生成物与本地文件

不应提交：

```text
.godot/
exports/
build/
Build/
dist/
bin/
obj/
screenshots/
captures/
recordings/
assetstemp/
*.tmp
*.log
```

`.csproj`、`.sln`、`.editorconfig` 和必要的 `Directory.Build.props` 应作为源码配置提交。当前 `export_presets.cfg` 已保存 Windows Desktop 基础 preset；提交前必须检查是否包含证书、密钥、账号、平台签名路径或个人绝对路径。

## 结构调整规则

- 只在真实功能需要时创建目录。
- 跨层移动前先更新本文档和 [03_DEV_WORKFLOW.md](./03_DEV_WORKFLOW.md)。
- 玩法规模变大时，再考虑从“按职责分层”升级为“按功能包组织 + 层边界检查”。
- 不把 Godot 示例场景、导入缓存或本地构建产物当作正式内容。
