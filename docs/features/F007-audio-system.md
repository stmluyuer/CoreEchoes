# F007 音频系统

## 元数据

- 状态：Draft
- 优先级：P1
- 适用阶段：Game Jam 前准备 / 首个可玩切片
- 主要层：Audio、UI、Presentation、配置
- 权威风险：Low。音频只反馈结果，不裁定结果。
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)

## 目标

准备 BGM、SFX、UI 音效的播放入口和音量控制边界，让正式玩法事件出现后可以统一播放反馈。

## 非目标

- 不制作正式音乐和音效。
- 不实现复杂混音、动态音乐或音频中间件。
- 不让音频回调决定规则结果。

## 建议分类

```text
BGM
SFX
UI
Ambient（如后续需要）
```

## 边界

```text
GameEvent / UI Event
-> Audio Presenter / Audio Manager
-> 播放声音
```

音频只响应状态或事件，不反向修改 Core。

## 验收标准

1. Given UI 按钮触发，When 播放 UI 音效，Then 不影响 Runtime 状态。
2. Given GameEvent 发生，When Audio Presenter 接收，Then 播放对应 SFX。
3. Given 用户修改音量，When 应用配置，Then 对应分类音量变化。

## 验证方式

- 手动播放 UI 音效、SFX、BGM 占位。
- 检查音频脚本不写 Core 状态。
