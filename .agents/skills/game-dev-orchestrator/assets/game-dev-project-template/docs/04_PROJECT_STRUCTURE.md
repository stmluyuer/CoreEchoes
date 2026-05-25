# 04_PROJECT_STRUCTURE.md

本文档记录当前仓库目录结构和各目录职责。

## 总览

```text
[PROJECT_NAME]/
├── Assets/ 或 Source/
│   └── _Project/
├── Packages/ 或 Config/
├── ProjectSettings/
├── docs/
├── tools/
├── build/
├── .gitignore
├── AGENTS.md
└── README.md
```

## 项目自有内容目录

推荐统一放入 `Assets/_Project` 或 `Source/Project`，避免和引擎、第三方、插件目录混在一起。

```text
_Project/
├── Art/
│   ├── Materials/
│   ├── Models/
│   ├── Sprites/
│   └── Textures/
├── Audio/
│   ├── Music/
│   └── SFX/
├── Prefabs/
│   ├── Characters/
│   ├── UI/
│   └── World/
├── Scenes/
│   ├── Main/
│   ├── Levels/
│   └── Test/
├── Scripts/
│   ├── Core/
│   ├── Gameplay/
│   ├── Systems/
│   ├── UI/
│   └── Utilities/
└── Tests/
    ├── EditMode/
    └── PlayMode/
```

## Scripts

- `Scripts/Core`：纯规则层。允许被测试和引擎适配层引用，禁止引用引擎、网络或 UI。
- `Scripts/Gameplay`：场景中的玩家、世界对象、资源点和 gameplay view。
- `Scripts/Systems`：Bootstrap、运行时系统、Host / Client、Adapters、保存加载等入口。
- `Scripts/UI`：UI 逻辑、HUD、菜单、胜负界面和反馈。
- `Scripts/Utilities`：引擎层通用工具，不承载核心规则裁定。

## Tests

- `Tests/EditMode/Core`：Core Given / When / Then 叙述式 TDD 测试。
- `Tests/PlayMode`：引擎场景、联机或端到端冒烟测试。

## Art / Audio / Prefabs

- 美术资源按运行用途归档。
- 不在项目根目录长期维护空占位。
- 第三方资源放入 `ThirdParty` 或引擎推荐的插件目录。
- 能走包管理器的依赖优先走包管理器。

## 本地或生成目录

这些目录不应进入 Git：

```text
Library/
Logs/
Temp/
UserSettings/
build/
bin/
obj/
```

Unity 项目必须提交 `.meta` 文件。

## 当前执行状态来源

当前里程碑、下一任务和阻塞状态不在本文档维护，避免目录结构说明和任务状态分叉。请以以下文档为准：

```text
docs/02_BACKLOG.md
docs/tasks/MVP_EXECUTION_ORDER.md
```

