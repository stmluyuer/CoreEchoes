using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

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

    public const string FrostSlash = "frost_slash";
    public const string ShatterIce = "shatter_ice";
    public const string FrostArmor = "frost_armor";
    public const string ColdEntanglement = "cold_entanglement";
    public const string ColdSurge = "cold_surge";
    public const string FrozenBlood = "frozen_blood";
    public const string SteadyDescent = "steady_descent";
    public const string RecenterBreath = "recenter_breath";

    public const string HeartClaw = "heart_claw";
    public const string BlackBloodReturn = "black_blood_return";
    public const string BorrowedCold = "borrowed_cold";
    public const string EchoTrade = "echo_trade";

    public const string CalmEcho = "calm_echo";
    public const string GuardHeart = "guard_heart";
    public const string SurfaceMemory = "surface_memory";
}

public enum CardKind
{
    Normal,
    Dark,
    Echo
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
/// 卡牌构筑流派标签。
/// 用于奖励三选一预览和候选去重，不直接裁定卡牌效果。
/// </summary>
public enum CardArchetype
{
    Attack,
    Block,
    Cooling,
    Freeze,
    Draw,
    Economy,
    DarkDebt,
    RestraintEcho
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
    DamageAndFreeze,

    Unimplemented
}

/// <summary>
/// 卡牌定义。
/// 记录打牌校验和表现层展示需要的稳定数据，不持有运行时实例状态。
/// </summary>
/// <param name="Id">卡牌定义 ID。</param>
/// <param name="NameKey">卡牌名称本地化 key。</param>
/// <param name="DescriptionKey">卡牌效果描述本地化 key。</param>
/// <param name="Cost">打出卡牌消耗的行动点。</param>
/// <param name="TargetType">卡牌目标类型。</param>
/// <param name="EffectType">卡牌效果分类。</param>
/// <param name="Kind">卡牌来源类型，用于奖励、商店和解锁卡池。</param>
/// <param name="Archetypes">构筑标签，第一项作为奖励候选多样性主标签。</param>
/// <param name="IsCombatEffectImplemented">该卡牌当前是否拥有可执行战斗效果。</param>
public sealed record CardDefinition(
    string Id,
    string NameKey,
    string DescriptionKey,
    int Cost,
    CardTargetType TargetType,
    CardEffectType EffectType,
    CardKind Kind = CardKind.Normal,
    IReadOnlyList<CardArchetype> Archetypes = null!,
    bool IsCombatEffectImplemented = false
);

/// <summary>
/// 首批卡牌定义目录。
/// 第一版使用代码内常量保证规则测试稳定，后续可迁移到资源或数据表。
/// </summary>
public static class CardCatalog
{
    // F012 首切片的最小卡牌池，数值来自功能文档的验收范围。
    public static readonly IReadOnlyList<string> NormalCardIds = Array.AsReadOnly(new[]
    {
        CardIds.IceBlade,
        CardIds.FrostSlash,
        CardIds.WaterFlow,
        CardIds.ShatterIce,
        CardIds.IceShield,
        CardIds.FrostArmor,
        CardIds.ColdEntanglement,
        CardIds.IceBreath,
        CardIds.ColdSurge,
        CardIds.FrozenBlood,
        CardIds.SteadyDescent,
        CardIds.RecenterBreath
    });

    /// <summary>
    /// 新局初始牌组使用的卡牌定义。
    /// 商店售卖池和战斗奖励池会排除这些基础牌，避免成长入口给出开局已经拥有的通用工具牌。
    /// </summary>
    public static readonly IReadOnlyList<string> InitialCardIds = Array.AsReadOnly(new[]
    {
        CardIds.IceBlade,
        CardIds.IceShield,
        CardIds.IceBreath,
        CardIds.WaterFlow
    });

    /// <summary>
    /// 牌组成长入口可获得的普通卡牌池。
    /// 奖励和商店都使用该池，保持它们都不包含初始牌。
    /// </summary>
    public static readonly IReadOnlyList<string> ProgressionNormalCardIds = Array.AsReadOnly(
        NormalCardIds.Where(cardId => !InitialCardIds.Contains(cardId)).ToArray()
    );

    /// <summary>
    /// 商店可售卖的普通卡牌池。
    /// 仍保持普通卡类型，但不包含初始牌组卡牌。
    /// </summary>
    public static readonly IReadOnlyList<string> ShopNormalCardIds = ProgressionNormalCardIds;

    /// <summary>
    /// 战斗奖励可出现的普通卡牌池。
    /// </summary>
    public static readonly IReadOnlyList<string> RewardNormalCardIds = ProgressionNormalCardIds;

    public static readonly IReadOnlyList<string> DarkCardIds = Array.AsReadOnly(new[]
    {
        CardIds.HeartClaw,
        CardIds.BlackBloodReturn,
        CardIds.BorrowedCold,
        CardIds.EchoTrade
    });

    public static readonly IReadOnlyList<string> EchoCardIds = Array.AsReadOnly(new[]
    {
        CardIds.CalmEcho,
        CardIds.GuardHeart,
        CardIds.SurfaceMemory
    });

    private static readonly Dictionary<string, CardDefinition> Definitions = new()
    {
        [CardIds.IceBlade] = new(
            CardIds.IceBlade,
            "card.ice_blade.name",
            "card.ice_blade.desc",
            1,
            CardTargetType.Enemy,
            CardEffectType.Damage,
            Archetypes: Tags(CardArchetype.Attack, CardArchetype.Cooling),
            IsCombatEffectImplemented: true
        ),
        [CardIds.IceShield] = new(
            CardIds.IceShield,
            "card.ice_shield.name",
            "card.ice_shield.desc",
            1,
            CardTargetType.Self,
            CardEffectType.GainBlock,
            Archetypes: Tags(CardArchetype.Block, CardArchetype.Cooling),
            IsCombatEffectImplemented: true
        ),
        [CardIds.IceBreath] = new(
            CardIds.IceBreath,
            "card.ice_breath.name",
            "card.ice_breath.desc",
            0,
            CardTargetType.None,
            CardEffectType.Draw,
            Archetypes: Tags(CardArchetype.Cooling, CardArchetype.Draw),
            IsCombatEffectImplemented: true
        ),
        [CardIds.WaterFlow] = new(
            CardIds.WaterFlow,
            "card.water_flow.name",
            "card.water_flow.desc",
            1,
            CardTargetType.Enemy,
            CardEffectType.DamageAndFreeze,
            Archetypes: Tags(CardArchetype.Freeze, CardArchetype.Attack),
            IsCombatEffectImplemented: true
        ),
        [CardIds.FrostSlash] = CreateImplemented(CardIds.FrostSlash, "card.frost_slash.name", "card.frost_slash.desc", 2, CardTargetType.Enemy, CardEffectType.Damage, Tags(CardArchetype.Attack, CardArchetype.Freeze)),
        [CardIds.ShatterIce] = CreateImplemented(CardIds.ShatterIce, "card.shatter_ice.name", "card.shatter_ice.desc", 2, CardTargetType.None, CardEffectType.Damage, Tags(CardArchetype.Freeze, CardArchetype.Attack)),
        [CardIds.FrostArmor] = CreateImplemented(CardIds.FrostArmor, "card.frost_armor.name", "card.frost_armor.desc", 2, CardTargetType.Self, CardEffectType.GainBlock, Tags(CardArchetype.Block, CardArchetype.Cooling)),
        [CardIds.ColdEntanglement] = CreateImplemented(CardIds.ColdEntanglement, "card.cold_entanglement.name", "card.cold_entanglement.desc", 1, CardTargetType.Self, CardEffectType.GainBlock, Tags(CardArchetype.Block, CardArchetype.Freeze)),
        [CardIds.ColdSurge] = CreateImplemented(CardIds.ColdSurge, "card.cold_surge.name", "card.cold_surge.desc", 2, CardTargetType.None, CardEffectType.Draw, Tags(CardArchetype.Cooling, CardArchetype.Draw)),
        [CardIds.FrozenBlood] = CreateImplemented(CardIds.FrozenBlood, "card.frozen_blood.name", "card.frozen_blood.desc", 1, CardTargetType.None, CardEffectType.Unimplemented, Tags(CardArchetype.Cooling, CardArchetype.DarkDebt)),
        [CardIds.SteadyDescent] = CreateImplemented(CardIds.SteadyDescent, "card.steady_descent.name", "card.steady_descent.desc", 1, CardTargetType.Self, CardEffectType.GainBlock, Tags(CardArchetype.Economy, CardArchetype.Block)),
        [CardIds.RecenterBreath] = CreateImplemented(CardIds.RecenterBreath, "card.recenter_breath.name", "card.recenter_breath.desc", 1, CardTargetType.None, CardEffectType.Draw, Tags(CardArchetype.Draw, CardArchetype.Cooling)),
        [CardIds.HeartClaw] = CreateImplemented(CardIds.HeartClaw, "card.heart_claw.name", "card.heart_claw.desc", 1, CardTargetType.Enemy, CardEffectType.Damage, Tags(CardArchetype.DarkDebt, CardArchetype.Attack), CardKind.Dark),
        [CardIds.BlackBloodReturn] = CreateImplemented(CardIds.BlackBloodReturn, "card.black_blood_return.name", "card.black_blood_return.desc", 1, CardTargetType.Self, CardEffectType.Unimplemented, Tags(CardArchetype.DarkDebt), CardKind.Dark),
        [CardIds.BorrowedCold] = CreateImplemented(CardIds.BorrowedCold, "card.borrowed_cold.name", "card.borrowed_cold.desc", 0, CardTargetType.None, CardEffectType.Draw, Tags(CardArchetype.DarkDebt, CardArchetype.Cooling), CardKind.Dark),
        [CardIds.EchoTrade] = CreateImplemented(CardIds.EchoTrade, "card.echo_trade.name", "card.echo_trade.desc", 0, CardTargetType.None, CardEffectType.Draw, Tags(CardArchetype.DarkDebt, CardArchetype.Draw), CardKind.Dark),
        [CardIds.CalmEcho] = CreateImplemented(CardIds.CalmEcho, "card.calm_echo.name", "card.calm_echo.desc", 0, CardTargetType.None, CardEffectType.Draw, Tags(CardArchetype.RestraintEcho, CardArchetype.Cooling), CardKind.Echo),
        [CardIds.GuardHeart] = CreateImplemented(CardIds.GuardHeart, "card.guard_heart.name", "card.guard_heart.desc", 1, CardTargetType.Self, CardEffectType.GainBlock, Tags(CardArchetype.RestraintEcho, CardArchetype.Block), CardKind.Echo),
        [CardIds.SurfaceMemory] = CreateImplemented(CardIds.SurfaceMemory, "card.surface_memory.name", "card.surface_memory.desc", 2, CardTargetType.None, CardEffectType.Unimplemented, Tags(CardArchetype.RestraintEcho, CardArchetype.Cooling), CardKind.Echo)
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

    private static CardDefinition CreateImplemented(
        string id,
        string nameKey,
        string descriptionKey,
        int cost,
        CardTargetType targetType,
        CardEffectType effectType,
        IReadOnlyList<CardArchetype> archetypes,
        CardKind kind = CardKind.Normal
    )
    {
        return new CardDefinition(
            id,
            nameKey,
            descriptionKey,
            cost,
            targetType,
            effectType,
            kind,
            archetypes,
            IsCombatEffectImplemented: true
        );
    }

    private static IReadOnlyList<CardArchetype> Tags(params CardArchetype[] archetypes)
    {
        return Array.AsReadOnly(archetypes);
    }
}
