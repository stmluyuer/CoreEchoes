# 地心回响 / CoreEchoes

这是《地心回响》（英文名：`CoreEchoes`）的 Godot 4.x Game Jam 项目仓库。当前 Godot 显示工程名、C# assembly、`.csproj` / `.sln` 文件名和 Windows 导出默认文件名已统一为 `CoreEchoes`。

《地心回响》是一款 21 天 Game Jam 规模的地下探索卡牌构筑小游戏。玩家在不断升温的地下世界中打牌、压热值，并面对一个始终存在的暗红色 P 键诱惑：触碰它可以立刻回血、降温、抽牌、获得暗黑卡或复活，但每一次触碰都会留下地心印记，并在最终 Boss 战中被收回。

当前项目已经从“赛前通用模板”切换为《地心回响》的正式开发基线。玩法事实以 [docs/01_GAME_DESIGN.md](./docs/01_GAME_DESIGN.md) 为准，完整策划原文保留在 [docs/《地心回响》策划简案.md](./docs/%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md)。

## 当前状态

- Godot 工程已初始化，默认运行场景仍是 `res://scenes/main_menu.tscn`。
- 主菜单、游戏占位场景、HUD、暂停菜单、配置管理、本地化、音频总线、主菜单选项入口和轻量冒烟验证已经作为基础设施存在。
- 当前主菜单“开始游戏”已接入 `res://scenes/combat_scene.tscn` 正式战斗入口；`res://scenes/game_scene.tscn` 仍保留为工程占位场景，用于验证通用流程、HUD、暂停、音频和配置等链路。
- 已确认 Jam 版目标是一局 15 至 25 分钟的短流程卡牌游戏，内容量控制在 8 至 10 层、12 张普通卡、4 张暗黑卡、3 张回响卡、4 种普通敌人、1 个精英、1 个最终 Boss、3 个事件和 3 个主要结局。
- F001-F011 通用工程基础已完成；F009 Windows Desktop 导出检查和本地冒烟准备已收口，当前可以进入后续导出。
- F012 卡牌战斗核心已完成最小可验证切片：Core 规则、Runtime 转发、最小战斗验证场景、点击兜底和基础拖拽出牌。
- F013 热值与生存压力已完成最小可验证切片：热值规则、卡牌降热、层间升温、回合热值压力、死亡入口、Runtime 快照和验证场景展示。
- F014 P 键诱惑、地心印记与克制回响已完成最小可验证切片：Core 诱惑状态、战斗馈赠确认、死亡复活、商店馈赠、克制回响、Boss 回收记录、Runtime 转发、`temptation` 输入和验证场景展示。
- F015 商店、奖励与牌组成长已完成最小可验证切片：Core 金币、长期牌组、战斗奖励、购买、升级标记、删除、暗黑卡加入牌组、离店克制收益、Runtime 快照和最小验证场景展示。
- F016 下潜结构、事件与敌人内容已完成最小可验证切片：9 层固定线性下潜、3 个事件规则、4 种普通敌人与 1 个精英敌人、Runtime Run 快照和最小验证场景展示。
- F017 终局 Boss、真结局试炼与结局已完成最小可验证切片：Core 终局路线、地心之影、印记强化、暗黑卡回收能力、地心回生、真结局试炼、3 个结局、Runtime Finale 快照和最小验证场景展示。
- F018 正式战斗 UI、低语反馈与表现已完成 MVP 切片：新增第一人称战斗 HUD、手牌出牌请求、P 键键盘请求边界、中文低语、边缘反馈、音频请求、奖励 / 商店 / 终局状态入口和三档分辨率冒烟截图；最终数值调参、正式美术音效 polish、终局长演出和通关检查继续按 O16 接入。
- O16-B 完整可通关 Run 流程已接入：主菜单进入正式 Battle HUD 后，可以通过战斗、奖励、事件、商店、继续下潜、Boss / 试炼、结局和返回主菜单形成完整链路；占位 `game_scene.tscn` 继续作为基础设施回归场景。
- O16-C 自动体验收口已完成：新增提交前通关体验检查清单，完整 Run 冒烟刷新事件 / 商店 / 结局三档截图，并修复结局阶段仍显示手牌、结束回合和 P 键造成的下一步误导；真实手打一局仍建议在 O17 导出包中复核。
- F019 运行时调试控制台适配已完成：`RuntimeConsole` 支持只读 Runtime provider、`status` / `combat` / `run` / `pkey` / `finale` 等诊断命令、事件 / 日志缓冲、命令历史、焦点处理和正式导出默认禁用边界。
- F020 开发期控制台调试指令已完成：`RuntimeConsole` 支持开发 / Debug 可用的 `dbg` 可变状态指令、安全门、默认检查点、热值 / 生命 / 金币 / P 键 / 奖励 / 商店 / Run / 终局构造、dump / screenshot 辅助和 `[debug mutation]` 日志；正式导出默认禁用。

## 核心体验

游戏只抓三件事：

```text
打牌
-> 压热值
-> 忍住不要碰那个按键
```

玩家每层下潜会遭遇战斗、事件或精英敌人。战斗结束后获得金币和卡牌奖励，进入商店购买、升级或删除卡牌，然后继续向地心前进。

基础循环：

```text
进入地下层
-> 遭遇战斗 / 事件 / 精英敌人
-> 使用卡牌处理敌人并控制热值
-> 获得金币和卡牌奖励
-> 进入商店
-> 购买、升级或删除卡牌
-> 看见它
-> 选择离开，或者按 P 触碰它
-> 继续下潜
-> 最终 Boss 或真结局试炼
```

最小可展示体验至少要跑通：

- 1 场普通战斗。
- 1 次商店。
- 1 次 P 键馈赠。
- 1 次地心印记记录。
- 1 场最终 Boss。
- 1 个根据印记变化的 Boss 能力。
- 1 个结局。

## 项目结构

```text
.
+-- project.godot
+-- export_presets.cfg
+-- default_bus_layout.tres
+-- CoreEchoes.csproj
+-- CoreEchoes.sln
+-- global.json
+-- AGENTS.md
+-- README.md
+-- scenes/
|   +-- main_menu.tscn
|   +-- combat_scene.tscn
|   +-- game_scene.tscn
|   +-- mcp_complex_validation_scene.tscn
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
+-- assets/
|   +-- README.md
|   +-- audio/
|   +-- localization/
|   +-- ui/
|   +-- third_party/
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
|   +-- forme/                # 本地忽略的草稿区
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
|   +-- export-windows.ps1
+-- addons/
+-- icon.svg
```

当前仍采用 .NET/C# 轻量目录版。F012 已按需要创建 `core/` 与 `game/combat/`；后续正式玩法目录仍不会提前铺空，等具体切片需要时再逐步新增 `game/cards/`、`game/run/`、`game/shop/`、`game/events/`、`game/enemies/`、`game/boss/` 或 `game/presentation/` 等目录。

## 环境

- Godot：项目配置面向 Godot 4.x。
- 脚本：Godot .NET / C#。
- 渲染方式：当前使用 `gl_compatibility`。
- 物理引擎：当前配置为 Jolt Physics。
- 默认主场景：`res://scenes/main_menu.tscn`。
- 导出预设：当前已有 `Windows Desktop` preset，基础导出检查已在 F009 中收口。

当前仓库不提交本地 `tools/` 目录。如需命令行验证，可使用本机 Godot 安装、Godot MCP，或在本地临时放置被 `.gitignore` 忽略的 `tools/godot` 与 `tools/dotnet/`。

如果本地 Godot 版本和项目配置不一致，优先通过 Godot 编辑器打开项目并查看导入或升级提示，不建议直接手改 `project.godot` 中不熟悉的配置项。

## 运行

1. 使用 Godot 打开本仓库目录。
2. 打开项目后运行主场景。
3. 如果需要手动打开场景，选择 `scenes/main_menu.tscn`。
4. 点击主菜单“开始游戏”进入 `scenes/combat_scene.tscn` 正式战斗入口；如需验证旧基础设施，可手动打开 `scenes/game_scene.tscn`。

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

其中 `XDG_*` 目录指向仓库内 `.godot-xdg/`，用于避免服务器或受限沙箱环境下 Godot 尝试写入用户目录失败。

服务器环境需要截图时，优先参考 [docs/03_DEV_WORKFLOW.md](./docs/03_DEV_WORKFLOW.md) 的“服务器截图验证”流程：用 Xvfb + Mesa 软件渲染启动 Godot，再由 Godot Viewport 直接保存 PNG。截图输出放在已忽略的 `screenshots/`，不要作为正式资源提交。

## 开发约定

- 玩法事实以 [docs/01_GAME_DESIGN.md](./docs/01_GAME_DESIGN.md) 为准。
- 策划原文以 [docs/《地心回响》策划简案.md](./docs/%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md) 为参考源，不把 `docs/forme/` 草稿区当作正式状态源。
- 功能边界、验收标准和实现提示进入 [docs/features/](./docs/features/)。
- 执行顺序和下一步进入 [docs/tasks/MVP_EXECUTION_ORDER.md](./docs/tasks/MVP_EXECUTION_ORDER.md)。
- 新增玩法规则时，优先进入纯 Core / Simulation，Godot `Control`、HUD、场景脚本和音频表现只展示状态或发送请求。
- UI、View、Presenter 不直接裁定血量、热值、地心印记、克制回响、卡牌效果、奖励、死亡、Boss 强化或结局。
- 临时验证场景、Godot 缓存、导出包、本地构建产物、私人 IDE 配置和未授权素材不提交。
- 默认不自动 commit，不自动 push；提交信息如需创建，按项目约定使用中文。

## 当前推荐下一步

优先推进终局闭环：

```text
O17 Windows Desktop 导出、启动冒烟和提交材料
```

O16-C 自动体验收口、关键 UI 误导修复和提交前检查清单已完成；O17-A/F019 只读控制台和 O17-B/F020 开发期调试指令也已收口。真实手打一局的 15-25 分钟节奏、数值压力和首局可理解性仍建议在 O17 导出包中按清单人工复核。

## AI 协作技能

`.agents/skills/` 保存本项目给 AI 协作者使用的本地技能说明。它们用于规范开发流程、文档写法和交付记录，不替代 `README.md`、`docs/` 或 `project.godot` 中的项目事实。

- `game-dev-orchestrator`：用于 Godot 任务编排、下一步任务推进、架构边界检查、实现切片、验证选择和交付整理。
- `game-feature-doc-writer`：用于新功能设计、`docs/features/Fxxx-*.md` 编写或审查、验收标准、影响层和权威边界说明。
- `game-task-log-manager`：用于任务日志、验证记录、变更摘要和交付报告。

使用原则：

1. 每次任务先按 [docs/03_DEV_WORKFLOW.md](./docs/03_DEV_WORKFLOW.md) 的“AI 上下文读取顺序”读取最少必要文档。
2. 只启用和当前任务直接相关的 skill，避免把通用模板当作项目规则。
3. 修改代码、场景、资源或配置后，交付时必须记录实际运行过的验证；没有运行 Godot 时说明原因。
4. 任务日志按 [docs/03_DEV_WORKFLOW.md](./docs/03_DEV_WORKFLOW.md) 的风险分级创建。
