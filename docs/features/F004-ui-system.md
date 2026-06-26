# F004 UI 系统

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：基础设施 / 首个可玩切片
- 主要层：UI、Presentation、Runtime Adapter
- 权威风险：Medium。UI 很容易直接改状态，因此必须先建立“UI 只请求、Runtime / Core 裁定、Presenter 展示”的边界。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../05_DEBUG_CONSOLE_DESIGN.md](../05_DEBUG_CONSOLE_DESIGN.md)

## 目标

准备轻量 UI 骨架：主菜单、HUD、暂停菜单、弹窗、Toast、基础 Theme 和后续 Debug Panel 落点。当前已实现前述 UI 骨架，Debug Panel 仍是后续调试功能入口。

## 非目标

- 不实现背包、商店、技能树、任务日志等业务 UI。
- 不裁定道具使用成功、资源增减、胜负、任务完成或存档结果。
- 不引入大型第三方 UI 框架。

## 最小结构

```text
ui/
  hud/
    hud.tscn
    HUD.cs
  menus/
    main_menu.tscn
    MainMenu.cs
    pause_menu.tscn
    PauseMenu.cs
  common/
    GameButton.cs
    default_theme.tres
```

当前已按最小结构创建 HUD、暂停菜单、通用按钮脚本和默认 Theme；主菜单场景仍保留在 `scenes/main_menu.tscn` 作为当前主场景入口，并引用 `ui/menus/MainMenu.cs`。

## 边界

| 层 | 可以做 | 不可以做 |
|---|---|---|
| UI / HUD / Menu | 显示状态、发出请求、管理焦点和弹层 | 裁定规则结果 |
| Presenter | 把状态和事件映射到 Control / Node | 修改权威状态 |
| Runtime | 调度暂停、场景切换、命令缓冲和 Tick | 写散落的核心规则 |

## 验收标准

1. Given 主菜单显示，When 点击开始，Then 发出开始请求并进入场景流。
2. Given HUD 已显示，When Presenter 收到只读状态，Then UI 只刷新显示。
3. Given 弹窗打开，When 按取消，Then 只关闭顶层弹窗，不触发规则结果。
4. Given 调整窗口尺寸，When UI 重排，Then 主菜单、HUD、暂停菜单仍可读。当前已配置工程默认拉伸策略，并由分辨率冒烟验证覆盖关键锚点。
5. Given 主菜单选项设置页打开，When 用户调整音量、窗口模式、分辨率或语言，Then UI 只写入用户偏好、立即应用表现设置，并保持可返回主菜单。

## 验证方式

- 手动冒烟：主菜单、HUD、暂停、返回。
- 布局检查：常见 16:9、16:10、窄窗口。
- 边界检查：UI 脚本不直接写 `GameState`。

## 实现记录

- `assets/ui/rpg_ui_pack/` 纳入 Franuka RPG UI pack 的 2x 图集和两套像素字体作为占位素材。
- `ui/common/default_theme.tres` 统一接入占位字体，`GameButton.cs` 提供基础焦点和鼠标光标行为。
- `ui/hud/hud.tscn` / `HUD.cs` 提供只读状态展示、Toast、弹窗和暂停请求信号。
- `ui/menus/pause_menu.tscn` / `PauseMenu.cs` 提供暂停菜单显示、恢复请求和返回主菜单请求信号；实际暂停调度留给 F005。
- 早期 `scenes/game_scene.tscn` 曾引用占位 UI 素材、HUD / PauseMenu 和临时表现素材；该占位场景已清理，正式入口使用 `scenes/combat_scene.tscn` 和 `ui/combat/battle_hud.tscn`。
- `scenes/main_menu.tscn` / `ui/menus/MainMenu.cs` 的选项入口已提供可拖拽设置页、语言页、显示页和占位分类；设置页支持 Master / BGM / SFX / UI 音量，显示页支持窗口 / 全屏 / 无边框全屏与 1920x1080、1280x720、当前窗口尺寸。
- `tests/ui/ui_smoke_validation.tscn` 覆盖 HUD、弹窗、Toast、暂停菜单和资源路径加载。
- `tests/ui/main_menu_options_smoke_validation.tscn` 覆盖主菜单选项、设置页音量、显示设置、语言切换、关闭和 cancel 行为。
- `project.godot` 已配置 1920x1080 设计分辨率、640x360 最小窗口，以及 `canvas_items` / `expand` 拉伸策略；`tests/resolution/resolution_smoke_validation.tscn` 覆盖关键 UI 锚点。

## 已验证

- `dotnet build CoreEchoes.csproj --no-restore`：通过；离线环境保留 NuGet `NU1900` 警告。
- Godot MCP 运行 `res://tests/ui/main_menu_options_smoke_validation.tscn`：通过，覆盖主菜单选项、音量设置、显示设置、语言切换和关闭行为。
- Godot MCP 运行 `res://tests/ui/ui_smoke_validation.tscn`：通过，输出 `[UiSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn`：通过，输出 `[SceneFlowSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://scenes/main_menu.tscn`：通过，errors 为空；旧 `res://scenes/game_scene.tscn` 验证记录仅作历史参考。
- headless 运行 `res://tests/resolution/resolution_smoke_validation.tscn`：通过，输出 `[ResolutionSmokeValidation] Passed.`。
