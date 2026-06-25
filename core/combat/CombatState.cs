using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 战斗阶段。
/// Core 通过阶段限制可接受的玩家命令和结算流程。
/// </summary>
public enum CombatPhase
{
    /// <summary>
    /// 玩家回合，允许打牌和结束回合。
    /// </summary>
    PlayerTurn,

    /// <summary>
    /// 敌人回合，由 Core 结算敌人意图。
    /// </summary>
    EnemyTurn,

    /// <summary>
    /// 战斗已结束，不再接受普通战斗命令。
    /// </summary>
    Complete
}

/// <summary>
/// 战斗结果。
/// InProgress 表示仍在结算中，胜负由 Core 根据生命状态刷新。
/// </summary>
public enum CombatOutcome
{
    /// <summary>
    /// 战斗仍在进行。
    /// </summary>
    InProgress,

    /// <summary>
    /// 所有敌人被击败。
    /// </summary>
    Victory,

    /// <summary>
    /// 玩家生命归零。
    /// </summary>
    Defeat
}

/// <summary>
/// 热值阶段。
/// Core 用阶段决定后续回合开始惩罚、抽牌修正和死亡入口。
/// </summary>
public enum HeatStage
{
    /// <summary>
    /// 0-49，无额外惩罚。
    /// </summary>
    Low,

    /// <summary>
    /// 50-74，每回合开始承受中等热值伤害。
    /// </summary>
    Medium,

    /// <summary>
    /// 75-99，每回合开始承受高热伤害并减少基础抽牌。
    /// </summary>
    High,

    /// <summary>
    /// 100，进入死亡入口。
    /// </summary>
    DeathThreshold
}

/// <summary>
/// 战斗死亡入口来源。
/// F014 会基于该原因接入死亡时 P 键选择，避免 UI 只能从通用失败结果推断。
/// </summary>
public enum CombatDeathReason
{
    /// <summary>
    /// 当前未进入死亡入口。
    /// </summary>
    None,

    /// <summary>
    /// 玩家生命归零触发死亡入口。
    /// </summary>
    PlayerHealthDepleted,

    /// <summary>
    /// 热值达到 100 触发死亡入口。
    /// </summary>
    HeatReachedMaximum
}

/// <summary>
/// 热值规则常量与阶段判断。
/// 数值来自 F013 热值与生存压力首版规则。
/// </summary>
public static class CombatHeatRules
{
    /// <summary>
    /// 提交到仓库的默认热值阈值和压力数据。
    /// Core 优先读取它；读取失败时回退到内置默认值。
    /// </summary>
    public const string HeatDataPath = "assets/data/gameplay/heat.json";

    private static readonly CombatHeatRuleData RuleData = LoadRuleData();

    public static int MinHeat => RuleData.MinHeat;
    public static int MaxHeat => RuleData.MaxHeat;
    public static int HeatOnDepthEnter => RuleData.HeatOnDepthEnter;
    public static int MediumHeatStart => RuleData.MediumHeatStart;
    public static int HighHeatStart => RuleData.HighHeatStart;
    public static int MediumHeatDamage => RuleData.MediumHeatDamage;
    public static int HighHeatDamage => RuleData.HighHeatDamage;
    public static int HighHeatDrawPenalty => RuleData.HighHeatDrawPenalty;
    public static int MinTurnStartHeatIncrease => RuleData.MinTurnStartHeatIncrease;
    public static int MaxTurnStartHeatIncrease => RuleData.MaxTurnStartHeatIncrease;

    public static bool IsDataFileLoaded => RuleData.IsDataFileLoaded;

    /// <summary>
    /// 将任意热值夹取到战斗允许范围。
    /// </summary>
    /// <param name="heat">待夹取热值。</param>
    /// <returns>0-100 范围内的热值。</returns>
    public static int ClampHeat(int heat)
    {
        return System.Math.Clamp(heat, MinHeat, MaxHeat);
    }

    /// <summary>
    /// 将回合开始升温夹取到当前 F013 允许的区域热度范围。
    /// </summary>
    /// <param name="heatIncrease">调用方传入的区域热度。</param>
    /// <returns>0-4 范围内的回合开始升温。</returns>
    public static int ClampTurnStartHeatIncrease(int heatIncrease)
    {
        return System.Math.Clamp(heatIncrease, MinTurnStartHeatIncrease, MaxTurnStartHeatIncrease);
    }

    /// <summary>
    /// 根据当前热值判断阶段。
    /// </summary>
    /// <param name="heat">当前热值。</param>
    /// <returns>对应热值阶段。</returns>
    public static HeatStage GetStage(int heat)
    {
        var clampedHeat = ClampHeat(heat);
        if (clampedHeat >= MaxHeat)
        {
            return HeatStage.DeathThreshold;
        }

        if (clampedHeat >= HighHeatStart)
        {
            return HeatStage.High;
        }

        if (clampedHeat >= MediumHeatStart)
        {
            return HeatStage.Medium;
        }

        return HeatStage.Low;
    }

    private static CombatHeatRuleData LoadRuleData()
    {
        var defaults = CombatHeatRuleData.Default;
        var path = ResolveDataPath();
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return defaults;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            if (!TryReadNonNegativeInt(root, "minHeat", out var minHeat)
                || !TryReadPositiveInt(root, "maxHeat", out var maxHeat)
                || !TryReadNonNegativeInt(root, "heatOnDepthEnter", out var heatOnDepthEnter)
                || !TryReadPositiveInt(root, "mediumHeatStart", out var mediumHeatStart)
                || !TryReadPositiveInt(root, "highHeatStart", out var highHeatStart)
                || !TryReadNonNegativeInt(root, "mediumHeatDamage", out var mediumHeatDamage)
                || !TryReadNonNegativeInt(root, "highHeatDamage", out var highHeatDamage)
                || !TryReadNonNegativeInt(root, "highHeatDrawPenalty", out var highHeatDrawPenalty)
                || !TryReadNonNegativeInt(root, "minTurnStartHeatIncrease", out var minTurnStartHeatIncrease)
                || !TryReadNonNegativeInt(root, "maxTurnStartHeatIncrease", out var maxTurnStartHeatIncrease))
            {
                return defaults;
            }

            if (minHeat >= mediumHeatStart
                || mediumHeatStart >= highHeatStart
                || highHeatStart >= maxHeat
                || minTurnStartHeatIncrease > maxTurnStartHeatIncrease)
            {
                return defaults;
            }

            return new CombatHeatRuleData(
                minHeat,
                maxHeat,
                heatOnDepthEnter,
                mediumHeatStart,
                highHeatStart,
                mediumHeatDamage,
                highHeatDamage,
                highHeatDrawPenalty,
                minTurnStartHeatIncrease,
                maxTurnStartHeatIncrease,
                IsDataFileLoaded: true
            );
        }
        catch (IOException)
        {
            return defaults;
        }
        catch (JsonException)
        {
            return defaults;
        }
        catch (InvalidOperationException)
        {
            return defaults;
        }
    }

    private static string ResolveDataPath()
    {
        if (File.Exists(HeatDataPath))
        {
            return HeatDataPath;
        }

        var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, HeatDataPath);
        if (File.Exists(baseDirectoryPath))
        {
            return baseDirectoryPath;
        }

        var currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, HeatDataPath);
        return File.Exists(currentDirectoryPath) ? currentDirectoryPath : string.Empty;
    }

    private static bool TryReadPositiveInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value > 0;
    }

    private static bool TryReadNonNegativeInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value >= 0;
    }

    private sealed record CombatHeatRuleData(
        int MinHeat,
        int MaxHeat,
        int HeatOnDepthEnter,
        int MediumHeatStart,
        int HighHeatStart,
        int MediumHeatDamage,
        int HighHeatDamage,
        int HighHeatDrawPenalty,
        int MinTurnStartHeatIncrease,
        int MaxTurnStartHeatIncrease,
        bool IsDataFileLoaded
    )
    {
        public static CombatHeatRuleData Default => new(
            MinHeat: 0,
            MaxHeat: 100,
            HeatOnDepthEnter: 8,
            MediumHeatStart: 50,
            HighHeatStart: 75,
            MediumHeatDamage: 2,
            HighHeatDamage: 4,
            HighHeatDrawPenalty: 1,
            MinTurnStartHeatIncrease: 0,
            MaxTurnStartHeatIncrease: 4,
            IsDataFileLoaded: false
        );
    }
}

/// <summary>
/// 玩家在单场战斗中的规则状态。
/// 使用不可变 record 表达单次结算后的新状态，避免 UI 直接改写字段。
/// </summary>
/// <param name="MaxHealth">玩家最大生命。</param>
/// <param name="Health">玩家当前生命。</param>
/// <param name="MaxActionPoints">玩家每回合最大行动点。</param>
/// <param name="ActionPoints">玩家当前可用行动点。</param>
/// <param name="Block">玩家当前格挡。</param>
public sealed record PlayerCombatState(
    int MaxHealth,
    int Health,
    int MaxActionPoints,
    int ActionPoints,
    int Block
);

/// <summary>
/// 敌人当前意图。
/// 第一版只包含攻击伤害，后续热值、强化或特殊意图可继续扩展。
/// </summary>
/// <param name="Id">意图 ID。</param>
/// <param name="Damage">本意图预计造成的基础伤害。</param>
public sealed record EnemyIntent(string Id, int Damage);

/// <summary>
/// 敌人在单场战斗中的规则状态。
/// </summary>
/// <param name="Id">敌人实例 ID。</param>
/// <param name="NameKey">敌人名称本地化 key。</param>
/// <param name="MaxHealth">敌人最大生命。</param>
/// <param name="Health">敌人当前生命。</param>
/// <param name="Block">敌人当前格挡。</param>
/// <param name="FreezeStacks">敌人冻结层数。</param>
/// <param name="Intent">敌人当前意图。</param>
public sealed record EnemyCombatState(
    string Id,
    string NameKey,
    int MaxHealth,
    int Health,
    int Block,
    int FreezeStacks,
    EnemyIntent Intent
);

/// <summary>
/// 本局战斗中的卡牌实例。
/// CardId 指向定义目录，InstanceId 用于区分牌组中的多张同名卡。
/// </summary>
/// <param name="InstanceId">战斗内唯一的卡牌实例 ID。</param>
/// <param name="CardId">卡牌定义 ID。</param>
public sealed record CardInstance(string InstanceId, string CardId);

/// <summary>
/// 战斗牌堆状态。
/// 管理抽牌堆、手牌和弃牌堆，不包含卡牌定义或 UI 表现数据。
/// </summary>
public sealed class CombatPiles
{
    private readonly List<CardInstance> _drawPile;
    private readonly List<CardInstance> _hand;
    private readonly List<CardInstance> _discardPile;
    private readonly ReadOnlyCollection<CardInstance> _drawPileView;
    private readonly ReadOnlyCollection<CardInstance> _handView;
    private readonly ReadOnlyCollection<CardInstance> _discardPileView;

    /// <summary>
    /// 创建一组战斗牌堆。
    /// 入参会复制为内部列表，避免调用方保留外部集合后绕过 Core 修改状态。
    /// </summary>
    /// <param name="drawPile">初始抽牌堆。</param>
    /// <param name="hand">初始手牌。</param>
    /// <param name="discardPile">初始弃牌堆。</param>
    public CombatPiles(
        IReadOnlyList<CardInstance> drawPile,
        IReadOnlyList<CardInstance> hand,
        IReadOnlyList<CardInstance> discardPile
    )
    {
        _drawPile = drawPile.ToList();
        _hand = hand.ToList();
        _discardPile = discardPile.ToList();
        _drawPileView = _drawPile.AsReadOnly();
        _handView = _hand.AsReadOnly();
        _discardPileView = _discardPile.AsReadOnly();
    }

    /// <summary>
    /// 当前抽牌堆，列表头部视为下一张要抽的牌；外层只能读取，不能直接修改。
    /// </summary>
    public IReadOnlyList<CardInstance> DrawPile => _drawPileView;

    /// <summary>
    /// 当前手牌；外层只能读取，不能直接修改。
    /// </summary>
    public IReadOnlyList<CardInstance> Hand => _handView;

    /// <summary>
    /// 当前弃牌堆；外层只能读取，不能直接修改。
    /// </summary>
    public IReadOnlyList<CardInstance> DiscardPile => _discardPileView;

    /// <summary>
    /// Core 内部结算用抽牌堆。
    /// </summary>
    internal List<CardInstance> MutableDrawPile => _drawPile;

    /// <summary>
    /// Core 内部结算用手牌。
    /// </summary>
    internal List<CardInstance> MutableHand => _hand;

    /// <summary>
    /// Core 内部结算用弃牌堆。
    /// </summary>
    internal List<CardInstance> MutableDiscardPile => _discardPile;

    /// <summary>
    /// 三个牌堆中的总卡牌数量。
    /// </summary>
    public int TotalCardCount => _drawPile.Count + _hand.Count + _discardPile.Count;

    /// <summary>
    /// 统计某个卡牌定义在全部牌堆中的数量。
    /// </summary>
    /// <param name="cardId">卡牌定义 ID。</param>
    /// <returns>抽牌堆、手牌和弃牌堆中的总数量。</returns>
    public int CountAll(string cardId)
    {
        return _drawPile.Count(card => card.CardId == cardId)
            + _hand.Count(card => card.CardId == cardId)
            + _discardPile.Count(card => card.CardId == cardId);
    }
}

/// <summary>
/// 单场战斗的权威规则状态。
/// 该类型只使用纯 C# 数据，不引用 Godot 节点、资源或表现层对象。
/// </summary>
public sealed class CombatState
{
    private readonly List<EnemyCombatState> _enemies;
    private readonly ReadOnlyCollection<EnemyCombatState> _enemiesView;
    private readonly Dictionary<string, int> _temporaryCardCostModifiers = new();
    private int _pendingCoolingBonus;

    /// <summary>
    /// 创建战斗状态。
    /// </summary>
    /// <param name="player">玩家规则状态。</param>
    /// <param name="piles">战斗牌堆状态。</param>
    /// <param name="enemies">敌人规则状态列表。</param>
    /// <param name="heat">当前热值。</param>
    /// <param name="phase">当前战斗阶段。</param>
    /// <param name="outcome">当前战斗结果。</param>
    /// <param name="turnNumber">当前回合数。</param>
    /// <param name="deathReason">当前死亡入口来源。</param>
    /// <param name="temptation">本局 P 键诱惑、印记和回响状态。</param>
    /// <param name="progression">本局金币、长期牌组、奖励和商店状态。</param>
    public CombatState(
        PlayerCombatState player,
        CombatPiles piles,
        IReadOnlyList<EnemyCombatState> enemies,
        int heat,
        CombatPhase phase,
        CombatOutcome outcome,
        int turnNumber,
        CombatDeathReason deathReason = CombatDeathReason.None,
        HeartTemptationState temptation = null!,
        RunProgressionState progression = null!,
        RunState run = null!,
        FinaleState finale = null!
    )
    {
        Player = player;
        Piles = piles;
        _enemies = enemies.ToList();
        _enemiesView = _enemies.AsReadOnly();
        Heat = CombatHeatRules.ClampHeat(heat);
        Phase = phase;
        Outcome = outcome;
        TurnNumber = turnNumber;
        DeathReason = deathReason;
        Temptation = temptation ?? new HeartTemptationState();
        Progression = progression ?? RunProgressionState.CreateDefault();
        Run = run ?? RunState.CreateDefault();
        Finale = finale ?? new FinaleState();
    }

    /// <summary>
    /// 玩家规则状态。
    /// 仅允许 Core 同程序集结算代码替换，避免外层直接裁定生命、行动点或格挡。
    /// </summary>
    public PlayerCombatState Player { get; internal set; }

    /// <summary>
    /// 当前战斗牌堆。
    /// </summary>
    public CombatPiles Piles { get; internal set; }

    /// <summary>
    /// 当前敌人列表。
    /// </summary>
    public IReadOnlyList<EnemyCombatState> Enemies => _enemiesView;

    /// <summary>
    /// Core 内部结算用敌人列表。
    /// </summary>
    internal List<EnemyCombatState> MutableEnemies => _enemies;

    /// <summary>
    /// 当前热值，范围固定为 0-100。
    /// 仅允许 Core 结算代码通过统一热值入口修改。
    /// </summary>
    public int Heat { get; internal set; }

    /// <summary>
    /// 当前热值阶段。
    /// </summary>
    public HeatStage HeatStage => CombatHeatRules.GetStage(Heat);

    /// <summary>
    /// 当前战斗阶段。
    /// </summary>
    public CombatPhase Phase { get; internal set; }

    /// <summary>
    /// 当前战斗结果。
    /// </summary>
    public CombatOutcome Outcome { get; internal set; }

    /// <summary>
    /// 当前死亡入口来源。
    /// 非 None 时表示后续 F014 可接入死亡选择，而不是继续普通战斗流程。
    /// </summary>
    public CombatDeathReason DeathReason { get; internal set; }

    /// <summary>
    /// 是否已经进入死亡选择待处理入口。
    /// F013 只暴露入口，具体按 P 复活或拒绝死亡由 F014 实现。
    /// </summary>
    public bool IsDeathPending => Outcome == CombatOutcome.Defeat && DeathReason != CombatDeathReason.None;

    /// <summary>
    /// 本局 P 键诱惑、地心印记、克制回响和 Boss 回收记录。
    /// </summary>
    public HeartTemptationState Temptation { get; }

    /// <summary>
    /// 本局金币、长期牌组、奖励和商店状态。
    /// F015 首版仍挂在 CombatState 上，后续完整 Run 流程可提升为独立一局状态。
    /// </summary>
    public RunProgressionState Progression { get; }

    /// <summary>
    /// 本局下潜层级、区域和当前遭遇状态。
    /// </summary>
    public RunState Run { get; }

    /// <summary>
    /// 本局终局 Boss、试炼和结局状态。
    /// </summary>
    public FinaleState Finale { get; }

    public IReadOnlyDictionary<string, int> TemporaryCardCostModifiers => _temporaryCardCostModifiers;

    internal Dictionary<string, int> MutableTemporaryCardCostModifiers => _temporaryCardCostModifiers;

    /// <summary>
    /// 本回合下一次卡牌降热的临时加成。
    /// 由调息等卡牌写入，只能在 Core 打牌结算中消费。
    /// </summary>
    public int PendingCoolingBonus => _pendingCoolingBonus;

    internal int MutablePendingCoolingBonus
    {
        get => _pendingCoolingBonus;
        set => _pendingCoolingBonus = System.Math.Max(0, value);
    }

    /// <summary>
    /// 当前回合数，从 1 开始。
    /// </summary>
    public int TurnNumber { get; internal set; }
}
