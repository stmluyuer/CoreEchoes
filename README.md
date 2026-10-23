# 地心回响 / CoreEchoes

《地心回响》是一款 21 天 Game Jam 规模的地下探索卡牌构筑小游戏。玩家在不断升温的地下世界中打牌、压热值，并面对一个始终存在的暗红色 P 键诱惑：触碰它可以立刻回血、降温、抽牌、获得暗黑卡或复活，但每一次触碰都会留下地心印记，并在最终 Boss 战中被收回。

项目使用 Godot .NET / C# 开发。玩法事实以 [docs/01_GAME_DESIGN.md](./docs/01_GAME_DESIGN.md) 为准，完整策划原文保留在 [docs/《地心回响》策划简案.md](./docs/%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md)。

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

## 获取与状态

当前仓库提供源码，尚未在 GitHub Releases 提供下载包。[项目状态](docs/02_BACKLOG.md)记录了 Jam 主线和 Windows 导出的完成情况；构建、人工复核与导出记录可从开发文档继续查阅。

## 环境

- Godot：使用 .NET 版；C# 项目锁定 `Godot.NET.Sdk/4.6.3`。
- 脚本：C#，桌面目标为 .NET 8；`global.json` 指定 SDK `8.0.403` 并通过 `latestFeature` 允许使用更新的功能带。
- 渲染方式：当前使用 `gl_compatibility`。
- 物理引擎：当前配置为 Jolt Physics。
- 默认主场景：`res://scenes/main_menu.tscn`。
- 导出预设：当前已有 `Windows Desktop` preset，基础导出检查已在 F009 中收口。

当前仓库不提交本地 `tools/` 目录。如需命令行验证，可使用本机 Godot 安装、Godot MCP，或在本地临时放置被 `.gitignore` 忽略的 `tools/godot` 与 `tools/dotnet/`。

如果本地 Godot 版本和项目配置不一致，优先通过 Godot 编辑器打开项目并查看导入或升级提示，不建议直接手改 `project.godot` 中不熟悉的配置项。

## 运行

1. 安装匹配的 Godot .NET 编辑器和 .NET SDK，用编辑器导入根目录的 `project.godot`。
2. 等待资源导入，先构建 C# 项目，再运行主场景。
3. 如果需要手动打开场景，选择 `scenes/main_menu.tscn`。
4. 点击主菜单“开始游戏”进入 `scenes/combat_scene.tscn` 正式战斗入口。

<details>
<summary>服务器与无图形界面环境</summary>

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

</details>

<details>
<summary>开发状态、项目结构与协作约定</summary>

## 日常入口

平时不要从全部文档开始读。优先按下面入口定位：

- 想知道项目现在做到哪：看 [docs/02_BACKLOG.md](./docs/02_BACKLOG.md)。
- 想知道下一步或执行顺序：看 [docs/tasks/MVP_EXECUTION_ORDER.md](./docs/tasks/MVP_EXECUTION_ORDER.md)。
- 想查功能状态：看 [docs/06_FEATURE_DESIGN.md](./docs/06_FEATURE_DESIGN.md)。
- 想查玩法规则：看 [docs/01_GAME_DESIGN.md](./docs/01_GAME_DESIGN.md)。
- 想查文档边界和归档材料：看 [docs/README.md](./docs/README.md)。

## 当前状态

- 默认运行场景是 `res://scenes/main_menu.tscn`；主菜单“开始游戏”进入 `res://scenes/combat_scene.tscn` 正式战斗入口。
- MVP / Jam 版主线已收口：卡牌战斗、热值、P 键诱惑、商店奖励、下潜事件、Boss / 试炼、结局、正式 Battle HUD 和完整 Run 流程均已完成。
- O16-C 人工体验复核、O17 Windows Desktop 最终导出和启动冒烟均已完成，当前没有阻塞提交的问题。
- F022 卡组预览、F023 游戏配置与资源映射迁移、F024 场景静态对象节点化均已完成，属于 MVP 收口后的体验和可维护性补强。
- 旧 `res://scenes/game_scene.tscn`、MCP 工具验证场景和对应占位暂停 smoke 已清理；当前场景流只保留主菜单、正式战斗入口和必要验证 harness。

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
|   +-- resolution/
|   +-- scene_flow/
|   +-- ui/
+-- scripts/
|   +-- export-windows.ps1
+-- addons/
+-- icon.svg
```

当前仍采用 .NET/C# 轻量目录版。F012 已按需要创建 `core/` 与 `game/combat/`；后续正式玩法目录仍不会提前铺空，等具体切片需要时再逐步新增 `game/cards/`、`game/run/`、`game/shop/`、`game/events/`、`game/enemies/`、`game/boss/` 或 `game/presentation/` 等目录。

当前 Godot 显示工程名、C# assembly、工程文件和 Windows 导出默认文件名均为 `CoreEchoes`。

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

MVP / Jam 版主线、人工复核、Windows Desktop 导出、启动冒烟、F022、F023 和 F024 均已完成，当前没有阻塞项。后续按实际需要选择：

- 整理并提交最终参赛材料。
- 进入赛后维护、内容扩展或正式美术音效替换。
- 另开小切片处理新的体验或可维护性问题。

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

</details>
