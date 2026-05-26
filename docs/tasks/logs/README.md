# 任务日志目录

本目录按年份和月份保存 `game-task-log-manager` 产出的结构化任务日志源文件。

## 存放规则

- 路径格式：`docs/tasks/logs/YYYY/MM/YYYY-MM-DD-short-slug.json`。
- 每次修改仓库文件后创建或更新一条日志。
- 同一工作切片只保留一条日志；补充验证或修正文案时可以更新原日志。
- 新功能切片、回滚、热修复或独立问题修复创建新日志。
- 字段参考 [../TEMPLATE_TASK_LOG.json](../TEMPLATE_TASK_LOG.json)。

## 生成物

当前仓库还没有 AI changelog JSON / HTML / 索引生成器。后续如果加入生成工具，`logs/` 下的 JSON 仍作为源数据，生成文件视为输出，不手工维护。
