# F005 暂停流程

## 元数据

- 状态：Draft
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

## 验收标准

1. Given 游戏运行中，When 按暂停，Then Runtime 进入暂停状态并显示菜单。
2. Given 暂停菜单显示，When 点击继续，Then 返回运行状态。
3. Given 暂停菜单显示，When 点击返回主菜单，Then 通过场景切换流程返回。
4. Given 弹窗打开，When 按取消，Then 优先关闭弹窗，不误恢复或退出。

## 验证方式

- 手动运行暂停、继续、返回。
- 检查暂停时输入不会继续推进玩法命令。
