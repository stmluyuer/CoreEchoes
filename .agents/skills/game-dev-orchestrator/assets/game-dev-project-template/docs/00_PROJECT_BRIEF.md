# 00_PROJECT_BRIEF.md

## 一句话简介

`[GAME_ONE_LINE]`

示例格式：

```text
一款 [视角/类型] 的 [核心冲突] 游戏。玩家通过 [核心动作]，在 [主要限制] 下达成 [胜利目标]。
```

## 项目目标

第一版目标不是完整商业 Demo，而是验证核心玩法循环是否成立：

```text
进入体验 -> 学会基础操作 -> 做出关键决策 -> 获得反馈 -> 达成胜负或阶段目标 -> 愿意再来一局
```

## 目标平台

- `[TARGET_PLATFORM]`

## 技术栈

- Godot 4
- `[LANGUAGE]`
- `[GODOT_RENDERER_OR_FRAMEWORK]`
- `[NETWORK_STACK_OR_NONE]`
- 核心规则测试：`[TEST_COMMAND]`

## 团队规模

`[TEAM_SIZE]`

- 程序：`[COUNT]`
- 美术：`[COUNT]`
- 策划：`[COUNT]`
- 音频 / 其他：`[COUNT_OR_DEFERRED]`

## 首个可玩版本目标

首个可玩版本必须支持：

- 玩家可以从入口进入核心玩法。
- 玩家可以完成最小核心循环。
- 关键规则由权威层裁定。
- 有最少一条自动化验证路径。
- 有人工试玩记录。

## MVP 范围

### P0：必须完成

P0 只验证核心循环，优先级最高。

#### 架构与基础

- 建立纯规则 Core 层。
- 建立测试层。
- 建立 Godot 项目结构。
- 明确输入、状态、事件的边界。
- 明确权威运行时。

#### 对局 / 关卡 / 回合

- `[P0_MATCH_OR_LEVEL_REQUIREMENT]`
- `[P0_PLAYER_OR_ENTITY_REQUIREMENT]`
- `[P0_END_CONDITION]`

#### 地图 / 世界 / 资源

- `[P0_WORLD_REQUIREMENT]`
- `[P0_RESOURCE_REQUIREMENT]`

#### 玩家能力

- `[P0_ACTION_1]`
- `[P0_ACTION_2]`
- `[P0_ACTION_3]`

#### AI / NPC / 系统行为

- `[P0_AI_OR_SYSTEM_REQUIREMENT]`

### P1：核心循环成立后再做

- 更清晰的 UI 和反馈。
- 更完整的音效、特效和动画。
- 数值调优。
- 新内容扩展。
- 更强的 AI / NPC 行为。
- 更完整的本地化、设置和可访问性。

### P2：暂缓

- 正式发布流程。
- 账号、匹配、排行榜。
- 反作弊。
- 回放或高级观战。
- 大规模内容制作。
- 商店页面和商业化接入。

## 不做什么

MVP 不做：

- `[NON_GOAL_1]`
- `[NON_GOAL_2]`
- `[NON_GOAL_3]`

## 首版验收标准

1. 玩家可以进入核心玩法。
2. 最小核心循环可完成。
3. 权威层裁定关键结果。
4. 表现层只展示状态和反馈。
5. 核心规则有自动测试。
6. Godot 场景层有最小冒烟或人工验证。
7. 任务日志记录了验证结果。

