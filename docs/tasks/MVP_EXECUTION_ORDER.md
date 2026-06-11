# MVP 执行顺序

本项目当前优先采用 [../单机规则型游戏开发框架_Godot轻量切片版.md](../单机规则型游戏开发框架_Godot轻量切片版.md)。项目尚未正式启动，因此当前顺序先建立文档和通用系统落点；Game Jam 题目明确后，再接 Runtime、输入、Core 和首条玩法链路。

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
-> O08 F009 导出检查和本地冒烟准备 [In Progress]
-> O09 题目公布后：Runtime + Core Tick
-> O10 题目公布后：玩家输入命令
-> O11 题目公布后：GameState -> PlayerView / HUD
-> O12 题目公布后：一条核心玩法链路
-> O13 题目公布后：DebugLog + 最小 Core 测试
-> O14 题目公布后：一个 AI / NPC / 系统对象
-> O15 题目公布后：本地导出冒烟
```

## O00 F001 工程基础与文档基线

状态：Done

目标：

- 补齐 `00_PROJECT_BRIEF.md` 到 `06_FEATURE_DESIGN.md`。
- 补齐 `docs/features/` 和 `docs/tasks/` 的说明与模板。
- 让当前阶段、非目标、目录职责、候选通用系统和验证方式可追踪。

验证：

- Markdown 链接指向真实文件。
- 文档不预设正式玩法。
- 文档中的当前场景、Godot 配置和目录与仓库一致。
- 已用 Godot MCP 4.6.3 Mono 运行 `res://scenes/simple_mcp_scene.tscn`，输出无错误。

## O01 F002 输入系统

状态：Done

目标：

- 预留通用 InputMap：移动、确认、取消、暂停。
- 明确 Input Adapter 只生成请求或命令，不直接改状态。
- 后续玩法动作等题目明确后再补。

当前进度：

- 已接入键盘基础映射。
- 已新增 Debug 输入适配脚本，输入触发时只输出请求日志。
- 已挂到默认验证场景。
- 已新增输入冒烟验证场景，覆盖 7 个通用动作的 pressed / released 请求。

验证：

- Godot 编辑器检查 InputMap。
- 运行场景后手动确认通用动作能被捕获。
- 已用 Godot MCP 运行 `res://tests/input/input_smoke_validation.tscn`，输出 `[InputSmokeValidation] Passed. requests=14`，errors 为空。
- 已用 Godot MCP 运行 `res://scenes/simple_mcp_scene.tscn`，`InputDebugAdapter` 正常启动，errors 为空。
- 已运行 `dotnet build SandBox.csproj --no-restore`，编译通过；离线环境保留 NuGet 漏洞数据 `NU1900` 警告。

## O02 F003 场景切换

状态：Done

目标：

- 主菜单可以进入游戏场景。
- 游戏中可以通过 Runtime / SceneRouter 返回主菜单。
- 场景路径失败时有错误或日志。

当前进度：

- 已新增主菜单、游戏占位场景和 `SceneRouter`。
- 已把默认主场景切到 `res://scenes/main_menu.tscn`。
- 主菜单按钮请求进入游戏场景，游戏场景按钮请求返回主菜单。
- 当前不接键盘快捷切换，避免和后续暂停 / UI 导航边界混淆。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过；保留离线 `NU1900` 警告。
- Godot MCP 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn`：通过，errors 为空。
- Godot MCP 运行默认主场景和 `res://scenes/game_scene.tscn`：均可启动，errors 为空。

## O03 F004 UI 系统

状态：Done

目标：

- 游戏中有 HUD、暂停菜单、弹窗 / Toast、Debug 面板的基础结构。
- UI 控件只发请求，不直接改权威状态。
- 后续 Runtime / GameState 可以接入 `HudPresenter.apply_state(state, events)`。

当前进度：

- 已接入 Franuka RPG UI pack 的 2x 图集和两套像素字体作为占位素材，并记录来源和授权。
- 主菜单引用占位 Theme、面板和按钮样式。
- 游戏场景实例化 HUD 和暂停菜单。
- HUD 提供只读状态显示、Toast、Modal 和暂停请求信号。
- 暂停菜单提供恢复请求和返回主菜单请求信号；实际暂停调度留给 F005。
- 已新增 UI 冒烟验证场景，覆盖资源加载、HUD 状态刷新、Modal 打开 / 关闭和 PauseMenu 打开 / 关闭。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过；离线环境保留 NuGet `NU1900` 警告。
- Godot MCP 运行 `res://tests/ui/ui_smoke_validation.tscn`：通过，errors 为空。
- Godot MCP 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn`：通过，errors 为空。
- Godot MCP 运行 `res://scenes/main_menu.tscn` 和 `res://scenes/game_scene.tscn`：均可启动，errors 为空。

## O04 F005 暂停流程

状态：Done

目标：

- 暂停、恢复、返回主菜单、退出游戏由 Runtime 统一调度。
- 输入和 UI 只发暂停请求。

当前进度：

- `GameSceneController` 维护 `IsPaused`，统一切换 `SceneTree.Paused`。
- HUD 暂停按钮和 `pause` 输入都进入 Runtime 暂停请求。
- 暂停菜单恢复会清理暂停状态，返回主菜单前也会先解除暂停。
- 已新增 `res://tests/pause_flow/pause_flow_smoke_validation.tscn`。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过，0 warnings，0 errors。
- headless 运行 `res://tests/pause_flow/pause_flow_smoke_validation.tscn`：通过。
- headless 运行 `res://tests/ui/ui_smoke_validation.tscn`：通过。
- headless 运行 `res://tests/scene_flow/scene_flow_smoke_validation.tscn`：通过。
- headless 运行 `res://scenes/game_scene.tscn`：通过。

限制：

- 不实现依赖具体题目的玩法命令。
- 不把暂停菜单写成规则裁定入口。

## O05 F006 配置管理

状态：Done

目标：

- 明确并实现音量、窗口模式、分辨率、语言等用户偏好的最小读写契约。

当前进度：

- 已新增 `UserSettings`，集中保存 F006 默认字段、字段校验和 JSON 序列化。
- 已新增 `UserSettingsStore`，固定使用 `user://settings.json` 作为用户偏好读写入口。
- 配置文件不存在、字段缺失、字段类型错误、数值越界、枚举未知或 JSON 损坏时会回退默认值或夹取，不阻止项目启动。
- 已新增 `res://tests/config/config_smoke_validation.tscn`，覆盖默认值、缺失字段、非法字段、损坏 JSON 和 snake_case 序列化。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过，0 warnings，0 errors。
- Godot MCP 运行 `res://tests/config/config_smoke_validation.tscn`：通过，输出 `[ConfigSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://scenes/main_menu.tscn`：可启动并输出 `[MainMenu] Ready.`。

限制：

- 不接设置 UI、暂停菜单或 AudioManager。
- 不把用户配置写入 `project.godot` 或 `res://`。
- 不处理 gameplay 存档、账号、云同步或敏感信息。

## O05a F010 多语言切换

状态：Done

目标：

- 基于 F006 的 `language` 字段补充中英文切换。
- 使用 Godot `TranslationServer` 和 UTF-8 翻译表刷新主菜单、游戏占位场景、HUD 和暂停菜单的通用 UI 文案。

当前进度：

- 已新增 `assets/localization/ui.csv` 作为第一版 UI 翻译表。
- 已新增 `LocalizationService` 和 `LocalizationKeys`，负责注册翻译、解析 `auto` / `zh_CN` / `en` 和缺 key 回退。
- 主菜单已新增语言切换按钮，用户选择写回 `user://settings.json` 的 `language` 字段。
- 游戏占位场景、HUD 和暂停菜单已接入本地化 key。
- 已新增 `res://tests/localization/localization_smoke_validation.tscn`。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过，0 warnings，0 errors。
- Godot MCP 运行 `res://tests/localization/localization_smoke_validation.tscn`：通过，输出 `[LocalizationSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://tests/ui/ui_smoke_validation.tscn`：通过，输出 `[UiSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://scenes/main_menu.tscn` 和 `res://scenes/game_scene.tscn`：均可启动，errors 为空。

限制：

- 不新增正式剧情、玩法文本或完整设置菜单。
- 不引入第三方本地化框架。

## O05b F011 主菜单选项入口

状态：Done

目标：

- 已将当前主菜单独立语言按钮迁入主菜单选项的设置页。
- 已实现开始游戏、选项、退出游戏，以及设置、控制、显示、开发人员名单分类。

当前进度：

- 已实现 `scenes/main_menu.tscn` 和 `ui/menus/MainMenu.cs` 中的选项主面板、设置小面板、语言小面板、占位小面板和拖拽标题栏。
- 已新增 `tests/ui/main_menu_options_smoke_validation.tscn` 覆盖 F011 基础交互。

限制：

- 不把 F011 当作完整设置系统；控制、显示和开发人员名单仍是占位页。
- 不在本切片扩大到完整控制改键、显示设置、音频设置或正式鸣谢系统。

## O06 F007 音频系统

状态：Done

目标：

- 明确 BGM、SFX、UI 音效的播放入口和总线划分方向。

当前进度：

- 已新增 `default_bus_layout.tres`，包含 `Master`、`BGM`、`SFX`、`UI` 总线。
- 已新增 `AudioManager` Autoload，启动时应用 F006 音量配置，并提供 BGM / SFX / UI 请求入口。
- 主菜单设置面板已接入 Master / BGM / SFX / UI 四个音量滑杆，调整后写回 `user://settings.json` 并立即应用。
- 已新增 `res://tests/audio/audio_smoke_validation.tscn`。

验证：

- `dotnet build SandBox.csproj --no-restore`：通过。
- Godot MCP 运行 `res://tests/audio/audio_smoke_validation.tscn`：通过。
- Godot MCP 运行 `res://tests/ui/main_menu_options_smoke_validation.tscn`：通过。

限制：

- 不制作正式音乐和音效。
- 当前播放请求只记录分类、ID 和目标总线；缺少正式资源时记录诊断并跳过播放。

## O07 F008 资源组织

状态：Done

目标：

- 明确资源目录、命名和第三方资源放置规则。
- 记录当前 UI 占位素材、本地化 CSV 和临时表现素材的归档边界。

当前进度：

- 已建立 `assets/README.md`、`assets/third_party/sources.md` 和第三方许可证目录。
- 已记录 Franuka RPG UI pack 来源和授权。
- 已在 F008 中明确 `assets/localization/ui.csv`、`ui/theme/textures/` 和 `ui/` 顶层临时 PNG 的当前状态。

限制：

- 不提前制作正式资源体系。
- 不提交第三方素材或导出产物。

## O08 F009 导出检查和本地冒烟准备

状态：In Progress

目标：

- 记录目标平台待定。
- 当前已有 Windows Desktop 基础 `export_presets.cfg`，后续确认导出模板和目标平台。
- 建立导出前检查、目录规则和本地导出包不提交的规则。
- 执行本地导出和导出包启动冒烟后，再把 F009 收口为 Done。

限制：

- 题目和平台未定前不承诺正式发布流程。
- 当前不声明已完成完整导出验证。

## 后续衔接

Game Jam 题目明确后，O09 起按轻量框架继续推进：

- Runtime 建立 `LocalGameRuntime` 和 `Simulation.tick()`。
- 输入通过 `GodotInputAdapter` 生成 `InputCommand`。
- Presenter 把 `GameState` 和 `GameEvents` 映射到 HUD 和 View。
- 首条玩法链路完成后，用 Debug Panel 验证 tick、命令、事件和状态变化。
