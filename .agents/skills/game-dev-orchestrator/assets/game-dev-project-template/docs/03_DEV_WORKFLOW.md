# 03_DEV_WORKFLOW.md

本文档定义开发流程、架构边界、AI 协作、叙述式 TDD、Git 和测试规则。

## AI 上下文与记忆管理

项目采用“短启动文件 + 按需读取源文档”的协作方式：

- `AGENTS.md` 只保留项目不变量、硬边界和收尾要求。
- 本文档是架构、测试、Git、任务日志和验证规则的权威来源。
- 玩法事实只从 `docs/01_GAME_DESIGN.md` 读取。
- 阶段优先级只从 `docs/02_BACKLOG.md` 和 `docs/tasks/MVP_EXECUTION_ORDER.md` 读取。
- AI 不应因为记忆中出现过旧规则就直接执行；每次实现前应读取当前任务相关源文件。

## 核心架构

推荐边界：

```text
Input Command -> Authority Runtime -> Pure Core Rules -> State Snapshot + Game Event -> Godot Scene/UI Presentation
```

如果是联机项目：

```text
Client 只发送输入意图
Host / Server 执行权威规则
Core 负责纯规则模拟
Godot Multiplayer / Adapter 负责同步
Scene / UI / Presentation 负责画面、音效、UI 和反馈
```

如果是单机项目：

```text
Player Input -> Local Authority Runtime -> Core -> Presentation
```

## 推荐目录结构

```text
[PROJECT_NAME]/
├── project.godot
├── Game/
│   ├── Core/
│   ├── Gameplay/
│   ├── Systems/
│   ├── UI/
│   └── Utilities/
├── Scenes/
│   ├── Main/
│   ├── Levels/
│   └── Test/
├── Assets/
│   ├── Art/
│   └── Audio/
├── Addons/
├── Tests/
│   ├── Unit/
│   └── Scene/
├── docs/
├── tools/
└── build/
```

## Core 层规则

Core：

- 只写纯规则。
- 不引用 Godot 节点、场景树、输入、UI、音频、渲染、物理表现或网络 API。
- 不引用网络。
- 不引用 UI。
- 可用命令行测试快速验证。
- 负责所有权威结果。

禁止在 Core 中出现 `Node`、`Control`、`SceneTree`、`PackedScene`、`MultiplayerSynchronizer`、`Input`、`AudioStreamPlayer`、`AnimationPlayer`、`CharacterBody*`、`Area*`、`RigidBody*` 等运行时表现对象。

## Godot / UI 层规则

Godot 场景层负责：

- 场景和对象生命周期。
- 输入采集。
- 网络同步。
- 状态映射。
- UI、动画、音效、特效。
- 场景冒烟测试和 headless 项目加载验证。

禁止在 Godot 场景脚本、UI 或 Autoload 中直接写核心规则结果裁定。

## Adapter 边界

Adapter 只做翻译：

```text
Godot Input -> Core InputCommand
Core State -> Godot ViewModel / Network State
Core Event -> Presentation Feedback
```

Adapter 不应该写：

- 伤害公式。
- 胜负判断。
- 资源采集裁定。
- 道具效果。
- 经济结算。
- 存档合法性。

## 推荐 Tick / Update 顺序

固定顺序：

```text
1. 收集输入命令
2. 验证输入合法性
3. 更新 AI / NPC 命令
4. 处理移动意图
5. 处理交互
6. 处理资源 / 道具
7. 处理状态持续效果
8. 处理冲突 / 战斗
9. 计算结果
10. 处理失败 / 死亡 / 完成
11. 更新世界状态
12. 判断胜负或阶段切换
13. 输出事件
14. 同步或刷新表现
```

除非明确修改设计，否则不要随意打乱顺序。

## 输入、状态、事件三分法

### Input Command

玩家想做什么，例如移动、攻击、交互、使用道具、取消动作。

### State Snapshot

现在世界是什么状态，例如位置、生命值、资源数量、阶段、胜者。

### Game Event

刚刚发生了什么，例如命中、死亡、拾取、使用物品、关卡结束。

## 叙述式 TDD 硬性流程

核心规则任务必须使用：

```text
行为叙述式 Red 测试 -> Green 最小实现 -> Refactor -> 测试 -> 提交
```

Red 阶段测试代码必须包含：

- 中文 Given / When / Then 行为注释。
- Arrange / Act / Assert。
- 正式断言。
- 可验证的失败结果。
- 不得修改生产代码让测试提前通过。

## 任务流程分级

### 快速修复流程

适用：

- 明确的 UI / Presentation / Adapter 初始化或显示 bug。
- 单文件或少量文件修改。
- 不改变 Core 玩法规则、权威裁定、网络协议、任务顺序或架构边界。

流程：

1. 定位根因并做最小修复。
2. 运行最窄验证。
3. 保留人工试玩验证点。
4. 写任务日志并提交。

### 标准实现流程

适用：

- Core 规则变化。
- 输入、资源、战斗、胜负、AI 等会改变行为的任务。
- Network / Adapter 同步链路变化。

流程：

1. Given / When / Then 叙述式 Red 测试。
2. Green 最小实现。
3. 必要重构。
4. 运行对应测试命令。
5. 新增任务日志、刷新生成物、本地 commit。

### 重型流程

适用：

- 新里程碑。
- 新系统或跨层架构变化。
- 新第三方库、开源组件、构建发布、CI、测试基础设施。

流程：

1. 先检查现有文档和代码边界。
2. 搜索成熟方案或官方最佳实践。
3. 写简短执行计划。
4. 分阶段验证和提交。

## 测试策略

### Core 规则测试

```powershell
[CORE_TEST_COMMAND]
```

适合测试：

- 资源、道具、状态变化。
- 战斗、死亡、胜负。
- AI 决策。
- Tick 顺序。
- 边界条件。

### Godot / Editor 测试

适合测试：

- 配置转换。
- Adapter 映射。
- PackedScene / Scene / NodePath 引用。
- Resource 数据。
- Core 不引用 Godot 场景、网络、输入、UI、音频、渲染或物理表现 API 的检查。

### 场景冒烟测试

只测基础链路：

- 场景能启动。
- 玩家或主控对象生成。
- 输入能进入权威运行时。
- 状态能映射回表现层。
- 事件能触发反馈。
- 对局或关卡能结束。

## 架构守门检查

PowerShell：

```powershell
powershell -ExecutionPolicy Bypass -File tools/check_core_boundaries.ps1 -CorePath "Game/Core"
```

Core 禁止引用 Godot 场景、网络、输入、UI、音频、渲染和物理表现 API。按项目实际技术栈扩展 `tools/check_core_boundaries.ps1`。

## Git 分支规则

默认使用：

```text
main + feature 分支
```

分支命名：

```text
feature/m00-setup-workflow
feature/m01-core-and-tests
feature/m02-godot-vertical-slice
feature/m03-gameplay-loop
feature/m04-ui-feedback
feature/m05-build-qa-release
```

## 提交规范

推荐提交格式：

```text
<milestone>: <中文简短说明>
```

每次提交前必须说明：

- 改了哪些文件。
- 运行了哪些测试命令。
- 是否通过。
- 本地 commit 信息。

默认只提交本阶段相关改动，不执行 `git push`。

## AI 代码变更追溯日志

AI 修改以下内容后，必须自动新增或修改 `docs/tasks/logs/YYYY/MM/*.json`：

- 生产代码。
- 测试代码。
- 场景、PackedScene、资源、`project.godot`、导出预设、配置。
- 工具脚本。
- 会改变开发流程、架构边界、任务规则或测试要求的文档。

固定收尾流程：

```powershell
python tools/new_task_log.py --title "任务标题" --actor "codex" --slug "short-slug"
python tools/update_task_logs.py
```

`docs/tasks/ai-change-log.json` 和 `docs/tasks/AI_CHANGELOG.html` 是生成文件，不手写维护。

## 功能设计可视化看板

```powershell
python tools/update_feature_docs.py
```

生成：

```text
docs/features/feature-index.json
docs/features/FEATURES.html
```

## 构建产物提交规则

不提交：

- `.godot/`
- `.import/`（仅 Godot 3 项目）
- `Temp/`
- `Obj/`
- `Build/`
- `Logs/`
- `.mono/`
- 构建产物。
- 本地缓存。

Godot 4 项目通常应提交 `project.godot`、`.tscn` / `.tres` / `.gd` / `.cs`、源素材和必要的 `.uid` 文件；不要提交 `.godot/` 编辑器缓存或导出包。

## 人工试玩验证规则

需要人工验证的内容：

- 操作手感。
- UI 提示是否清楚。
- 反馈是否及时。
- 数值节奏是否合理。
- AI / NPC 行为是否可接受。
- 构建包是否可运行。

人工试玩结果写入本轮任务日志。

