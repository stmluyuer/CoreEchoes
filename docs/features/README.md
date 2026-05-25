# 功能设计目录

本目录保存功能设计文档。每个正式功能使用 `Fxxx-*.md` 命名，模板和说明文件不要以 `F` 开头，避免被未来工具误识别为正式功能。

## 当前功能

当前正式功能索引以 [../06_FEATURE_DESIGN.md](../06_FEATURE_DESIGN.md) 为准。

## 写作边界

功能文档负责说明：

- 功能目标和非目标。
- 影响层：规则、Runtime、输入、场景、UI、资源、工具或文档。
- 权威风险和层边界。
- 用户流程或开发流程。
- 数据 / 配置。
- 验收标准。
- 验证方式。
- 实现交接提示。

功能文档不负责维护排期、任务状态或完整玩法规则。排期和顺序进入 `docs/tasks/`，玩法规则进入 `docs/01_GAME_DESIGN.md`。

## 新增功能步骤

1. 在 `docs/06_FEATURE_DESIGN.md` 中确认下一个 ID。
2. 复制 [TEMPLATE-feature-design.md](./TEMPLATE-feature-design.md) 或参考已有功能文档。
3. 只写当前功能的目标、边界和验收，不顺手扩大范围。
4. 更新 `docs/06_FEATURE_DESIGN.md` 的索引表。
5. 如果功能改变执行顺序，再更新 `docs/tasks/MVP_EXECUTION_ORDER.md` 或具体任务文档。
