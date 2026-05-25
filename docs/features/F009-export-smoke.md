# F009 导出检查

## 元数据

- 状态：Draft
- 优先级：P1
- 适用阶段：Game Jam 前准备 / 提交前
- 主要层：构建、导出、QA、文档
- 权威风险：Low
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)

## 目标

提前记录导出检查项，避免 Game Jam 最后阶段才发现导出模板、平台设置或本地冒烟问题。

## 非目标

- 不承诺正式发布流程。
- 不配置未知平台的签名、证书或商店信息。
- 不提交导出包。

## 检查项

- 目标平台：待 Game Jam 要求确认。
- Godot 导出模板：后续确认本机可用。
- `export_presets.cfg`：后续决定是否提交，提交前检查敏感字段。
- 导出目录：本地输出，不进入 Git。
- 冒烟流程：启动、进入主菜单、进入游戏、暂停、退出。

## 验收标准

1. Given 目标平台已确定，When 配置导出，Then export preset 可生成本地包。
2. Given 导出包生成，When 启动，Then 能进入主流程。
3. Given 准备提交，When 检查 Git，Then 导出包和敏感字段不被提交。

## 验证方式

- 后续运行 Godot 导出。
- 手动启动导出包。
- 检查 Git 状态和 `export_presets.cfg` 内容。
