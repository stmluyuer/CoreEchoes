# F023 游戏配置与资源映射迁移

## 元数据

- 状态：In Progress
- 优先级：P1
- 适用阶段：MVP 收口 / 后续可维护性改造
- 主要层：Core / 规则、Runtime、Presentation / UI、资源 / 配置、工具 / 文档
- 权威风险：Medium。迁移对象包含 Core 规则数值；配置只能提供数据，规则裁定仍由 Core 完成。
- 源文档：[../01_GAME_DESIGN.md](../01_GAME_DESIGN.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)、[F006 配置管理](./F006-config-management.md)

## 目标

把当前散落在 C# 代码中的游戏配置、玩法数据和表现资源映射逐步迁移到稳定的数据入口，方便调数、替换资源、检查缺失配置和后续内容扩展。

迁移完成后，项目应能明确回答：

- 哪些配置属于用户偏好，哪些属于玩法数据，哪些属于表现资源映射。
- Core 规则读取了哪些玩法数据，以及默认值从哪里来。
- UI、音频和表现层使用了哪些资源 ID 与 `res://` 路径映射。
- 配置缺失、字段非法或资源不存在时如何失败、回退和验证。

## 非目标

- 不把 `user://settings.json` 扩展成通用游戏配置文件；它继续只保存本机用户偏好。
- 不把 `project.godot`、InputMap、Autoload、导出预设、音频总线布局迁入自定义 JSON。
- 不在本功能中实现存档、云同步、玩家进度迁移或调试快照持久化。
- 不允许 UI、场景脚本、资源 manifest 或配置加载器裁定伤害、死亡、奖励、Boss 强化、结局等规则结果。
- 不要求一次性迁移全部硬编码；每个配置域必须能独立验证和回滚。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 读取玩法配置快照；继续拥有卡牌效果、热值、奖励、死亡、Boss 和结局裁定权。 |
| Runtime | 启动或新局创建时选择配置源，把配置快照传入 Core；不直接改写规则。 |
| Input | 无直接影响；InputMap 仍由 `project.godot` 管理。 |
| Presentation / UI | 读取资源映射 manifest，使用稳定 ID 加载卡图、敌人图、背景、图标等资源。 |
| Audio | 音频 ID 到 BGM / SFX / UI 资源路径的映射迁出 `AudioManager` 的硬编码表。 |
| 资源 / 配置 | 新增 gameplay data 与 presentation manifest；保留 schema version、默认值和校验规则。 |
| 工具 / 文档 | 新增配置清单、schema 说明、迁移顺序和最小验证策略。 |

## 配置分类

| 类别 | 归属 | 推荐位置 | 可迁移内容 | 不迁移内容 |
|---|---|---|---|---|
| 用户偏好 | Godot 本机用户配置 | `user://settings.json`，源码契约在 `game/config/UserSettings.cs` | 音量、窗口、分辨率、语言 | 玩法数值、卡牌、敌人、存档、资源路径 |
| 玩法数据 | Core 可消费数据 | `assets/data/gameplay/*.json` 或等价只读数据源；C# 类型在 `core/config/` | 卡牌定义、卡池、敌人定义、下潜脚本、奖励/商店价格、热值阈值 | Godot Node、Texture、AudioStream、UI 布局 |
| 表现资源映射 | Godot 表现层 | `assets/data/presentation/*.json` | 音频 ID、卡图、敌人图、背景、图标、UI 装饰资源路径 | 规则数值、伤害公式、奖励判定 |
| 工程配置 | Godot 工程 | `project.godot`、`export_presets.cfg`、`.tres` | 继续由 Godot 管理 | 不迁入 gameplay config |

## 当前优先迁移清单

| 优先级 | 当前位置 | 迁移目标 | 原因 | 推荐验证 |
|---|---|---|---|---|
| 1 | `game/audio/AudioManager.cs` 的 BGM / SFX / UI 资源表 | `assets/data/presentation/audio_manifest.json` | 表现层映射，风险低，便于资源替换和缺失检查 | 音频 smoke，缺失资源检查 |
| 2 | `ui/combat/BattleHud.cs` 的背景、敌人图、卡图、图标路径 | `assets/data/presentation/combat_art_manifest.json` | 表现层资源集中管理，避免 HUD 文件继续膨胀 | 战斗 HUD smoke / 手动截图检查 |
| 3 | `core/combat/CardCatalog.cs` 的卡牌定义、卡池和标签 | `assets/data/gameplay/cards.json` + Core typed catalog | 调数频繁，奖励、商店、UI 都依赖稳定定义 | Core 测试：卡牌定义、卡池、效果分派一致 |
| 4 | `core/combat/CombatStarter.cs` 的玩家/敌人基础数值 | `assets/data/gameplay/enemies.json` 和 `player.json` | 敌人内容扩展需要数据化 | Core 测试：默认战斗、敌人创建、快照 |
| 5 | `core/combat/RunState.cs` 的 9 层下潜脚本 | `assets/data/gameplay/run_script.json` | 后续调层级、事件、Boss 入口更直观 | Core 测试：层级顺序、事件/敌人 ID、终局入口 |
| 6 | `RunProgressionRules` 与 `CombatHeatRules` 的经济和热值阈值 | `assets/data/gameplay/progression.json`、`heat.json` | 规则敏感，迁移时必须保留边界校验 | Core 测试：奖励、商店、热值阶段、死亡 |
| 7 | 已迁移的 gameplay JSON 集合 | `core/config/GameplayConfigValidator.cs` | 统一检查字段、枚举、重复 ID 和跨文件引用，避免调数时静默断链 | Core 测试：默认 gameplay 配置校验通过 |

## 目标结构建议

```text
assets/
  data/
    gameplay/
      schema_version.json
      cards.json
      enemies.json
      player.json
      run_script.json
      progression.json
      heat.json
    presentation/
      audio_manifest.json
      combat_art_manifest.json
core/
  config/
    GameplayConfig.cs
    GameplayConfigLoader.cs
    GameplayConfigValidator.cs
game/
  presentation/
    PresentationResourceManifest.cs
```

说明：

- `assets/data/gameplay/` 是提交到仓库的只读默认数据，不是用户本机配置。
- `core/config/` 只能使用纯 C# 类型，不引用 Godot `Node`、`Resource`、`Texture` 或 `AudioStream`。
- `game/presentation/` 可以使用 Godot API 检查 `res://` 路径和加载资源，但不向 Core 回写规则结果。

## 迁移流程

```text
清单与 schema
-> 加载器读取等价默认数据
-> 表现资源映射迁移
-> Core 玩法数据逐域迁移
-> 移除旧硬编码或保留兼容入口
-> 文档和验证收口
```

每个切片都应满足：

1. 新数据源的默认行为和旧硬编码一致。
2. 缺失、非法字段能给出明确错误或安全回退。
3. 只迁当前域，不顺手重构无关规则。
4. 验证只跑当前域最直接的一档，不默认全链路。

## 边界约束

- Core 只能消费已经校验的玩法配置快照。
- 玩法配置可以决定“数值是多少”和“有哪些定义”，不能决定“谁有权修改状态”。
- 表现资源 manifest 只能影响展示和播放资源，不能影响卡牌效果、奖励、敌人行为或结局。
- `CardIds`、`EnemyIds` 等稳定 ID 可继续保留为代码常量，作为编译期引用和测试锚点。
- 配置加载失败时，开发期应尽早报错；正式导出若需要回退，必须记录明确日志，不能静默改变规则。
- 修改默认玩法数据时，必须同步相关 Core 测试断言或新增测试，避免“调数”伪装成无验证变更。

## 验收标准

1. Given 新增配置迁移文档，When 后续开发者查看功能索引，Then 能找到 F023 并确认用户偏好、玩法数据、表现资源映射和工程配置的边界。
2. Given 迁移音频或 HUD 资源映射，When 某个资源路径缺失，Then 对应 smoke 或资源检查能指出缺失 ID 和路径，不让 HUD / AudioManager 静默失败。
3. Given 迁移卡牌定义，When Core 测试读取 `CardCatalog.All`、初始牌组、奖励池和商店池，Then 行为与迁移前一致，未知卡牌 ID 仍能在开发期暴露错误。
4. Given 迁移敌人或 run script，When 创建默认战斗和推进层级，Then 敌人 ID、层级顺序、事件入口和终局入口与迁移前一致。
5. Given 迁移热值、奖励或商店经济配置，When 数值越界或字段缺失，Then 配置校验拒绝或回退到明确默认值，并保留 Core 对死亡、奖励和消费的裁定权。
6. Given 准备提交迁移切片，When 检查 Git 状态，Then 不包含 `user://settings.json`、本机绝对路径、导出产物、缓存、密钥或临时验证截图。

## 验证方式

- V0 文档/配置清单：检查 Markdown 链接、路径和分类是否清晰。
- V1 Core 规则：迁移卡牌、敌人、run script、热值或经济时，运行 `dotnet run --project tests\core\CoreEchoes.CoreTests.csproj`。
- V1 配置校验：修改 `assets/data/gameplay/*.json` 时，运行 Core 测试；其中 `GameplayConfigValidator.ValidateDefaultFiles()` 会统一检查默认玩法数据文件。
- V2 / V3 Godot 表现：迁移音频和 HUD 资源映射时，运行对应 smoke 或手动打开战斗 HUD 检查资源显示 / 播放。
- 不要求每个小切片自动更新任务日志或全量测试；跨 Core + 表现 + 文档的大切片再按项目流程补日志和更完整验证。

## 开放问题

- 第一版 gameplay data 使用 JSON、Godot `.tres` Resource，还是先用 C# typed defaults 生成再落盘；推荐先用 JSON，因为便于审阅和外部工具处理。
- 配置加载失败在正式导出中是直接阻止启动，还是回退内置默认值；推荐开发期 fail fast，正式导出保守回退并记录错误。
- 后续是否需要编辑器内配置检查工具；第一阶段不做，等资源和玩法数据都迁出后再评估。

## 实现交接提示

1. 第一刀已选择 `audio_manifest`：`AudioManager` 优先读取 `assets/data/presentation/audio_manifest.json`，读取失败时回退内置默认资源表。
2. 第二刀已选择 `combat_art_manifest`：`BattleHud` 优先读取 `assets/data/presentation/combat_art_manifest.json`，读取失败时回退内置默认资源表，不改 Core 规则。
3. 第三刀已选择 `cards.json`：`CardCatalog` 优先读取 `assets/data/gameplay/cards.json`，保留 `CardCatalog.Get(id)`、`All`、`NormalCardIds`、`InitialCardIds`、`RewardNormalCardIds` 和 `ShopNormalCardIds` 等旧公开入口；读取失败时回退内置默认数据。
4. 第四刀已选择 `player.json` / `enemies.json`：`CombatStarter` 优先读取 `assets/data/gameplay/player.json` 和 `assets/data/gameplay/enemies.json`，保留 `StartDefault`、`CreateEnemy(id)` 和 `OpeningHandSize` 等旧公开入口；读取失败时回退内置默认数据。
5. 第五刀已选择 `run_script.json`：`RunState` 优先读取 `assets/data/gameplay/run_script.json`，保留 `CreateDefault()`、`CreateDefaultScript()`、`CurrentEncounter` 和 `Script` 等旧公开入口；读取失败时回退内置默认脚本。
6. 第六刀已选择 `progression.json` / `heat.json`：`RunProgressionRules` 和 `CombatHeatRules` 优先读取 `assets/data/gameplay/progression.json` 与 `assets/data/gameplay/heat.json`，保留旧公开字段名；读取失败时回退内置默认数据，Core 继续裁定奖励、消费、热值阶段和死亡。
7. 第七刀已选择配置校验器：`GameplayConfigValidator.ValidateDefaultFiles()` 统一检查 `cards.json`、`player.json`、`enemies.json`、`run_script.json`、`progression.json` 和 `heat.json` 的基础字段、枚举、重复 ID 与跨文件引用；Core 测试入口已覆盖默认数据集。
8. 下一刀建议评估 presentation manifest 的资源路径校验，或开始把已迁移 gameplay loader 从“静默回退”收紧为“测试中明确失败、导出中保守回退并记录日志”。
9. 每迁一个配置域，保留旧公开 API 名称一段时间，例如 `CardCatalog.Get(id)`，让调用方不被迫一起重构。
10. 迁移完成后再删除旧硬编码表；删除前必须有等价测试或 smoke 证明。
