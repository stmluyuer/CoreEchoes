# F005 暂停流程

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：Runtime、Input、UI
- 权威风险：Medium。暂停会影响 Tick、输入和场景切换，需要由 Runtime 统一调度。
- 源文档：[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)

## 目标

准备暂停、恢复、返回主菜单和退出游戏的基础行为，让后续玩法不需要在每个场景中重复实现暂停逻辑。

## 非目标

- 不实现存档确认。
- 不实现设置菜单完整功能。
- 不处理平台专属退出规则。

## 最小流程

```text
pause input / PauseButton
-> pause_requested
-> Runtime 切换 Paused
-> UI 显示 Pause Menu
-> resume 或 return_to_menu
```

## 边界

- Input 和 UI 只请求暂停。
- Runtime 决定是否暂停、是否恢复、是否返回主菜单。
- Core 规则不直接依赖 Pause Menu。

## 当前进度

- `GameSceneController` 作为当前轻量 Runtime 边界，统一维护 `IsPaused` 并切换 `SceneTree.Paused`。
- HUD 暂停按钮和 `pause` 输入只请求 Runtime 暂停或恢复。
- `PauseMenu` 在暂停状态下仍可处理继续和返回主菜单请求。
- 返回主菜单前会先清理暂停状态，避免把 `SceneTree.Paused` 泄漏到主菜单。
- 新增 `tests/pause_flow/pause_flow_smoke_validation.tscn`，覆盖暂停输入、恢复、菜单显示和 HUD Modal 取消优先级。

## 验收标准

1. Given 游戏运行中，When 按暂停，Then Runtime 进入暂停状态并显示菜单。已由暂停流程冒烟验证覆盖。
2. Given 暂停菜单显示，When 点击继续，Then 返回运行状态。已由暂停流程冒烟验证覆盖。
3. Given 暂停菜单显示，When 点击返回主菜单，Then 通过场景切换流程返回。当前由代码路径清理暂停状态后调用 `SceneRouter.RequestMainMenu`；手动点击仍建议在编辑器中复查。
4. Given 弹窗打开，When 按取消，Then 优先关闭弹窗，不误恢复或退出。已由暂停流程冒烟验证覆盖 HUD Modal 取消不恢复暂停。

## 验证方式

- `dotnet build SandBox.csproj --no-restore`。
- `tools/godot --headless --path /root/sandbox res://tests/pause_flow/pause_flow_smoke_validation.tscn --quit-after 3`。
- `tools/godot --headless --path /root/sandbox res://tests/ui/ui_smoke_validation.tscn --quit-after 3`。
- `tools/godot --headless --path /root/sandbox res://tests/scene_flow/scene_flow_smoke_validation.tscn --quit-after 3`。
- 仍建议后续在编辑器中手动点击暂停菜单的继续和返回主菜单按钮，确认实际焦点和鼠标交互手感。
