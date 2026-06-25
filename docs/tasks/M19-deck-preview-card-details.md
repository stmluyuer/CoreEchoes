# M19 / F022 卡组预览与卡牌详情

## 里程碑目标

实现 F022 的只读卡组预览和卡牌详情体验，让玩家能在战斗、奖励、商店和暂停状态查看当前构筑、抽牌堆和弃牌堆信息。首版重点是 StS2 式大面板结构、动态卡牌网格、四类排序、第二层详情、焦点恢复和底层输入阻断；不改变 Core 玩法规则，不泄露未公开的未来抽牌顺序。

## 当前状态

- 状态：已完成
- 已完成：T19.1-T19.6 已实现并通过验证。Runtime 已提供长期牌组、抽牌堆和弃牌堆只读预览；Battle HUD 已接入牌组 / 抽牌堆 / 弃牌堆入口和本地暂停态预览；Overlay 已支持动态网格、排序、详情、升级预览、逐层关闭、输入阻断和三档截图 smoke。
- 缺口：未做标签筛选、全局快捷键、正式美术 polish 和真实手打一局专项体验复核；这些不阻塞 F022 首版验收。
- 完成日期：2026-06-25。

## 前置条件

- 已阅读 `docs/README.md`。
- 已阅读 `docs/03_DEV_WORKFLOW.md`。
- 已阅读 `docs/features/F018-battle-ui-whisper-feedback.md`、`docs/features/F021-card-reward-preview-archetypes.md` 和 `docs/features/F022-deck-preview-card-details.md`。
- 已确认 F022 不修改卡牌、奖励、商店、抽牌、弃牌、P 键、热值、敌人、Boss、试炼或结局规则。
- 已确认 STS2 反编译文件只作为交互研究参考，不建立运行时、编译时或资源依赖。
- 已确认预览 UI 只展示 Runtime 授权公开的快照，不从 Godot 节点树、旧控件文本或调试命令反推牌组。

## 输入文档和代码

- `docs/features/F022-deck-preview-card-details.md`
- `docs/features/F018-battle-ui-whisper-feedback.md`
- `docs/features/F021-card-reward-preview-archetypes.md`
- `docs/features/F015-shop-rewards-deck-growth.md`
- `game/combat/CombatRuntime.cs`
- `game/combat/RunFlowRuntime.cs`
- `ui/combat/BattleHud.cs`
- `ui/combat/battle_hud.tscn`
- `core/combat/CardCatalog.cs`
- `core/combat/CombatState.cs`
- `core/combat/RunProgressionState.cs`
- `assets/localization/ui.zh_CN.translation`
- `assets/localization/ui.en.translation`
- `tests/combat/BattleHudSmokeValidation.cs`
- `tests/combat/RunFlowSmokeValidation.cs`

研究参考：

- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Nodes/Screens/NDeckViewScreen.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Nodes/Screens/NCardsViewScreen.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Nodes/Screens/NCardPileScreen.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Nodes/Screens/NInspectCardScreen.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Nodes/Cards/NCardGrid.cs`

## 影响层

| 层 | 是否影响 | 说明 |
|---|---|---|
| 规则 / Core | 否 | 不改规则；如需补字段，只能暴露已有状态派生的只读信息。 |
| Runtime | 是 | 增加长期牌组、抽牌堆、弃牌堆的只读预览快照和入口查询。 |
| 输入 | 是 | 处理打开 / 关闭预览、取消键逐层返回、详情左右切换、焦点恢复和底层输入阻断。 |
| 场景 | 是 | 可能新增或调整 Battle HUD 子节点、Overlay 场景和冒烟验证场景。 |
| UI / Presentation | 是 | 新增卡牌浏览 Overlay、动态网格、排序栏、详情 Overlay、空状态和响应式布局。 |
| 资源 / 配置 | 是 | 补充预览 UI 文案和可能的原创图标 / Theme 复用；不引入 STS2 资源。 |
| 工具 / 文档 | 是 | 更新任务文档、验证记录；实现完成后按风险同步功能状态和任务日志。 |

## 权威边界

```text
玩家点击查看牌组 / 牌堆入口
-> Battle HUD / 当前 UI 发送只读预览请求
-> Runtime 从当前公开状态构造 DeckPreviewSnapshot
-> DeckPreviewOverlay 展示、排序和打开详情
-> 关闭后恢复原入口焦点和挂起流程
```

- Core / Runtime 拥有牌组、抽牌堆、弃牌堆、卡牌实例和公开状态事实。
- UI 可以排序、滚动、切换详情、显示升级预览，但不能修改 `CombatState`、`RunState` 或长期牌组。
- 抽牌堆预览必须隐藏未来抽取顺序，只显示剩余卡牌集合或稳定展示顺序。
- 详情层打开时，底层卡组层和 Battle HUD 均不能接收点击、滚轮、确认、方向、出牌、结束回合或 P 键输入。

## 任务切片

### T19.1 Runtime 只读预览快照

目标：建立 F022 所需的数据来源，先让 UI 有稳定、可测的只读快照。

范围：

- 定义 `DeckPreviewSnapshot`、`DeckPreviewCardSnapshot`、`DeckPreviewContext` 或等价结构。
- 暴露长期牌组预览，字段至少包含实例 ID、定义 ID、名称 / 描述 key、费用、类型、目标、标签、升级、暗黑 / 回响状态和获得顺序。
- 暴露战斗抽牌堆、弃牌堆的精简预览；抽牌堆不得按真实未来抽取顺序展示。
- 空状态和当前状态不允许查看时返回明确结果，不复用旧快照。
- 保持 Core 规则和状态修改入口不变。

验收：

1. Given 当前 Run 已有长期牌组，When Runtime 请求牌组预览，Then 返回每张实例的只读展示字段。
2. Given 战斗中存在抽牌堆和弃牌堆，When 请求牌堆预览，Then 返回对应集合且不暴露未来抽牌顺序。
3. Given 当前没有可用快照，When UI 请求预览，Then Runtime 返回空状态或不可用状态，不抛异常。
4. Given 搜索 F022 新增代码，When 检查 UI / Runtime 调用，Then 不存在直接修改牌组或战斗结果的路径。

验证：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`

AI 预估：1.5-2.5 小时。

### T19.2 牌组预览 Overlay 和长期牌组入口

目标：实现首个可用 UI 切片，从 Battle HUD 打开长期牌组大面板。

范围：

- 新增或整理 `DeckPreviewOverlay` / `CardGrid` / `DeckPreviewCardView` 等 UI 结构。
- Battle HUD 增加长期牌组入口，打开独立顶层 Overlay。
- 网格根据容器宽度动态计算列数，默认按获得顺序升序展示。
- 排序栏支持获得顺序、类型、费用、名称；再次触发切换升降序。
- Overlay 打开时压暗底层 HUD 并阻断底层输入；关闭后恢复入口焦点。
- 空牌组显示可关闭的空状态。

验收：

1. Given 玩家处于 Battle HUD，When 点击查看牌组入口，Then 打开卡组预览 Overlay。
2. Given Overlay 打开，When 点击手牌、结束回合或 P 键区域，Then 底层动作不会触发。
3. Given 长期牌组有多张卡，When 触发四类排序，Then UI 列表顺序变化且 Runtime 牌组顺序不变。
4. Given 关闭 Overlay，When 回到 HUD，Then 原入口焦点恢复，战斗状态未被修改。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`
- 1920x1080 / 1280x720 / 640x360 截图目检。

AI 预估：3-5 小时。

### T19.3 第二层卡牌详情、升级预览和焦点恢复

目标：补齐高还原交互中最关键的详情层和逐层返回体验。

范围：

- 点击或确认网格卡牌后打开第二层居中详情 Overlay。
- 详情基于当前排序后的可见列表左右切换上一张 / 下一张。
- 支持只读“查看升级”开关；不修改卡牌实例。
- 详情关闭后恢复原网格滚动位置和卡牌焦点。
- 取消键逐层关闭：先关详情，再关卡组层，不允许一次输入穿透两层。

验收：

1. Given 网格中已选择一张卡，When 点击或确认，Then 打开放大详情。
2. Given 详情层已打开，When 触发上一张 / 下一张，Then 在当前可见列表内切换。
3. Given 详情层已打开，When 按取消，Then 只关闭详情并恢复原网格位置和焦点。
4. Given 启用查看升级，When 卡牌可升级但未升级，Then 展示只读升级预览且真实牌组不变。

验证：

- Battle HUD 冒烟覆盖详情打开 / 关闭 / 左右切换。
- 三档分辨率截图目检详情层不溢出、不遮挡关键控件。

AI 预估：2.5-4 小时。

### T19.4 抽牌堆 / 弃牌堆精简浏览

目标：把同一套网格和详情能力复用到战斗牌堆入口，同时守住信息隐藏边界。

范围：

- Battle HUD 增加抽牌堆和弃牌堆入口。
- 复用 Overlay，但上下文标题、空状态和说明文案按 `Deck` / `DrawPile` / `DiscardPile` 区分。
- 抽牌堆隐藏真实未来顺序，不显示长期牌组专用的获得顺序排序。
- 牌堆详情仍支持当前列表左右切换和逐层返回。

验收：

1. Given 战斗中存在抽牌堆，When 打开抽牌堆预览，Then 显示剩余卡牌集合且提示不代表抽取顺序。
2. Given 战斗中存在弃牌堆，When 打开弃牌堆预览，Then 显示弃牌集合和卡牌详情。
3. Given 牌堆预览打开，When 触发排序或详情，Then 只影响 UI 列表，不改变战斗牌堆。
4. Given 牌堆为空，When 打开入口，Then 显示空状态并允许关闭。

验证：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- Godot MCP 运行 Battle HUD 冒烟。
- 人工检查抽牌堆顺序说明和输入阻断。

AI 预估：2-3.5 小时。

### T19.5 奖励 / 商店 / 暂停入口接入

目标：让 F022 覆盖功能文档要求的全部使用场景，并确认原流程保持挂起。

范围：

- 奖励界面打开牌组预览，关闭后奖励候选保持不变，不领取、不跳过。
- 商店界面打开牌组预览，关闭后商品和金币状态保持不变，不购买、不删除、不离店。
- 暂停状态打开牌组预览，预览跟随暂停层，不推进战斗或 Run 流程。
- 统一入口焦点恢复和底层输入阻断。
- 补齐中英文 UI 文案。

验收：

1. Given 奖励界面打开预览，When 关闭预览，Then 奖励选择仍挂起且没有自动领取。
2. Given 商店界面打开预览，When 关闭预览，Then 没有购买、升级、删除、P 键馈赠或离店。
3. Given 暂停状态打开预览，When 预览保持打开，Then 战斗、Run 和 HUD 输入不推进。
4. Given 切换中英文 UI，When 打开预览，Then 标题、排序、空状态和说明文案可读。

验证：

- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn`
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`
- 手动检查奖励 / 商店 / 暂停挂起行为。

AI 预估：2.5-4 小时。

### T19.6 响应式、验证和收口

目标：完成三档布局、冒烟证据和文档状态同步。

范围：

- 检查 1920x1080、1280x720、640x360 下标题、返回、排序栏、网格、详情和按钮不重叠。
- 补齐或更新 Battle HUD / Run Flow 冒烟验证对预览入口、排序、详情和输入阻断的覆盖。
- 更新 `docs/features/F022-deck-preview-card-details.md` 状态。
- 更新 `docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/README.md` 和 `docs/tasks/MVP_EXECUTION_ORDER.md`。
- 按风险创建任务日志；如形成完整切片，按项目约定创建中文本地 commit，不 push。

验收：

1. Given 三档目标分辨率，When 打开预览、排序、滚动、进入详情并返回，Then 主要 UI 不重叠、不溢出。
2. Given F022 实现完成，When 查看功能索引、Backlog 和执行顺序，Then 状态一致。
3. Given 验证已运行，When 查看交付记录，Then 能看到命令、截图 / 手动检查和剩余风险。
4. Given 后续协作者接手，When 阅读 M19，Then 能明确未完成项和下一步验证方式。

验证：

- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`
- `dotnet build --no-restore CoreEchoes.csproj`
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`
- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn`
- `git diff --check`

AI 预估：1.5-3 小时。

## AI 完成预估

| 范围 | 预估耗时 | 说明 |
|---|---:|---|
| 最小可用版本：T19.1 + T19.2 | 4.5-7.5 小时 | 只能在 Battle HUD 查看长期牌组、排序和关闭，尚无详情和多入口。 |
| 推荐首版：T19.1-T19.4 | 9-15 小时 | 覆盖 Runtime 快照、长期牌组、详情、抽牌堆 / 弃牌堆和核心输入阻断。 |
| 完整 F022：T19.1-T19.6 | 13-22 小时 | 覆盖奖励 / 商店 / 暂停入口、三档分辨率、验证、文档和收口。 |

估算前提：

- 复用现有 Battle HUD、卡牌预览元数据、Theme、RunFlowRuntime 和 Godot 冒烟框架。
- 不新增第三方库，不迁移卡牌数据，不制作正式美术资源。
- 当前工作区已有改动不与 F022 入口和 Runtime 快照发生大冲突。
- Godot MCP / 构建环境可正常运行；若需要反复调整 640x360 布局，完整耗时可能增加 2-4 小时。

## 最小可交付顺序

如果时间紧张，按这个顺序裁剪：

1. 必做：T19.1 Runtime 只读预览快照。
2. 必做：T19.2 Battle HUD 长期牌组 Overlay、动态网格和四类排序。
3. 强烈建议：T19.3 第二层详情、逐层关闭和焦点恢复。
4. 建议：T19.4 抽牌堆 / 弃牌堆精简浏览。
5. 可延后：T19.5 奖励 / 商店 / 暂停入口。
6. 不可省略收口检查：T19.6 中的三档分辨率检查和底层输入阻断验证。

## 不允许顺手做的内容

- 不新增删牌、升级、购买、奖励领取、P 键馈赠、死亡复活、Boss 强化或结局规则。
- 不让 UI、Control、Overlay、Presenter 或输入适配器裁定牌组、抽牌、弃牌、奖励、商店或战斗结果。
- 不显示未公开的未来抽牌顺序、随机种子、隐藏候选池或调试状态。
- 不复制 STS2 代码、素材、类名、字体、卡框、图标、动画曲线或场景结构。
- 不把 `STS2/sts2_decompiled` 加入项目引用、资源导入或发布包。
- 不引入新第三方库。
- 不处理 F023 配置迁移、正式美术替换、音效增强或其他 P1 / P2 内容。

## 完成记录

2026-06-25 已完成首版。

改动文件：

- `game/combat/CombatRuntime.cs`：`CombatSnapshot` 增加抽牌堆 / 弃牌堆只读预览列表；抽牌堆按稳定展示顺序映射，不暴露未来抽牌顺序。
- `ui/combat/DeckPreviewOverlay.cs`、`ui/combat/deck_preview_overlay.tscn`：新增 / 场景化顶层卡牌浏览 Overlay，支持牌组 / 抽牌堆 / 弃牌堆上下文、动态网格、排序栏、精简牌堆模式、第二层详情、左右切换、升级预览和逐层关闭。
- `ui/combat/BattleHud.cs`、`ui/combat/battle_hud.tscn`：接入牌组、抽牌堆和弃牌堆入口；补充本地暂停态，暂停时阻断出牌、结束回合、P 键和流程动作，但仍允许打开预览；Overlay 打开时阻断底层 HUD 输入，关闭后恢复入口焦点。
- `game/localization/LocalizationKeys.cs`、`assets/localization/ui.csv`：补充 F022 上下文和抽牌堆顺序隐藏提示文案。
- `tests/combat/BattleHudSmokeValidation.cs`：扩展 Battle HUD 冒烟，覆盖牌组排序 / 详情 / 升级预览、真实升级卡状态显示，以及抽牌堆 / 弃牌堆上下文入口、奖励 / 商店挂起和暂停态阻断。
- `docs/features/F022-deck-preview-card-details.md`、`docs/06_FEATURE_DESIGN.md`、`docs/02_BACKLOG.md`、`docs/tasks/README.md`、`docs/tasks/MVP_EXECUTION_ORDER.md`、`docs/tasks/M19-deck-preview-card-details.md`：同步 F022 完成状态、任务拆分和验证记录。
- `docs/tasks/logs/2026/06/2026-06-25-f022-deck-preview-card-details.json`：记录本轮任务日志。

已完成切片：

- T19.1 Runtime 只读预览快照。
- T19.2 牌组预览 Overlay 和长期牌组入口。
- T19.3 第二层卡牌详情、升级预览和焦点恢复。
- T19.4 抽牌堆 / 弃牌堆精简浏览。
- T19.5 奖励 / 商店 / 暂停状态下的只读入口保持挂起：通过 Battle HUD 顶层入口访问牌组，关闭 Overlay 不触发领取、购买、跳过、离店或推进；暂停态下结束回合和 P 键请求被阻断。
- T19.6 响应式、验证和收口。

验证：

- `dotnet build --no-restore CoreEchoes.csproj`：通过；保留既有 `RuntimeConsoleSmokeValidation.cs` async 警告。
- `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`：通过。
- Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`：通过，`screenshots/battle_hud_smoke_result.txt` 为 `PASSED`；覆盖牌组 / 抽牌堆 / 弃牌堆入口、排序、详情、真实升级卡状态显示、升级预览、奖励 / 商店挂起、暂停态阻断和三档截图输出。
- Godot MCP 运行 `res://tests/combat/run_flow_smoke_validation.tscn`：通过，`screenshots/run_flow_smoke_result.txt` 为 `PASSED`。

剩余风险：

- 未执行真实手打一局专项体验复核；仍建议用正式 HUD 手动检查奖励 / 商店决策前查看牌组是否足够顺手。
- 抽牌堆预览当前按稳定字段排序，满足“不暴露未来顺序”，但不是分组统计 UI；后续若牌数增多可改成按卡名聚合。
- 首版升级预览是只读说明，不展示升级后完整数值差异；后续可结合正式升级数据补细节。

Git commit 状态：未提交；等待用户明确要求本地 commit。
