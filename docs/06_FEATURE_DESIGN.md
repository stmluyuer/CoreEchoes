# 功能设计索引

本索引跟踪当前项目的功能文档。状态值暂定为：

- `Draft`：设计草案，可用于实现准备，但仍允许根据首个切片调整。
- `Ready`：边界、验收和切片足够清晰，可以直接进入实现。
- `In Progress`：正在实现。
- `Done`：已实现并通过对应验证。

本文件是功能状态的权威索引；`README.md`、`docs/README.md` 和 `02_BACKLOG.md` 只写摘要或下一步，不重复维护完整验收记录。执行顺序仍以 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准。

## P0 优先功能

| ID | 功能 | 状态 | 优先级 | 实现顺序 | 说明 |
|---|---|---|---|---|---|
| F001 | [工程基础与文档基线](./features/F001-project-baseline.md) | Done | P0 | 已完成 | 补齐文档入口、当前状态、目录职责、Backlog 和任务入口。 |
| F002 | [输入系统](./features/F002-input-system.md) | Done | P0 | 已完成 | 预留通用 InputMap、输入请求和命令转换边界。 |
| F003 | [场景切换](./features/F003-scene-flow.md) | Done | P0 | 已完成 | 主菜单、游戏场景和最小返回边界已接入。 |
| F004 | [UI 系统](./features/F004-ui-system.md) | Done | P0 | 已完成 | 主菜单、HUD、暂停菜单、弹窗、Toast 和 Theme 的轻量骨架。 |
| F005 | [暂停流程](./features/F005-pause-flow.md) | Done | P0 | 已完成 | 暂停、恢复和返回主菜单前清理暂停状态已由 Runtime 统一调度。 |

## P1 候选通用系统

项目尚未正式启动，后续候选只覆盖根目录 `README.md` 中列出的工程基础和通用系统：

| ID | 功能 | 优先级 | 状态 | 说明 |
|---|---|---|---|---|
| F006 | [配置管理](./features/F006-config-management.md) | P1 | Done | 已完成默认字段、`user://settings.json` 读写入口、JSON 校验和冒烟验证；语言偏好已由 F011 迁入主菜单选项的设置页。 |
| F007 | [音频系统](./features/F007-audio-system.md) | P1 | Done | 已完成 BGM / SFX / UI 总线、`AudioManager`、配置音量应用、主菜单音量滑杆和冒烟验证。 |
| F008 | [资源组织](./features/F008-resource-organization.md) | P1 | Done | 目录、命名、第三方资源和导入约定。 |
| F009 | [导出检查](./features/F009-export-smoke.md) | P1 | In Progress | 已有 Windows Desktop 基础 preset；仍需敏感字段复查、导出模板确认和本地导出包启动冒烟。 |
| F010 | [多语言切换](./features/F010-localization.md) | P1 | Done | 基于配置管理的中英文切换和基础 UI 文案本地化。 |
| F011 | [主菜单选项入口](./features/F011-main-menu-options.md) | P1 | Done | 主菜单新增可拖拽选项入口，设置分类承载语言偏好，并为控制、显示和开发人员名单提供占位页面。 |

## 开赛后候选玩法链路

Game Jam 题目明确后，再把轻量框架中的纵向链路转为正式功能：

1. Runtime + Core Tick。
2. 玩家输入命令。
3. 状态驱动表现。
4. 一条核心玩法链路。
5. 最小 AI / NPC / 系统对象。
6. 本地导出冒烟。

UI 系统实现时，只搭建显示、请求、导航和调试入口；实际规则结果仍由后续 Core / Runtime 切片接入。
