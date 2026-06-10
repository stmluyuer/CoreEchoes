# Debug 面板与日志设计

本文档定义预启动阶段的最小调试能力。当前不做完整调试控制台，只为后续 Runtime、Input、Core、UI 接入时预留可观察入口。

当前仓库尚未实现 Debug Panel。已有的 HUD Toast、Modal 和输入 Debug 日志只用于验证 UI / Input / Runtime 边界，不等同于本文设计的完整调试面板。

## 定位

Debug 系统用于原型期快速确认：

- 当前 Tick 是否推进。
- 输入是否被转换为命令或请求。
- Runtime 是否接收并调度命令。
- Core / Simulation 是否产出状态和事件。
- Presenter / HUD 是否正确展示只读状态。

## 非目标

- 不做正式遥测。
- 不做复杂命令控制台。
- 不在 UI 中绕过 Runtime 修改权威状态。
- 不记录敏感信息、系统路径、账号、密钥或平台凭据。
- 不在正式导出中默认开启高频日志。

## 最小 UI

第一版可在后续调试功能中作为 Debug Panel，不再追溯要求 F004 已实现：

```text
DebugPanel
  Tabs or Sections:
    Runtime
    Commands
    Events
    State
    Logs
```

显示字段：

| 区域 | 字段 |
|---|---|
| Runtime | `tick_index`、`phase`、`paused`、`scene_id` |
| Commands | 本 Tick 输入命令数量、最近命令摘要 |
| Events | 最近事件类型、目标、结果、原因 |
| State | 只读状态摘要，不展示完整复杂对象 |
| Logs | 等级、分类、消息、时间 |

## 数据边界

```text
Core / Simulation
  -> GameEvents / TickResult
Runtime
  -> RuntimeSnapshot / DebugLog
Presenter / DebugPanel
  -> 只读展示
```

约束：

- Core 可以产出结构化事件，但不依赖 Debug UI。
- Runtime 可以收集日志和状态摘要，但不把 Debug 逻辑写进规则裁定。
- DebugPanel 只能读取快照、筛选、展开、复制或导出。
- 会改状态的调试命令必须等正式需求出现后单独设计，并默认仅开发构建可用。

## 日志级别

| 级别 | 用途 |
|---|---|
| `trace` | 高频 Tick / 输入细节，默认可关闭 |
| `info` | 场景切换、运行时启动、状态阶段变化 |
| `warn` | 可恢复异常、配置缺失、请求被拒绝 |
| `error` | 加载失败、脚本错误、不可恢复流程 |

## 结构化事件建议

```text
time
tick_index
category
event_type
actor_id
target_id
result
reason
summary
```

当前没有正式玩法，因此 `actor_id`、`target_id`、`result` 只作为未来字段，不提前绑定具体规则。

## 实现切片

### D1：Debug Panel 壳

- 随 UI 系统新增可开关面板。
- 显示静态占位或 Runtime mock snapshot。
- 不接调试命令。

### D2：Runtime 快照

- Runtime 暴露 `tick_index`、暂停状态、最近命令和最近事件。
- Debug Panel 只读显示。

### D3：轻量日志缓冲

- 维护固定容量日志数组。
- 支持等级筛选。
- 高频 trace 默认关闭。

### D4：导出诊断文本

- 仅开发阶段使用。
- 导出前过滤敏感字段。
- 本地导出文件不提交。

## 验收标准

1. Debug Panel 可以打开和关闭。
2. 后续 Debug Panel 实现后，不阻塞主流程输入和暂停流程。
3. Debug Panel 不直接修改 `GameState`。
4. Runtime 快照缺失时，面板显示空状态而不报错。
5. 高频日志可关闭，避免每帧生成大量字符串。
6. 导出诊断文本时不包含密钥、证书、用户私有路径或平台账号。
