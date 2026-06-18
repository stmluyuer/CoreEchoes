# Game Jam 前准备清单归档

本文档原本用于记录 Game Jam 题目公布前还可以继续准备的通用工程事项。当前项目已经确定为《地心回响》，因此本文不再作为下一步任务源，只保留赛前准备事项的归档和当前衔接说明。

当前权威入口：

- 项目范围：[00_PROJECT_BRIEF.md](./00_PROJECT_BRIEF.md)
- 玩法规则：[01_GAME_DESIGN.md](./01_GAME_DESIGN.md)
- Backlog：[02_BACKLOG.md](./02_BACKLOG.md)
- 执行顺序：[tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)
- 功能索引：[06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md)

## 已完成的赛前准备

| 准备项 | 当前状态 | 说明 |
|---|---|---|
| 工程基础 | 已完成 | Godot .NET 工程、默认主场景、基础目录和文档入口已建立 |
| 输入系统 | 已完成 | 移动、确认、取消、暂停等通用 InputMap 已建立；P 键玩法输入由 F014 接入 |
| UI 系统 | 已完成 | 主菜单、HUD、暂停菜单、Toast、Modal、Theme 和主菜单选项入口已建立 |
| 场景切换 | 已完成 | 主菜单和游戏占位场景之间可切换 |
| 暂停流程 | 已完成 | 暂停、恢复和返回主菜单由 Runtime 统一处理 |
| 配置管理 | 已完成 | 音量、窗口模式、分辨率、语言偏好已接入 `user://settings.json` |
| 本地化 | 已完成 | 中英文 UI 翻译表和语言切换已接入 |
| 音频系统 | 已完成 | Master / BGM / SFX / UI 总线、`AudioManager` 和占位音频已接入 |
| 资源组织 | 已完成 | `assets/`、第三方来源记录和 `assetstemp/` 流程已建立 |
| 导出检查 | 已完成 | F009 已完成导出模板确认、导出检查和本地冒烟准备 |

## 转入正式开发后的处理

原清单中的“继续准备项”现在按以下方式处理：

| 原准备项 | 当前归属 |
|---|---|
| F009 导出检查收口 | 已按 [F009-export-smoke.md](./features/F009-export-smoke.md) 完成；正式提交前仍需基于最终版本复查导出包和提交材料 |
| 设置 UI 补全 | 已部分由 F011 完成；后续具体设置扩展单独开功能 |
| Debug Panel 壳 | 进入 [05_DEBUG_CONSOLE_DESIGN.md](./05_DEBUG_CONSOLE_DESIGN.md)，可随 F012-F018 接入 |
| 手柄输入映射 | 暂缓，除非试玩或提交平台明确需要 |
| 开赛当天 Checklist | 已被《地心回响》策划案、`01_GAME_DESIGN.md` 和 `MVP_EXECUTION_ORDER.md` 替代 |

## 当前不再适用的规则

赛前“不预设正式玩法、主题、美术方向、关卡、剧情或胜负规则”的限制已经解除。现在应遵循新的规则：

- 玩法事实进入 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)。
- 正式功能按 F012-F018 推进。
- 代码实现前先确认 Core / Runtime / UI / Presentation 边界。
- 仍然不引入联网、账号、排行榜、云存档或未知平台发布流程。

## 后续建议

如果需要保留赛前准备历史，可继续保留本文。后续任务判断不要再从本文选择下一步，而应看 [02_BACKLOG.md](./02_BACKLOG.md) 和 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)。
