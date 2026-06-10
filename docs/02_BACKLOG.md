# Backlog

本文档记录当前阶段、候选任务、优先级和阻塞。项目尚未正式启动，因此 Backlog 只覆盖工程基础和通用系统，不包含正式玩法、内容制作或发布承诺。

状态源约定：功能完成状态以 [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md) 为准，执行顺序以 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准。本文只保留阶段、优先级、候选项、阻塞和当前推荐下一步。

## 当前阶段

- 阶段：Game Jam 前准备。
- 当前框架：[单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)。
- 当前原则：先保证工程和文档能承接正式题目，再按最小可运行切片实现。

## 优先级定义

| 优先级 | 含义 |
|---|---|
| P0 | 开赛后会直接提高开发效率或降低集成风险的基础能力 |
| P1 | 常见但可等正式题目明确后再做的通用系统 |
| P2 | 可能有用，但 Game Jam 早期不应投入的扩展 |

## P0：工程基础

| 项 | 状态 | 说明 |
|---|---|---|
| 文档索引 | 已完成 | `README.md`、`docs/README.md`、项目简报、Backlog、结构、工作流已和当前仓库对齐 |
| 默认主场景 | 已验证 | `res://scenes/main_menu.tscn` 只用于通用流程验证 |
| 架构边界 | 草案 | 先采用 UI / Runtime / Core / Presentation 轻量边界 |
| 功能设计入口 | 已建立 | 以 `06_FEATURE_DESIGN.md` 和 `docs/features/` 维护 |
| 执行顺序入口 | 已建立 | 以 `docs/tasks/MVP_EXECUTION_ORDER.md` 维护 |
| 团队协作文档流程 | Ready | 以 `docs/COLLABORATION.md` 维护；第一版推荐使用腾讯文档表格，实际在线协作文档待创建 |

## P0：通用系统候选

这些系统来自根目录 `README.md` 的开赛前准备清单。当前只维护设计入口和边界，不要求全部立即实现。

| 系统 | 当前优先级 | 状态 | 说明 |
|---|---|---|---|
| 工程基础与文档基线 | P0 | Done | `features/F001-project-baseline.md` |
| 输入系统 | P0 | Done | `features/F002-input-system.md` |
| 场景切换 | P0 | Done | `features/F003-scene-flow.md` |
| UI 系统 | P0 | Done | `features/F004-ui-system.md` |
| 暂停流程 | P0 | Done | `features/F005-pause-flow.md` |
| 配置管理 | P1 | Done | `features/F006-config-management.md` 已完成默认字段、保存路径、JSON 校验、读写入口和冒烟验证；语言偏好已由 F011 迁入主菜单选项的设置页 |
| 音频系统 | P1 | Ready | `features/F007-audio-system.md` |
| 资源组织 | P1 | Done | `features/F008-resource-organization.md` |
| 导出检查 | P1 | In Progress | `features/F009-export-smoke.md` |
| 多语言切换 | P1 | Done | `features/F010-localization.md` 已完成中英文翻译表、配置驱动 locale 应用和主菜单语言切换 |
| 主菜单选项入口 | P1 | Done | `features/F011-main-menu-options.md` 已完成可拖拽选项面板、设置语言小页面和控制 / 显示 / 开发人员名单占位页 |

## P2：暂缓

- 正式存档迁移。
- 复杂内容管线。
- 自动化发布和 CI。
- 大型第三方框架。
- 正式本地化管线。
- 商店页面、排行榜、账号、云存档等发布后系统。

## 当前推荐下一任务

```text
协作准备：创建腾讯文档团队协作表，并按 docs/COLLABORATION.md 建立页面。
工程功能：O06 F007 音频系统。
导出收口：O08 F009 Windows Desktop preset 敏感字段复查和本地导出冒烟。
```

理由：如果团队已经开始共同编辑和分工，优先把在线协作文档建起来，可以降低需求、反馈和进度流转风险；如果当前仍是单人准备工程基础，则继续推进 O06 / F007 音频系统，或收口 O08 / F009 的导出 preset 检查与本地冒烟，不进入正式玩法。

## 阻塞

- Game Jam 题目、限制条件、提交平台和目标平台尚未公布。
- 正式 gameplay、正式资源体系、完整测试框架和发布流水线尚未确定。
- 当前已有 Windows Desktop 导出 preset，但尚未完成目标平台确认、导出模板检查和导出包启动冒烟。

## 状态维护规则

- 玩法规则一律进入 `01_GAME_DESIGN.md`，不写在 Backlog。
- 具体功能边界进入 `docs/features/Fxxx-*.md`。
- 具体功能状态进入 `06_FEATURE_DESIGN.md`。
- 执行顺序进入 `docs/tasks/MVP_EXECUTION_ORDER.md`。
- 当前文件只维护阶段、优先级、候选项和阻塞。
