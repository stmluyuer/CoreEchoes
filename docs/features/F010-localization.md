# F010 多语言切换

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：基础设施 / 首个可玩切片
- 主要层：配置、UI、资源、Runtime、文档、测试
- 权威风险：Low。语言偏好只影响展示文本，不裁定玩法结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[F004-ui-system.md](./F004-ui-system.md)、[F006-config-management.md](./F006-config-management.md)

## 目标

补充轻量多语言入口，让项目可以在自动、中文和英文之间切换，并把用户选择保存到配置管理已有的 `language` 字段。第一版覆盖主菜单、选项面板、游戏占位场景、战斗 HUD、通用 HUD 和暂停菜单中的通用占位文案，证明后续正式 UI 可以沿用同一套本地化链路。

## 非目标

- 不新增正式玩法文本、剧情文本或关卡内容。
- 不实现完整设置菜单、字幕系统、字体回退策略或平台语言选择页。
- 不引入第三方本地化框架；优先使用 Godot 内置 `TranslationServer`。
- 不把语言偏好写入 `project.godot` 或 gameplay 存档。
- 不处理复数、上下文翻译、右到左排版或翻译平台同步。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无。语言不进入规则状态。 |
| Runtime | 游戏占位场景启动时应用已保存语言，并把占位状态文本交给 UI 展示。 |
| Input | 无新增输入动作。 |
| Presentation / UI | 主菜单、选项面板、战斗 HUD、通用 HUD、暂停菜单和游戏占位场景刷新可见文案；提交到场景文件的初始占位文本默认使用中文，方便编辑器内直接查看。 |
| 资源 / 配置 | 新增 UTF-8 CSV 翻译表；复用 `UserSettings.Language` 和 `UserSettingsStore` 保存偏好。 |
| 工具 / 文档 | 新增本功能文档和本地化冒烟验证入口。 |

## 职责边界

| 文档 / 功能 | 职责 |
|---|---|
| [F006 配置管理](./F006-config-management.md) | 定义 `UserSettings.Language`、允许值、默认值和 `user://settings.json` 读写契约。 |
| F010 多语言切换 | 注册翻译资源、解析 locale、提供本地化 key 和缺 key 回退。 |
| [F011 主菜单选项入口](./F011-main-menu-options.md) | 提供主菜单选项面板里的语言设置 UI，把用户选择写回 F006 配置。 |

后续完整设置菜单、字幕、字体回退或剧情文本管线应单独扩展对应功能文档，不把 UI 入口、配置契约和本地化服务混在一个文件里维护。

## 用户流程或开发流程

```text
启动主菜单
-> 读取 user://settings.json
-> 根据 language 解析目标 locale
-> 注册翻译表并调用 TranslationServer.SetLocale
-> UI 使用本地化 key 刷新文案
-> 用户打开主菜单选项面板并选择语言
-> 写回 UserSettings.Language
-> 重新应用 locale 并刷新当前 UI
```

## 边界约束

- UI 只读写用户偏好和刷新展示文本，不裁定任何 gameplay 结果。
- `language = auto` 只在运行时解析为当前支持的显示语言；保存用户明确选择时使用 `zh_CN` 或 `en`。
- 翻译资源使用 UTF-8 文本，便于 Game Jam 中快速追加和审查。
- 未知语言继续由配置管理回退到默认值 `zh_CN`，避免启动失败并保持新用户默认中文。
- 后续新增正式玩法文本时，只追加翻译 key，不把大量业务文案硬编码进场景脚本。

## 数据与配置

- 配置字段：复用 `user://settings.json` 中的 `language`。
- 默认值：`zh_CN`，新用户和配置读取失败时默认显示简体中文；用户选择 `auto` 时，当前解析规则为系统语言以 `zh` 开头时使用 `zh_CN`，否则使用 `en`。
- 支持值：`auto`、`zh_CN`、`en`，与 F006 保持一致。
- 翻译源文件：`assets/localization/ui.csv`，首列为 key，后续列为 Godot locale。
- 运行时资源：Godot 导入 CSV 后生成的 `assets/localization/ui.en.translation` 和 `assets/localization/ui.zh_CN.translation`；当前 `LocalizationService` 运行时加载 `.translation` 资源。`.translation` 属于 Godot 导入产物，运行或导出前需要确保项目已完成导入。
- 场景初始文案：`scenes/*.tscn` 和 `ui/**/*.tscn` 中可见占位文本默认写中文；运行时仍以 `LocalizationService` 刷新为当前 locale。

## 验收标准

1. Given `UserSettings.Language` 为 `zh_CN`，When 应用本地化设置，Then `TranslationServer` 使用中文 locale，主菜单开始按钮显示中文。
2. Given `UserSettings.Language` 为 `en`，When 应用本地化设置，Then `TranslationServer` 使用英文 locale，主菜单开始按钮显示英文。
3. Given `UserSettings.Language` 为 `auto`，When 当前系统语言不在中文范围，Then 回退为英文；系统语言是中文时解析为 `zh_CN`。
4. Given 用户在主菜单选项的设置页点击语言按钮，When 保存配置成功或失败，Then 当前 UI 都先刷新为新语言；保存失败时输出错误但不阻断界面。
5. Given 进入游戏占位场景、正式战斗 HUD 或打开暂停菜单，When 当前 locale 已设置，Then HUD、返回按钮、暂停菜单等占位文案使用同一套翻译 key。
6. Given 在 Godot 编辑器中直接打开主菜单、战斗 HUD、通用 HUD、暂停菜单或临时验证场景，When 尚未运行本地化刷新逻辑，Then 可见占位文本默认显示中文；按键名 `P` 可保留为机制标识。
7. Given 翻译表缺失某个 key，When UI 请求该 key，Then 显示 key 本身而不是抛出异常。

## 验证方式

- `dotnet build CoreEchoes.csproj --no-restore`：确认 C# 编译通过。
- Godot MCP 运行 `res://tests/localization/localization_smoke_validation.tscn`：确认导入后的 `.translation` 资源可加载、翻译注册、locale 应用、中文 / 英文 key 和语言切换逻辑。
- 新机器或清理导入缓存后，先用 Godot 打开项目或运行一次导入流程，避免 `.translation` 尚未生成导致验证失败。
- Godot MCP 运行 `res://tests/ui/ui_smoke_validation.tscn`：确认通用 HUD、暂停菜单在本地化后仍能实例化和基础交互。
- Godot MCP 运行 `res://tests/ui/main_menu_options_smoke_validation.tscn`：确认选项面板语言设置、自动 / 中文 / 英文按钮和占位分类基础交互。
- Godot MCP 运行 `res://scenes/main_menu.tscn`：确认主菜单启动时能应用配置语言。

## 开放问题

- 后续是否需要独立设置菜单、语言下拉框或首次启动语言确认页，等正式 UI 流程确定后再定。
- 若正式游戏需要大量剧情文本，再评估是否从 CSV 升级到 gettext 或外部翻译平台。

## 实现交接提示

1. 先读本文件、F004 和 F006。
2. 保持本地化服务只处理翻译资源、locale 解析和配置偏好，不进入 Core 规则。
3. 主菜单选项的设置页语言按钮只保存 `UserSettings.Language`，不修改工程默认配置。
4. 新增 UI 文案时同步更新 `assets/localization/ui.csv`、对应场景初始中文占位和本地化冒烟验证。
