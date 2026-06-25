# F007 音频系统

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：基础设施 / 首个可玩切片
- 主要层：Audio、Presentation、UI、配置、资源
- 权威风险：Low。音频只反馈结果，不裁定结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)

## 目标

明确项目后续音频系统的最小边界：Godot 音频总线、BGM / SFX / UI 三类声音、以及 `AudioManager` 的职责。当前实现已建立最小总线、Autoload 音频入口、配置音量应用、主菜单音量设置、一组自制测试音频，以及 `docs/production/AUDIO_TASKS.md` 对应的程序化占位音频注册表。

## 非目标

- 不制作人工最终版音乐和音效；当前新增 WAV 仍是程序化占位素材。
- 不实现正式 `AudioStreamPlayer` 播放器池、淡入淡出、动态音乐或音频中间件。
- 不提前创建 `assets/audio/` 下的正式音频文件。
- 不让音频回调决定规则结果。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 不引用 Godot 音频类型，不因播放成功或失败改变规则结果。 |
| Runtime | 后续只发布状态变化或事件，不直接操作播放器。 |
| Presentation / Audio | 后续 `AudioManager` 接收表现事件并路由到对应分类和总线。 |
| UI | 菜单、按钮和弹窗后续可请求 UI 音效，但不直接修改音量配置或规则状态。 |
| 资源 / 配置 | 后续音频资源按分类归档；音量配置与 F006 配置管理衔接。 |
| 工具 / 文档 | 本文记录边界和验收，不建立导出或资源验证工具。 |

## 音频总线规划

后续在 Godot 音频面板中只需要维护轻量总线树：

```text
Master
├── BGM
├── SFX
└── UI
```

| 总线 | 用途 | 音量来源 | 备注 |
|---|---|---|---|
| `Master` | 全局总音量和静音入口。 | `master_volume` | 作为所有分类的父总线。 |
| `BGM` | 标题、关卡、结算等背景音乐。 | `bgm_volume` | 同一时刻通常只播放一条主音乐。 |
| `SFX` | 玩法反馈、碰撞、命中、拾取、环境触发等音效。 | `sfx_volume` | 只响应已发生事件，不裁定事件是否发生。 |
| `UI` | 按钮、焦点移动、确认、取消、弹窗等界面音效。 | `ui_volume` | 由 UI 请求或 UI 事件触发，不写 Runtime 状态。 |

暂不规划 `Ambient`、`Voice`、`Cinematic` 等总线；如果 Game Jam 题目需要，再通过新功能或本文修订补充。

## 声音分类

| 分类 | 触发来源 | 典型例子 | 边界 |
|---|---|---|---|
| BGM | 场景、流程或状态阶段变化。 | 主菜单音乐、关卡循环、胜负结算音乐。 | 可以反映当前阶段，但不决定场景切换或胜负。 |
| SFX | Runtime / Presenter 收到的已确认玩法事件。 | 命中、受伤、拾取、门开、倒计时。 | 只播放反馈，不修改 Core / Runtime 状态。 |
| UI | Control UI、菜单导航或弹窗事件。 | Hover、Focus、Confirm、Cancel、Open、Close。 | 只表达交互反馈，不保存配置或执行业务命令。 |

## 当前实现

- `default_bus_layout.tres`：提交 `Master`、`BGM`、`SFX`、`UI` 的轻量总线布局。
- `project.godot`：将 `res://game/audio/AudioManager.cs` 注册为 Autoload。
- `assets/data/presentation/audio_manifest.json`：提交到仓库的表现层音频资源映射，记录 BGM / SFX / UI 音频 ID 到 `res://` 资源路径的关系。
- `game/presentation/PresentationManifestValidator.cs`：统一检查表现层 manifest 的分类结构和 `res://` 资源路径存在性；音频 smoke 会调用它验证 `audio_manifest.json`。
- `game/audio/AudioManager.cs`：启动时读取 `audio_manifest.json` 作为唯一默认音频资源映射；确保 BGM / SFX / UI 总线存在，读取 `UserSettingsStore.Load()` 并应用音量；提供 BGM、SFX、UI 三类播放请求入口，并将测试音频与 AUD-001 到 AUD-037 的占位音频 ID 路由到对应资源和总线。
- `ui/menus/MainMenu.cs` 与 `scenes/main_menu.tscn`：在主菜单设置面板接入 Master / BGM / SFX / UI 四个音量滑杆，写回 F006 的 `user://settings.json`，并立即应用到音频总线。
- `assets/audio/music/main_menu_loop.wav`：自制 6 秒占位菜单 BGM，保留用于历史测试素材。
- `assets/audio/music/main_menu_theme.wav`、`combat_cavern_loop.wav`、`boss_debt_reclaim_loop.wav`、`true_trial_echo_loop.wav`、`ending_screen_loop.wav`：生产音频表对应的 BGM 占位资源。
- `assets/audio/sfx/placeholder_hit.wav`：自制占位 SFX。
- `assets/audio/sfx/ui/ui_confirm.wav` 和 `assets/audio/sfx/ui/ui_cancel.wav`：自制 UI 确认 / 取消音效。
- `assets/audio/sfx/` 与 `assets/audio/sfx/ui/` 下的新增 WAV：生产音频表对应的战斗、P 键、Boss、商店、事件、结局和 UI 占位音效。
- `tests/audio/audio_smoke_validation.tscn`：覆盖总线存在、音量映射、测试资源加载播放、未知 ID 跳过和分类路由。

## AudioManager 边界

`AudioManager` 是 Godot 表现层服务，不是规则系统。职责：

- 读取 F006 配置管理提供的音量值，并应用到 `Master`、`BGM`、`SFX`、`UI` 总线。
- 接收表现层事件或 UI 音效请求，把请求路由到 BGM / SFX / UI 分类。
- 维护最近一次 BGM / SFX / UI 请求的分类、ID 和目标总线，便于验证与后续接入。
- 屏蔽上层对具体 `AudioStreamPlayer`、总线名和资源路径的直接依赖。
- 对缺失音频资源、未知音效 ID 或未配置总线给出可诊断日志，避免直接崩溃。

明确不属于 `AudioManager` 的职责：

- 不决定玩家血量、资源、胜负、任务进度或暂停状态。
- 不直接读取输入或执行业务命令。
- 不保存用户配置，只应用配置管理传入的值。
- 不把 `AudioStream`、`Node`、`Resource` 或 Godot 总线对象传入 Core。
- 不持有正式玩法规则表；声音 ID 到资源的映射属于表现 / 资源配置。

## 开发流程

```text
Core / Runtime 确认结果
-> Presenter / UI 产生表现事件
-> AudioManager 按分类路由
-> Godot 音频总线控制音量
```

UI 音效可从 UI 事件进入 `AudioManager`，但 UI 仍只发请求，不直接改音频配置文件。配置保存和读取继续由 F006 配置管理负责。

## 数据与配置

| 配置项 | 来源 | 作用范围 |
|---|---|---|
| `master_volume` | F006 配置管理 | 应用于 `Master` 总线。 |
| `bgm_volume` | F006 配置管理 | 应用于 `BGM` 总线。 |
| `sfx_volume` | F006 配置管理 | 应用于 `SFX` 总线。 |
| `ui_volume` | F006 配置管理 | 应用于 `UI` 总线。 |
| `assets/data/presentation/audio_manifest.json` | F023 游戏配置与资源映射迁移 | 声明 BGM / SFX / UI 音频 ID 到资源路径的只读表现层映射。 |

当前测试资源路径与后续正式资源方向保持一致：

```text
assets/audio/music/
assets/audio/sfx/
assets/audio/sfx/ui/
```

当前目录下的新增 WAV 来自 `scripts/generate_audio_tasks.py` 本地程序化合成，用于 Game Jam 阶段表现占位和播放链路。正式采用或替换素材时，仍需按 F008 记录来源、用途和授权。

## 验收标准

1. Given Godot 音频总线布局，When 项目启动或 `AudioManager.EnsureAudioBuses()` 执行，Then 至少存在 `Master`、`BGM`、`SFX`、`UI` 四类总线关系。
2. Given UI 请求确认或取消音效，When 请求进入 `AudioManager.RequestUiSound()`，Then 请求被归类为 UI 音效，且不修改 Runtime / Core 状态。
3. Given Runtime 后续发布已确认玩法事件，When 表现层请求播放反馈音效，Then 请求被归类为 SFX，且音频播放结果不反向裁定事件是否成立。
4. Given 流程进入主菜单、游戏或结算阶段，When 表现层请求切换音乐，Then 请求被归类为 BGM，且场景切换仍由 Runtime / SceneRouter 裁定。
5. Given F006 提供 `master_volume`、`bgm_volume`、`sfx_volume`、`ui_volume`，When `AudioManager` 应用配置，Then 只调整对应总线音量，不保存配置文件。
6. Given 音频资源缺失或音效 ID 未配置，When 播放请求到达 `AudioManager`，Then 记录诊断信息并跳过播放，不导致规则层异常。
7. Given 主菜单设置面板打开，When 用户调整 Master / BGM / SFX / UI 音量滑杆，Then 设置写回 `user://settings.json` 并立即应用到对应音频总线。
8. Given `audio_manifest.json` 存在，When `AudioManager` 初始化，Then 读取 manifest 中的 BGM / SFX / UI 映射；文件缺失或结构非法时明确失败。
9. Given 测试音频资源已导入，When 请求 `main_menu`、`placeholder_hit`、`ui_confirm` 或 `ui_cancel`，Then `AudioManager` 能加载对应资源并通过正确总线播放。
10. Given `audio_manifest.json` 中存在资源路径，When 音频 smoke 运行，Then `PresentationManifestValidator` 会检查路径使用 `res://` 且 Godot 能找到对应资源。

## 验证方式

- `dotnet build CoreEchoes.csproj --no-restore`：确认 C# 编译通过。
- Godot MCP 运行 `res://tests/audio/audio_smoke_validation.tscn`：确认 manifest 路径校验、总线存在、音量映射、测试音频资源加载播放和未知 ID 请求边界。
- Godot MCP 运行 `res://tests/ui/main_menu_options_smoke_validation.tscn`：确认主菜单设置面板音量滑杆可应用到音频总线。
- 边界检查：确认 Core / Runtime 不引用 `AudioStream`、`AudioStreamPlayer`、Godot 总线对象或具体音频资源路径。

## 开放问题

- 后续如果 F018 的低语、心跳、试炼音乐或结局演出需要，是否增加 `Ambient`、`Voice` 或 `Cinematic` 等额外总线。
- BGM 是否需要淡入淡出、分层音乐或战斗 / 探索段落切换。
- 后续是否需要把 `PresentationManifestValidator` 做成独立编辑器 / CLI 检查入口；当前先由音频 smoke 和战斗 HUD smoke 覆盖。

## 实现交接提示

1. 当前 `assets/audio/` 下 WAV 为程序生成的占位测试音频，不代表正式风格；正式音频素材出现后，先按 [F008 资源组织](./F008-resource-organization.md) 归档和登记来源。
2. 后续接播放器、对象池或淡入淡出时继续保持 UI / Presenter 只发送播放意图，Runtime / Core 继续裁定规则结果。
3. 若新增 `Ambient`、`Voice` 或 `Cinematic` 等总线，必须同步 `default_bus_layout.tres`、`AudioManager`、配置字段和冒烟验证。
