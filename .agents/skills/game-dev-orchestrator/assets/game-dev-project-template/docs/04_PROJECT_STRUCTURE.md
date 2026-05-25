# 04_PROJECT_STRUCTURE.md

本文档记录当前仓库目录结构和各目录职责。

## 总览

```text
[PROJECT_NAME]/
├── project.godot
├── Game/
├── Scenes/
├── Assets/
├── Addons/
├── Tests/
├── docs/
├── tools/
├── build/
├── .gitignore
├── AGENTS.md
└── README.md
```

## 项目自有内容目录

推荐把项目自有脚本和场景放在清晰的 Godot 目录中，避免和第三方插件、导入缓存、导出产物混在一起。

```text
Game/
├── Core/
├── Gameplay/
├── Systems/
├── UI/
└── Utilities/

Scenes/
├── Main/
├── Levels/
└── Test/

Assets/
├── Art/
│   ├── Materials/
│   ├── Models/
│   ├── Sprites/
│   └── Textures/
└── Audio/
    ├── Music/
    └── SFX/

Tests/
├── Unit/
└── Scene/
```

## Game

- `Game/Core`：纯规则层。允许被测试和 Godot 适配层引用，禁止引用 Godot 节点、场景树、网络、输入、UI、音频、渲染或物理表现 API。
- `Game/Gameplay`：场景中的玩家、世界对象、资源点和 gameplay view 的适配脚本。
- `Game/Systems`：Bootstrap、运行时系统、Host / Client、Adapters、保存加载等入口。
- `Game/UI`：UI 逻辑、HUD、菜单、胜负界面和反馈。
- `Game/Utilities`：Godot 层通用工具，不承载核心规则裁定。

## Tests

- `Tests/Unit`：Core Given / When / Then 叙述式 TDD 测试，可由 GUT、GdUnit4 或项目约定测试框架运行。
- `Tests/Scene`：Godot 场景、联机或端到端冒烟测试。

## Scenes / Assets / Addons

- `Scenes/` 存放 `.tscn`、关卡、测试场景和入口场景。
- `Assets/` 存放美术、音频和其他导入源素材，按运行用途归档。
- `Addons/` 存放 Godot 插件；第三方插件应保留来源和授权记录。
- 不在项目根目录长期维护空占位。
- 第三方资源放入 `Assets/ThirdParty`、`Addons/` 或项目约定目录。
- 能走 Godot Asset Library、NuGet 或包管理器的依赖优先走可复现安装方式。

## 本地或生成目录

这些目录不应进入 Git：

```text
.godot/
.import/
.mono/
Logs/
build/
bin/
obj/
```

Godot 4 项目通常应提交 `project.godot`、`.tscn` / `.tres` / `.gd` / `.cs`、源素材和必要的 `.uid` 文件；不要提交 `.godot/` 编辑器缓存或导出包。

## 当前执行状态来源

当前里程碑、下一任务和阻塞状态不在本文档维护，避免目录结构说明和任务状态分叉。请以以下文档为准：

```text
docs/02_BACKLOG.md
docs/tasks/MVP_EXECUTION_ORDER.md
```
