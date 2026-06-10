# 任务日志目录

本目录按年份和月份保存 `game-task-log-manager` 产出的结构化任务日志源文件。

## 存放规则

- 路径格式：`docs/tasks/logs/YYYY/MM/YYYY-MM-DD-short-slug.json`。
- 是否创建或更新日志按 `docs/03_DEV_WORKFLOW.md` 的风险分级决定；小型问答、typo 和不改变项目事实的小文案修正不强制记录。
- 同一工作切片只保留一条日志；补充验证或修正文案时可以更新原日志。
- 新功能切片、回滚、热修复或独立问题修复创建新日志。
- 字段参考 [../TEMPLATE_TASK_LOG.json](../TEMPLATE_TASK_LOG.json)。

## 生成物

当前仓库还没有可复跑的 AI changelog JSON / HTML / 索引生成器说明。若 `docs/tasks/ai-change-log.json` 或 `docs/tasks/AI_CHANGELOG.html` 存在，它们只视为历史生成物或临时输出，不作为权威状态源。

后续如果恢复生成流程：

- `logs/` 下的 JSON 仍作为源数据。
- 需要先补充生成脚本、运行命令、输入范围和输出校验方式。
- 生成文件视为输出，不手工维护。
