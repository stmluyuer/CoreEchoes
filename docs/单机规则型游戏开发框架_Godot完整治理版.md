# 单机规则型游戏开发框架（Godot 完整治理版）

> 版本定位：偏重版 / 完整治理版 / Godot 适配版。适合中大型单机、规则复杂、AI 较多、需要存档版本管理、内容数据校验、可复现调试和长期维护的 Godot 项目。
>
> 本文档面向 Godot 4.x。示例命名默认采用 GDScript / Godot 项目习惯；如果项目使用 C#，大体分层和边界不变，只需要把脚本、测试和命令行细节替换成 C# 方案。
>
> 本版本不是早期原型的强制清单。早期验证玩法时，建议先使用轻量切片版；当规则、AI、存档、内容数据、调试和导出复杂度上来后，再升级到本版本。

---

## 0. 框架定位

### 0.1 一句话定义

```text
本地权威 Tick 驱动的 Godot 单机规则型游戏框架。
```

核心目标不是“适合所有游戏”，而是让规则型单机项目在中后期仍然保持清晰、可测、可复现、可调试：

```text
玩家输入只表达意图；
GodotRuntimeHost / LocalGameRuntime 负责调度；
Core 负责规则裁定；
Adapter 负责 Godot 场景事实、Core 状态和表现数据之间的转换；
Presentation 负责 Node、动画、音效、特效、UI 和反馈。
```

### 0.2 适用项目

适合：

- 回合制、战棋、卡牌、Roguelike、经营、模拟、生存、轻量 RPG。
- 状态可枚举、规则可测试、AI 和玩家共享规则的项目。
- 需要 Debug Trace、可复现随机、存档读档、配置校验和持续迭代的项目。
- 多个系统会互相影响，例如战斗、资源、道具、任务、AI、事件、胜负条件同时存在。
- 使用 Godot 场景和节点做表现，但希望核心玩法不被 Node、SceneTree、输入设备和资源加载污染的项目。

谨慎使用：

- 强动作、强物理、强动画根运动、强手感驱动项目。
- 玩法尚未验证、需要极快试错的原型项目。
- 一次性小项目、Game Jam、纯表现型交互项目。
- 物理碰撞、CharacterBody、RigidBody 或 AnimationTree 本身就是玩法权威的项目，除非先明确权威归属。

---

## 1. 基本原则

### 1.1 核心边界

```text
输入层只能请求；
Runtime 只能调度；
Core 只能裁定规则；
Adapter 只能转换；
Presentation 只能呈现。
```

### 1.2 不变约束

- Core 不依赖 Godot 场景树。
- Core 不访问 `Input`、`InputMap`、`Viewport`、`SceneTree`。
- Core 不继承 `Node`、`Node2D`、`Node3D`、`Control`、`Area2D`、`CharacterBody2D` 等场景节点。
- Core 不播放动画、音效、特效。
- Core 不直接操作 UI。
- Core 不保存 `Node`、`PackedScene`、`Resource`、`Texture2D`、`AudioStream`、`AnimationPlayer`、`NodePath` 等 Godot 对象引用。
- Runtime 不计算伤害、奖励、任务完成、胜负结算。
- View / UI 不直接修改权威状态。
- 玩家、AI、NPC、系统对象通过同一套命令路径进入 Core。
- 规则数值来自配置，不硬编码在 Node、UI 或场景脚本中。

### 1.3 Core 纯度分级

Godot 项目常见两种 Core 纯度，建议在项目开始时明确选择。

#### A. 严格纯 Core

目标是未来可以移植到其他引擎或独立跑测试。

```text
Core 使用自定义 Vec2 / Vec2I / Random / Time / Result。
Core 不使用 Vector2、Vector2i、StringName 等 Godot 类型。
Core 不使用 Resource、Node、PackedScene、SceneTree、Input。
Godot Resource 配置先转换成纯 DTO，再传给 Core。
```

适合：长期项目、可能移植、多端复用、复杂规则测试。

#### B. Godot 实用纯 Core

目标是提高 Godot 内开发效率，但仍然隔离场景和表现。

```text
Core 可使用 Vector2、Vector2i、StringName 等轻量值类型。
Core 仍然禁止 Node、SceneTree、Input、ResourceLoader、PackedScene、Control、Audio、Animation、Physics 对象。
```

适合：个人项目、小团队、中等规模 Godot 单机。

### 1.4 允许的原型豁免

完整治理版仍然允许早期短暂破例，但必须有回收条件。

原型阶段允许：

- View 中临时写表现逻辑。
- 输入直接驱动占位 Node 移动。
- 暂时不接完整 AI Runtime。
- 暂时不做完整 WorldSnapshotAdapter。
- 暂时不做 Debug Trace 全链路。
- 暂时不做完整配置、存档和版本迁移。

回收条件：

```text
一条玩法链路被确认保留后，必须回收进 Core / Runtime / Adapter / Presentation 边界。
任何会影响存档、胜负、资源、血量、任务、道具、AI 行为的逻辑，不应长期留在 View 或 UI。
```

---

## 2. Godot 分层总览

```text
MainMenu.tscn
  -> LaunchConfigResource / LaunchConfigDto
  -> SceneRouter / SceneTree.change_scene_to_file()
  -> GameScene.tscn
  -> GodotRuntimeHost.gd
  -> LocalGameRuntime
  -> TickSource
  -> GodotInputAdapter
  -> CommandBuffer
  -> AgentRuntime
  -> GodotWorldSnapshotAdapter
  -> Simulation.tick()
  -> GameState + GameEvents
  -> CoreToGodotPresentationAdapter
  -> EntityView / WorldView / HUD / DebugPanel / ResultUI
```

### 2.1 分层关系

```text
Godot Scene / Node / UI / Audio / Animation
        |
        v
Presentation + Godot Adapters
        |
        v
LocalGameRuntime
        |
        v
Pure Core
```

### 2.2 Godot 对应关系

| 框架概念 | Godot 中的推荐实现 |
|---|---|
| 启动入口 | `main_menu.tscn`、`scene_router.gd`、可选 Autoload |
| 游戏场景 | `game_scene.tscn` |
| 运行时宿主 | `GodotRuntimeHost.gd`，通常挂在 `GameScene` 根节点或子节点上 |
| 固定 Tick | `_physics_process(delta)`、`Timer`、或调试用 `ManualTickSource` |
| 输入适配 | `GodotInputAdapter.gd`，读取 `InputMap` / `Input` / UI 按钮 |
| 场景事实 | `Area2D/3D`、`RayCast2D/3D`、`ShapeCast2D/3D`、物理查询、Group、Node 状态 |
| 表现对象 | `Node2D/Node3D/Control`、`AnimationPlayer`、`AudioStreamPlayer`、粒子、Shader |
| 配置资产 | `.tres` / `.res` 自定义 `Resource`，进入 Core 前转换成 DTO |
| 场景实例 | `PackedScene.instantiate()`，只在工厂、Presentation 或 Adapter 层使用 |
| 存档 | `user://` 下的 JSON / binary / 自定义格式，只保存 Core 权威状态和元数据 |
| 第三方插件 | `addons/` |

---

## 3. 核心模块

### 3.1 Core 层

Core 保持纯规则层。

Core 不做：

- 不读取 Godot 场景树。
- 不调用 `get_tree()`。
- 不读取 `Input`。
- 不加载 `Resource` 或 `PackedScene`。
- 不实例化 Node。
- 不播放动画、音效、特效。
- 不直接操作 UI。
- 不处理场景切换。
- 不直接写入文件。

Core 负责：

```text
common/
  id.gd / vec.gd / game_time.gd / random_stream.gd / result.gd

config/
  game_config.gd / rule_config.gd / balance_config.gd

state/
  game_state.gd / entity_state.gd / player_state.gd / world_state.gd
  inventory_state.gd / quest_state.gd / agent_memory_state.gd

command/
  input_command.gd / command_source.gd / command_validator.gd / command_result.gd

simulation/
  simulation.gd / tick_context.gd / tick_result.gd

rules/
  movement_rule.gd / interaction_rule.gd / resource_rule.gd
  item_rule.gd / combat_rule.gd / victory_rule.gd

ai/
  agent_decision_rule.gd / target_selector.gd / utility_score.gd

events/
  game_event.gd / state_change_event.gd / feedback_intent.gd
```

GDScript 边界示例：

```gdscript
# scripts/core/simulation/simulation.gd
class_name Simulation
extends RefCounted

func tick(state: GameState, context: TickContext) -> TickResult:
    # 只处理规则，不访问 Node、Input、SceneTree、ResourceLoader。
    pass
```

禁止示例：

```gdscript
# Core 内禁止
extends Node
extends Node2D
extends Control

Input.is_action_pressed("attack")
get_tree().change_scene_to_file("res://scenes/game.tscn")
load("res://scenes/enemy.tscn")
preload("res://audio/hit.wav")
var enemy_node: Node2D
var scene: PackedScene
```

### 3.2 本地权威运行时

本地运行时建议保留名称：

```text
LocalGameRuntime
```

Godot 宿主建议命名：

```text
GodotRuntimeHost
```

二者职责分开：

```text
GodotRuntimeHost:
  是 Node，接 Godot 生命周期、输入、场景引用、导出属性、调试面板。

LocalGameRuntime:
  是纯调度对象，持有 GameState、CommandBuffer、AgentRuntime、Simulation。
```

`GodotRuntimeHost` 负责：

- 从场景或启动器接收 `LaunchConfig`。
- 创建 `LocalGameRuntime`。
- 连接输入适配器、世界快照适配器、表现适配器和 Debug 面板。
- 在 `_physics_process(delta)` 或 TickSource 回调中推进 Tick。
- 暂停、继续、重开、退出。
- 将 Core 输出分发给 Presentation。

`LocalGameRuntime` 负责：

- 初始化初始 GameState。
- 持有 `CommandBuffer`。
- 调用 AI 调度。
- 调用 `Simulation.tick()`。
- 处理 TickResult。
- 记录 Trace。

禁止：

- 不直接计算伤害、奖励、胜负或任务完成。
- 不绕过 Core 修改关键状态。
- 不让 UI 输入直接变成最终结果。
- 不把 Node、PackedScene、Resource、Texture、AudioStream 塞进 Core 状态。

### 3.3 Tick 来源

Godot 下推荐三种 TickSource。

#### A. PhysicsProcessTickSource

适合大多数固定 Tick 项目。

```text
GodotRuntimeHost._physics_process(delta)
  -> TickSource.step(delta)
  -> LocalGameRuntime.tick(tick_index)
```

原则：

- Core 只认 `tick_index` 和配置时间，不直接依赖渲染帧率。
- 表现层可以在 `_process(delta)` 做插值、动画和 UI 刷新。
- TickRate 从配置读取。
- 如果 Core TickRate 与 Godot Physics FPS 不一致，用累加器或 ManualTickSource，不要让 Core 随渲染帧漂移。

#### B. TimerTickSource

适合菜单、轻量模拟、低频回合推进。

```text
Timer.timeout
  -> LocalGameRuntime.tick()
```

注意：Timer 仍然是 Godot 对象，只能存在于 RuntimeHost / Adapter 层，不能进入 Core。

#### C. ManualTickSource

适合测试、暂停单步、回放和 Debug。

```text
DebugPanel 点击 Step
  -> LocalGameRuntime.tick_once()
```

调试模式要求：

- 暂停 Tick。
- 单步 Tick。
- 加速 Tick。
- 固定随机种子重放。
- 根据 Trace 定位某个 Tick。

### 3.4 输入路径

```text
InputMap / Input / UI Button
  -> GodotInputAdapter
  -> InputCommand
  -> CommandBuffer
  -> Simulation.tick()
```

边界：

- 输入只表示“想做什么”。
- 输入层不判断最终是否成功。
- 输入层不直接扣血、加资源、完成任务或结算。
- 输入层只把键鼠、手柄、触屏或 UI 按钮转换成 Core 命令。

推荐：

```gdscript
# scripts/input/godot_input_adapter.gd
class_name GodotInputAdapter
extends Node

func collect_player_commands(player_id: StringName, tick_index: int) -> Array[InputCommand]:
    var commands: Array[InputCommand] = []

    var move_vec := Input.get_vector("move_left", "move_right", "move_up", "move_down")
    if move_vec != Vector2.ZERO:
        commands.append(InputCommand.move(player_id, move_vec))

    if Input.is_action_just_pressed("interact"):
        commands.append(InputCommand.interact(player_id))

    if Input.is_action_just_pressed("attack"):
        commands.append(InputCommand.attack(player_id))

    return commands
```

UI 按钮也走命令：

```text
Button.pressed
  -> GodotInputAdapter.create_ui_command()
  -> CommandBuffer
  -> Core 验证
```

禁止：

```gdscript
# UI 或 Input 层禁止这样做
player_state.hp -= 10
quest_state.completed = true
enemy.queue_free() # 如果这代表规则死亡，就不应由 UI/Input 直接做
```

### 3.5 AI / NPC 路径

```text
AgentRuntime
  -> AgentDecisionRule
  -> InputCommand / AgentCommand
  -> CommandBuffer
  -> Simulation.tick()
```

Godot 适配原则：

- AI 调度器可以是 Node，也可以是纯对象。
- AI 决策规则优先放入 Core，便于测试和复现。
- AI 感知 Godot 场景时，只能通过 `WorldSnapshot` 的事实数据，而不是直接读 Node。
- AI 输出仍然是命令，不能直接改状态。

AI 每 Tick 建议顺序：

```text
1. 读取上一 Tick 结束后的 GameState。
2. 读取当前 GodotWorldSnapshot。
3. 对每个 Agent 生成候选命令。
4. 写入 CommandBuffer。
5. 交给 Core 统一验证和裁定。
```

AI 原则：

- AI 不绕过规则。
- AI 不直接改状态。
- AI 使用与玩家一致的状态结构。
- AI 策略可配置、可测试、可复现。
- AI 的随机数来自 Core RandomStream 或 TickContext，不直接调用 Godot 随机 API。

### 3.6 世界快照

Godot 场景只提供事实快照，不裁定规则。

```text
GodotWorldSnapshotAdapter
  -> ContactSnapshot
  -> ProximitySnapshot
  -> VisibilitySnapshot
  -> EnvironmentSnapshot
  -> PhysicsQuerySnapshot
  -> Simulation.tick()
```

Godot 中可读取的事实来源：

- Node 是否存在。
- Node 所在 group。
- `Area2D/Area3D` 的重叠对象。
- `RayCast2D/3D`、`ShapeCast2D/3D` 的查询结果。
- `PhysicsDirectSpaceState2D/3D` 的射线、形状、点查询结果。
- `CharacterBody2D/3D` 的碰撞接触事实。
- 地图边界、TileMap / GridMap 单元、导航区域、触发区域。
- 遮挡、距离、区域、接触、可见性等事实。

Core 仍然裁定：

- 是否可以交互。
- 是否命中。
- 是否获得奖励。
- 是否死亡或失败。
- 是否进入结算。
- 是否触发任务或阶段切换。

#### 3.6.1 权威归属模式

Godot 项目必须提前决定空间和物理的权威归属。

##### 模式 A：Core 权威位置

适合战棋、网格、回合、卡牌、轻量 Roguelike。

```text
Core 决定逻辑位置。
Node2D / Node3D 只根据 GameState 插值表现。
碰撞主要用于表现、鼠标拾取、辅助查询。
```

优点：最容易测试、存档、回放和复现。

缺点：不适合强物理和强动作手感。

##### 模式 B：Godot 引擎权威空间，Core 权威规则

适合动作、平台跳跃、物理互动、CharacterBody / RigidBody 驱动项目。

```text
Godot 决定位置、碰撞、接触、移动结果。
WorldSnapshot 把空间事实交给 Core。
Core 裁定血量、资源、任务、状态、胜负。
```

优点：充分利用 Godot 物理和角色控制。

缺点：确定性、回放、测试难度更高。

##### 模式 C：混合权威

适合中大型项目，但复杂度最高。

```text
Core 决定部分逻辑位置和规则。
Godot 决定物理接触和运动结果。
Adapter 负责同步、纠偏和冲突处理。
```

必须定义：

- Core 位置和 Node 位置冲突时谁覆盖谁。
- 物理接触事实进入 Core 的时机。
- 动画根运动是否允许改变权威位置。
- 纠偏是否产生事件。
- 存档读取后如何重建 Node 空间状态。

### 3.7 表现层

```text
CoreToGodotPresentationAdapter
  -> EntityView.gd
  -> WorldView.gd
  -> HudPresenter.gd
  -> MenuPresenter.gd
  -> ResultPresenter.gd
  -> DebugPresenter.gd
```

表现层负责：

- 根据 Core 状态更新 Node 位置、朝向、可见性、动画参数。
- 根据 Core 事件播放动画、音效、特效、屏幕震动、飘字。
- 显示血条、资源、目标、提示、结果和调试信息。
- 对 Core 事件做视觉反馈。
- 管理 `PackedScene.instantiate()`、对象池和 Node 生命周期。

表现层禁止：

- 自行修改权威状态。
- 自行裁定命中、奖励、死亡、任务完成或胜负。
- 让 UI 状态成为规则状态的唯一来源。
- 让动画播放结果反向决定核心规则，除非项目明确采用 Godot 引擎权威空间模式，并通过 Snapshot 进入 Core。

事件映射建议：

```text
Core Event: DamageApplied(entity_id, amount)
Presentation: 受击动画、飘字、音效、材质闪烁

Core Event: ItemAdded(entity_id, item_id, count)
Presentation: HUD 更新、拾取提示、音效

Core Event: InteractionRejected(reason)
Presentation: 提示文本、失败音效、按钮抖动
```

Core 事件不要直接写成：

```text
ShowRedFlash
PlayLowHealthWarning
OpenQuestPanel
DisplayFloatingText
```

更稳的方式：

```text
Core 输出发生了什么；
Presentation 决定怎么演。
```

---

## 4. 推荐 Godot 目录结构

Godot 没有强制项目目录结构，本框架推荐如下：

```text
game_root/
├── project.godot
├── export_presets.cfg
├── addons/
│   └── third_party_plugins/
├── assets/
│   ├── art/
│   ├── audio/
│   ├── fonts/
│   ├── shaders/
│   └── vfx/
├── scenes/
│   ├── main/
│   │   └── main_menu.tscn
│   ├── game/
│   │   └── game_scene.tscn
│   ├── levels/
│   ├── actors/
│   │   ├── player/
│   │   ├── enemies/
│   │   └── npcs/
│   ├── objects/
│   ├── ui/
│   │   ├── hud.tscn
│   │   ├── pause_menu.tscn
│   │   └── result_screen.tscn
│   └── test/
├── scripts/
│   ├── core/
│   │   ├── common/
│   │   ├── config/
│   │   ├── state/
│   │   ├── command/
│   │   ├── simulation/
│   │   ├── rules/
│   │   ├── ai/
│   │   └── events/
│   ├── runtime/
│   ├── input/
│   ├── ai/
│   ├── adapters/
│   ├── presentation/
│   ├── ui/
│   ├── debugging/
│   └── utilities/
├── resources/
│   ├── config/
│   ├── balance/
│   ├── items/
│   ├── enemies/
│   ├── quests/
│   └── localization/
├── tests/
│   ├── unit/
│   │   └── core/
│   ├── integration/
│   │   └── runtime/
│   └── smoke/
├── docs/
├── tools/
└── build/
```

### 4.1 命名建议

```text
文件夹和文件：snake_case
Godot Node 名称：PascalCase
GDScript class_name：PascalCase
Core 数据字段：统一 snake_case 或统一项目约定
第三方插件：addons/
```

示例：

```text
scripts/runtime/godot_runtime_host.gd
scripts/core/simulation/simulation.gd
scenes/actors/player/player_view.tscn
resources/config/default_game_config.tres
```

### 4.2 目录职责

| 目录 | 职责 |
|---|---|
| `scripts/core` | 纯规则、状态、事件、配置 DTO、AI 决策、结算规则 |
| `scripts/runtime` | 本地运行时、Tick、启动、暂停、重开、退出 |
| `scripts/input` | Godot 输入到 Core 命令的转换 |
| `scripts/ai` | AI / NPC 调度，具体决策优先下沉 Core |
| `scripts/adapters` | Godot 场景事实、Core 状态、表现数据互转 |
| `scripts/presentation` | EntityView、WorldView、对象池、动画事件映射 |
| `scripts/ui` | 菜单、HUD、面板、结算、设置 |
| `scripts/debugging` | 调试面板、Trace、日志、单步 Tick |
| `resources/config` | Godot 可编辑配置 Resource |
| `tests/unit/core` | Core 规则测试 |
| `tests/integration/runtime` | Runtime 集成测试 |
| `tests/smoke` | 场景冒烟和导出后手动验证脚本 |

### 4.3 版本控制建议

建议提交：

```text
project.godot
export_presets.cfg
scenes/
scripts/
resources/
assets/
addons/ 中明确需要随项目提交的插件
```

通常不提交：

```text
.godot/
build/
临时导出产物
本机缓存
包含密钥或签名信息的导出凭据
```

---

## 5. 核心运行流程

### 5.1 启动流程

```text
MainMenu.tscn 选择开始
-> 生成 LaunchConfigResource 或 LaunchConfigDto
-> SceneRouter 切换到 game_scene.tscn
-> GameScene._ready()
-> GodotRuntimeHost.start(config)
-> 加载或转换配置 Resource 到 Core Config DTO
-> 创建初始实体和世界状态
-> 创建初始 GameState
-> 进入 Running
```

建议：

- 菜单只生成启动意图和启动参数。
- 场景切换只发生在 Godot Runtime / SceneRouter 层。
- Core 不知道 `main_menu.tscn`、`game_scene.tscn` 或 `res://` 路径。

### 5.2 每 Tick 流程

推荐统一为：

```text
Tick N:
1. GodotRuntimeHost 从 TickSource 收到固定 Tick。
2. 读取上一 Tick 结束后的 GameState[N-1]。
3. GodotWorldSnapshotAdapter 读取当前 Godot 场景事实 WorldSnapshot[N]。
4. GodotInputAdapter 收集玩家输入命令。
5. AgentRuntime 基于 GameState[N-1] + WorldSnapshot[N] 生成 AI / NPC 命令。
6. CommandBuffer 合并玩家、AI、系统命令。
7. Core 验证命令合法性。
8. Simulation.tick() 按稳定顺序执行规则。
9. Core 输出 GameState[N] + GameEvents[N]。
10. CoreToGodotPresentationAdapter 更新 Node / UI / 事件表现。
11. DebugTraceRecorder 记录输入、快照、命令、状态变化、事件和表现同步。
```

### 5.3 Core 内推荐规则顺序

```text
1. 读取 TickContext。
2. 过滤或拒绝非法命令。
3. 按 CommandSortKey 排序命令。
4. 处理移动意图。
5. 处理交互意图。
6. 处理资源 / 物品 / 技能。
7. 处理持续状态、冷却、Buff / Debuff。
8. 处理冲突、战斗、碰撞事实。
9. 计算状态变化。
10. 处理死亡、失败、完成或结算。
11. 更新世界状态。
12. 判断阶段切换。
13. 输出事件。
14. 生成表现层同步数据。
```

### 5.4 命令冲突策略

必须在 Core 中固定，不允许散落在 View。

建议命令排序键：

```text
tick_index
command_priority
source_type: System > Player > AI
actor_id
sequence_number
```

必须定义：

- 同 Tick 多命令如何排序。
- 玩家和 AI 命令谁先。
- 多个实体同时攻击如何结算。
- 死亡实体本 Tick 后续命令是否取消。
- 非法命令是静默忽略、返回拒绝事件，还是记录 Debug Warning。
- 同一 Actor 同一 Tick 是否允许多个命令。

推荐默认：

```text
System 命令优先，用于阶段推进和环境规则。
玩家命令优先于 AI 命令。
同类命令按 actor_id 稳定排序。
死亡后未执行命令取消，并产生 CommandRejected 或 ActorUnavailable 事件。
所有拒绝都进入 Debug Trace，是否显示给玩家由 Presentation 决定。
```

---

## 6. 状态模型

### 6.1 状态分类

#### Static Config

不随游戏过程变化。

示例：

```text
最大血量
基础速度
交互距离
伤害表
道具定义
敌人配置
任务配置
胜负规则
```

Godot 侧可以用 `.tres` Resource 编辑，但进入 Core 前建议转换为纯配置对象。

#### Authoritative Runtime State

Core 权威状态，必须可测试、可序列化、可存档。

示例：

```text
实体 ID
逻辑位置
生命值
资源
背包
任务进度
冷却
Buff
生死状态
当前阶段
随机种子
TickIndex
```

#### Derived State

可从权威状态计算出来，不建议存档。

示例：

```text
是否可交互
是否可攻击
UI 显示文本
当前危险等级
敌对关系显示
```

#### Presentation State

只属于 Godot 表现层。

示例：

```text
AnimationPlayer 当前动画
AnimationTree 参数
AudioStreamPlayer 播放状态
粒子实例
Camera2D 震动
Control 展开状态
Tween 进度
Node 可见性缓存
```

#### Transient Tick Events

一次性事件，不应作为长期权威状态。

示例：

```text
DamageApplied
ItemCollected
QuestCompleted
InteractionRejected
EntityDied
LevelCompleted
```

#### Save Metadata

存档元数据。

示例：

```text
save_version
schema_version
game_version
created_at
last_played_at
tick_index
seed
play_time_seconds
```

### 6.2 ID 规则

Core 只认稳定 ID。

```text
entity_id
actor_id
item_id
quest_id
level_id
config_id
scene_binding_id
```

禁止在 Core 状态中保存：

```text
NodePath
Node 引用
PackedScene
Texture2D
AudioStream
Resource 实例
```

Adapter 负责：

```text
entity_id <-> EntityView Node
item_id <-> Resource / Icon / Display Name
scene_binding_id <-> Godot 场景对象
```

---

## 7. 配置入口与内容管线

### 7.1 配置分层

```text
Godot Resource Authoring
  -> ConfigLoader
  -> ConfigValidator
  -> Core Config DTO
  -> Simulation
```

推荐配置：

```text
GameConfig:
  tick_rate
  player_count
  agent_count
  seed
  debug_mode

WorldConfig:
  map_size
  spawn_rules
  object_spawn_rules
  boundary_rules

EntityConfig:
  initial_stats
  movement
  interaction_range
  recovery_rules

InventoryConfig:
  capacity
  initial_items
  item_stack_rules

RuleConfig:
  movement_rules
  interaction_rules
  resource_rules
  item_rules
  combat_rules
  victory_rules

UiConfig:
  hud_visibility
  debug_panel_enabled
  minimap_enabled
```

### 7.2 Godot Resource 使用原则

Godot 自定义 Resource 适合给策划或开发者编辑：

```gdscript
# resources/config/entity_config_resource.gd
class_name EntityConfigResource
extends Resource

@export var entity_id: StringName
@export var max_hp: int = 10
@export var move_speed: float = 100.0
@export var interaction_range: float = 32.0
```

进入 Core 前转换：

```text
EntityConfigResource
  -> EntityConfigDto
  -> Core
```

原因：

- Resource 是 Godot 对象，不应该污染严格 Core。
- Resource 可以引用贴图、音效、场景，这些不能进入 Core。
- DTO 更容易测试、序列化、版本迁移和批量校验。

### 7.3 内容管线职责

```text
Content Pipeline:
- Config Authoring
- Config Validation
- Stable ID Convention
- Localization Binding
- Asset Reference Policy
- Balance Sheet Import
- Scene Binding Validation
```

必须校验：

- 每个 ID 唯一。
- 配置引用存在。
- 数值范围合法。
- 本地化 Key 存在。
- 场景绑定的 ID 与配置一致。
- `PackedScene`、贴图、音效只在表现映射中使用，不进入 Core 状态。

---

## 8. Godot 场景与节点策略

### 8.1 场景拆分

建议按职责拆：

```text
main_menu.tscn
  菜单入口、设置、开始、退出

game_scene.tscn
  游戏根场景、RuntimeHost、WorldRoot、ActorRoot、UIRoot、DebugRoot

player_view.tscn
  玩家表现节点，不持有权威规则

enemy_view.tscn
  敌人表现节点，不直接决策最终规则

hud.tscn
  HUD 显示 Core 状态和事件映射
```

### 8.2 RuntimeHost 场景结构示例

```text
GameScene (Node)
├── GodotRuntimeHost
├── WorldRoot
│   ├── TileMap / GridMap / LevelGeometry
│   └── TriggerAreas
├── ActorRoot
│   ├── PlayerView
│   └── EnemyViews
├── PresentationRoot
│   ├── FloatingTextRoot
│   ├── VfxRoot
│   └── AudioRoot
├── UIRoot
│   ├── Hud
│   ├── PauseMenu
│   └── ResultScreen
└── DebugRoot
    └── DebugPanel
```

### 8.3 Autoload 使用建议

可用作：

```text
SceneRouter
SaveSlotService
AudioBusService
SettingsService
LocalizationService
GlobalDebugService
```

不建议用作：

```text
Core 规则单例
全局可变 GameState
让任何 UI 都能直接改规则状态的入口
```

原则：

```text
Autoload 可以提供服务，但不能破坏 Runtime -> Core 的权威路径。
```

---

## 9. 存档、读档与版本迁移

### 9.1 存档原则

单机框架必须把存档当作核心系统。

```text
SaveGame:
  metadata
  core_state
  config_references
  random_state
  tick_index
```

必须保存：

- Core 权威状态。
- 存档版本。
- TickIndex。
- 随机种子或随机流状态。
- 当前关卡 / 场景 ID。
- 配置版本或内容版本。

禁止保存：

- Node 引用。
- NodePath 作为唯一权威引用。
- PackedScene 实例。
- Texture、Audio、Animation 等表现资源。
- UI 展开状态，除非它确实是游戏规则的一部分。

### 9.2 Godot 存档路径

建议：

```text
user://saves/slot_001.save
user://saves/slot_001.json
```

读档流程：

```text
SaveSlotService.load(slot)
-> SaveGameDto
-> SaveGameMigrator.migrate_to_current()
-> LocalGameRuntime.restore(save_game)
-> SceneRouter 加载对应 GameScene / LevelScene
-> GodotPresentationAdapter 根据 GameState 重建 Node 表现
```

### 9.3 版本迁移

```text
SaveVersion 1 -> 2:
  补默认字段
  重命名字段
  转换旧 ID
  修复已废弃配置引用
```

要求：

- 每个 SaveVersion 有迁移函数。
- 存档 Round Trip 测试必须覆盖关键状态。
- 旧存档无法迁移时给出明确错误，而不是静默损坏。
- Config ID 变化必须有 alias 或 migration。

---

## 10. 调试与 Trace

### 10.1 Trace 目标

必须能追踪：

```text
Godot Input / UI Button
-> InputCommand
-> CommandBuffer
-> CommandValidator
-> Simulation.tick()
-> StateChange
-> GameEvent
-> PresentationAdapter
-> Node / HUD / Audio / Animation
```

### 10.2 Trace 内容

```text
TraceRecord:
  tick_index
  command_source
  commands
  world_snapshot_summary
  validation_results
  state_changes
  game_events
  presentation_actions
  warnings
  random_draws
```

### 10.3 DebugPanel 功能

```text
暂停 / 继续
单步 Tick
加速 Tick
查看当前 GameState
查看本 Tick 命令
查看事件列表
查看实体状态
查看随机种子和随机调用次数
筛选 Actor / Event / Rule
导出 Trace JSON
```

### 10.4 Godot 调试边界

- DebugPanel 是 UI，不参与规则裁定。
- Debug 命令也必须走 CommandBuffer 或 Runtime Debug API。
- 修改 Core 状态的 Debug 功能必须标记来源为 `DebugCommand`，进入 Trace。
- Debug-only 代码不得影响 Release 导出主流程。

---

## 11. TDD 与验证规则

### 11.1 测试分级

#### 必须 TDD 的规则

```text
伤害结算
资源消耗
道具使用
任务完成
胜负条件
死亡规则
存档相关规则
经济数值
随机掉落
命令合法性
```

#### 建议测试的规则

```text
移动规则
交互距离
AI 权重
冷却和 Buff
事件生成
配置校验
```

#### 不建议写 Core 测试的内容

```text
动画节奏
音效触发
镜头表现
UI 过渡
视觉反馈
```

### 11.2 Godot 项目测试策略

GDScript 项目：

```text
可选 GUT / gdUnit4 / 自建 test_runner.gd。
Core 测试应尽量不加载场景。
Runtime 集成测试可以加载最小 test scene。
Smoke 测试验证主菜单、游戏场景、最小闭环。
```

C# Godot 项目：

```text
Core 可放到独立 C# class library，用 NUnit / xUnit 测试。
Godot Runtime / Node 集成测试再通过 Godot Headless 或测试插件验证。
```

### 11.3 叙述式 TDD 格式

```text
Given: 初始 GameState、配置、命令和世界事实。
When: 调用 Simulation.tick()。
Then: 状态变化和事件符合预期。
```

### 11.4 边界检查

建议建立脚本扫描 `scripts/core`：

禁止关键词示例：

```text
extends Node
extends Node2D
extends Node3D
extends Control
get_tree(
Input.
InputMap.
ResourceLoader
PackedScene
AudioStream
AnimationPlayer
CollisionObject
CharacterBody
RigidBody
Area2D
Area3D
NodePath
```

注意：如果项目采用“Godot 实用纯 Core”，可以允许 `Vector2` / `Vector2i` 等值类型；如果采用严格纯 Core，则一并禁止。

### 11.5 推荐验证命令

Godot Headless 测试示例：

```bash
godot --headless --path . --script res://tests/run_core_tests.gd
```

边界检查示例：

```bash
python tools/check_core_boundaries.py
```

Runtime 场景冒烟示例：

```bash
godot --headless --path . --script res://tests/scene_smoke/run_runtime_smoke.gd
```

导出示例：

```bash
godot --headless --path . --export-release "Windows Desktop" build/game.exe
```

---

## 12. 功能拆分模板

### F001 主菜单与启动入口

目标：

- `main_menu.tscn` 包含开始、设置、退出。
- 进入 Godot 本地运行时。
- 生成并传递 `LaunchConfig`。

完成标准：

- 可以从菜单进入 `game_scene.tscn`。
- 可以返回菜单或退出。
- 启动配置可追踪。
- 菜单不直接创建 Core 状态，只发起启动请求。

### F002 Godot 本地运行时

目标：

- 建立 `GodotRuntimeHost`。
- 建立 `LocalGameRuntime`。
- 建立 Tick 驱动。
- 连接 Core、输入、AI、世界快照和表现层。

完成标准：

- Runtime 可以启动、暂停、继续、重开和退出。
- Runtime 只调度，不裁定规则。
- Core 不知道 Godot 场景路径和 Node。

### F003 输入命令系统

目标：

- 定义 `InputCommand`。
- 将 Godot `InputMap`、键鼠、手柄、触屏和 UI 按钮转换成命令。
- 命令按 Tick 进入 `CommandBuffer`。

完成标准：

- 输入层只发送意图。
- Core 能拒绝非法命令。
- View 不直接改权威状态。

### F004 Core 状态与规则

目标：

- 定义核心状态模型。
- 建立 `Simulation.tick()`。
- 实现基础规则和事件输出。

完成标准：

- Core 可独立测试。
- Core 不依赖 Godot Node、SceneTree、Input、PackedScene、Resource。
- 规则变更有测试覆盖。

### F005 AI / NPC 调度

目标：

- AI / NPC 根据 Core 状态和 WorldSnapshot 生成命令。
- 决策可配置、可测试、可复现。
- 与玩家共享 Core 规则。

完成标准：

- AI / NPC 能推动最小闭环。
- AI / NPC 不绕过 Core。
- AI 决策基于明确的 Tick 时序。

### F006 Godot 世界快照与适配

目标：

- 将 Godot 场景事实转换为 Core 可读快照。
- 将 Core 输出转换为 Node、UI 和事件表现。

完成标准：

- 场景只提供事实。
- Core 仍是规则裁定者。
- 位置、碰撞、动画根运动的权威归属已写明。

### F007 HUD 与 UI

目标：

- 显示 Core 状态。
- 显示 Core 事件。
- 支持暂停、继续、重开和结算。

完成标准：

- UI 不裁定规则。
- UI 与 Core 状态一致。
- 常用分辨率下布局稳定。
- UI 按钮通过命令或 Runtime API 请求，不直接改 GameState。

### F008 调试与 Trace

目标：

- 记录输入、Tick、状态变化、事件和表现同步。
- 支持筛选、暂停、单步 Tick。

完成标准：

- 可以定位一条输入从 Godot 事件到 Node 表现更新的完整链路。
- 关键异常有日志和上下文。

### F009 Godot 本地导出与冒烟

目标：

- 配置 `export_presets.cfg`。
- 生成目标平台本地导出包。
- 验证主流程。
- 不提交导出产物和本机导出凭据。

完成标准：

- 导出包可启动。
- 可进入场景并完成最小闭环。
- 测试和边界检查通过。

### F010 存档与读档

目标：

- 保存 Core 权威状态。
- 支持读档恢复场景表现。
- 建立版本迁移基础。

完成标准：

- Save / Load Round Trip 通过。
- Presentation State 不进入存档。
- 旧存档迁移策略明确。

### F011 内容配置与校验

目标：

- 建立 Godot Resource 配置入口。
- 建立 Config DTO 和 Validator。
- 建立 ID 规范和资源映射。

完成标准：

- 配置错误能在启动或工具脚本中暴露。
- Core 只使用稳定 ID 和纯配置。
- 资源引用只存在于 Godot 表现映射中。

---

## 13. 开发里程碑模板

### O00：文档与边界

目标：

- 确认框架分层。
- 建立 Godot 目录结构。
- 建立任务日志模板。
- 建立 Core 边界检查。

完成标准：

- Core、Runtime、Adapter、Presentation 边界明确。
- Godot Node / Scene / Resource 的使用边界明确。
- 开发入口和验证入口明确。

### O01：Core 模型与测试基础

目标：

- 建立纯规则 Core。
- 建立测试入口。
- 创建基础类型、状态、事件和 `Simulation`。
- 建立叙述式 TDD 约定。

完成标准：

- Core 测试可运行。
- Core 不引用 Godot 场景对象。
- 基础模型可表达实体、世界、命令、规则和事件。

### O02：Godot Runtime 技术切片

目标：

- 建立 `game_scene.tscn`。
- 建立 `GodotRuntimeHost`。
- 建立 `LocalGameRuntime`。
- 建立 TickSource。
- 生成最小可玩实体。
- 输入能进入 Core。
- Core 状态能驱动占位 Node 表现。

完成标准：

- 可以从菜单进入场景。
- 玩家可以通过 Core 状态变化驱动表现。
- HUD 能看到基础状态变化。

### O03：命令缓冲与输入合法性

目标：

- `InputCommand` 覆盖基础操作。
- `CommandBuffer` 按 Tick 缓存命令。
- 输入合法性进入 Core 测试。

完成标准：

- Core 可以接受合法命令。
- Core 可以拒绝非法命令。
- 输入路径可追踪。

### O04：AI / NPC 接入

目标：

- AI / NPC 根据 Core 状态和 WorldSnapshot 生成命令。
- 决策策略可配置。
- 与玩家共享规则。

完成标准：

- AI / NPC 能参与最小闭环。
- 决策可测试或可复现。

### O05：核心规则闭环

目标：

- 实现移动、交互、资源、物品、任务、战斗或结算中的核心子集。
- 规则输出事件。
- 表现层响应事件。

完成标准：

- 至少一条完整玩法链路可从开始跑到结果。
- Core 测试覆盖关键规则。

### O06：UI 与表现完善

目标：

- 完成 HUD、提示、菜单、暂停、结算。
- 完成主要动画、音效和特效接入。
- 支持常用分辨率。

完成标准：

- UI 显示与 Core 状态一致。
- UI 不参与规则裁定。
- Core 事件映射到 Godot 表现，不反向污染 Core。

### O07：调试、平衡与验证

目标：

- 接入 DebugPanel。
- 接入结构化 Trace。
- 调整配置和节奏。
- 记录问题和修复结果。

完成标准：

- 可定位输入、Tick、Core 事件和 Node 表现更新链路。
- 关键问题有任务日志。

### O08：Godot 导出与冒烟

目标：

- 配置 export presets。
- 生成目标平台导出包。
- 完成主流程冒烟。
- 验证测试和边界检查。

完成标准：

- 导出包可启动。
- 能完成最小闭环。
- 自动测试和手动冒烟通过。

### O09：存档与内容治理

目标：

- 建立 Save / Load。
- 建立配置 Resource 到 DTO 的转换。
- 建立配置校验和版本迁移。

完成标准：

- 存档 Round Trip 通过。
- 配置错误可定位。
- 内容 ID 稳定。

---

## 14. 验收标准模板

### 14.1 首个可玩切片验收

1. `main_menu.tscn` 可进入 `game_scene.tscn`。
2. 本地玩家和至少一个系统对象 / AI / NPC 可以同场存在。
3. 玩家输入进入 Core，而不是直接改表现 Node。
4. AI / NPC 通过 Core 规则行动。
5. 至少一条核心玩法链路可完成。
6. Core 规则有自动测试。
7. 调试日志能追踪输入到表现的链路。
8. Godot 本地导出可运行。

### 14.2 正式版本验收

1. 完整启动、游玩、暂停、重开、退出流程。
2. 完整 Core 规则闭环。
3. 完整 UI、表现、调试和结算流程。
4. AI / NPC 或系统对象不会阻断主流程。
5. 配置可调，关键数值不硬编码在 Node 或 UI 中。
6. 自动测试、边界检查和本地冒烟通过。
7. 可定位关键问题并复现。
8. 存档、读档、版本迁移通过。
9. Godot Resource、PackedScene、Node 引用没有进入 Core 状态。

---

## 15. 文档拆分建议

建议建立框架文档目录：

```text
docs-framework/
├── 00_FRAMEWORK_BRIEF_GODOT.md
├── 01_ARCHITECTURE_GODOT.md
├── 02_BACKLOG_TEMPLATE.md
├── 03_DEV_WORKFLOW_GODOT.md
├── 04_DIRECTORY_STRUCTURE_GODOT.md
├── 05_DEBUG_TRACE_DESIGN.md
├── 06_FEATURE_TEMPLATE.md
├── 07_SAVE_AND_CONTENT_PIPELINE.md
├── tasks/
│   ├── EXECUTION_ORDER.md
│   ├── O00_BOUNDARIES_AND_WORKFLOW.md
│   ├── O01_CORE_MODEL_AND_TESTS.md
│   ├── O02_GODOT_RUNTIME_SLICE.md
│   ├── O03_INPUT_COMMAND_BUFFER.md
│   ├── O04_AGENT_RUNTIME.md
│   ├── O05_CORE_RULE_LOOP.md
│   ├── O06_UI_PRESENTATION.md
│   ├── O07_DEBUG_BALANCE_VERIFY.md
│   ├── O08_GODOT_EXPORT_SMOKE.md
│   └── O09_SAVE_CONTENT_GOVERNANCE.md
└── features/
    ├── F001-main-menu-launch.md
    ├── F002-godot-local-runtime.md
    ├── F003-input-command-system.md
    ├── F004-core-state-and-rules.md
    ├── F005-agent-runtime.md
    ├── F006-godot-world-snapshot-adapter.md
    ├── F007-hud-and-ui.md
    ├── F008-debug-trace.md
    ├── F009-godot-export-smoke.md
    ├── F010-save-load.md
    └── F011-content-config-validation.md
```

---

## 16. Unity 到 Godot 的迁移对照

| Unity 版概念 | Godot 适配概念 |
|---|---|
| `Assets/` | `scenes/`、`scripts/`、`resources/`、`assets/` |
| `Packages/` | `addons/` 或外部包管理策略 |
| `ProjectSettings/` | `project.godot`、项目设置、Input Map、export presets |
| `GameObject` | `Node` / `Node2D` / `Node3D` / `Control` |
| `Prefab` | `PackedScene` / `.tscn` |
| `MonoBehaviour` | 挂在 Node 上的 `.gd` / C# 脚本 |
| `FixedUpdate` | `_physics_process(delta)` 或 Timer / Manual Tick |
| `Update` | `_process(delta)`，只做表现插值和 UI 刷新 |
| `ScriptableObject` | 自定义 `Resource` `.tres` |
| `SceneManager` | `SceneTree.change_scene_to_file()` / 自建 SceneRouter |
| `EditMode Tests` | Core 单元测试 / Headless test runner / GUT / gdUnit4 / C# test project |
| `PlayMode Tests` | Godot 场景集成测试 / smoke scene |
| `StreamingAssets` | `res://` 资源、导出过滤、或 `user://` 存档数据 |
| `Resources.Load` | `load()` / `preload()`，仅在 Adapter / Presentation / Loader 层使用 |
| `UnityEngine 禁止` | Core 禁止 Node、SceneTree、Input、PackedScene、ResourceLoader、Audio、Animation 等 |

---

## 17. 推荐落地顺序

```text
O00 文档与边界
-> O01 Core 模型与测试基础
-> O02 Godot Runtime 技术切片
-> O03 命令缓冲与输入合法性
-> O04 AI / NPC 接入
-> O05 核心规则闭环
-> O06 UI 与表现完善
-> O07 调试、平衡与验证
-> O08 Godot 导出与冒烟
-> O09 存档与内容治理
```

优先保证：

```text
菜单 -> GameScene -> RuntimeHost -> 输入 -> Core Tick -> 状态事件 -> Godot 表现层 -> HUD -> Debug Trace
```

核心策略：

```text
先形成一条可玩的纵向闭环；
再扩展规则、内容、表现和导出质量；
最后治理存档、配置、调试和长期维护成本。
```
