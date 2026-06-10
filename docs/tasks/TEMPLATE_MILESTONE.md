# Mxx 里程碑名称

## 里程碑目标

说明本里程碑要交付的最小可验证结果。

## 当前状态

- 状态：未开始
- 已完成：无
- 缺口：待补

## 前置条件

- 已阅读 `docs/README.md`。
- 已阅读 `docs/03_DEV_WORKFLOW.md`。
- 已确认本任务不会破坏 UI / Runtime / Core / Presentation 边界。
- 若涉及玩法规则，已更新或确认 `docs/01_GAME_DESIGN.md`。

## 输入文档

- `docs/00_PROJECT_BRIEF.md`
- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/features/Fxxx-*.md`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 待补 | 待补 |
| Runtime | 待补 | 待补 |
| 输入 | 待补 | 待补 |
| 场景 | 待补 | 待补 |
| UI / Presentation | 待补 | 待补 |
| 资源 / 配置 | 待补 | 待补 |
| 工具 / 文档 | 待补 | 待补 |

## 具体任务列表

1. 明确验收标准。
2. 补充最小测试或手动验证清单。
3. 实现最小可运行切片。
4. 运行验证。
5. 更新相关文档和交付记录。

## 验收标准

1. Given 待补，When 待补，Then 待补。
2. Given 待补，When 待补，Then 待补。
3. Given 待补，When 待补，Then 待补。

## 验证方式

- 文档：检查路径、链接和事实一致。
- Godot：打开项目并运行相关场景。
- Core：运行后续建立的规则测试。
- 手动：记录布局、交互、音效、手感等自动化难以判断的结果。

## 不允许顺手做的内容

- 不做本里程碑外的 P1 / P2。
- 不预设未公布的 Game Jam 题目或正式玩法。
- 不重构无关模块。
- 不让 UI、View、Presenter 或输入适配器裁定核心结果。

## 完成记录

当前项目已有结构化任务日志模板，但尚未建立自动生成工具。完成后先按 [TEMPLATE_WORK_HANDOFF.md](./TEMPLATE_WORK_HANDOFF.md) 提交工作内容，并按风险决定是否在 `docs/tasks/logs/YYYY/MM/*.json` 创建或更新日志；交付说明或本节至少记录：

- 改动文件。
- 验证命令或手动检查。
- 未验证原因。
- 剩余风险。
- Git commit 状态和中文 commit 信息。
