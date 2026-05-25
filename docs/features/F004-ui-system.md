# F004 UI 系统

## 元数据

- 状态：Draft
- 优先级：P0
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：UI、Presentation、Runtime Adapter
- 权威风险：Medium。UI 很容易直接改状态，因此必须先建立“UI 只请求、Runtime / Core 裁定、Presenter 展示”的边界。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../05_DEBUG_CONSOLE_DESIGN.md](../05_DEBUG_CONSOLE_DESIGN.md)

## 目标

准备轻量 UI 骨架：主菜单、HUD、暂停菜单、弹窗、Toast、基础 Theme 和后续 Debug Panel 落点。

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

未进入实现前，不需要提前创建空目录。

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
4. Given 调整窗口尺寸，When UI 重排，Then 主菜单、HUD、暂停菜单仍可读。

## 验证方式

- 手动冒烟：主菜单、HUD、暂停、返回。
- 布局检查：常见 16:9、16:10、窄窗口。
- 边界检查：UI 脚本不直接写 `GameState`。
