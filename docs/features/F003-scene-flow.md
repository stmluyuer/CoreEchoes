# F003 场景切换

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：Runtime、场景、UI
- 权威风险：Low 到 Medium。场景切换通常不裁定玩法，但可能影响暂停、重开和状态恢复。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)

## 目标

准备主菜单、游戏场景、加载或过渡场景之间的最小切换方式，让正式题目确定后能快速进入可玩场景。

## 非目标

- 不实现正式关卡系统。
- 不实现复杂加载队列、进度条或异步资源管线。
- 不实现存档恢复或章节选择。

## 最小流程

```text
main_menu.tscn
-> start_requested
-> SceneRouter 或 get_tree().change_scene_to_file()
-> game_scene.tscn
-> Runtime start
```

## 边界

- UI 可以请求开始、返回、退出。
- Runtime / SceneRouter 决定是否切换和切到哪里。
- Core 不持有 `PackedScene`、`NodePath` 或 `SceneTree`。

## 验收标准

1. Given 主菜单显示，When 点击开始，Then 进入游戏场景。
2. Given 游戏中请求返回主菜单，When Runtime 允许，Then 清理当前运行态并返回。
3. Given 场景路径缺失，When 切换失败，Then 有可见错误或日志，不静默失败。

## 验证方式

- 手动运行主菜单到游戏场景。
- 手动返回主菜单。
- 检查场景路径存在且不依赖临时绝对路径。

## 实现记录

- 已新增 `game/runtime/SceneRoute.cs` 和 `game/runtime/SceneRouter.cs`，集中维护 `res://scenes/main_menu.tscn` 与 `res://scenes/game_scene.tscn` 的路由和缺失路径检查。
- 已新增 `ui/menus/MainMenu.cs`，主菜单按钮只请求 `SceneRouter.RequestStartGame(this)`，不直接裁定玩法状态。
- 已新增 `game/runtime/GameSceneController.cs`，游戏占位场景按钮只请求 `SceneRouter.RequestMainMenu(this)`；当前控制器还负责占位角色移动、HUD 文案注入、暂停请求调度和返回主菜单前清理暂停状态。
- 已新增 `scenes/main_menu.tscn` 和 `scenes/game_scene.tscn`，并把 `project.godot` 默认主场景改为主菜单。
- 已新增 `tests/scene_flow/scene_flow_smoke_validation.tscn` 和 `tests/scene_flow/SceneFlowSmokeValidation.cs`，验证路由路径、PackedScene 加载、关键按钮节点、背景 / 角色贴图、占位角色移动和缺失路径拒绝。
- TSCN 保持 Godot 4.6 `format=3`，外部脚本资源使用项目现有的 `res://` 文本路径写法；脚本 `.uid` 文件由 Godot 4.6.3 运行后生成，没有在 TSCN 中保留手写 UID，避免无效 UID 警告。

## 验证记录

- `dotnet build SandBox.csproj --no-restore`：通过；保留离线 NuGet 漏洞数据 `NU1900` 警告。
- Godot MCP 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn`：通过，输出 `[SceneFlowSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行默认主场景：通过，启动 `res://scenes/main_menu.tscn`，输出 `[MainMenu] Ready.`，errors 为空。
- Godot MCP 运行 `res://scenes/game_scene.tscn`：通过，输出 `[GameSceneController] Ready.`，errors 为空。
- 未做真实鼠标点击人工操作；当前自动化覆盖场景资源、路由边界和节点引用，按钮点击可在编辑器中手动复核。
