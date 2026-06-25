# MVP 执行顺序

本项目当前优先采用 [../单机规则型游戏开发框架_Godot轻量切片版.md](../单机规则型游戏开发框架_Godot轻量切片版.md)。项目已确定为《地心回响》，当前顺序先保留已完成的通用基础设施，然后按最小可玩闭环推进正式玩法。

## 优先顺序

```text
O00 F001 工程基础与文档基线 [Done]
-> O01 F002 输入系统 [Done]
-> O02 F003 场景切换 [Done]
-> O03 F004 UI 系统 [Done]
-> O04 F005 暂停流程 [Done]
-> O05 F006 配置管理 [Done]
-> O05a F010 多语言切换 [Done]
-> O05b F011 主菜单选项入口 [Done]
-> O06 F007 音频系统 [Done]
-> O07 F008 资源组织 [Done]
-> O08 F009 导出检查和本地冒烟准备 [Done]
-> O09 F012 卡牌战斗核心 [Done]
-> O10 F013 热值与生存压力 [Done]
-> O11 F014 P 键诱惑、地心印记与克制回响 [Done]
-> O12 F015 商店、奖励与牌组成长 [Done]
-> O13 F016 下潜结构、事件与敌人内容 [Done]
-> O14 F017 终局 Boss、真结局试炼与结局 [Done]
-> O15 F018 战斗 UI、低语反馈与表现 [Done]
-> O16-B 完整可通关 Run 流程 [Done]
-> O16-C 人工通关调参、修 Bug 和内容压缩 [Done]
-> O16-D F021 卡牌奖励预览与构筑分叉 [Done]
-> O16-E F022 卡组预览与卡牌详情 [Done]
-> O17-A F019 运行时调试控制台适配 [Done]
-> O17-B F020 开发期控制台调试指令 [Done]
-> O17 前人工手打复核 [Done]
-> O17 Windows Desktop 导出、启动冒烟和提交材料 [Done]
-> O18-A F023 游戏配置与资源映射迁移 [Done]
-> O18-B F024 场景静态对象节点化 [Done]
```

F009 和 O17 最终导出、启动冒烟均已收口；实际提交时仍需按平台要求复查材料格式和敏感字段。O18-A / O18-B 属于 MVP 收口后的可维护性改造，不阻塞已完成版本。

## 已完成基础设施摘要

### O00 F001 工程基础与文档基线

状态：Done

目标：

- 补齐项目入口、文档索引、Backlog、结构、工作流、功能和任务入口。
- 在本轮文档同步后，项目事实已经切换为《地心回响》。

### O01 F002 输入系统

状态：Done

目标：

- 预留通用 InputMap：移动、确认、取消、暂停。
- 明确 Input Adapter 只生成请求或命令，不直接改状态。
- 后续 F014 需要补 P 键作为正式玩法意图。

### O02 F003 场景切换

状态：Done

目标：

- 主菜单可以进入游戏占位场景。
- 游戏中可以通过 Runtime / SceneRouter 返回主菜单。
- 后续正式战斗场景创建后，主菜单入口可改为进入正式 Run / Combat 流程。

### O03 F004 UI 系统

状态：Done

目标：

- 已有主菜单、HUD、暂停菜单、弹窗 / Toast 和 Theme 的基础结构。
- 后续 F018 会基于该基础建立正式战斗 UI。

### O04 F005 暂停流程

状态：Done

目标：

- 暂停、恢复、返回主菜单由 Runtime 统一调度。
- 后续正式战斗中继续复用，不让 UI 直接修改 Core 状态。

### O05 F006 配置管理

状态：Done

目标：

- 已实现音量、窗口模式、分辨率、语言等用户偏好的最小读写契约。

### O05a F010 多语言切换

状态：Done

目标：

- 已提供中英文 UI 翻译表、配置驱动 locale 应用和主菜单语言切换。
- 正式剧情、低语、卡牌和结局文本是否完全本地化，按 F018 或后续文本功能处理。

### O05b F011 主菜单选项入口

状态：Done

目标：

- 已实现开始游戏、选项、退出游戏，以及设置、控制、显示、语言、开发人员名单分类。

### O06 F007 音频系统

状态：Done

目标：

- 已建立 Master / BGM / SFX / UI 总线和最小 `AudioManager`。
- 后续 F018 接入 P 键低语、心跳、冰系卡牌和暗黑卡牌反馈。

### O07 F008 资源组织

状态：Done

目标：

- 已明确资源目录、命名和第三方资源放置规则。

### O08 F009 导出检查和本地冒烟准备

状态：Done

目标：

- 记录目标平台待定。
- 当前已有 Windows Desktop 基础 `export_presets.cfg`。
- 已有 `scripts/export-windows.ps1` 和 `build-windows.bat` 辅助入口。
- 已完成导出模板确认、敏感字段复查、导出检查和本地冒烟准备；用户确认当前可以导出。

## 正式玩法主线

### O09 F012 卡牌战斗核心

状态：Done

任务拆分：[M09-card-combat-core.md](./M09-card-combat-core.md)

目标：

- 建立最小 Core 战斗状态。
- 支持抽牌、手牌、弃牌、行动点、打出卡牌、敌人回合和战斗结束。
- 接入初始牌组和一组基础卡牌效果。

首个验收：

- 玩家能在一场普通战斗中抽牌、出牌、造成伤害、防御、结束回合并击败敌人。

当前收口状态：

- T09.1-T09.7 已完成，最小 Core 战斗、Runtime、验证场景、点击兜底和基础拖拽出牌已收口。
- 已通过 `dotnet build CoreEchoes.csproj`、`dotnet run --project tests\core\CoreEchoes.CoreTests.csproj` 和 Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- Godot 冒烟已覆盖启动、拖拽出牌、非法释放、点击兜底、结束回合，并保存 1920x1080 / 640x360 截图供布局目检。

### O10 F013 热值与生存压力

状态：Done

任务拆分：[M10-heat-survival-pressure.md](./M10-heat-survival-pressure.md)

目标：

- 接入热值 0-100、层间升温、回合升温、阶段惩罚和热值死亡入口。

首个验收：

- 热值达到 100 时进入死亡选择流程，而不是直接静默失败。

当前收口状态：

- T10.1-T10.7 已完成，Core 热值规则、卡牌降热、回合热值压力、层间升温、Runtime 快照、死亡入口交接状态和最小验证场景展示已收口。
- 已通过 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`、`dotnet build CoreEchoes.csproj` 和 Godot 4.6.3 mono 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- Godot 冒烟已覆盖热值初始显示、层间升温、冰之呼吸降热、中高热提示、热值 100 死亡入口，并保存 1920x1080 / 640x360 截图供布局目检。
- P 键死亡选择、地心印记、克制回响、正式下潜结构和正式战斗 HUD 留给 F014 / F016 / F018。

### O11 F014 P 键诱惑、地心印记与克制回响

状态：Done

任务拆分：[M11-p-key-mark-restraint.md](./M11-p-key-mark-restraint.md)

目标：

- 接入战斗、商店和死亡中的 P 键馈赠。
- 记录地心印记、克制回响和 Boss 强化记录。

首个验收：

- 战斗中按 P 能通过权威规则获得即时收益和地心印记，并留下终局强化记录。

当前收口状态：

- M11 已拆分为 Core 诱惑状态、战斗确认与馈赠、死亡复活、商店 / 事件规则入口、Runtime / 输入接入、验证场景和收口记录。
- T11.1-T11.4 已完成，Core 已支持诱惑状态、地心印记、克制回响、Boss 回收记录、战斗确认与馈赠、死亡复活 / 拒绝、商店馈赠和事件拒绝帮助入口。
- T11.5-T11.7 已完成，Runtime 转发、`temptation` 输入、快照字段、最小验证场景展示、输入冒烟、战斗冒烟、文档和日志收口均已完成。
- 已通过 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`、`dotnet build CoreEchoes.csproj`、Godot MCP 运行 `res://tests/input/input_smoke_validation.tscn` 和 Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- 正式商店交易、事件内容、Boss 回收战、结局路线和正式低语 / HUD 表现留给 F015 / F016 / F017 / F018。

### O12 F015 商店、奖励与牌组成长

状态：Done

任务拆分：[M12-shop-rewards-deck-growth.md](./M12-shop-rewards-deck-growth.md)

目标：

- 战斗后获得金币和卡牌奖励。
- 商店提供购买、升级、删除和 P 键馈赠。
- 离开商店且未触碰它时获得克制回响。

首个验收：

- Core 拥有金币和长期牌组状态，能在战斗胜利后生成奖励，并能通过商店购买、升级、删除或选择 P 键馈赠改变牌组。

当前收口状态：

- T12.1-T12.8 已完成，Core 已支持金币、长期牌组、奖励生成 / 领取、商店商品、购买、升级标记、删除、最小牌组保护、暗黑卡加入牌组和回响卡池解锁。
- Runtime 已暴露 Progression 快照，并转发奖励、商店、购买、升级、删除、P 键馈赠和离店请求。
- 最小战斗验证场景已增加奖励 / 商店 / 牌组成长展示，并通过 Godot 冒烟刷新 1920x1080 / 640x360 截图。
- 已通过 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`、`dotnet build --no-restore CoreEchoes.csproj` 和 Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- 完整下潜结构、事件内容、敌人内容、正式商店 UI、Boss、结局和正式战斗 HUD 留给 F016 / F017 / F018。

### O13 F016 下潜结构、事件与敌人内容

状态：Done

任务拆分：[M13-dive-events-enemies.md](./M13-dive-events-enemies.md)

当前收口状态：

- T13.1-T13.7 已完成，Core 已支持 9 层固定线性下潜、区域、遭遇完成、继续下潜和终局路线判断。
- Core 已接入裂开的补给箱、被困的探险者和沉默祭坛事件规则。
- Core 已接入热岩虫、矿洞蝠、裂石傀儡、灰烬祭司和黑冰守卫首版敌人行为。
- Runtime 已暴露 Run 快照和 Run / Event 请求；最小战斗验证场景已展示层级、区域、遭遇和事件选项。
- 已通过 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`、`dotnet build --no-restore CoreEchoes.csproj` 和 Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。

### O14 F017 终局 Boss、真结局试炼与结局

状态：Done

任务拆分：[M14-boss-trial-endings.md](./M14-boss-trial-endings.md)

目标：

- 根据玩家是否触碰过它进入地心之影或真结局试炼。
- Boss 根据地心印记、死亡复活和暗黑卡牌记录动态强化。
- 接入死亡结局、残缺真相结局和真结局。

当前收口状态：

- T14.1-T14.6 已完成，Core 已支持终局路线、地心之影、印记强化、暗黑卡回收能力、地心回生、真结局试炼和 3 个结局。
- Runtime 已暴露 Finale 快照和终局请求；最小战斗验证场景已展示 Boss / 试炼 / 结局状态。
- 已通过 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`、`dotnet build --no-restore CoreEchoes.csproj` 和 Godot MCP 运行 `res://tests/combat/combat_scene_smoke_validation.tscn`。
- 正式战斗 HUD、P 键低语反馈、终局音画演出和最终调参留给 F018 / O16。

### O15 F018 战斗 UI、低语反馈与表现

状态：Done

任务拆分：[M15-battle-ui-whisper-feedback.md](./M15-battle-ui-whisper-feedback.md)

目标：

- 建立正式战斗 HUD、手牌、敌人意图、P 键图标、地心印记、克制回响和低语反馈。
- 接入关键音效和表现反馈，但不裁定规则结果。

当前收口状态：

- T15.1-T15.6 已完成；新增 `ui/combat/battle_hud.tscn`、HUD 控制脚本和 Godot HUD 冒烟场景。
- 正式 HUD 已支持战斗状态展示、手牌点击出牌、结束回合、Core 拒绝反馈、P 键鼠标 / 键盘边界、中文低语、低生命 / 高热值 / 印记 / 回响边缘反馈、音频请求、奖励 / 商店 / 终局状态入口。
- 已通过主项目构建、Core 测试、HUD 冒烟和既有战斗冒烟；HUD 冒烟刷新 1920x1080 / 1280x720 / 640x360 截图。

## 收尾阶段

### O16-B 完整可通关 Run 流程

状态：Done

任务拆分：[M16-polish-playtest-content-cut.md](./M16-polish-playtest-content-cut.md)

目标：

- 从正式 Battle HUD 串联战斗、奖励、事件、商店、继续下潜、终局、结局和返回主菜单。
- 完整 Run 冒烟覆盖全程克制真结局路线和触碰它后的 Boss 残缺真相路线。

当前收口状态：

- 已新增 `RunFlowRuntime` 作为整局编排层；Core 仍裁定生命、热值、卡牌、奖励、事件、商店、死亡、Boss、试炼和结局。
- 正式 HUD 已增加奖励、事件、商店、继续下潜、终局入口、试炼推进、死亡拒绝和结局返回动作。
- 已通过 Core 测试、主项目构建、完整 Run 冒烟、HUD 冒烟、战斗冒烟和场景流转冒烟。
- 真实手打 15-25 分钟节奏和最终调参留给 O16-C。

### O16-C 人工通关调参、修 Bug 和内容压缩

状态：Done

检查清单：[O16-C-playtest-tuning-checklist.md](./O16-C-playtest-tuning-checklist.md)

目标：

- 一局 15 至 25 分钟能打完。
- P 键诱惑和代价足够清楚。
- 如果时间不足，优先保留战斗、热值、P 键、印记、Boss 回收和至少一个结局。

当前收口状态：

- 已新增 O16-C 通关体验检查清单，覆盖真实手打时长、首局可理解性、战斗 / 奖励 / 事件 / 商店 / 下潜 / Boss / 试炼 / 结局、P 键诱惑与代价、热值压力、经济 / 敌人 / Boss / 试炼调参和三档分辨率。
- 已复跑 Core 测试、主项目构建、完整 Run 冒烟、HUD 冒烟、战斗冒烟和场景流转冒烟；完整 Run 冒烟刷新事件 / 商店 / 结局的 1920x1080、1280x720、640x360 截图。
- 已修复结局阶段仍显示手牌、结束回合和 P 键导致下一步误导的问题，结局动作改为“返回主菜单（完成本局）”。
- 当前环境无法完成真实手打一局计时；O17 导出前仍建议按检查清单人工复核 15-25 分钟节奏、数值压力和首局理解成本。

### O16-D F021 卡牌奖励预览与构筑分叉

状态：Done

功能文档：[F021-card-reward-preview-archetypes.md](../features/F021-card-reward-preview-archetypes.md)

目标：

- 战斗结束三选一奖励直接显示卡名、费用、目标、类型、构筑标签和效果说明。
- 奖励池候选尽量按主流派拉开差异，让玩家在每场战斗后能看到不同构筑方向。
- 首批可获得卡都拥有可执行战斗效果，避免奖励 / 商店卡变成抽到后不能打的死牌。

当前收口状态：

- Core 卡牌目录已补充效果描述 key、构筑标签和可执行状态。
- Core 奖励候选已按主标签尽量去重；Runtime 快照已暴露奖励 / 牌组 / 商店 / 手牌预览元数据。
- Battle HUD 奖励按钮已改为简易卡牌预览，并为手牌 tooltip / 标签补充效果信息。
- 已通过 Core 测试；用户已在 O17 收口时完成人工手打复核，当前未发现阻塞问题。

### O16-E F022 卡组预览与卡牌详情

状态：Done

功能文档：[F022-deck-preview-card-details.md](../features/F022-deck-preview-card-details.md)

目标：

- 参考 StS2 式大面板卡牌网格，让玩家在战斗、奖励、商店和暂停状态查看当前构筑。
- 首版保持只读，展示名称、费用、类型、目标、效果、构筑标签、升级 / 暗黑 / 回响状态。
- 不通过 UI 修改牌组，不泄露未公开的未来抽牌顺序。

当前收口状态：

- Runtime 快照已暴露长期牌组、抽牌堆和弃牌堆的只读预览；抽牌堆使用稳定展示顺序，不暴露未来抽牌顺序。
- Battle HUD 已接入牌组、抽牌堆和弃牌堆入口；奖励、商店和暂停状态下仍通过同一顶层 HUD 入口查看牌组，不领取、不购买、不推进流程。
- `DeckPreviewOverlay` 已支持动态列数网格、获得顺序 / 类型 / 费用 / 名称排序、抽 / 弃牌堆精简排序模式、第二层详情、左右切换、升级预览和逐层关闭。
- 已通过 Core 测试、C# 构建和 Battle HUD Godot 冒烟；三档截图由 smoke 输出到本地忽略目录。

### O17-A F019 运行时调试控制台适配

状态：Done

任务拆分：[M17-runtime-debug-console.md](./M17-runtime-debug-console.md)

目标：

- 基于现有 `RuntimeConsole`，接入只读 Runtime / Combat / Run / P 键 / 终局快照命令。
- 增加最近事件、日志缓冲、命令历史、焦点处理和导出开关边界。
- 服务 O17 导出前人工复核和后续开发定位问题，但不改变任何玩法规则或权威状态。

首个验收：

- 在 Battle HUD 启动完整 Run 后，打开控制台执行 `combat`、`run`、`pkey` 和 `finale`，能看到当前只读状态摘要；关闭控制台后 HUD 输入不受影响。

当前收口状态：

- 已新增 `IRuntimeDebugProvider` / `CombatRuntimeDebugProvider`，由 Battle HUD 和旧战斗验证场景显式注册当前只读 Runtime 快照来源。
- `RuntimeConsole` 已支持 `status`、`combat`、`player`、`cards`、`enemies`、`run`、`reward`、`shop`、`pkey`、`finale`、`events` 和 `logs` 等只读命令；无 provider 或快照不可用时输出空状态。
- 已接入固定容量日志 / 事件缓冲、命令历史、打开 / 关闭焦点处理、640x360 面板尺寸适配和正式导出默认禁用策略；首版仍固定不提供可改状态命令。
- 已通过 Core 测试、主项目构建、输入冒烟、控制台冒烟、Battle HUD 冒烟和完整 Run 冒烟。

### O17-B F020 开发期控制台调试指令

状态：Done

任务拆分：[M18-dev-debug-commands.md](./M18-dev-debug-commands.md)

目标：

- 在 F019 只读控制台基础上，新增 `dbg` 前缀的开发期可变状态指令。
- 支持安全门、检查点、热值 / 生命 / 金币 / P 键状态、战斗胜利、下潜推进、商店 / 奖励、终局入口和截图 / dump 辅助。
- 所有可变指令必须通过 Runtime / Core 调试入口裁定，不能由 RuntimeConsole 或 UI 直接修改权威状态。
- 正式导出默认禁用可变指令。

首个验收：

- 在 Debug 运行中执行 `dbg snapshot save`、`dbg heat 90`、`combat`、`dbg snapshot restore`，能看到热值改变并恢复；在未启用可变指令或正式导出中执行 `dbg heat 90` 不会改变状态。

当前收口状态：

- 已完成 `dbg help` / `dbg status` / 安全门、默认检查点、`dbg heat`、`dbg hp`、`dbg gold`、`dbg pkey touch`、`dbg pkey marks`、`dbg pkey echo`、`dbg combat win`、`dbg combat reset`、`dbg run next`、`dbg finale enter`。
- 已完成 `dbg reward generate`、`dbg shop open`、`dbg deck add`、`dbg enemy kill all`、`dbg dump combat|run|all` 和 `dbg screenshot`。
- `dbg ending`、`dbg run goto`、多命名检查点、`dbg hand`、细粒度 enemy 指令、resolution / locale / audio 辅助继续延后。
- 已通过 Core 测试、主项目构建、控制台冒烟、Battle HUD 冒烟和完整 Run 冒烟。

### O17 Windows Desktop 导出、启动冒烟和提交材料

状态：Done

目标：

- 基于已完成的 F009 检查导出最终包。
- 导出包能启动到主菜单并进入可玩流程。
- 提交材料、截图、GIF 和页面文案与当前版本一致。

当前收口状态：

- 正式 HUD 人工手打复核已完成，当前未发现阻塞问题。
- Windows Desktop 最终导出已成功完成。
- 导出包启动冒烟已通过，可以进入主菜单和可玩流程。
- 以上结果来自用户于 2026-06-25 的完成确认；本次文档收口未重复执行导出或烟测命令。

### O18-A F023 游戏配置与资源映射迁移

状态：Done

功能文档：[F023-gameplay-config-migration.md](../features/F023-gameplay-config-migration.md)

目标：

- 把用户偏好、玩法数据、表现资源映射和工程配置分层，避免继续混在代码硬编码和 `user://settings.json` 里。
- 已迁移音频 / HUD 资源映射、卡牌、敌人、下潜脚本、经济和热值等 Core 玩法数据。
- 每个切片保留旧行为等价验证，不让配置加载器或 UI 接管规则裁定；已迁移域不保留代码内硬编码兜底。

当前状态：

- 功能文档已收口为 Done。
- 默认 gameplay JSON 由 Core 测试校验，默认 presentation manifest 由音频 smoke 和战斗 HUD smoke 校验。
- `initialDeck` 数量已迁入 `cards.json`，`echo_trial` 表现资源已补入 `combat_art_manifest.json`。

### O18-B F024 场景静态对象节点化

状态：Done

功能文档：[F024-scene-authored-static-objects.md](../features/F024-scene-authored-static-objects.md)

目标：

- 把运行时代码创建、但固定存在的 HUD / 场景表现对象迁为 `.tscn` 节点。
- 让背景、遮罩、边缘反馈、固定容器、固定按钮和状态文本能在 Godot 编辑器中直接布置。
- 保留手牌、敌人、奖励候选、商店商品等动态列表由 Runtime 根据快照刷新。

当前状态：

- 功能文档已收口为 Done，并定义静态 / 动态对象边界、节点绑定约束、验收标准和验证方式。
- 早期切片已完成：`BuildLayout()` 固定根结构、背景、遮罩、边缘反馈、P 键触碰覆盖层、玩家受击覆盖层、卡组预览挂载点、顶栏、战场层、底栏、关键按钮 / Label、`EnemyRow`、`HandFan`、`FlowActions` 等固定容器已迁入 `ui/combat/battle_hud.tscn`。
- 本轮第一刀已完成：`DeckPreviewOverlay` 固定结构已迁入独立 `ui/combat/deck_preview_overlay.tscn`；牌组 / 抽牌堆 / 弃牌堆的动态卡牌网格仍由 Runtime 快照刷新。
- 本轮第二刀已完成：手牌卡和敌人表现卡已改为 `ui/combat/hand_card_button.tscn`、`ui/combat/enemy_panel.tscn` 模板实例化；名称、费用、贴图、血量、意图和可交互状态仍由 Runtime / HUD 根据快照填充。
- 已通过 `dotnet build --no-restore CoreEchoes.csproj`、Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`，并刷新 1920x1080、1280x720、640x360 战斗 HUD 截图。
- `CombatValidationController` 和 `RuntimeConsole` 工具面板不纳入本轮 F024 未完成项；如后续要长期维护调试 UI，应另开独立工具 UI 场景化任务。

## 当前推荐下一步

```text
MVP / Jam 版主线、F022 只读卡组预览、F023 配置迁移和 F024 场景静态对象节点化均已收口；后续可按需整理最终提交材料，或另开新的体验 / 可维护性切片
```

若后续继续做工具 UI 场景化、奖励 / 商店动态项模板化或其他维护性任务，先另开明确的小切片，不再作为 F024 剩余项追砍。
