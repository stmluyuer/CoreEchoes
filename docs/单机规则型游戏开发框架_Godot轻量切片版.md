# 单机规则型游戏开发框架（Godot 轻量切片版）

> 版本定位：轻量化 / 首个可玩切片 / Godot 适配版。适合原型期、个人项目、小团队、玩法还没完全验证的阶段。
>
> 目标不是一次性搭出完整框架，而是用最少结构保证：输入不直接改权威状态、规则有一个权威入口、表现层不偷偷裁定玩法、后续可以平滑升级到 Godot 完整治理版。
>
> 本版本面向 Godot 4.x，默认以 GDScript 表达。C# 项目也可以使用同样结构。

---

## 0. 轻量版一句话

```text
先用 Godot 跑通一条好玩的纵向玩法链路，再把确认下来的规则收进 Core。
```

轻量版只保留最小闭环：

```text
main_menu.tscn
  -> game_scene.tscn
  -> GodotRuntimeHost
  -> TickSource
  -> GodotInputAdapter
  -> InputCommand
  -> CommandBuffer
  -> Simulation.tick()
  -> GameState + GameEvents
  -> Presenter / HUD / DebugLog
```

暂时不强制完整接入：

- 完整 AI Runtime。
- 完整 WorldSnapshotAdapter。
- 完整 Debug Trace。
- 完整存档迁移。
- 完整内容管线。
- 完整 Runtime 测试矩阵。
- 完整导出自动化。

---

## 1. 适用范围

适合：

- 玩法仍在探索。
- 项目规模较小。
- 只有 1 名玩家和少量对象。
- AI 很简单或暂时没有 AI。
- 存档暂时不复杂。
- 需要快速做出首个可玩版本。
- 你想利用 Godot 场景和节点快速搭原型，但不想让规则散落在 UI 和 View 里。

不适合长期停留在轻量版的情况：

- 规则数量明显增加。
- AI 开始变复杂。
- 存档需要兼容旧版本。
- 内容配置越来越多。
- Debug 问题难以定位。
- UI、View、Runtime 已经开始偷偷改规则状态。
- Godot 物理、动画、场景对象和 Core 状态经常互相冲突。

---

## 2. 轻量版核心原则

### 2.1 必须守住的底线

```text
输入只表达意图。
Core 是规则裁定入口。
Presentation 不直接改权威状态。
Runtime 只调度，不计算核心规则。
Godot Node 不进入 Core 状态。
```

### 2.2 可以暂时放松的内容

原型阶段允许：

- 不做完整目录。
- 不做复杂事件总线。
- 不做完整 Snapshot。
- 不做完整存档系统。
- 不做完整 AI 框架。
- 不做自动导出流水线。
- 不做所有规则的 TDD。

但不建议放松：

- 血量、资源、背包、任务、胜负等关键规则不能长期写在 Node 或 UI 中。
- `Button.pressed` 不能直接改 `GameState`。
- `Area2D.body_entered` 不能直接发奖励或判定胜负。
- `AnimationPlayer` 回调不能直接决定核心命中，除非你明确采用 Godot 引擎权威模式并通过 Snapshot 进入 Core。

---

## 3. 最小 Godot 目录结构

```text
game_root/
├── project.godot
├── scenes/
│   ├── main_menu.tscn
│   ├── game_scene.tscn
│   ├── player_view.tscn
│   ├── enemy_view.tscn
│   └── hud.tscn
├── scripts/
│   ├── core/
│   │   ├── game_state.gd
│   │   ├── input_command.gd
│   │   ├── simulation.gd
│   │   └── game_event.gd
│   ├── runtime/
│   │   ├── godot_runtime_host.gd
│   │   ├── local_game_runtime.gd
│   │   └── command_buffer.gd
│   ├── input/
│   │   └── godot_input_adapter.gd
│   ├── presentation/
│   │   ├── entity_presenter.gd
│   │   └── hud_presenter.gd
│   └── debugging/
│       └── debug_log.gd
├── resources/
│   └── config/
├── tests/
│   └── core/
└── build/
```

轻量版可以先不拆得太细，但要保留 `core / runtime / input / presentation` 四条线。

---

## 4. 最小模块设计

### 4.1 GameState

只放首个切片需要的权威状态。

示例：

```text
GameState:
  tick_index
  player_state
  entities
  world_state
  phase
  rng_seed
```

`player_state` 示例：

```text
player_id
position
hp
resource
inventory
can_act
```

禁止放入：

```text
Node
NodePath
PackedScene
Texture2D
AudioStream
AnimationPlayer
Control
```

### 4.2 InputCommand

输入只表达意图。

示例：

```text
MoveCommand(actor_id, direction)
InteractCommand(actor_id, target_id?)
AttackCommand(actor_id, target_id?)
UseItemCommand(actor_id, item_id)
WaitCommand(actor_id)
```

### 4.3 Simulation.tick()

轻量版只需要一个权威入口。

```gdscript
class_name Simulation
extends RefCounted

func tick(state: GameState, commands: Array[InputCommand], context: TickContext) -> TickResult:
    # 1. 验证命令
    # 2. 执行规则
    # 3. 返回新状态和事件
    pass
```

Core 内禁止：

```gdscript
extends Node
Input.is_action_pressed("attack")
get_tree()
load("res://scenes/enemy_view.tscn")
preload("res://audio/hit.wav")
```

### 4.4 GameEvents

Core 只说发生了什么，不说 UI 怎么演。

推荐：

```text
DamageApplied
ItemCollected
InteractionSucceeded
InteractionRejected
EntityDied
LevelCompleted
```

不推荐：

```text
PlayHitSound
ShowRedFlash
OpenInventoryPanel
ShakeCamera
```

这些由 Godot Presenter 决定。

---

## 5. Godot Runtime 最小流程

### 5.1 启动流程

```text
main_menu.tscn 点击开始
-> SceneRouter 或 get_tree().change_scene_to_file("res://scenes/game_scene.tscn")
-> game_scene.tscn _ready()
-> GodotRuntimeHost.start()
-> 创建初始 GameState
-> 进入 Running
```

轻量版允许 `GodotRuntimeHost` 直接在场景中导出一些配置字段：

```gdscript
@export var tick_rate: int = 60
@export var debug_enabled: bool = true
```

但一旦配置变多，就迁移到 `Resource` 配置和 ConfigLoader。

### 5.2 每 Tick 流程

```text
1. _physics_process(delta) 收到固定步进。
2. GodotInputAdapter 读取 InputMap / Input。
3. 生成 InputCommand。
4. CommandBuffer 收集本 Tick 命令。
5. LocalGameRuntime 调用 Simulation.tick()。
6. Core 返回 TickResult。
7. Presenter 根据 GameState 更新 Node / HUD。
8. DebugLog 记录 Tick、命令和事件。
```

轻量默认：

```text
TickSource = _physics_process(delta)
视觉插值 = _process(delta)
规则推进 = Simulation.tick()
```

### 5.3 最小 RuntimeHost 示例

```gdscript
class_name GodotRuntimeHost
extends Node

@export var tick_rate: int = 60

var runtime: LocalGameRuntime
@onready var input_adapter: GodotInputAdapter = $GodotInputAdapter
@onready var presenter: EntityPresenter = $EntityPresenter
@onready var hud: HudPresenter = $HudPresenter

func _ready() -> void:
    runtime = LocalGameRuntime.new()
    runtime.start(create_initial_config())

func _physics_process(delta: float) -> void:
    var commands := input_adapter.collect_commands(runtime.state.tick_index)
    var result := runtime.tick(commands)
    presenter.apply_state(result.state, result.events)
    hud.apply_state(result.state, result.events)
```

这只是结构示意。真正项目中可以再抽出 TickSource、CommandBuffer、TraceRecorder。

---

## 6. Godot 输入适配

### 6.1 InputMap 命名建议

```text
move_left
move_right
move_up
move_down
interact
attack
use_item
pause
confirm
cancel
```

### 6.2 输入转命令

```gdscript
class_name GodotInputAdapter
extends Node

func collect_commands(tick_index: int) -> Array[InputCommand]:
    var commands: Array[InputCommand] = []

    var move := Input.get_vector("move_left", "move_right", "move_up", "move_down")
    if move != Vector2.ZERO:
        commands.append(InputCommand.move("player_1", move))

    if Input.is_action_just_pressed("interact"):
        commands.append(InputCommand.interact("player_1"))

    if Input.is_action_just_pressed("attack"):
        commands.append(InputCommand.attack("player_1"))

    return commands
```

### 6.3 UI 输入

UI 也只生成请求。

```text
PauseButton.pressed
  -> Runtime.request_pause()

UseItemButton.pressed
  -> InputCommand.use_item(player_id, item_id)
  -> CommandBuffer
  -> Core 验证
```

UI 可以请求暂停、打开菜单、返回主菜单；但不能直接判定道具使用成功、任务完成或胜负。

---

## 7. Godot 表现层

### 7.1 EntityPresenter

负责把 Core 状态映射到 Node。

```text
GameState.entity.position
  -> PlayerView.global_position 或目标插值位置

GameEvent.DamageApplied
  -> AnimationPlayer 播放受击
  -> AudioStreamPlayer 播放音效
  -> FloatingText 显示数字
```

### 7.2 View 允许做什么

允许：

- 播放动画。
- 播放音效。
- 播放特效。
- 插值移动。
- 更新 Sprite、Mesh、Label、ProgressBar。
- 执行 Tween。
- 维护只影响表现的临时状态。

禁止：

- 直接扣血。
- 直接加道具。
- 直接完成任务。
- 直接决定命中。
- 直接让敌人死亡并认为规则已结算。

### 7.3 PackedScene 使用边界

`PackedScene.instantiate()` 只应出现在：

```text
Presentation
ViewFactory
SceneFactory
VfxFactory
UIFactory
```

不要出现在 Core。

Core 只输出：

```text
SpawnRequested(entity_id, entity_type_id, position)
```

Presentation 决定：

```text
entity_type_id -> enemy_view.tscn -> instantiate -> add_child
```

---

## 8. 世界事实与碰撞的轻量处理

轻量版不强制完整 `WorldSnapshotAdapter`，但要先定权威模式。

### 8.1 Core 权威位置

适合网格、回合、Roguelike、轻量 RPG。

```text
Core 决定位置。
Godot Node 只表现位置。
Area2D / RayCast 只辅助显示或拾取。
```

这是轻量版最推荐的默认模式。

### 8.2 Godot 权威空间

适合动作、平台跳跃、强物理。

```text
CharacterBody2D / CharacterBody3D 决定移动和碰撞结果。
GodotInputAdapter 或 MovementAdapter 把移动事实传给 Core。
Core 仍裁定血量、资源、任务、状态、胜负。
```

注意：这种模式更容易出现 Core 状态和 Node 状态不一致，后续最好升级到 Godot 完整治理版的 WorldSnapshotAdapter。

### 8.3 轻量 Snapshot

可以只传最小事实：

```text
nearby_interactables
current_contact_ids
visible_target_ids
current_zone_id
```

不要一开始就做很复杂的物理抽象。先让一条玩法链路跑通。

---

## 9. 轻量存档

早期只保存最小权威状态。

```text
SaveGame:
  save_version
  tick_index
  seed
  current_scene_id
  game_state
```

规则：

- 存 Core 状态，不存 Node。
- 存 ID，不存 PackedScene。
- 存配置版本，不直接存 Resource 实例。
- UI 展开状态、动画状态、音效状态一般不存。

读档流程：

```text
读取 SaveGame
-> 恢复 GameState
-> 加载对应 game_scene / level_scene
-> Presenter 根据 GameState 重建 Node
```

轻量阶段可以先用 JSON；复杂后再考虑二进制、压缩、加密或版本迁移。

---

## 10. 轻量测试策略

### 10.1 必须测

只测试已经确认要保留的核心规则。

```text
命令是否合法
移动是否改变状态
交互是否产生事件
伤害是否正确扣除
死亡是否产生事件
胜负是否能触发
```

### 10.2 可以暂时不测

```text
动画是否好看
音效是否准时
UI 动效
镜头震动
粒子表现
临时手感参数
```

### 10.3 最小测试入口

可以选择：

```text
GDScript 自建 tests/run_core_tests.gd
GUT / gdUnit4
C# NUnit / xUnit
手动 smoke scene
```

命令示例：

```bash
godot --headless --path . --script res://tests/run_core_tests.gd
```

边界检查示例：

```bash
python tools/check_core_boundaries.py
```

轻量版至少要检查 `scripts/core` 里没有：

```text
extends Node
Input.
get_tree(
PackedScene
ResourceLoader
AudioStream
AnimationPlayer
NodePath
```

---

## 11. 轻量功能拆分

### F001 菜单进入游戏

目标：

- `main_menu.tscn` 有开始按钮。
- 点击后进入 `game_scene.tscn`。
- `GodotRuntimeHost` 启动。

完成标准：

- 菜单能进入游戏。
- 游戏能返回菜单或退出。
- 启动参数可追踪。

### F002 Runtime + Core Tick

目标：

- 建立 `LocalGameRuntime`。
- 建立 `Simulation.tick()`。
- 每个 `_physics_process` 推进一次或按配置 TickRate 推进。

完成标准：

- TickIndex 增加。
- GameState 由 Core 更新。
- Runtime 不计算核心规则。

### F003 玩家输入命令

目标：

- 建立 InputMap。
- 输入转 `InputCommand`。
- 命令进入 Core。

完成标准：

- 按键不直接移动 PlayerView。
- Core 接受或拒绝命令。
- DebugLog 能看到命令。

### F004 状态驱动表现

目标：

- PlayerView 根据 GameState 更新位置或动画。
- HUD 根据 GameState 更新。
- Core Event 触发表现反馈。

完成标准：

- View 不改权威状态。
- HUD 与 Core 状态一致。

### F005 一条玩法链路

目标：

至少完成一条链路：

```text
输入 -> Core 规则 -> 状态变化 -> 事件 -> Godot 表现 -> HUD -> 结果
```

示例：

```text
移动到物体附近 -> 按交互 -> 获得资源 -> HUD 更新 -> 物体消失或变为已收集
```

完成标准：

- 可以从开始玩到一个明确结果。
- 关键规则在 Core 中。
- DebugLog 能定位问题。

### F006 最小 AI 或系统对象

目标：

- 一个敌人、NPC 或系统对象通过命令参与玩法。

完成标准：

- AI 不直接改状态。
- AI 输出命令或系统命令。
- Core 统一裁定。

### F007 最小导出冒烟

目标：

- 配置导出 preset。
- 生成本地导出包。
- 手动跑通主流程。

完成标准：

- 导出包能启动。
- 能进入游戏。
- 能完成首条玩法链路。
- 导出产物不提交。

---

## 12. 轻量里程碑

```text
O00 建立 Godot 项目和目录
-> O01 main_menu.tscn -> game_scene.tscn
-> O02 GodotRuntimeHost + Simulation.tick()
-> O03 InputMap -> InputCommand -> CommandBuffer
-> O04 GameState -> PlayerView / HUD
-> O05 一条核心玩法链路
-> O06 一个 AI / NPC / 系统对象
-> O07 DebugLog + 最小 Core 测试
-> O08 本地导出冒烟
```

每一步都要保持：

```text
能运行。
能看见结果。
能定位问题。
不要为了架构完整而阻塞玩法验证。
```

---

## 13. 升级到 Godot 完整治理版的触发条件

出现以下任意情况，就应该从轻量版升级：

```text
Core 状态字段明显增多。
同 Tick 命令冲突开始难以解释。
AI 行为需要复现和测试。
场景碰撞、Area、RayCast 事实越来越多。
Godot Node 状态和 Core 状态开始不一致。
存档需要兼容旧版本。
配置资源越来越多。
调试日志不够用了。
导出和冒烟需要自动化。
```

升级顺序：

```text
1. 明确权威归属：Core 位置权威 / Godot 空间权威 / 混合权威。
2. 拆出 WorldSnapshotAdapter。
3. 拆出 AgentRuntime。
4. 拆出 Config Resource -> DTO -> Validator。
5. 加 SaveGameVersion 和 Migrator。
6. 加结构化 Trace。
7. 加导出和 Smoke 验证。
```

---

## 14. Unity 到 Godot 的轻量替换表

| 原 Unity 表达 | Godot 轻量版表达 |
|---|---|
| `Assets/` | `scenes/`、`scripts/`、`resources/`、`assets/` |
| `Prefab` | `PackedScene` / `.tscn` |
| `MonoBehaviour` | 挂在 Node 上的 `.gd` / C# 脚本 |
| `FixedUpdate` | `_physics_process(delta)` |
| `Update` | `_process(delta)`，主要做表现插值 |
| `ScriptableObject` | 自定义 `Resource` / `.tres` |
| `Input System` | `InputMap` + `Input` + UI 信号 |
| `SceneManager` | `SceneTree` / 自建 `SceneRouter` |
| `EditMode Test` | Core 单元测试 / Headless test runner |
| `PlayMode Test` | Godot scene smoke test |
| `UnityEngine 禁止` | Core 禁止 Node、Input、SceneTree、PackedScene、ResourceLoader 等 |

---

## 15. 轻量版最终验收

首个可玩切片完成时，至少满足：

1. `main_menu.tscn` 可以进入 `game_scene.tscn`。
2. 玩家输入通过 `GodotInputAdapter` 变成 `InputCommand`。
3. `Simulation.tick()` 是规则裁定入口。
4. `GameState` 能驱动 PlayerView 和 HUD。
5. 至少一条玩法链路可完成。
6. 至少一个 Core 规则有自动测试或可重复测试脚本。
7. DebugLog 能看到 Tick、命令、状态变化和事件。
8. Godot 本地导出可以启动并跑通主流程。

一句话标准：

```text
Godot 负责呈现和场景运行；Core 负责规则结果；两者通过 Runtime 和 Adapter 相连。
```
