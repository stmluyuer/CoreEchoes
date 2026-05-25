# F003 场景切换

## 元数据

- 状态：Draft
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
