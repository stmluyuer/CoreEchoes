# F001 工程基础与文档基线

## 元数据

- 状态：Done
- 优先级：P0
- 适用阶段：Game Jam 前准备
- 主要层：文档、项目配置、目录约定、协作流程
- 权威风险：Low
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)

## 目标

确保项目在正式题目公布前具备稳定入口：文档能说明当前状态、Godot 工程能运行、目录职责清晰、后续功能能按轻量切片推进。

## 非目标

- 不实现正式玩法。
- 不提前创建大量空目录。
- 不承诺正式发布流程、完整测试框架或最终目标平台。

## 影响层

| 层 | 影响 |
|---|---|
| 文档 | 补齐索引、简报、Backlog、结构、工作流、功能和任务入口 |
| 项目配置 | 保持 `project.godot` 当前可运行状态 |
| 场景 | 默认主场景为 `res://scenes/main_menu.tscn`，`simple_mcp_scene.tscn` 继续作为临时输入验证场景 |
| 工具 | 暂不引入自动化工具，先保留验证建议 |

## 验收标准

1. Given 新开发者进入仓库，When 阅读 `README.md` 和 `docs/README.md`，Then 能理解项目尚未正式启动。
2. Given 需要找下一步，When 查看 `02_BACKLOG.md` 和 `tasks/MVP_EXECUTION_ORDER.md`，Then 能看到通用系统顺序。
3. Given 新增功能，When 查看 `06_FEATURE_DESIGN.md`，Then 能找到功能文档入口和模板。
4. Given 检查目录，When 阅读 `04_PROJECT_STRUCTURE.md`，Then 能知道当前目录和后续演进规则。

## 验证方式

- 检查 Markdown 链接。
- 检查文档事实是否与当前仓库一致。
- 不要求运行 Godot，除非修改 `project.godot` 或场景。

## 完成记录

- 已确认 `README.md`、`docs/README.md`、`02_BACKLOG.md`、`06_FEATURE_DESIGN.md` 和 `tasks/MVP_EXECUTION_ORDER.md` 与当前仓库状态一致。
- 已确认当前仍处于 Game Jam 前准备阶段，不预设正式玩法。
- 已用 Godot MCP 4.6.3 Mono 运行 `res://scenes/simple_mcp_scene.tscn`，输出无错误。
- 后续已进入并完成 O01 / F002 输入系统、O02 / F003 场景切换、O03 / F004 UI 系统、O04 / F005 暂停流程、O05 / F006 配置管理、O05a / F010 多语言切换和 O07 / F008 资源组织。
