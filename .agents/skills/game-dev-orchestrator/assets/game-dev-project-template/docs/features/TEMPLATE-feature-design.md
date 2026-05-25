# 功能设计文档模板

复制本模板时：

- 文件名使用 `Fxxx-kebab-case-title.md`，例如 `F002-inventory-ui.md`。
- 顶部元数据必须保留，字段名不要改。
- `layers` 使用一行内联列表，供 `tools/update_feature_docs.py` 解析。
- 只把具体功能事实写进功能文档；玩法规则仍以 `docs/01_GAME_DESIGN.md` 为准。
- 涉及边界时必须写清 Player/Client、Authority Runtime、Core、Network、Godot Scene / UI / Presentation 各自职责。

```md
---
id: Fxxx
title: 功能名称
status: 想法
priority: P1
layers: [Core, Godot, Scene, UI, Presentation, Docs]
authorityRisk: 中
next: 写清目标、边界和首个可验证切片
summary: 一句话说明这个功能解决什么问题，以及不做什么。
---

# Fxxx 功能名称

## 目标

说明这个功能要解决的玩家问题、开发问题或架构问题。

## 优先级

说明为什么是 P0 / P1 / P2。

## 不做

明确排除项，避免后续实现时扩张范围。

## 当前状态

已经具备：

- 现有能力 1。

缺口：

- 缺口 1。

## 玩家流程

```text
入口 -> 操作 -> 反馈 -> 结果
```

## 权威边界

### Core

- 只写纯规则。
- 不引用引擎、网络或 UI。

### Authority Runtime

- 收集输入意图。
- 调用 Core。
- 应用 Core 返回的权威状态。

### Network

- 只负责同步、RPC、多人节点状态和场景同步。
- 不裁定玩法结果。

### Client / UI / Presentation

- 采集输入。
- 展示状态。
- 播放动画、音效、特效。
- 不计算规则结果。

## 配置

| 字段 | 默认值 | 范围 | 说明 |
|---|---:|---:|---|
| ExampleCount | 1 | 0-4 | 示例配置 |

## 数据和接口建议

只写建议，不在需求文档里贴过长实现。

## 任务拆分

### Fxxx-A 技术切片

目标：先证明最小可行链路。

### Fxxx-B 正式体验

目标：补齐玩家可感知体验。

### Fxxx-C 收口与回归

目标：降低重复、补充测试和冒烟。

## 验收标准

- 验收项 1。
- Core 层没有新增引擎、网络或 UI 依赖。
- UI 没有新增任何结果裁定入口。
- 对应验证命令已运行。
- 任务日志已记录验证结果和人工试玩点。

## 风险

- 风险 1。

## 后续任务建议

- 下一步 1。
```

## 常用元数据取值

### status

- `想法`
- `已设计`
- `实现中`
- `已实现`
- `暂缓`

### priority

- `P0`
- `P1`
- `P2`

### layers

按实际影响选择：

```text
Core / Authority / Network / Godot / Scene / UI / Presentation / Docs / Tools / Tests
```

### authorityRisk

- `低`：只影响文档、展示或无规则裁定的 UI。
- `中`：影响输入、状态显示、配置或同步数据，但不直接改核心裁定。
- `高`：影响规则、权威运行时、Client 权限、Tick、生成、胜负或跨层边界。

