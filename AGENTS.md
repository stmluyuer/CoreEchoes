# CoreEchoes 项目规则

## 项目基线

《地心回响》是 Godot 4.x / C# 的单机卡牌构筑游戏。启动场景是 `res://scenes/main_menu.tscn`，“开始游戏”进入 `res://scenes/combat_scene.tscn`。旧 `game_scene.tscn` 已移除，不作接入入口。

## 文档入口

- 从 [README.md](README.md) 或 [docs/README.md](docs/README.md) 按任务定位。玩法以 [游戏设计](docs/01_GAME_DESIGN.md) 为准，[策划简案](docs/《地心回响》策划简案.md) 是原始参考；阶段和阻塞看 [Backlog](docs/02_BACKLOG.md)，执行顺序看 [MVP 执行顺序](docs/tasks/MVP_EXECUTION_ORDER.md)。
- 新增正式玩法前，从 [功能索引](docs/06_FEATURE_DESIGN.md) 找到或建立对应的 `docs/features/Fxxx-*.md`，明确影响层和验收标准。文案、局部 UI 和不改变玩法边界的小修不强制补功能文档。C# 注释参考 [项目模板](docs/TEMPLATE_CSHARP_COMMENT_STYLE.md)。
- `docs/forme/` 是本地忽略的草稿区。开发框架和 STS2 研究只作参考，不是项目事实、源码或依赖；只借鉴组织思路，不复制代码、素材或专有设计资源。

## 架构边界

- 输入和 UI 只发意图或请求；`game/runtime/` 调度命令、Tick、回合和状态分发；`core/` 的 Simulation 裁定规则。HUD、View、Presenter、场景脚本和音频只展示结果或提供反馈，Godot 节点和资源对象不进 Core 状态。
- 生命、热值、行动点、卡牌、金币、奖励、死亡、Boss 强化、试炼和结局由 Core 裁定。P 键只提交触碰意图；是否可触碰、馈赠、地心印记和克制回响都不能由 UI 决定。

## 验证与收尾

- 不自动验证。已明确要求验证时，按 [开发工作流](docs/03_DEV_WORKFLOW.md#测试与验证) 取最小相关入口：Core 用 `tests/core/CoreEchoes.CoreTests.csproj`，Godot 接入用对应场景或 Runtime 冒烟，显示问题只查涉及的 HUD、布局或试玩环节。
- 普通切片不补 Backlog 或任务日志；明确要求里程碑收尾或需要复杂交接时，按 [开发工作流](docs/03_DEV_WORKFLOW.md#任务记录) 使用 `docs/tasks/logs/YYYY/MM/*.json`，不恢复旧的 AI changelog 生成物。
- 不自动提交；不提交临时验证场景、缓存、导出包或本地构建产物。改 `export_presets.cfg` 时不要写入签名或证书私密字段。
