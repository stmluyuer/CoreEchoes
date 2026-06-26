# STS2 卡牌设计提取

本文记录本地 `STS2/sts2_decompiled/` 中卡牌系统的只读提取结果，用于后续改进《地心回响》的卡牌设计和实现组织。

## 参考边界

- `STS2/sts2_decompiled/` 只作为本地研究资料，不是本项目源码、依赖或资源来源。
- 可以参考：卡牌模型组织、卡池分层、起始牌组结构、卡牌浏览交互、复杂效果拆分方式。
- 不复制：代码、素材、场景文件、命名、美术风格、卡框、字体、图标、动画或专有表达。

## 本次查看范围

主要入口：

- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Models/CardModel.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Models/Cards/*.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Models/CardPools/*.cs`
- `STS2/sts2_decompiled/MegaCrit/sts2/Core/Models/Characters/*.cs`

对照入口：

- `core/combat/CardCatalog.cs`
- `core/combat/CombatResolver.cs`
- `assets/data/gameplay/cards.json`
- `docs/features/F012-card-combat-core.md`
- `docs/01_GAME_DESIGN.md`

## STS2 卡牌组织方式

STS2 的卡牌开发期内容主要是强类型代码模型，而不是外部表格主导：

```text
CardModel 子类
-> ModelDb 注册和查询
-> CardPoolModel 组织角色 / 无色 / 事件 / 状态 / 诅咒等卡池
-> CharacterModel.StartingDeck 定义初始牌组
-> 本地化 key 和 Godot 资源路径补齐文本与美术
-> 运行时从 canonical 模型克隆出可变实例
```

典型单卡结构：

- 构造函数定义费用、类型、稀有度、目标类型。
- `CanonicalVars` 定义伤害、格挡、能力层数等动态数值。
- `CanonicalKeywords` / `CanonicalTags` 定义关键字和标签。
- `OnPlay(...)` 写具体效果，调用命令式规则接口。
- `OnUpgrade()` 写升级变化。
- `Title` / `Description` 通过 `cards.<id>.title` 和 `cards.<id>.description` 这类本地化 key 取得。

例如 `Bash` 的形态是：2 费、攻击、基础稀有度、单体敌人目标；动态数值包含伤害和易伤层数；打出时先造成伤害，再施加易伤；升级时同时提高伤害和易伤层数。

## 数量和分布

本次批量扫描排除了 `Mocks/` 下的测试卡牌，共得到 578 张非 Mock 卡牌。

### 卡池

| 卡池 | 数量 |
|---|---:|
| Necrobinder | 88 |
| Regent | 88 |
| Silent | 88 |
| Defect | 88 |
| Ironclad | 87 |
| Colorless | 64 |
| Event | 27 |
| Curse | 18 |
| Token | 14 |
| Status | 12 |
| Quest | 3 |
| Deprecated | 1 |

### 类型

| 类型 | 数量 |
|---|---:|
| Skill | 234 |
| Attack | 195 |
| Power | 111 |
| Curse | 18 |
| Status | 17 |
| Quest | 3 |

### 稀有度

| 稀有度 | 数量 |
|---|---:|
| Uncommon | 219 |
| Rare | 155 |
| Common | 100 |
| Basic | 19 |
| Event | 19 |
| Ancient | 18 |
| Curse | 18 |
| Status | 17 |
| Token | 10 |
| Quest | 3 |

### 费用

| 费用 | 数量 |
|---|---:|
| 1 | 293 |
| 0 | 115 |
| 2 | 94 |
| 3 | 41 |
| -1 / 特殊费用 | 31 |
| 4 | 2 |
| 5 | 1 |
| 9 | 1 |

### 目标

| 目标类型 | 数量 |
|---|---:|
| Self | 303 |
| AnyEnemy | 183 |
| AllEnemies | 35 |
| None | 35 |
| RandomEnemy | 9 |
| AnyAlly | 8 |
| AllAllies | 5 |

### 行为覆盖

| 行为 | 数量 |
|---|---:|
| 重写 `OnPlay` | 544 |
| 重写 `OnUpgrade` | 521 |
| 定义 `CanonicalKeywords` | 156 |
| 定义 `CanonicalTags` | 45 |

结论：STS2 的卡牌差异主要来自“每张牌自己的规则逻辑 + 动态数值 + 升级逻辑”，不是来自一张巨大的效果枚举表。

## 起始牌组结构

角色起始牌组直接写在角色模型中。

| 角色 | 起始牌组 |
|---|---|
| Ironclad | 5 `StrikeIronclad`、4 `DefendIronclad`、1 `Bash` |
| Silent | 5 `StrikeSilent`、5 `DefendSilent`、1 `Neutralize`、1 `Survivor` |
| Defect | 4 `StrikeDefect`、4 `DefendDefect`、1 `Zap`、1 `Dualcast` |
| Regent | 4 `StrikeRegent`、4 `DefendRegent`、1 `FallingStar`、1 `Venerate` |
| Necrobinder | 4 `StrikeNecrobinder`、4 `DefendNecrobinder`、1 `Bodyguard`、1 `Unleash` |
| Deprived | 空牌组，偏测试 / 特殊入口 |

这个结构的设计意义是：每个角色的基础节奏都从“攻击、防御、两张特色牌”展开，特色牌负责把角色机制尽早暴露给玩家。

## 对 CoreEchoes 当前卡牌的对照

CoreEchoes 当前卡牌内容更接近“配置表 + 中央规则分派”：

- `assets/data/gameplay/cards.json` 存卡牌 ID、费用、目标、类型、构筑标签、卡池和初始牌组。
- `core/combat/CardCatalog.cs` 读取并校验 JSON，暴露 `CardDefinition`。
- `core/combat/CombatResolver.cs` 的 `ApplyEffect(...)` 按 `CardIds` 分支执行具体效果。
- 当前共有 21 张定义：12 普通、4 暗黑、5 回响。

这个形态适合快速落地首批玩法，但继续扩展会有几个压力点：

- `CombatResolver.ApplyEffect(...)` 会随着卡牌数量持续膨胀。
- `CardEffectType` 目前主要用于展示和分类，不能表达多段效果、条件、升级差异或代价。
- 卡牌数值散在 JSON 和代码分支之间，批量调参和规则审查不够直观。
- 特殊卡效果全部挤在一个分派函数里，后续测试粒度会变粗。
- 初始牌组已经可配置，但缺少“基础牌 + 特色牌”的设计审查视角。

## 适合 CoreEchoes 的吸收方式

不建议照搬 STS2 的“每张卡一个类”。《地心回响》当前内容量较小，且需要保持 Jam 项目的调参效率。更合适的方向是混合模型：

```text
JSON / manifest
-> 定义基础字段、数值、卡池、初始牌组、标签、升级数值
-> Core 解析为 CardDefinition / CardEffectSpec
-> 常见效果由可组合规则片段执行
-> 少数特殊牌使用代码 hook 或专用 resolver
```

推荐下一版卡牌定义拆成三层：

| 层 | 归属 | 说明 |
|---|---|---|
| 展示与静态字段 | JSON | ID、名称 key、描述 key、费用、目标、卡池、标签、稀有度、是否初始牌 |
| 可组合规则片段 | JSON + Core 执行器 | 伤害、格挡、抽牌、降热、升热、冻结、回血、金币、行动点、印记、条件判断 |
| 特殊规则 hook | Core 代码 | Boss 回收、整局代价、跨战斗费用变化、终局路线等难以表格化的效果 |

## 可组合效果草案

下一步可以把当前 `ApplyEffect(...)` 拆成类似下面的结构，而不是一次性重写全部系统。

```json
{
  "id": "ice_blade",
  "cost": 1,
  "targetType": "Enemy",
  "effects": [
    { "type": "Damage", "amount": 6 },
    { "type": "Heat", "amount": -3 }
  ],
  "upgrade": {
    "effects": [
      { "type": "Damage", "amount": 9 },
      { "type": "Heat", "amount": -4 }
    ]
  }
}
```

条件效果可以显式表达：

```json
{
  "id": "frost_armor",
  "cost": 2,
  "targetType": "Self",
  "effects": [
    { "type": "Block", "amount": 16 },
    {
      "type": "Conditional",
      "when": { "stat": "Heat", "op": "GreaterThan", "value": 50 },
      "then": [{ "type": "Heat", "amount": -5 }]
    }
  ]
}
```

仍建议保留少量特殊 hook：

```json
{
  "id": "black_blood_return",
  "cost": 1,
  "targetType": "Self",
  "specialResolver": "BlackBloodReturn"
}
```

## 卡牌设计启发

从 STS2 的分布看，成熟卡牌池不是只堆伤害 / 防御数值，而是用多种维度制造决策：

- 0 费牌多，但通常需要限制收益、消耗资源或绑定条件。
- 1 费牌是主体，承担大多数基础循环。
- 2-3 费牌应该提供更明确的回合规划价值。
- 攻击、技能、能力牌需要不同的节奏位置；如果没有 Power / 持续效果，本项目可以先用“本回合 / 本场战斗 / 本局”三种持续层级替代。
- 每个流派需要基础牌、条件牌、收益牌和风险牌，不只是同一个效果的数值变体。
- 初始牌组最好保留“多数基础牌 + 1-2 张机制提示牌”，让玩家第一场就理解本角色或本路线的核心矛盾。

对《地心回响》而言，最值得强化的是：

- 冰系普通牌：不仅降热，还要制造“低热收益 / 高热救急 / 冻结爆发 / 防御反制”的分支。
- 暗黑牌：不只是强牌加印记，应明确记录被 Boss 回收的能力，让玩家知道代价会回来。
- 回响牌：需要成为“不碰它”的正反馈，而不是弱版冰牌。
- 初始牌组：当前 4 冰刃、3 冰盾、2 冰之呼吸、1 水波流已经能教学，但后续可以审查是否需要更早暴露“冻结爆发”或“热值高危救急”。

## 建议落地切片

1. 只做文档和设计表：把 21 张现有卡按“效果片段、条件、代价、升级方向、流派职责”重新标注。
2. 先重构数据结构，不改数值：为 `CardDefinition` 增加 `Effects` / `UpgradeEffects` 的内部模型，保留旧 `ApplyEffect(...)` 对照测试。
3. 迁移 4 张初始牌：冰刃、冰盾、冰之呼吸、水波流先走可组合效果执行器。
4. 迁移普通卡池：把纯伤害、格挡、抽牌、降热、冻结类卡迁出 `switch`。
5. 最后保留特殊牌 hook：暗黑卡、Boss 回收、克制回响和跨战斗代价继续由 Core 专用代码裁定。

## 验证建议

文档阶段只需 V0：

- 检查路径和链接真实存在。
- 检查没有把 STS2 代码或资源当作项目依赖。

进入实现阶段后属于 Core 规则改动，应按 V1：

- 为每张迁移卡保留或补充 Core 规则测试。
- 迁移前后对同一卡牌的行动点、伤害、格挡、热值、抽牌、冻结、金币、印记事件进行等价断言。
- 特殊 hook 继续测试拒绝状态不变、事件来源 ID、Boss 回收记录和跨战斗状态。
