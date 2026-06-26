# F024 场景静态对象节点化

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：MVP 收口 / 后续可维护性改造
- 主要层：Runtime、场景、Presentation / UI、资源 / 配置、工具 / 文档
- 权威风险：Low。迁移对象是静态场景结构和表现节点；规则裁定仍由 Core 完成，Runtime 只绑定和刷新节点。
- 源文档：[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)、[F018 战斗 UI、低语反馈与表现](./F018-battle-ui-whisper-feedback.md)、[F023 游戏配置与资源映射迁移](./F023-gameplay-config-migration.md)

## 目标

把当前由运行时代码创建、但本质上固定存在的场景对象逐步迁移为 `.tscn` 中可见、可选中、可布置的节点，让关卡、UI 和表现调整可以优先在 Godot 编辑器里完成。

迁移完成后，项目应能明确回答：

- 哪些对象是场景作者可直接布置的静态节点。
- 哪些对象仍然必须由 Runtime 根据快照动态创建。
- Runtime 依赖哪些导出的 `NodePath` 或节点组进行绑定。
- 缺少关键节点时如何在开发期报错，并保持问题容易定位。

## 非目标

- 不改变生命、热值、行动点、卡牌效果、奖励、敌人行为、Boss、试炼或结局规则。
- 不把动态数量的手牌、敌人、奖励候选、商店商品和调试命令结果一次性改成纯场景节点。
- 不在本功能中替代 F023 的玩法数据或表现资源映射迁移；资源路径和内容 ID 仍按 F023 的 manifest / 配置边界处理。
- 不把 `AudioManager` 自动创建的 `AudioStreamPlayer`、`RippleButton` 的内部涟漪 / 文本子节点等非布景节点强行迁进场景。
- 不引入编辑器插件、自动摆放工具或外部关卡编辑器。
- 不要求一次性重写全部代码构建 UI；每个场景或组件必须能独立迁移、验证和回滚。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无直接影响；Core 不引用 Godot 节点、场景或资源。 |
| Runtime | 从主动创建固定节点，改为按 `NodePath`、唯一节点名或场景约定绑定已有节点并刷新状态。 |
| Input | 无直接规则变化；已有按钮和交互节点迁入场景后继续由 Runtime 连接信号。 |
| Presentation / UI | 背景、遮罩、边缘反馈、固定容器、固定按钮和状态文本等可编辑节点进入 `.tscn`。 |
| 资源 / 配置 | 节点的默认贴图、布局、锚点、尺寸和层级可由场景维护；资源 ID 到路径映射仍归 F023。 |
| 工具 / 文档 | 增加节点命名、绑定失败、场景冒烟和截图检查要求。 |

## 当前实现状态

- 正式入口是 `project.godot -> scenes/main_menu.tscn -> scenes/combat_scene.tscn -> ui/combat/battle_hud.tscn`；旧 `scenes/game_scene.tscn` 占位场景已清理，`scenes/combat_validation_scene.tscn` 是验证用 harness。
- 第一刀已完成：`BuildLayout()` 中每次启动都存在的背景、遮罩、边缘反馈、P 键触碰覆盖层、HUD 根容器、玩家受击覆盖层和卡组预览挂载点已迁入 `ui/combat/battle_hud.tscn`，`BattleHud.cs` 通过导出 `NodePath` 绑定。
- 第二刀已完成：`BuildTopBar()`、`BuildBattlefield()`、`BuildBottomBar()` 中固定栏位、状态 Label、按钮、进度条、手牌容器、敌人行容器和流程动作容器已迁入 `ui/combat/battle_hud.tscn`；`BattleHud.cs` 只负责绑定节点、刷新文本 / 贴图 / 可见性并连接按钮信号。
- 本轮第一刀已完成：`DeckPreviewOverlay` 的固定遮罩、面板、排序行、详情层和导航按钮已迁入独立 `ui/combat/deck_preview_overlay.tscn`；动态卡牌网格仍由 Runtime 快照刷新。
- 本轮第二刀已完成：手牌卡和敌人表现卡已改为 `ui/combat/hand_card_button.tscn`、`ui/combat/enemy_panel.tscn` 模板实例化；名称、费用、贴图、血量、意图和交互仍由 Runtime / HUD 根据快照填充。
- 奖励候选、商店商品和流程动作按钮仍由 Runtime 根据快照动态创建；`RuntimeConsole` 和 `CombatValidationController` 属于开发 / 验证工具，不纳入本轮 F024 收口范围。
- `AudioManager` 创建的播放器节点属于服务内部运行节点，不影响场景布置；`RippleButton` 内部子节点属于控件封装，不作为本功能首版静态布景迁移对象。

## 当前优先迁移清单

| 优先级 | 当前位置 | 迁移目标 | 原因 | 推荐验证 |
|---|---|---|---|---|
| 1 | `ui/combat/BattleHud.cs` 的 `BuildLayout()` 固定背景、遮罩、边缘反馈、根容器和覆盖层 | `ui/combat/battle_hud.tscn` 中的可编辑节点 | 已完成；这些节点现在由场景持有，Runtime 绑定和刷新 | Battle HUD smoke + 三档截图目检已通过 |
| 2 | `BuildTopBar()`、`BuildBattlefield()`、`BuildBottomBar()` 中固定面板、容器、状态 Label、按钮和占位容器 | `battle_hud.tscn` 的固定 UI 层级 | 已完成；顶栏、战场层、底栏和固定容器现在可在编辑器中布置 | Battle HUD smoke + 640x360 布局检查已通过 |
| 3 | `DeckPreviewOverlay` 的固定遮罩、面板、排序行、详情层和导航按钮 | 独立 `deck_preview_overlay.tscn` | 已完成；卡组预览固定外壳现在可在编辑器中布置，卡牌网格内容仍动态刷新 | Battle HUD smoke 已通过 |
| 4 | 动态手牌卡和敌人表现卡 | `hand_card_button.tscn` / `enemy_panel.tscn` 模板 | 已完成；模板只描述显示结构，具体内容仍来自 Runtime 快照 | Battle HUD smoke 已通过 |
| 5 | `CombatValidationController` / `RuntimeConsole` 工具面板 | 暂不迁移 | 本轮 F024 两刀收口不继续拆工具 UI，避免维护性任务无限扩张 | 后续如长期维护调试 UI 可另开小任务 |

## 静态与动态对象边界

| 类型 | 迁移策略 |
|---|---|
| 固定背景、遮罩、边缘反馈、全屏覆盖层 | 迁入 `.tscn`，Runtime 只切换可见性、颜色、透明度或贴图。 |
| 固定栏位、面板、容器、按钮、状态文本 | 迁入 `.tscn`，Runtime 通过导出路径绑定并刷新文本、进度和信号。 |
| 固定插槽容器，例如敌人行、手牌区、奖励动作区 | 容器迁入 `.tscn`，容器内的动态子项继续由 Runtime 创建或池化。 |
| 动态手牌、敌人卡 | 使用 `PackedScene` 模板实例化，模板只描述显示结构；真实名称、费用、贴图、血量、意图和可交互状态仍来自 Runtime 快照。 |
| 奖励候选、商店商品、流程动作按钮 | 首版保持 Runtime 创建，因为数量、状态、按钮命令和可见性都来自快照。 |
| 规则数据、卡牌定义、敌人定义、下潜脚本 | 不属于本功能，继续按 Core / F023 边界处理。 |

## UI / 场景编辑要求

- 迁移后的固定节点必须能在 Godot Scene 面板中直接选中、重命名、移动和调整锚点。
- 节点层级应保持表现顺序清晰：背景层、全屏反馈层、HUD 内容层、临时覆盖层和独立 overlay 层分开。
- 默认布局由 `.tscn` 持有；Runtime 只在状态变化时更新贴图、文本、可见性、颜色、透明度、进度值或按钮禁用状态。
- 固定插槽容器必须留在场景中，例如 `EnemyRow`、`HandFan`、`FlowActions`；容器内动态子项可以继续由代码创建。
- 编辑器可调的 Inspector 参数只能影响表现和布局，不能成为生命、热值、奖励、牌组或敌人行为的来源。
- 如果后续新增 `PackedScene` 模板，例如手牌卡片或敌人面板模板，模板只描述显示结构；真实内容仍来自 Runtime 快照。

## 节点绑定约定

- 必需节点使用导出 `NodePath` 或稳定默认路径绑定；默认路径必须与 `.tscn` 中的节点名一致。
- C# 侧使用统一的必需节点绑定方法，失败时 `GD.PushError` 写出节点名和路径，并停止该 HUD 的初始化。
- 可选节点可以降级，但必须 `GD.PushWarning`，不能静默创建替代节点掩盖场景配置错误。
- 迁移后的节点不得在绑定失败时回退到旧的代码生成分支；否则编辑器布置错误会被隐藏。
- 按钮信号仍在 Runtime / UI 脚本中连接，避免 `.tscn` 里出现不易追踪的规则调用。
- 重复初始化或测试场景多次实例化时，不能重复连接同一信号导致一次点击触发多次请求。

## 开发流程

```text
确认静态节点清单
-> 在 .tscn 中建立节点层级、命名和默认布局
-> C# 改为绑定已有节点并连接信号
-> 保留动态内容刷新逻辑
-> 运行最小 smoke 和截图检查
-> 删除已迁移的代码生成分支
```

每个切片都应满足：

1. 场景打开后能直接看到并选中已迁移的静态节点。
2. Runtime 缺少必需节点时给出包含节点路径的明确错误。
3. 动态内容行为与迁移前一致。
4. 不顺手重构 Core、配置加载、资源 manifest 或 unrelated UI。

## 边界约束

- Core 不得引用 Godot `Node`、`Control`、`PackedScene`、`Resource` 或 `.tscn` 路径。
- Runtime / UI 只能请求、绑定和展示，不裁定规则结果。
- 场景节点可以持有默认表现、布局和 Inspector 参数，但不能成为隐藏规则状态源。
- 对必须存在的节点使用清晰名称和导出 `NodePath`；可选节点缺失时允许降级，但必须记录日志。
- 迁移时优先保持公开 smoke helper 和测试断言可用，避免验证场景被迫大改。
- 运行时动态列表如果后续改为模板实例化，模板只负责显示结构，不负责决定卡牌、敌人或奖励结果。

## 网络 / 同步

当前项目是单机规则型游戏，本功能没有联网、同步或 RPC 影响。若未来加入多人或回放系统，场景节点仍只能展示本地已授权快照，不能从节点树反推或修改权威状态。

## 边界情况

- 必需节点缺失、类型错误或路径错误时，HUD 初始化应失败并输出明确错误，而不是创建临时替代节点。
- 资源 manifest 缺失或资源路径错误仍按 F023 的校验和加载失败策略处理，不由场景节点决定规则或内容。
- 动态列表刷新时必须只清理动态子项，不能误删场景中预布置的固定容器。
- Overlay 打开时仍要保持输入阻断，迁入场景后不能让底层手牌、结束回合或 P 键收到穿透输入。
- 多分辨率下如果编辑器布局和旧代码布局有差异，优先按截图验收调整 `.tscn`，不要在 Runtime 中新增大量分辨率分支。

## 数据与配置

- 固定节点默认属性存放在对应 `.tscn`，例如锚点、尺寸、层级、基础颜色、默认可见性和占位贴图。
- 表现资源 ID 到 `res://` 路径的映射继续由 F023 的 manifest 维护。
- C# 侧保留必要的导出路径和轻量绑定方法，例如 `BackgroundTexturePath`、`EnemyRowPath`、`HandContainerPath`。
- 第一阶段不新增 schema；如果后续节点清单变多，再考虑单独的场景绑定检查工具。

## 验收标准

1. Given 打开 `ui/combat/battle_hud.tscn`，When 查看 Scene 面板，Then 背景、遮罩、边缘反馈、主 HUD 根容器、顶栏、战场容器、底栏和关键按钮 / Label 都能作为已有节点被选中和调整。
2. Given 启动 Battle HUD smoke，When HUD 初始化，Then `BattleHud` 通过已有节点完成绑定，不再由 `BuildLayout()` 创建已迁移的固定节点。
3. Given 默认战斗快照刷新，When 玩家生命、热值、敌人、手牌、P 键提示和下潜状态变化，Then UI 文本、贴图、按钮可见性和动态列表行为与迁移前一致。
4. Given 删除或重命名一个必需静态节点，When HUD 初始化，Then 日志明确指出缺失节点路径，且验证失败原因可定位。
5. Given 运行 1920x1080、1280x720 和 640x360 截图检查，When 对比迁移前布局，Then 主要 HUD 元素无明显遮挡、错位或不可点击区域。
6. Given 检查 Core 和 Runtime 边界，When 审阅迁移改动，Then 没有把规则裁定、卡牌效果、敌人行为、奖励、死亡或结局逻辑放入场景节点。
7. Given 动态敌人、手牌或流程动作刷新，When Runtime 清理并重建动态子项，Then `EnemyRow`、`HandFan`、`FlowActions` 等场景固定容器不会被删除或替换。
8. Given P 键触碰覆盖层、玩家受击闪屏或卡组预览 overlay 显示，When 触发对应表现，Then 迁入场景的覆盖节点保持正确层级并继续阻断不该穿透的输入。

## 验证方式

- V0 文档检查：确认 F024 链接、边界和目标路径清晰。
- V2 Godot 接入：运行 `res://tests/combat/battle_hud_smoke_validation.tscn` 或等价 Battle HUD smoke，确认节点绑定、信号连接和动态刷新仍可用。
- V3 UI / 表现：刷新或检查 `battle_hud_1920x1080.png`、`battle_hud_1280x720.png`、`battle_hud_640x360.png`，重点看布局、遮挡和可点击区域。
- 不需要运行 Core 测试，除非迁移过程中误触 Core 规则或 Runtime 快照契约。

## 开放问题

- `DeckPreviewOverlay` 已拆成独立 `.tscn`。
- 动态手牌和敌人 UI 已改为 `PackedScene` 模板实例化。
- `CombatValidationController` 和 `RuntimeConsole` 的固定面板结构不作为本轮 F024 剩余项；如后续需要长期维护调试 UI，再单独开工具 UI 场景化任务。

## 实现交接提示

1. 先读本文件、[F018](./F018-battle-ui-whisper-feedback.md)、[F023](./F023-gameplay-config-migration.md)，再打开 `ui/combat/battle_hud.tscn` 和 `ui/combat/BattleHud.cs`。
2. 当前 `BattleHud` 根结构、顶栏、战场层、底栏和固定容器已迁入 `battle_hud.tscn`；`DeckPreviewOverlay` 固定结构已迁入 `deck_preview_overlay.tscn`；手牌卡和敌人表现卡模板已迁入 `hand_card_button.tscn` / `enemy_panel.tscn`。
3. C# 中继续通过导出 `NodePath` 和必需节点绑定方法访问这些节点，缺失时 `GD.PushError` 并停止初始化；不要静默创建替代节点掩盖场景错误。
4. 动态敌人、手牌、奖励 / 商店动作按钮继续由 Runtime 根据快照刷新，暂不改规则和数据来源。
5. 本轮 F024 已按两刀收口：`DeckPreviewOverlay` 场景化、手牌 / 敌人模板化。后续不要把 RuntimeConsole 或验证面板继续挂作 F024 未完成项。
6. 已通过 `dotnet build --no-restore CoreEchoes.csproj` 和 Godot MCP 运行 `res://tests/combat/battle_hud_smoke_validation.tscn`；三档截图已刷新到本地忽略目录。
