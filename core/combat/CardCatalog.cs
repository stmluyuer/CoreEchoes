using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 首批战斗卡牌 ID。
/// 这些稳定 ID 同时服务规则、快照、本地化和调试日志。
/// </summary>
public static class CardIds
{
    /// <summary>
    /// 冰刃：单体伤害，并产出待接入的降热事件。
    /// </summary>
    public const string IceBlade = "ice_blade";

    /// <summary>
    /// 冰盾：获得格挡，并产出待接入的降热事件。
    /// </summary>
    public const string IceShield = "ice_shield";

    /// <summary>
    /// 冰之呼吸：抽牌，并产出待接入的降热事件。
    /// </summary>
    public const string IceBreath = "ice_breath";

    /// <summary>
    /// 水波流：单体伤害并施加冻结。
    /// </summary>
    public const string WaterFlow = "water_flow";
}

/// <summary>
/// 卡牌目标类型。
/// Core 用它校验目标请求，UI 只能据此做预览和提示。
/// </summary>
public enum CardTargetType
{
    /// <summary>
    /// 需要选择一个存活敌人。
    /// </summary>
    Enemy,

    /// <summary>
    /// 作用于玩家自身。
    /// </summary>
    Self,

    /// <summary>
    /// 不需要目标。
    /// </summary>
    None
}

/// <summary>
/// 第一版卡牌效果分类。
/// 当前结算仍按卡牌 ID 分派，分类用于快照、UI 和后续数据化迁移。
/// </summary>
public enum CardEffectType
{
    /// <summary>
    /// 造成伤害。
    /// </summary>
    Damage,

    /// <summary>
    /// 获得格挡。
    /// </summary>
    GainBlock,

    /// <summary>
    /// 抽牌。
    /// </summary>
    Draw,

    /// <summary>
    /// 造成伤害并施加冻结。
    /// </summary>
    DamageAndFreeze
}

/// <summary>
/// 卡牌定义。
/// 记录打牌校验和表现层展示需要的稳定数据，不持有运行时实例状态。
/// </summary>
/// <param name="Id">卡牌定义 ID。</param>
/// <param name="NameKey">卡牌名称本地化 key。</param>
/// <param name="Cost">打出卡牌消耗的行动点。</param>
/// <param name="TargetType">卡牌目标类型。</param>
/// <param name="EffectType">卡牌效果分类。</param>
public sealed record CardDefinition(
    string Id,
    string NameKey,
    int Cost,
    CardTargetType TargetType,
    CardEffectType EffectType
);

/// <summary>
/// 首批卡牌定义目录。
/// 第一版使用代码内常量保证规则测试稳定，后续可迁移到资源或数据表。
/// </summary>
public static class CardCatalog
{
    // F012 首切片的最小卡牌池，数值来自功能文档的验收范围。
    private static readonly Dictionary<string, CardDefinition> Definitions = new()
    {
        [CardIds.IceBlade] = new(
            CardIds.IceBlade,
            "card.ice_blade.name",
            1,
            CardTargetType.Enemy,
            CardEffectType.Damage
        ),
        [CardIds.IceShield] = new(
            CardIds.IceShield,
            "card.ice_shield.name",
            1,
            CardTargetType.Self,
            CardEffectType.GainBlock
        ),
        [CardIds.IceBreath] = new(
            CardIds.IceBreath,
            "card.ice_breath.name",
            0,
            CardTargetType.None,
            CardEffectType.Draw
        ),
        [CardIds.WaterFlow] = new(
            CardIds.WaterFlow,
            "card.water_flow.name",
            1,
            CardTargetType.Enemy,
            CardEffectType.DamageAndFreeze
        )
    };
    private static readonly IReadOnlyDictionary<string, CardDefinition> ReadOnlyDefinitions =
        new ReadOnlyDictionary<string, CardDefinition>(Definitions);

    /// <summary>
    /// 当前已注册的全部卡牌定义。
    /// </summary>
    public static IReadOnlyDictionary<string, CardDefinition> All => ReadOnlyDefinitions;

    /// <summary>
    /// 根据卡牌 ID 读取定义。
    /// 未知 ID 代表规则数据错误，直接抛出异常让测试和开发阶段尽早暴露。
    /// </summary>
    /// <param name="id">卡牌定义 ID。</param>
    /// <returns>对应的卡牌定义。</returns>
    public static CardDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out var definition))
        {
            return definition;
        }

        throw new ArgumentException($"Unknown card id: {id}", nameof(id));
    }
}
