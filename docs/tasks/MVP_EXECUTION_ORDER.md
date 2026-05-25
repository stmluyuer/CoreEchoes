# MVP 执行顺序

本项目当前优先采用 [../单机规则型游戏开发框架_Godot轻量切片版.md](../单机规则型游戏开发框架_Godot轻量切片版.md)。项目尚未正式启动，因此当前顺序先建立文档和通用系统落点；Game Jam 题目明确后，再接 Runtime、输入、Core 和首条玩法链路。

## 优先顺序

```text
O00 F001 工程基础与文档基线
-> O01 F002 输入系统
-> O02 F003 场景切换
-> O03 F004 UI 系统
-> O04 F005 暂停流程
-> O05 F006 配置管理
-> O06 F007 音频系统
-> O07 F008 资源组织
-> O08 F009 导出检查和本地冒烟准备
-> O09 题目公布后：Runtime + Core Tick
-> O10 题目公布后：玩家输入命令
-> O11 题目公布后：GameState -> PlayerView / HUD
-> O12 题目公布后：一条核心玩法链路
-> O13 题目公布后：DebugLog + 最小 Core 测试
-> O14 题目公布后：一个 AI / NPC / 系统对象
-> O15 题目公布后：本地导出冒烟
```

## O00 F001 工程基础与文档基线

目标：

- 补齐 `00_PROJECT_BRIEF.md` 到 `06_FEATURE_DESIGN.md`。
- 补齐 `docs/features/` 和 `docs/tasks/` 的说明与模板。
- 让当前阶段、非目标、目录职责、候选通用系统和验证方式可追踪。

验证：

- Markdown 链接指向真实文件。
- 文档不预设正式玩法。
- 文档中的当前场景、Godot 配置和目录与仓库一致。

## O01 F002 输入系统

目标：

- 预留通用 InputMap：移动、确认、取消、暂停。
- 明确 Input Adapter 只生成请求或命令，不直接改状态。
- 后续玩法动作等题目明确后再补。

验证：

- Godot 编辑器检查 InputMap。
- 运行场景后手动确认通用动作能被捕获。

## O02 F003 场景切换

目标：

- 主菜单可以进入游戏场景。
- 游戏中可以通过 Runtime / SceneRouter 返回主菜单。
- 场景路径失败时有错误或日志。

验证：

- 手动运行主菜单到游戏场景。
- 手动返回主菜单。

## O03 F004 UI 系统

目标：

- 游戏中有 HUD、暂停菜单、弹窗 / Toast、Debug 面板的基础结构。
- UI 控件只发请求，不直接改权威状态。
- 后续 Runtime / GameState 可以接入 `HudPresenter.apply_state(state, events)`。

验证：

- HUD 能显示 mock 或 Runtime 状态。
- UI 不直接写 `GameState`。
- `core/` 不引用 Godot UI 或具体场景类型。

## O04 F005 暂停流程

目标：

- 暂停、恢复、返回主菜单、退出游戏由 Runtime 统一调度。
- 输入和 UI 只发暂停请求。

限制：

- 不实现依赖具体题目的玩法命令。
- 不把暂停菜单写成规则裁定入口。

## O05 F006 配置管理

目标：

- 明确音量、窗口模式、分辨率、语言等设置的后续读写位置。

## O06 F007 音频系统

目标：

- 明确 BGM、SFX、UI 音效的播放入口和总线划分方向。

## O07 F008 资源组织

目标：

- 明确资源目录、命名和第三方资源放置规则。

限制：

- 不提前制作正式资源体系。
- 不提交第三方素材或导出产物。

## O08 F009 导出检查和本地冒烟准备

目标：

- 记录目标平台待定。
- 后续确认导出模板和 export preset。
- 建立本地导出包不提交的规则。

限制：

- 题目和平台未定前不承诺正式发布流程。

## 后续衔接

Game Jam 题目明确后，O09 起按轻量框架继续推进：

- Runtime 建立 `LocalGameRuntime` 和 `Simulation.tick()`。
- 输入通过 `GodotInputAdapter` 生成 `InputCommand`。
- Presenter 把 `GameState` 和 `GameEvents` 映射到 HUD 和 View。
- 首条玩法链路完成后，用 Debug Panel 验证 tick、命令、事件和状态变化。
