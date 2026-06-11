# F011 主菜单选项入口

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：场景、UI、配置、本地化、文档、测试
- 权威风险：Low。主菜单和选项菜单只负责导航、展示和用户偏好请求，不裁定玩法结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[F004-ui-system.md](./F004-ui-system.md)、[F006-config-management.md](./F006-config-management.md)、[F010-localization.md](./F010-localization.md)

## 目标

补充主界面的选项入口，把当前独立语言切换按钮迁入设置菜单，让主菜单结构更接近正式游戏入口：

```text
开始游戏
选项
退出游戏
```

选项入口打开一个可拖拽的同屏菜单面板，右上角提供 `X` 关闭按钮。点击选项面板里的分类会另开一个可拖拽的小面板，而不是在同一个选项面板里切换同级内容。第一版选项菜单提供以下分类入口：

```text
设置
控制
显示
语言
开发人员名单
```

其中 `语言` 位于 `显示` 和 `开发人员名单` 之间，点击后打开独立语言小面板，并复用 F006 已定义的 `UserSettings.Language` 与 F010 已实现的本地化服务。`设置` 小面板接入音量设置，`显示` 小面板接入窗口模式和分辨率设置，`控制` 与 `开发人员名单` 仍作为占位入口。

## 非目标

- 不实现正式玩法、存档、难度选择、关卡选择或继续游戏。
- 不实现完整控制改键、手柄映射、字幕、无障碍、图形质量、抗锯齿、阴影或复杂音频路由。
- 不新增正式美术方向，不把参考图风格固化为项目最终主题。
- 不引入第三方 UI 框架、动画系统或复杂菜单状态机。
- 不把用户偏好写入 `project.godot`、`res://` 或 gameplay 存档。
- 不在 UI 中裁定任何 Core / 规则结果。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无。菜单只发起导航和配置请求，不进入规则状态。 |
| Runtime | 可复用现有 `SceneRouter.RequestStartGame` 进入游戏占位场景；退出游戏只请求 `SceneTree.Quit`。 |
| Input | 不新增 InputMap；按钮焦点、确认和关闭行为使用 Godot Control 默认交互；通用 `cancel` / ESC 会关闭当前最上层选项面板，不触发退出游戏。 |
| Presentation / UI | 调整 `scenes/main_menu.tscn` 的主菜单结构，新增可拖拽选项面板、右上角关闭按钮、设置小面板、显示小面板、语言小面板和占位小面板。 |
| 资源 / 配置 | 复用 `user://settings.json` 中的音量、窗口模式、分辨率和 `language` 字段；新增或调整 UI 本地化 key。 |
| 工具 / 文档 | 新增本功能文档；实现时需要补充或更新相关 UI / 本地化冒烟验证。 |

## 用户流程或开发流程

```text
启动主菜单
-> 读取 UserSettings 并应用当前语言
-> 显示开始游戏 / 选项 / 退出游戏
-> 点击选项
-> 打开可拖拽选项面板，右上角显示 X 关闭按钮
-> 点击语言
-> 打开语言小面板
-> 用户调整音量、窗口模式、分辨率或语言
-> 写回 UserSettings
-> 立即应用 AudioManager、DisplayServer 或 LocalizationService，并刷新当前菜单文案
-> 点击 X
-> 关闭选项面板，回到主菜单按钮列表
```

## UI / UX 方向

- 首屏主菜单采用垂直按钮列表，按钮文案居中，优先保证键盘 / 鼠标都可操作。
- 选项菜单采用同屏覆盖或中心面板，不切换到独立场景；右上角 `X` 用于关闭选项并返回主菜单。
- 选项菜单和由它打开的设置、语言、控制、显示、开发人员名单小面板都使用标题区域作为拖拽把手；拖拽后应限制在当前 Viewport 内。
- 视觉先复用现有 Theme、字体和占位 UI 资源，可使用深色背景、居中文字和轻量高亮，目标气质参考暗色游戏菜单，但不在本功能中锁定正式美术主题。
- 语言设置应出现在选项主面板中，位于 `显示` 和 `开发人员名单` 之间，而不是主菜单首屏的独立语言按钮。
- `设置` 页第一版提供 Master / BGM / SFX / UI 音量滑杆；`显示` 页第一版提供窗口、全屏、无边框全屏和 1920x1080、1280x720、当前窗口尺寸；`控制` 与 `开发人员名单` 仍显示“后续补充”。
- 所有可见文案都应通过 `LocalizationKeys` 和 `assets/localization/ui.csv` 管理，不再新增长期裸字符串。

## 边界约束

- UI 只能请求开始游戏、打开 / 关闭选项、切换设置分类、保存音量 / 显示 / 语言偏好和退出应用。
- 语言切换继续复用 `LocalizationService.ApplySettings`，不重新实现本地化解析逻辑。
- 保存失败时可以输出错误并保持当前 UI 可用，不因 `user://settings.json` 写入失败阻断菜单。
- `X` 关闭只负责关闭选项面板或返回上一级选项页，不触发退出游戏。
- 退出游戏只作为主菜单首屏按钮；在编辑器或本地运行中触发退出当前运行会话，不负责保存确认。
- 后续如果加入控制改键、图形质量、字幕、无障碍或更多真实设置，必须先扩展 F006 或新增对应功能文档和验收标准。

## 数据与配置

- 配置字段：复用 `UserSettings.MasterVolume`、`BgmVolume`、`SfxVolume`、`UiVolume`、`WindowMode`、`ResolutionWidth`、`ResolutionHeight` 和 `Language`。
- 保存路径：复用 `UserSettingsStore.DefaultPath = "user://settings.json"`。
- 语言允许值：沿用 F006 / F010 的 `auto`、`zh_CN`、`en`。
- 第一版语言控件使用三个独立按钮：`自动`、`简体中文`、`English`，覆盖全部允许值。
- 第一版显示控件使用三个窗口模式按钮和三个分辨率按钮：`windowed`、`fullscreen`、`borderless_fullscreen`、`1920x1080`、`1280x720` 和当前窗口尺寸。
- 新增本地化 key 建议覆盖：
  - 主菜单：选项、退出游戏。
  - 选项页：标题、设置、控制、显示、开发人员名单、关闭。
  - 设置页：音量、语言、自动、中文、英文。
  - 显示页：窗口模式、分辨率、保存成功和保存失败。

## 验收标准

1. Given 主菜单显示，When 用户点击 `开始游戏`，Then 继续通过现有场景流进入 `res://scenes/game_scene.tscn`。
2. Given 主菜单显示，When 用户点击 `选项`，Then 当前界面打开选项面板，并显示右上角 `X` 关闭按钮。
3. Given 选项面板已打开，When 用户点击右上角 `X`，Then 选项面板关闭，焦点回到主菜单的 `选项` 或合理的主菜单按钮。
4. Given 选项面板或任一小面板已打开，When 用户按 `cancel` / ESC，Then 先关闭最上层小面板；没有小面板时关闭选项主面板，不退出游戏。
5. Given 选项面板已打开，When 用户点击 `语言`，Then 另开语言小面板，并且语言不再作为主菜单首屏独立按钮或设置小面板内项目出现。
6. Given 用户在设置中切换语言，When 保存配置成功，Then `user://settings.json` 的 `language` 字段更新，当前主菜单和选项菜单文案立即刷新。
7. Given 用户在设置中切换语言，When 保存配置失败，Then 当前 UI 不崩溃，并输出可诊断错误。
8. Given 当前 locale 为中文或英文，When 主菜单和选项菜单显示，Then 所有新增可见文案都使用本地化 key 对应文本。
9. Given 用户调整 Master / BGM / SFX / UI 音量，When 保存成功，Then `user://settings.json` 中对应音量字段更新，并立即应用到 Godot 音频总线。
10. Given 用户在显示页选择窗口模式或分辨率，When 保存成功，Then `user://settings.json` 中 `window_mode`、`resolution_width`、`resolution_height` 更新，并立即应用到当前窗口。
11. Given 用户调整任一设置，When 保存失败，Then 当前 UI 不崩溃，并给出日志或可见状态反馈，不阻止返回主菜单。
12. Given 选项页显示 `控制`、`开发人员名单`，When 用户点击任一入口，Then 另开对应占位小面板并显示“后续补充”，不触发缺失节点、空白错误页或异常。
13. Given 主菜单显示，When 用户点击 `退出游戏`，Then 当前运行会话退出；该行为不写入玩法存档或工程配置。
14. Given 选项面板或任一小面板已打开，When 用户拖拽标题区域，Then 面板位置跟随鼠标移动，并保持在当前 Viewport 内。

## 验证方式

- `dotnet build SandBox.csproj --no-restore`：确认 C# 编译通过。
- Godot MCP 或本地 Godot 运行 `res://scenes/main_menu.tscn`：确认主菜单启动、选项打开 / 关闭、音量设置、显示设置、语言切换和退出按钮无脚本错误。
- Godot MCP 运行 `res://tests/localization/localization_smoke_validation.tscn`：确认新增 key 和语言切换仍符合 F010。
- Godot MCP 运行或扩展 `res://tests/ui/main_menu_options_smoke_validation.tscn`：确认选项菜单节点、关闭按钮、音量滑杆、显示设置、语言切换和占位入口可以实例化并完成基础交互。
- 手动布局检查：在 1920x1080 和最小窗口 640x360 下，主菜单按钮、选项面板和右上角 `X` 不重叠、不溢出。

## 实现记录

- `scenes/main_menu.tscn`：主菜单首屏改为开始游戏、选项、退出游戏；新增可拖拽 `OptionsPanel`，语言作为选项主面板项目放在显示和开发人员名单之间；新增设置 / 控制 / 显示 / 开发人员名单小面板、语言小面板，以及各面板右上角 `X`。
- `scenes/main_menu.tscn`：设置小面板接入 Master / BGM / SFX / UI 音量滑杆；显示小面板接入窗口 / 全屏 / 无边框全屏和 1920x1080 / 1280x720 / 当前窗口尺寸按钮。
- `ui/menus/MainMenu.cs`：接入选项面板打开 / 关闭、二级小面板打开 / 关闭、标题栏拖拽、音量保存与应用、显示保存与应用、语言按钮保存和当前 UI 文案刷新。
- `game/localization/LocalizationKeys.cs` 和 `assets/localization/ui.csv`：新增主菜单选项、退出、设置分类、语言选项、音量设置、显示设置和占位页文案 key。
- `tests/ui/main_menu_options_smoke_validation.tscn` 和 `tests/ui/MainMenuOptionsSmokeValidation.cs`：新增并扩展 F011 冒烟验证，覆盖选项主面板、二级小面板、音量滑杆、显示设置、语言小面板、语言按钮和关闭行为。
- 已补充主菜单 `cancel` / ESC 关闭行为：先关闭最上层二级面板，再关闭选项主面板；没有打开菜单时不触发退出游戏。
- `tests/localization/LocalizationSmokeValidation.cs`：补充 F011 新增 key 与显示设置 key 的中英文翻译断言。

## 已验证

- `dotnet build SandBox.csproj --no-restore`：通过，0 warnings，0 errors。
- Godot MCP 运行 `res://tests/ui/main_menu_options_smoke_validation.tscn`：通过，输出 `[MainMenuOptionsSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://tests/ui/ui_smoke_validation.tscn`：通过，输出 `[UiSmokeValidation] Passed.`，errors 为空。
- Godot MCP 运行 `res://scenes/main_menu.tscn`：通过，输出 `[MainMenu] Ready.`，errors 为空。
- Godot MCP 尝试运行 `res://tests/localization/localization_smoke_validation.tscn`：场景快速退出后 MCP 未保留可读取输出，未取得可记录结果；新增本地化 key 已由 `tests/localization/LocalizationSmokeValidation.cs` 补充断言，后续可用本地 Godot 命令行或编辑器再复查。

## 开放问题

- 退出游戏是否需要在 Web / itch / 移动平台隐藏或改成返回平台行为；当前只按桌面本地运行处理。
- 后续正式美术确定后，主菜单背景、标题字效、按钮动效和音效是否单独拆成视觉 / 音频功能。
- 全屏 / 无边框全屏在不同平台的具体表现可能不同；当前只按 Godot `DisplayServer` 桌面窗口 API 做轻量偏好应用。

## 实现交接提示

1. 先读本文件、F004、F006 和 F010。
2. 实现切片优先从 `scenes/main_menu.tscn`、`ui/menus/MainMenu.cs`、`game/localization/LocalizationKeys.cs` 和 `assets/localization/ui.csv` 入手。
3. 保持主菜单 UI 只请求导航和配置变更，不把任何 gameplay 规则写入菜单脚本。
4. 后续扩展控制和开发人员名单时，优先替换现有占位页内容；后续扩展显示或音频设置时，继续复用当前 `UserSettings` 保存与立即应用链路，不要把设置逻辑散落到多个入口。
5. 完成后续实现时记录实际运行过的 Godot / dotnet 验证；如果只完成文档，不需要运行 Godot，但需说明未运行原因。
