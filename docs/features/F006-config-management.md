# F006 配置管理

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：基础设施 / 首个可玩切片
- 主要层：配置、音频、窗口、本地化
- 权威风险：Low。配置只保存用户偏好，不裁定玩法结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)

## 目标

明确通用设置的默认字段、保存路径和敏感信息边界，并提供最小 JSON 读写入口，让后续设置 UI、音频和窗口系统可以消费稳定契约。第一版只记录用户偏好，不接 UI，也不改变 `project.godot` 中的工程默认配置。

说明：工程级默认分辨率自适应已由 `project.godot` 的 `display/window/stretch` 配置提供；本文件中的 `resolution_width` / `resolution_height` 仍只表示后续用户偏好保存契约。

## 非目标

- 不接设置菜单、暂停菜单或其他 UI。
- 不实现 Autoload、设置界面、AudioManager 播放器联动或窗口模式实际应用。
- 不做云同步、账号同步或平台设置同步。
- 不做复杂迁移；只预留 `schema_version` 作为后续兼容入口。
- 不保存敏感信息。
- 不把 gameplay 存档、关卡进度、统计、成就或调试快照混入配置文件。

## 默认字段

配置文件使用一个扁平 JSON 对象保存用户偏好。字段名使用 `snake_case`，便于和 Godot 资源、导出检查文档保持一致。

| 字段 | 类型 | 默认值 | 允许值 / 规则 | 用途 |
|---|---|---|---|---|
| `schema_version` | number | `1` | 正整数；缺失时按 `1` 处理 | 配置结构版本，后续兼容读取使用。 |
| `master_volume` | number | `1.0` | `0.0` 到 `1.0`，越界时夹取 | 总音量偏好，后续映射到 Master 总线。 |
| `bgm_volume` | number | `0.8` | `0.0` 到 `1.0`，越界时夹取 | BGM 音量偏好。 |
| `sfx_volume` | number | `0.9` | `0.0` 到 `1.0`，越界时夹取 | 游戏音效音量偏好。 |
| `ui_volume` | number | `0.8` | `0.0` 到 `1.0`，越界时夹取 | UI 音效音量偏好。 |
| `window_mode` | string | `windowed` | `windowed`、`fullscreen`、`borderless_fullscreen` | 窗口模式偏好。 |
| `resolution_width` | number | `1920` | 正整数；不支持时回退默认值 | 窗口宽度偏好。 |
| `resolution_height` | number | `1080` | 正整数；不支持时回退默认值 | 窗口高度偏好。 |
| `language` | string | `zh_CN` | 第一版允许 `auto`、`zh_CN`、`en`；未知值回退 `zh_CN` | 语言偏好；默认使用简体中文，`auto` 表示跟随系统语言。 |

## 当前实现

- `game/config/UserSettings.cs`：保存默认字段、JSON 读取校验和 snake_case 序列化。
- `game/config/UserSettingsStore.cs`：固定 `DefaultPath = "user://settings.json"`，提供 `Load()` 和 `Save()`。
- `tests/config/config_smoke_validation.tscn`：配置管理冒烟验证入口。
- `tests/config/ConfigSmokeValidation.cs`：覆盖默认值、缺失字段、非法字段、损坏 JSON 和序列化键名。

说明：F006 只负责用户偏好配置。玩法默认数据和表现资源映射的迁移、校验与边界记录在 [F023 游戏配置与资源映射迁移](./F023-gameplay-config-migration.md)；其中玩法 JSON 的统一校验入口是 `core/config/GameplayConfigValidator.cs`。

读取规则：

- 配置文件不存在时，使用上表默认值运行，不立即要求用户选择。
- 字段缺失时，只对缺失字段使用默认值，保留其他有效字段。
- 字段类型错误、数值越界或枚举值未知时，按该字段默认值或夹取规则回退，不让启动流程崩溃。
- 发现未知字段时保留读取兼容，不让未知字段影响当前版本行为。
- 配置文件损坏或无法解析时，忽略文件并使用默认值；后续实现可以选择重写为默认配置，但必须避免覆盖 gameplay 存档。

## 保存路径

| 用途 | 路径 | Git 策略 | 说明 |
|---|---|---|---|
| 用户配置文件 | `user://settings.json` | 不提交 | Godot 用户数据目录下的本机偏好文件，随平台映射到系统用户目录。 |
| 工程默认配置 | `UserSettings.Default` 和本文档表格 | 提交源码和文档 | 默认值由代码执行，文档必须同步说明。 |
| 玩法存档 | 待后续功能设计 | 不在本文件定义 | SaveGame 单独设计，不复用 `settings.json`。 |

路径约束：

- 不把用户偏好写入 `res://`，避免污染源码目录和导出包。
- 不把用户偏好写入 `project.godot`，避免把本机设置变成工程默认值。
- 不提交运行时生成的 `settings.json`、备份文件或本机用户目录内容。
- 不在配置文件中保存绝对资源路径；需要资源引用时后续优先使用 `res://` 或稳定资源 ID。

## 敏感信息边界

配置文件只能保存可公开讨论的用户偏好。以下内容禁止进入 `settings.json`、功能文档示例、日志和 Git：

- API key、访问令牌、账号密码、OAuth token、session cookie。
- 平台签名、证书、keystore、商店账号、发布者 ID、私钥。
- 玩家真实姓名、邮箱、手机号、设备唯一标识或其他个人身份信息。
- 本机绝对路径、用户名路径、私有网络地址、临时下载目录。
- 游戏存档、关卡进度、付费状态、排行榜身份或云同步凭据。
- Debug 控制台历史、错误报告全文或可能包含环境信息的运行快照。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无。配置不决定玩法结果，不进入 Core 状态。 |
| Runtime | 当前未接 gameplay runtime；主菜单启动时会读取偏好并应用表现设置。 |
| Audio | 当前已读取音量偏好并映射到 Master / BGM / SFX / UI 总线。 |
| 窗口 | 当前已由主菜单显示设置读取窗口模式和分辨率偏好，并通过 `DisplayServer` 应用到当前窗口。 |
| UI | F010 提供语言偏好应用链路，F011 已将音量、显示和语言偏好接入主菜单选项页。设置 UI 仍只能读写配置请求，不直接裁定规则。 |
| 资源 / 配置 | 已实现 `user://settings.json` 和默认字段契约。 |

## 边界约束

- 配置管理只处理用户偏好，不处理正式 gameplay 存档。
- 配置读取失败不应阻止项目启动，当前实现会回退 `UserSettings.Default`。
- UI、输入和暂停流程只发出设置变更请求；实际读取、校验和保存由后续配置服务负责。
- 音频、窗口和本地化系统只消费校验后的配置值，不直接解析配置文件。
- 默认字段变化必须更新本文档和对应验收标准。

## 验收标准

1. Given `user://settings.json` 不存在，When 读取配置，Then 使用本文档列出的默认字段和值启动。
2. Given 配置文件缺少某个字段，When 读取配置，Then 缺失字段回退默认值，其他有效字段保持生效。
3. Given 音量字段小于 `0.0` 或大于 `1.0`，When 读取配置，Then 音量被夹取到 `0.0` 到 `1.0` 范围内。
4. Given `window_mode` 或语言字段是未知值，When 读取配置，Then 该字段回退默认值且启动流程不崩溃；语言默认值为 `zh_CN`。
5. Given 准备提交配置相关改动，When 检查文件内容和 Git 状态，Then `settings.json`、API key、token、证书、账号和本机绝对路径不进入提交。
6. Given 后续接入设置 UI，When 用户调整配置，Then UI 只发出变更请求，不直接修改 Core 或 gameplay 存档。

## 验证方式

- `dotnet build CoreEchoes.csproj --no-restore`：确认 C# 编译通过。
- Godot MCP 运行 `res://tests/config/config_smoke_validation.tscn`：确认默认值、缺失字段、非法字段、损坏 JSON 和 snake_case 序列化通过。
- 文档检查：确认默认字段、保存路径、敏感信息边界齐全，且不要求接 UI。
- 提交前检查 Git 状态，确认本机配置文件、密钥、证书、导出包和用户目录内容未被提交。

## 开放问题

- 语言码列表等 Game Jam 题目、目标平台和实际本地化需求明确后再定。
- 是否需要无障碍、字幕、屏幕震动、控制器震动等更多设置项，等 UI 和玩法反馈需求明确后再补。
- 是否提交 `export_presets.cfg` 与平台敏感字段检查，归入 F009 导出检查，不在本文件决定。

## 实现交接提示

1. 后续扩展设置 UI 前，先读本文件、[F010 多语言切换](./F010-localization.md)、[F011 主菜单选项入口](./F011-main-menu-options.md)、[F007 音频系统](./F007-audio-system.md) 和 [F009 导出检查](./F009-export-smoke.md) 中的相关边界。
2. 设置 UI 只能发出配置变更请求，不直接修改 Core 或 gameplay 存档。
3. AudioManager、窗口和本地化系统只消费校验后的 `UserSettings`；当前 F011 通过选项面板写回音量、显示和语言偏好，不把用户偏好写入工程配置。
4. 若新增配置字段，必须同步 `UserSettings.Default`、本文档、冒烟验证和任务日志。
