# 01_GAME_DESIGN.md

本文档是玩法规则源。只写游戏事实，不写排期、任务状态或代码实现细节。

## 核心体验

玩家应在 `[CORE_EMOTION]` 中，通过 `[CORE_DECISION]` 获得 `[CORE_REWARD]`。

## 核心玩法循环

```text
[入口] -> [探索/观察] -> [行动选择] -> [风险/成本] -> [反馈] -> [成长/胜负/推进] -> [下一轮]
```

## 玩家 / 参与者

- 人数：`[PLAYER_COUNT]`
- 角色：`[ROLE_LIST]`
- 初始状态：`[INITIAL_STATE]`
- 失败状态：`[FAIL_STATE]`

## 视角与控制

- 视角：`[CAMERA_VIEW]`
- 输入方式：`[INPUT_METHOD]`
- 主要操作：
  - `[ACTION_1]`
  - `[ACTION_2]`
  - `[ACTION_3]`

## 玩家属性

| 属性 | 默认值 | 说明 |
|---|---:|---|
| Health | `[VALUE]` | 生命或耐久 |
| MoveSpeed | `[VALUE]` | 移动速度 |
| Attack | `[VALUE]` | 攻击或效果强度 |
| Defense | `[VALUE]` | 防御或抗性 |

## 世界规则

- 地图 / 关卡结构：`[WORLD_STRUCTURE]`
- 资源或互动对象：`[RESOURCE_RULES]`
- 刷新或一次性规则：`[SPAWN_RULES]`
- 环境风险：`[ENVIRONMENT_RISK]`

## 行动规则

### 行动一：`[ACTION_NAME]`

- 输入：`[INPUT]`
- 前置条件：`[CONDITION]`
- 成本：`[COST]`
- 结果：`[RESULT]`
- 反馈：`[FEEDBACK]`

### 行动二：`[ACTION_NAME]`

- 输入：`[INPUT]`
- 前置条件：`[CONDITION]`
- 成本：`[COST]`
- 结果：`[RESULT]`
- 反馈：`[FEEDBACK]`

## 战斗 / 冲突 / 判定规则

- 命中 / 成功判定：`[HIT_OR_SUCCESS_RULE]`
- 伤害 / 分数 / 进度公式：`[FORMULA]`
- 冷却和时序：`[TIMING]`
- 中断和取消：`[INTERRUPTION]`
- 死亡 / 失败 / 淘汰：`[ELIMINATION]`

## 资源、道具和经济

| 类型 | 获得方式 | 上限 | 用途 |
|---|---|---:|---|
| `[RESOURCE]` | `[SOURCE]` | `[LIMIT]` | `[USE]` |

## AI / NPC 规则

- 目标：`[AI_GOAL]`
- 可用行为：`[AI_ACTIONS]`
- 决策优先级：`[AI_PRIORITY]`
- 不做：`[AI_NON_GOALS]`

## 胜负条件

- 胜利：`[WIN_CONDITION]`
- 失败：`[LOSE_CONDITION]`
- 平局 / 特殊结算：`[DRAW_OR_SPECIAL]`

## 数据结构约定

只写规则层必要概念，避免贴过长代码：

```text
Input Command: 玩家想做什么
State Snapshot: 当前世界是什么状态
Game Event: 刚刚发生了什么
```

## UI / 反馈规则

- 玩家必须能看懂当前目标。
- 玩家必须能看懂行动是否可用。
- 玩家必须能看懂失败原因。
- UI 只展示权威状态，不自行计算结果。

