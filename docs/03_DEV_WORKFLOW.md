# 开发工作流

本文档定义《地心回响》当前阶段的开发协作、架构边界、实现流程、验证方式和 Git 约定。项目已从赛前模板切换为正式玩法开发，但现有 Godot 场景和代码仍主要是基础设施；正式玩法必须按可验证切片逐步接入。

## 适用范围

- 当前主场景是 `res://scenes/main_menu.tscn`。
- 主菜单开始游戏进入 `res://scenes/combat_scene.tscn` 正式战斗入口；旧 `game_scene.tscn` 占位场景已清理。
- 玩法事实以 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md) 为准。
- 当前优先采用 [单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)。
- 已完成 F001-F011 等基础设施；F009 导出检查已完成，后续正式提交前仍按导出清单复查最终包。
- F012 起进入正式玩法：卡牌战斗、热值、P 键、商店、事件、Boss、结局和战斗 UI。

## AI 上下文读取顺序

每次开始任务前，先判断问题类型，再读取 1-3 份最相关文档；不要把所有入口文档当作固定前置项。

1. 不确定该看哪份时，先读 [docs/README.md](./README.md) 的“先看哪份”。
2. 问当前状态、下一步、阻塞或优先级时，读 [02_BACKLOG.md](./02_BACKLOG.md)；需要顺序细节时再读 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)。
3. 涉及玩法规则、数值、卡牌、敌人、P 键、Boss、结局时，读 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)；只有需要策划原文语境时再参考 [《地心回响》策划简案.md](./%E3%80%8A%E5%9C%B0%E5%BF%83%E5%9B%9E%E5%93%8D%E3%80%8B%E7%AD%96%E5%88%92%E7%AE%80%E6%A1%88.md)。
4. 做功能设计或实现时，读 [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md) 和对应 `docs/features/Fxxx-*.md`。
5. 涉及目录职责时读 [04_PROJECT_STRUCTURE.md](./04_PROJECT_STRUCTURE.md)；涉及架构、测试、Git、日志或验证时读本文档。
6. 只有确认入口、主场景、导出或项目配置可能相关时，才读根 [README.md](../README.md) 或 `project.godot`。

不要默认通读全部历史文档、已完成任务文档或任务日志。`docs/forme/` 是本地忽略的草稿区，不作为正式状态源。

## 当前架构底线

正式玩法采用单机本地权威模型：

```text
Godot 输入 / UI 请求
-> InputCommand / Runtime Request
-> LocalGameRuntime
-> Simulation.Tick()
-> GameState + GameEvents
-> Presenter / HUD / View / Audio / DebugLog
```

必须守住的边界：

- 输入只表达意图，不直接改权威状态。
- UI、HUD、菜单、View、Presenter 只负责展示、导航、请求和反馈。
- Core / Simulation 负责生命值、热值、护盾、行动点、抽弃牌、卡牌效果、金币、奖励、地心印记、克制回响、死亡、复活、Boss 强化、试炼和结局。
- Runtime 负责调度 Tick、回合、暂停、场景切换、命令缓冲和状态分发，不把规则写散。
- Godot `Node`、`Control`、`PackedScene`、`Texture2D`、`AudioStream`、`AnimationPlayer` 不进入 Core 状态。
- P 键输入只是玩家意图；是否允许触碰、触碰结果、印记记录和 Boss 强化由 Core / Runtime 裁定。

如果某个原型切片临时把规则写在 Godot 节点里，必须在任务说明或交付记录中标记为临时债务，并说明后续迁入 Core 的条件。

### STS2 参考边界

`STS2/sts2_decompiled/` 仅作为本地研究参考，不加入编译、运行或导出依赖。可参考的方向包括界面层级、输入阻断、卡牌浏览、room 容器替换和复杂卡牌模型的组织方式；不可复制其代码、资源、场景文件、专有命名、字体、图标、卡框或动画。

当前观察结论：

- STS2 的卡牌等开发期内容主要由 C# 模型类型承载，通过 `ModelDb` 注册、`CardModel` 表达卡牌规则、`CardPoolModel` 组织卡池，本地化和 Godot 资源再补齐文本与美术。这个设计适合复杂规则和强类型维护，但不适合直接作为《地心回响》的默认内容生产方式；本项目仍优先保留 Core 规则权威，普通数值和表现映射可走配置 / manifest，特殊效果再落到 Core 代码。
- STS2 普通战斗会新实例化战斗 room 子场景，并替换 run 容器中的当前 room；它不是每场战斗都调用 Godot 主场景切换。若《地心回响》后续扩展为多 room / 多 overlay 流程，可参考“稳定 run 容器 + 当前 room 子节点替换”的结构，但不要因此绕过现有 Runtime / Core 权威边界。
- 详细卡牌提取和 CoreEchoes 改造建议见 [research/STS2-card-design-extraction.md](./research/STS2-card-design-extraction.md)。该文档只作为研究参考；若进入实现，应先更新对应卡牌 / Core 功能文档和验收标准。

## 推荐目录演进

当前仓库保持简单，不为未实现系统提前创建空目录。新增内容时优先按功能需要逐步演进：

```text
core/                     # 纯规则和 Simulation，开始 F012 时创建
game/
  runtime/                # 当前已有，后续承接 LocalGameRuntime
  input/                  # 当前已有，后续补 P 键和战斗意图适配
  config/
  localization/
  audio/
  combat/                 # 战斗场景/运行时接入，按需要创建
  cards/                  # 卡牌数据、表现或 Godot 资源接入，按需要创建
  run/                    # 下潜层级与一局流程，按需要创建
  shop/
  events/
  enemies/
  boss/
  endings/
ui/
  hud/
  menus/
  combat/                 # 战斗 UI，按 F018 需要创建
tests/
  core/                   # 纯规则测试，按 F012 需要创建
```

目录职责：

| 目录 | 职责 | 边界 |
|---|---|---|
| `core/` | 纯规则、状态、命令、事件、Simulation、测试友好的数据结构 | 不引用 Godot 场景、UI、Node、Resource 或音频 |
| `game/` | Godot 运行时接入、输入适配、配置、本地化、音频和玩法场景节点 | 不承载可复用纯规则公式 |
| `ui/` | 菜单、HUD、弹层、Toast、Theme、战斗 UI 和 Debug Panel | 只发请求和显示结果 |
| `assets/` | 全局共享素材、字体、音频、本地化、第三方资源记录 | 不存放导出包、未授权素材或对象私有素材 |
| `tests/` | 规则测试、调试场景和冒烟验证 | 不作为正式玩法入口 |

## 功能设计流程

新增正式功能前，先确认是否需要功能文档，并按风险升级：

1. 正式玩法、Core 规则、跨 UI / Runtime / Core 的系统、存档、资源管线、调试系统、导出或发布流程，创建或更新 `docs/features/Fxxx-*.md`。
2. 小型 UI 调整、文案修正、单点 bugfix、临时验证和不改变系统边界的文档整理，不强制新增功能文档。
3. 功能文档描述目标、非目标、影响层、权威风险、用户流程、数据 / 配置、验收标准和验证方式。
4. 任务文档只描述执行顺序、切片、阻塞、验证和交付状态。
5. 不把完整玩法规则复制到任务日志或功能索引里。

当前优先级以 [02_BACKLOG.md](./02_BACKLOG.md) 和 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准。

## 实现流程分级

### 极轻流程

适用：

- 问答、方案判断、上下文梳理。
- typo、文案、小型 Markdown 修正。
- 不改变项目事实或系统边界的小型文档整理。
- 不改变 Godot 场景、脚本、资源和项目配置。

流程：

1. 读取最少必要上下文。
2. 直接回答或做最小修改。
3. 若修改文档，检查标题、路径和项目事实是否一致。
4. 简短交付；不强制任务日志、交付模板或 commit 判断。

### 轻量实现流程

适用：

- UI、场景、Presenter、Adapter 或 Runtime 的小切片。
- 不新增复杂 Core 规则或发布流程。

流程：

1. 说明影响层：规则、Runtime、输入、场景、UI、资源、工具或文档。
2. 明确最小验收标准。
3. 实现最小可运行切片。
4. 运行最窄验证：Godot 打开项目、运行主场景、或对应脚本 / 场景冒烟。
5. 交付时记录验证结果和剩余风险。

### Core 规则流程

适用：

- 会改变生命值、热值、行动点、卡牌、敌人、金币、奖励、地心印记、克制回响、死亡、复活、胜负、结局或 AI 选择的任务。

流程：

1. 先写清楚规则设计和验收标准。
2. 优先补充可快速运行的 Core 测试。
3. 使用 Given / When / Then 行为注释组织测试意图。
4. Red -> Green -> Refactor 后再接入 Runtime、Input 或 Presentation。
5. 检查 Core 不引用 Godot UI、场景、节点或资源对象。
6. 记录验证证据和剩余风险。

### 重型流程

适用：

- 新第三方库、测试框架、构建发布、CI、存档系统、大型目录调整或跨层架构变更。

流程：

1. 先查官方文档、成熟插件或开源实践。
2. 写简短执行计划和回滚点。
3. 分切片实现，每个切片都可验证。
4. 完成后更新相关文档和验证记录，必要时使用完整任务日志和交付模板。

## 测试与验证

当前项目已有多组 Godot 场景级轻量冒烟验证。正式玩法开始后，Core 规则应优先补充快速确定性测试。

| 变更类型 | 推荐验证 |
|---|---|
| 文档 | 检查 Markdown 结构、路径、链接和项目事实一致性 |
| `project.godot` | 用 Godot 4.x 打开项目，确认无升级或导入错误 |
| Core 规则 | 运行 `tests/core/` 或对应 .NET 测试，验证确定性状态转移 |
| Runtime / Adapter | 用最小场景或 mock 状态验证输入转换、Tick 调度和状态分发 |
| 场景 | 运行对应场景，确认无加载错误、节点引用缺失或脚本错误 |
| UI | 检查主菜单、HUD、暂停、战斗 UI、弹层和 Toast 的显示和请求链路 |
| 分辨率适配 | 运行 `res://tests/resolution/resolution_smoke_validation.tscn` 并做人工布局检查 |
| 导出 | 复查敏感字段，确认导出模板，运行本地导出和启动冒烟 |

可用的 Godot 验证命令由本地安装决定。若命令行不可用，至少通过 Godot 编辑器打开项目并运行主场景；若无法运行，交付时明确记录阻塞原因。

### 服务器 / 无图形界面验证

服务器系统通常没有图形化界面，普通运行模式可能启动后立即退出。当前仓库不提交本地 `tools/` 目录；如需 headless 验证，可使用本机 Godot 安装、Godot MCP，或在本地临时放置被 `.gitignore` 忽略的 `tools/godot` 与 `tools/dotnet/`。

如果本地临时放置了 `tools/dotnet/`，可按下面方式把 .NET SDK 加入环境后运行场景：

```bash
env GODOT_SILENCE_ROOT_WARNING=1 \
  DOTNET_ROOT=/root/sandbox/tools/dotnet \
  PATH=/root/sandbox/tools/dotnet:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin \
  XDG_DATA_HOME=/root/sandbox/.godot-xdg/data \
  XDG_CONFIG_HOME=/root/sandbox/.godot-xdg/config \
  XDG_CACHE_HOME=/root/sandbox/.godot-xdg/cache \
  tools/godot --headless --path /root/sandbox res://scenes/main_menu.tscn --quit-after 3
```

### 服务器截图验证

无图形界面服务器需要确认实际画面时，推荐做法是：

1. 使用 Xvfb 提供虚拟显示。
2. 使用 Mesa 软件渲染，设置 `LIBGL_ALWAYS_SOFTWARE=1`。
3. 让 Godot 加载目标场景。
4. 从 Godot Viewport 调用 `get_texture().get_image().save_png()` 保存截图。

截图输出放在已忽略的 `screenshots/`，不要作为正式资源提交。

## 人工冒烟清单

通用基础设施：

- 项目能打开并运行默认主场景。
- 主菜单可以进入正式战斗场景。
- 主菜单选项面板可以打开、切换设置 / 控制 / 显示 / 语言 / 开发人员名单占位页并关闭。
- 正式 Battle HUD 有稳定状态显示，并能通过 Runtime / Core 请求刷新。

正式玩法接入后新增：

- 第一场普通战斗能开始、出牌、敌人行动并结束。
- 热值增长、降低、阶段惩罚和 100 死亡入口可观察。
- P 键图标常驻，危险时有低语或发光反馈。
- 战斗、商店和死亡中的 P 键请求都经过权威规则结算。
- 地心印记和克制回响显示符合规则。
- 最小 Boss 或真结局试炼可以到达并结束。

## Git 与文件提交约定

- 不重写、回滚或清理用户已有改动，除非用户明确要求。
- 每次只提交或交付当前任务相关文件。
- 发现无关未提交改动时，只需在必要时说明它们未纳入当前提交；只有当这些改动直接阻塞当前任务时，才请求用户指示。
- 提交信息必须使用中文描述本次改动。
- 默认不自动创建本地 commit；只有用户明确要求、当前任务明确要求，或双方在当前会话中约定要提交时，才执行 commit。
- 永远不要自动 push。
- 不提交 Godot 缓存、本地导出包、临时构建产物、IDE 私有配置或敏感信息。
- `export_presets.cfg` 可能包含平台签名或证书相关信息，提交前必须检查是否含敏感字段。

执行本地 commit 前必须：

- 只 stage 本次任务相关文件。
- 复查 staged diff，不纳入无关用户改动。
- 不为了让工作区变干净而提交、回滚或整理当前任务之外的文件。
- 使用中文 commit 信息。

## 工作内容提交

每次工作完成后都要给出与任务规模匹配的交付说明：

- 本次目标。
- 影响层。
- 改动文件。
- 验证结果。
- 剩余风险。
- 下一步建议。

重型流程或多人交接时，推荐使用 [tasks/TEMPLATE_WORK_HANDOFF.md](./tasks/TEMPLATE_WORK_HANDOFF.md)。

## 任务记录

任务日志用于记录值得追踪的 AI / Codex / 开发者工作切片，不是每次文件变更的强制手续。

按风险决定是否记录：

- 不需要任务日志：问答、调研、小型 Markdown / 文案 / typo 修正、只调整说明但不改变项目事实的文档整理。
- 建议任务日志：代码、场景、资源、配置、工具、正式功能文档，或会影响后续协作者判断的流程文档。
- 必须任务日志：Core 规则、跨层架构调整、存档、导出、发布、第三方库、测试框架、CI、大型目录调整、回滚、热修复和多步里程碑。

任务日志规则：

- 日志源文件放在 `docs/tasks/logs/YYYY/MM/*.json`。
- 字段参考 [tasks/TEMPLATE_TASK_LOG.json](./tasks/TEMPLATE_TASK_LOG.json)。
- 当前仓库尚未建立自动生成工具，因此 `generated_artifacts` 可记录为未刷新或无可用生成器。
- 同一工作切片只创建一条日志。

## 外部参考

- Godot Project organization：https://docs.godotengine.org/en/stable/tutorials/best_practices/project_organization.html
- Godot Scene organization：https://docs.godotengine.org/en/stable/tutorials/best_practices/scene_organization.html
- Godot Autoloads versus regular nodes：https://docs.godotengine.org/en/stable/tutorials/best_practices/autoloads_versus_internal_nodes.html
- Godot Version control systems：https://docs.godotengine.org/en/stable/tutorials/best_practices/version_control_systems.html
- Godot User interface：https://docs.godotengine.org/en/stable/tutorials/ui/index.html
- Godot Using Containers：https://docs.godotengine.org/en/stable/tutorials/ui/gui_containers.html
- Godot GUI skinning：https://docs.godotengine.org/en/stable/tutorials/ui/gui_skinning.html
