# F007 音频系统

## 元数据

- 状态：Ready
- 优先级：P1
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：Audio、Presentation、UI、配置、资源
- 权威风险：Low。音频只反馈结果，不裁定结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)

## 目标

明确项目后续音频系统的最小边界：Godot 音频总线、BGM / SFX / UI 三类声音、以及 `AudioManager` 的职责。本文只为后续实现提供约定，不创建播放器、Autoload、音频资源或场景节点。

## 非目标

- 不制作正式音乐和音效。
- 不实现 `AudioStreamPlayer`、对象池、淡入淡出、动态音乐或音频中间件。
- 不调整 `project.godot` 或 Godot 音频总线资源。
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

## AudioManager 边界

后续如果实现 `AudioManager`，它是 Godot 表现层服务，不是规则系统。建议职责：

- 读取 F006 配置管理提供的音量值，并应用到 `Master`、`BGM`、`SFX`、`UI` 总线。
- 接收表现层事件或 UI 音效请求，把请求路由到 BGM / SFX / UI 分类。
- 维护当前 BGM 的播放意图，例如“菜单音乐”和“游戏音乐”之间的切换请求。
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

后续资源路径建议与 F008 资源组织衔接：

```text
assets/audio/music/
assets/audio/sfx/
assets/audio/sfx/ui/
```

本文不要求现在创建这些目录或资源。

## 验收标准

1. Given 后续创建 Godot 音频总线，When 按本文规划配置，Then 至少存在 `Master`、`BGM`、`SFX`、`UI` 四类总线关系。
2. Given 后续实现 `AudioManager`，When UI 请求确认或取消音效，Then 请求被归类为 UI 音效，且不修改 Runtime / Core 状态。
3. Given 后续 Runtime 发布已确认玩法事件，When 表现层请求播放反馈音效，Then 请求被归类为 SFX，且音频播放结果不反向裁定事件是否成立。
4. Given 后续流程进入主菜单、游戏或结算阶段，When 表现层请求切换音乐，Then 请求被归类为 BGM，且场景切换仍由 Runtime / SceneRouter 裁定。
5. Given F006 提供 `master_volume`、`bgm_volume`、`sfx_volume`、`ui_volume`，When 后续 AudioManager 应用配置，Then 只调整对应总线音量，不保存配置文件。
6. Given 音频资源缺失或音效 ID 未配置，When 后续播放请求到达 AudioManager，Then 记录诊断信息并跳过播放，不导致规则层异常。

## 验证方式

- 文档检查：确认本文只描述总线、分类和 `AudioManager` 边界，没有要求实现播放器。
- 后续 Godot 检查：在音频总线面板确认 `Master`、`BGM`、`SFX`、`UI` 存在并命名一致。
- 后续边界检查：确认 Core / Runtime 不引用 `AudioStream`、`AudioStreamPlayer`、Godot 总线对象或具体音频资源路径。
- 后续配置检查：确认音量保存仍由 F006 配置管理负责，AudioManager 只应用传入值。

## 开放问题

- Game Jam 题目明确后，是否需要 `Ambient`、`Voice` 或 `Cinematic` 等额外总线。
- BGM 是否需要淡入淡出、分层音乐或战斗 / 探索段落切换。
- 音效 ID 到资源路径的映射使用代码常量、Godot `Resource`，还是后续轻量配置表。

## 实现交接提示

1. 先读本文、[F006 配置管理](./F006-config-management.md) 和 [F008 资源组织](./F008-resource-organization.md)。
2. 只建立必要总线和最小 `AudioManager` 边界，不制作正式音频素材。
3. UI / Presenter 只发送播放意图；Runtime / Core 继续裁定规则结果。
4. 完成后报告 Godot 总线截图或手动检查结果、配置应用方式和边界检查结果。
