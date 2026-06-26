# F005 暂停流程

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：基础设施 / 首个可玩切片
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

- 早期 `GameSceneController` / `game_scene.tscn` 负责轻量暂停验证；该占位场景和 `tests/pause_flow/pause_flow_smoke_validation.tscn` 已清理。
- 当前正式 Battle HUD 使用本地暂停态阻断出牌、结束回合、P 键和流程动作，并允许卡组预览保持只读打开；覆盖在 `tests/combat/battle_hud_smoke_validation.tscn` 中。
- 通用 `PauseMenu` 仍可作为 UI 组件保留，但当前不再由旧占位场景作为正式流程入口。

## 验收标准

1. Given 正式 Battle HUD 处于战斗中，When 进入暂停态，Then 战斗、Run 和 HUD 输入不推进。已由 Battle HUD 冒烟验证覆盖。
2. Given 暂停态打开卡组预览，When 关闭 Overlay，Then 不触发领取、购买、跳过、离店或推进。已由 Battle HUD 冒烟验证覆盖。
3. Given 后续重新接入全局暂停菜单，When 点击返回主菜单，Then 必须先清理暂停状态再通过 `SceneRouter.RequestMainMenu` 返回。
4. Given 弹窗或 Overlay 打开，When 按取消，Then 优先关闭顶层 UI，不误恢复或退出。

## 验证方式

- `dotnet build CoreEchoes.csproj --no-restore`。
- `tools/godot --headless --path /root/sandbox res://tests/ui/ui_smoke_validation.tscn --quit-after 3`。
- `tools/godot --headless --path /root/sandbox res://tests/scene_flow/scene_flow_smoke_validation.tscn --quit-after 3`。
- `tools/godot --headless --path /root/sandbox res://tests/combat/battle_hud_smoke_validation.tscn --quit-after 3`。
- 若后续重新启用全局暂停菜单，建议在编辑器中手动点击继续和返回主菜单按钮，确认实际焦点和鼠标交互手感。
