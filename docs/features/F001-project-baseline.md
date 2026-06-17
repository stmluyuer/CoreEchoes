# F001 工程基础与文档基线

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：项目基础 / 正式玩法基线
- 主要层：文档、项目配置、目录约定、协作流程
- 权威风险：Low
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)

## 目标

确保项目具备稳定入口：文档能说明当前状态、Godot 工程能运行、目录职责清晰、后续功能能按轻量切片推进。当前 F001 已随《地心回响》策划确定同步为正式项目文档基线。

## 非目标

- 不实现正式玩法。
- 不提前创建大量空目录。
- 不承诺正式发布流程、完整测试框架或最终目标平台。
- 不在本功能内修改工程名、assembly name 或导出产品名。

## 影响层

| 层 | 影响 |
|---|---|
| 文档 | 补齐索引、简报、Backlog、结构、工作流、功能和任务入口 |
| 项目配置 | 保持 `project.godot` 当前可运行状态 |
| 场景 | 默认主场景为 `res://scenes/main_menu.tscn`，当前游戏场景仍是占位验证场景 |
| 工具 | 暂不引入自动化工具，先保留验证建议 |

## 验收标准

1. Given 新开发者进入仓库，When 阅读 `README.md` 和 `docs/README.md`，Then 能理解项目当前是《地心回响》而不是中性模板。
2. Given 需要找玩法规则，When 查看 `docs/01_GAME_DESIGN.md`，Then 能找到卡牌、热值、P 键、印记、Boss 和结局规则。
3. Given 需要找下一步，When 查看 `02_BACKLOG.md` 和 `tasks/MVP_EXECUTION_ORDER.md`，Then 能看到 F012 起的正式玩法顺序。
4. Given 新增功能，When 查看 `06_FEATURE_DESIGN.md`，Then 能找到功能文档入口和模板。
5. Given 检查目录，When 阅读 `04_PROJECT_STRUCTURE.md`，Then 能知道当前目录和正式玩法目录演进规则。

## 验证方式

- 检查 Markdown 链接。
- 检查文档事实是否与当前仓库一致。
- 不要求运行 Godot，除非修改 `project.godot` 或场景。

## 完成记录

- 已建立 `README.md`、`docs/README.md`、`00_PROJECT_BRIEF.md` 到 `06_FEATURE_DESIGN.md`、`docs/features/` 和 `docs/tasks/`。
- 已完成 O01 / F002 输入系统、O02 / F003 场景切换、O03 / F004 UI 系统、O04 / F005 暂停流程、O05 / F006 配置管理、O05a / F010 多语言切换、O05b / F011 主菜单选项入口、O06 / F007 音频系统和 O07 / F008 资源组织。
- F009 导出检查仍为 In Progress。
- 已根据《地心回响》策划案同步正式玩法事实源、F012-F018 功能文档和 MVP 执行顺序。
