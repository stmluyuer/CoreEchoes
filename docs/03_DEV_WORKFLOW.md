# 开发工作流

本文档定义 SandBox 当前阶段的开发协作、架构边界、实现流程、验证方式和 Git 约定。项目仍处于 Godot 4.x 早期模板 / Game Jam 前准备阶段，因此本文件采用轻量规则：先保证首个可运行切片能稳定推进，再在玩法明确后升级治理强度。

## 适用范围

- 当前主场景是 `res://scenes/main_menu.tscn`，只用于验证通用菜单、场景切换、UI、暂停、配置和本地化等工程基础。
- 当前优先采用 [单机规则型游戏开发框架_Godot轻量切片版.md](./单机规则型游戏开发框架_Godot轻量切片版.md)。
- 当前已完成 F001 到 F006、F008、F010 和 F011；F007 音频系统是下一项通用系统候选，F009 导出检查仍需本地冒烟收口。
- 本文档只定义开发流程，不预设正式玩法、数值、关卡、资源体系或发布目标。

## AI 上下文读取顺序

每次开始任务前，按任务规模读取最少必要文档：

1. 先读 [README.md](../README.md)、[docs/README.md](./README.md)、[00_PROJECT_BRIEF.md](./00_PROJECT_BRIEF.md) 和 `project.godot`。
2. 判断当前任务是否涉及正式玩法；若涉及，先读或补 [01_GAME_DESIGN.md](./01_GAME_DESIGN.md)。
3. 做优先级和下一步判断时读 [02_BACKLOG.md](./02_BACKLOG.md) 与 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md)。
4. 做功能设计时读 [06_FEATURE_DESIGN.md](./06_FEATURE_DESIGN.md) 与对应 `docs/features/Fxxx-*.md`。
5. 涉及目录职责时读 [04_PROJECT_STRUCTURE.md](./04_PROJECT_STRUCTURE.md)。
6. 涉及架构、测试、Git、日志或验证时读本文档。

不要默认通读全部历史文档。若任务只影响文档，就优先做 Markdown 清晰度和路径检查；若任务影响场景或代码，再补充 Godot 运行验证。

## 当前架构底线

轻量阶段采用单机本地权威模型：

```text
Godot 输入 / UI 请求
-> InputCommand / Runtime Request
-> LocalGameRuntime
-> Simulation.tick()
-> GameState + GameEvents
-> Presenter / HUD / View / DebugLog
```

必须守住的边界：

- 输入只表达意图，不直接改权威状态。
- UI、HUD、菜单、View、Presenter 只负责展示、导航、请求和反馈。
- Core / Simulation 负责血量、资源、背包、任务、胜负、奖励、死亡等规则裁定。
- Runtime 负责调度 Tick、暂停、场景切换、命令缓冲和状态分发，不把规则写散。
- Godot `Node`、`Control`、`PackedScene`、`Texture2D`、`AudioStream`、`AnimationPlayer` 不进入 Core 状态。

如果某个原型切片临时把规则写在 Godot 节点里，必须在任务说明或交付记录中标记为临时债务，并说明后续迁入 Core 的条件。

## 推荐目录演进

当前仓库保持简单，不为未实现系统提前创建空目录。新增内容时优先按功能需要逐步演进：

```text
scenes/
  main_menu.tscn
  game_scene.tscn
game/
  runtime/
  input/
  config/
  localization/
ui/
resources/
tests/
```

目录职责：

| 目录 | 职责 | 边界 |
|---|---|---|
| `core/` | 纯规则、状态、命令、事件、Simulation、基础接口和工具 | 不引用具体 Godot 场景、UI 或对象私有资源 |
| `game/` | 当前通用 runtime、input、config 和 localization 入口；后续再承接玩家、敌人、道具、关卡和玩法系统 | 不存放全局插件或导出产物 |
| `ui/` | 菜单、HUD、弹层、Toast、Theme 和通用控件；Debug Panel 尚未实现 | 只发请求和显示结果 |
| `autoload/` | 跨场景常驻服务入口 | 不承载对象私有逻辑或临时玩法规则 |
| `resources/` | Theme、配置和可复用数据资源 | 不存放本地导出产物 |
| `tests/` | 规则测试、调试场景和冒烟验证 | 不作为正式玩法入口 |

Godot 官方文档提醒项目结构没有唯一标准，建议按项目工作方式组织文件；本项目当前优先按系统职责组织，等玩法稳定后再按 feature 或场景归并。

## 功能设计流程

新增正式功能前，先确认是否需要功能文档，并按风险升级：

1. 正式玩法、Core 规则、跨 UI / Runtime / Core 的系统、存档、资源管线、调试系统、导出或发布流程，创建或更新 `docs/features/Fxxx-*.md`。
2. 小型 UI 调整、文案修正、单点 bugfix、临时验证和不改变系统边界的文档整理，不强制新增功能文档；在交付说明中写清楚验收点即可。
3. 功能文档描述目标、非目标、影响层、权威风险、用户流程、数据 / 配置、验收标准和验证方式。
4. 任务文档只描述执行顺序、切片、阻塞、验证和交付状态。
5. 不把完整玩法规则复制到任务日志或功能索引里。

当前优先级以 [02_BACKLOG.md](./02_BACKLOG.md) 和 [tasks/MVP_EXECUTION_ORDER.md](./tasks/MVP_EXECUTION_ORDER.md) 为准；不要因为新增文档自动扩大 P0 范围。

## 实现流程分级

默认采用能说明清楚、能验证结果的最轻流程；只有当任务风险增加时，才升级到更重的计划、日志和交付模板。

### 极轻流程

适用：

- 问答、方案判断、上下文梳理。
- typo、文案、小型 Markdown 修正。
- 不改变项目事实或系统边界的小型文档整理。
- 补充索引、路径、验收标准或协作约定中的轻量条目。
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

1. 说明影响层：规则、场景、UI、资源、工具或文档。
2. 明确最小验收标准。
3. 实现最小可运行切片。
4. 运行最窄验证：Godot 打开项目、运行主场景、或对应脚本 / 场景冒烟。
5. 交付时记录验证结果和剩余风险；需要任务日志时优先使用简化记录。

### Core 规则流程

适用：

- 会改变血量、资源、背包、胜负、任务、AI、状态效果或其他权威结果的任务。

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

当前项目还没有完整测试框架，但已有多组 Godot 场景级轻量冒烟验证。验证按变更类型选择最窄可用方式：

| 变更类型 | 推荐验证 |
|---|---|
| 文档 | 检查 Markdown 结构、路径、链接和项目事实一致性 |
| `project.godot` | 用 Godot 4.x 打开项目，确认无升级或导入错误 |
| 场景 | 运行对应场景，确认无加载错误、节点引用缺失或脚本错误 |
| UI | 检查主菜单、HUD、暂停、弹层、Toast 的显示和请求链路；Debug Panel 等实现后再纳入 |
| 分辨率适配 | 检查 `display/window/stretch` 配置和关键 UI 锚点，运行 `res://tests/resolution/resolution_smoke_validation.tscn` |
| Core 规则 | 运行未来 `tests/` 中的快速规则测试 |
| Adapter / Presenter | 用 mock 状态确认输入转换和显示映射，不直接改 Core 状态 |
| 导出 | 当前已有 Windows Desktop preset；提交前检查敏感字段，目标平台明确后运行本地导出和启动冒烟 |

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

要点：

- `DOTNET_ROOT` 指向本地临时放置的 `tools/dotnet`。
- `PATH` 需要包含该 `tools/dotnet`，让 Godot .NET 能找到 `dotnet`。
- `XDG_DATA_HOME`、`XDG_CONFIG_HOME` 和 `XDG_CACHE_HOME` 指向仓库内 `.godot-xdg/`，避免 Godot 在受限服务器环境中写入用户主目录失败。
- 成功启动时至少应输出 Godot 引擎版本，并以退出码 `0` 结束。

### 服务器截图验证

无图形界面服务器需要确认实际画面时，不建议用外部截屏工具直接截 Xvfb 根窗口；它可能截到 Godot 启动画面或空黑屏。推荐做法是：

1. 使用 Xvfb 提供虚拟显示。
2. 使用 Mesa 软件渲染，设置 `LIBGL_ALWAYS_SOFTWARE=1`。
3. 让 Godot 加载目标场景。
4. 从 Godot Viewport 调用 `get_texture().get_image().save_png()` 保存截图。

当前环境示例依赖：

```bash
dnf install -y xorg-x11-server-Xvfb ImageMagick mesa-dri-drivers mesa-libEGL mesa-libgbm
```

一次性截图脚本可放在 `/tmp/capture_project_screenshot.gd`，不要作为正式项目脚本提交：

```gdscript
extends SceneTree

const SCENE_PATH := "res://scenes/main_menu.tscn"
const OUTPUT_PATH := "/root/sandbox/screenshots/main_menu_2026-05-27.png"

func _initialize() -> void:
	root.size = Vector2i(1920, 1080)

	var packed_scene: PackedScene = ResourceLoader.load(SCENE_PATH, "PackedScene")
	if packed_scene == null:
		push_error("Could not load scene: %s" % SCENE_PATH)
		quit(1)
		return

	var scene: Node = packed_scene.instantiate()
	root.add_child(scene)
	current_scene = scene
	call_deferred("_capture_after_draw")

func _capture_after_draw() -> void:
	await process_frame
	await process_frame
	await process_frame

	var image := root.get_texture().get_image()
	var error := image.save_png(OUTPUT_PATH)
	if error != OK:
		push_error("Could not save screenshot: %s error=%s" % [OUTPUT_PATH, error])
		quit(1)
		return

	print("Saved screenshot: %s" % OUTPUT_PATH)
	quit(0)
```

运行命令：

```bash
xvfb-run -a -s "-screen 0 1920x1080x24" \
  env GODOT_SILENCE_ROOT_WARNING=1 \
  LIBGL_ALWAYS_SOFTWARE=1 \
  DOTNET_ROOT=/root/sandbox/tools/dotnet \
  PATH=/root/sandbox/tools/dotnet:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin \
  XDG_DATA_HOME=/root/sandbox/.godot-xdg/data \
  XDG_CONFIG_HOME=/root/sandbox/.godot-xdg/config \
  XDG_CACHE_HOME=/root/sandbox/.godot-xdg/cache \
  /root/sandbox/tools/godot --path /root/sandbox --script /tmp/capture_project_screenshot.gd
```

输出文件示例：

```text
/root/sandbox/screenshots/main_menu_2026-05-27.png
```

注意：

- `screenshots/` 已在 `.gitignore` 中忽略，只用于本地视觉检查。
- 服务器缺少音频库时可能出现 ALSA / PulseAudio 警告，Godot 会回退到 dummy audio；只做截图时通常可接受。
- 若普通 `--headless` 模式保存 Viewport 图像得到空图，说明当前使用 dummy 渲染，应改用上面的 Xvfb + Mesa 软件渲染路径。

## 人工冒烟清单

UI 系统完成前后，至少保留以下人工检查点：

- 项目能打开并运行默认主场景。
- 主菜单可以进入游戏场景。
- 主菜单选项面板可以打开、切换设置 / 控制 / 显示 / 开发人员名单占位页并关闭。
- 游戏中 HUD 有稳定占位或状态显示。
- 暂停菜单可以打开、继续和返回。
- Toast / Modal 不阻塞基础流程；Debug Panel 尚未实现，等对应功能开始后再检查。
- UI 请求不会直接改写 `GameState`。

## Git 与文件提交约定

- 不重写、回滚或清理用户已有改动，除非用户明确要求。
- 每次只提交或交付当前任务相关文件；当前会话没有要求处理的并行改动、历史脏文件或其他功能切片一律保持原样。
- 发现无关未提交改动时，只需在必要时说明它们未纳入当前提交，不展开审查、修复、格式化、暂存或提交；只有当这些改动直接阻塞当前任务时，才说明阻塞并请求用户指示。
- 提交信息必须使用中文描述本次改动，后续所有本地提交、补充提交和历史提交信息修正都保持中文。
- 默认不自动创建本地 commit；只有用户明确要求、当前任务明确要求，或双方在当前会话中约定要提交时，才执行 commit。
- 永远不要自动 push。
- 不提交 Godot 缓存、本地导出包、临时构建产物、IDE 私有配置或敏感信息。
- `export_presets.cfg` 可能包含平台签名或证书相关信息，提交前必须检查是否含敏感字段。
- 遇到已有脏工作区时，先识别当前任务要触碰的文件，避免误改无关内容。

### Commit 判断

不是每次小改都需要 commit 判断。按下面规则处理：

- 不需要判断：问答、调研、方案讨论、未修改文件的工作、typo、小型文案修正和没有形成独立切片的中间态。
- 需要判断：代码、场景、资源、配置、工具、正式功能文档、跨层流程文档，或已经形成可解释、可回退的完整切片。
- 建议 commit：用户明确要求本地提交，或当前改动已经完成一个清晰切片、验证足够、文件范围可控、没有敏感信息和无关改动。
- 暂不 commit：任务仍是中间态、验证失败且未修复、改动混入无法拆分的无关内容、缺少必要验证，或用户要求不要提交。
- 拆分后 commit：一次工作包含多个独立主题，或同一轮工作中既有用户已有改动又有本次新增改动，且可以用文件或 hunk 明确分离。

执行本地 commit 前必须：

- 只 stage 本次任务相关文件。
- 复查 staged diff，不纳入无关用户改动。
- 不为了让工作区变干净而提交、回滚或整理当前任务之外的文件。
- 使用中文 commit 信息。
- 在最终交付中写明是否已 commit；若创建了任务日志，也同步记录 commit 状态。

## 工作内容提交

每次工作完成后都要给出与任务规模匹配的交付说明。这里的“提交”指交付说明或任务记录，不等同于自动执行 `git commit`。

极轻流程可以用一句话说明结果和未运行 Godot 的原因。轻量实现流程建议包含：

- 本次目标：用户请求、任务来源或对应功能 / 里程碑。
- 影响层：规则、Runtime、输入、场景、UI、资源、工具或文档。
- 改动文件：只列本次任务实际触碰的文件。
- 验证结果：实际运行过的命令、Godot / 手动检查，或未运行的明确原因。
- 剩余风险：未验证项、临时债务、阻塞和下一步建议。

重型流程或多人交接时，推荐使用 [tasks/TEMPLATE_WORK_HANDOFF.md](./tasks/TEMPLATE_WORK_HANDOFF.md)。

## 任务记录

任务日志用于记录值得追踪的 AI / Codex / 开发者工作切片，不是每次文件变更的强制手续。

按风险决定是否记录：

- 不需要任务日志：问答、调研、小型 Markdown / 文案 / typo 修正、只调整说明但不改变项目事实的文档整理。
- 建议任务日志：代码、场景、资源、配置、工具、正式功能文档，或会影响后续协作者判断的流程文档。
- 必须任务日志：Core 规则、跨层架构调整、存档、导出、发布、第三方库、测试框架、CI、大型目录调整、回滚、热修复和多步里程碑。

任务日志规则：

- 日志源文件放在 `docs/tasks/logs/YYYY/MM/*.json`，文件名建议使用 `YYYY-MM-DD-short-slug.json`。
- 日志字段参考 [tasks/TEMPLATE_TASK_LOG.json](./tasks/TEMPLATE_TASK_LOG.json)，如果后续引入 schema 或生成工具，以项目 schema / 工具为准。
- 简化记录至少包含：本次目标、改动文件、影响层、验证命令或未运行原因、风险、后续事项和 Git 状态。
- 代码、场景、资源、配置或工具变更时，若创建任务日志，必须记录实际运行过的 Godot / 测试 / 手动检查；无法运行时写明原因和后续验证建议。
- 当前仓库尚未建立自动生成工具，因此 `generated_artifacts` 可记录为未刷新或无可用生成器；后续引入生成工具后，源日志继续手写，生成的 JSON / HTML / 索引视为输出，不手工维护。
- 同一工作切片只创建一条日志；同一切片的补充验证可以更新原日志，新的功能切片、回滚或热修复创建新日志。

## 外部参考

- Godot Project organization：https://docs.godotengine.org/en/stable/tutorials/best_practices/project_organization.html
- Godot Scene organization：https://docs.godotengine.org/en/stable/tutorials/best_practices/scene_organization.html
- Godot Autoloads versus regular nodes：https://docs.godotengine.org/en/stable/tutorials/best_practices/autoloads_versus_internal_nodes.html
- Godot Version control systems：https://docs.godotengine.org/en/stable/tutorials/best_practices/version_control_systems.html
- Godot User interface：https://docs.godotengine.org/en/stable/tutorials/ui/index.html
- Godot Using Containers：https://docs.godotengine.org/en/stable/tutorials/ui/gui_containers.html
- Godot GUI skinning：https://docs.godotengine.org/en/stable/tutorials/ui/gui_skinning.html
