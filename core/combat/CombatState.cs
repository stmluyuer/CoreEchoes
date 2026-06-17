using System.Collections.Generic;
using System.Linq;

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
        DrawPile = drawPile.ToList();
        Hand = hand.ToList();
        DiscardPile = discardPile.ToList();
    }

    /// <summary>
    /// 当前抽牌堆，列表头部视为下一张要抽的牌。
    /// </summary>
    public List<CardInstance> DrawPile { get; }

    /// <summary>
    /// 当前手牌。
    /// </summary>
    public List<CardInstance> Hand { get; }

    /// <summary>
    /// 当前弃牌堆。
    /// </summary>
    public List<CardInstance> DiscardPile { get; }

    /// <summary>
    /// 三个牌堆中的总卡牌数量。
    /// </summary>
    public int TotalCardCount => DrawPile.Count + Hand.Count + DiscardPile.Count;

    /// <summary>
    /// 统计某个卡牌定义在全部牌堆中的数量。
    /// </summary>
    /// <param name="cardId">卡牌定义 ID。</param>
    /// <returns>抽牌堆、手牌和弃牌堆中的总数量。</returns>
    public int CountAll(string cardId)
    {
        return DrawPile.Count(card => card.CardId == cardId)
            + Hand.Count(card => card.CardId == cardId)
            + DiscardPile.Count(card => card.CardId == cardId);
    }
}

/// <summary>
/// 单场战斗的权威规则状态。
/// 该类型只使用纯 C# 数据，不引用 Godot 节点、资源或表现层对象。
/// </summary>
public sealed class CombatState
{
    /// <summary>
    /// 创建战斗状态。
    /// </summary>
    /// <param name="player">玩家规则状态。</param>
    /// <param name="piles">战斗牌堆状态。</param>
    /// <param name="enemies">敌人规则状态列表。</param>
    /// <param name="phase">当前战斗阶段。</param>
    /// <param name="outcome">当前战斗结果。</param>
    /// <param name="turnNumber">当前回合数。</param>
    public CombatState(
        PlayerCombatState player,
        CombatPiles piles,
        IReadOnlyList<EnemyCombatState> enemies,
        CombatPhase phase,
        CombatOutcome outcome,
        int turnNumber
    )
    {
        Player = player;
        Piles = piles;
        Enemies = enemies.ToList();
        Phase = phase;
        Outcome = outcome;
        TurnNumber = turnNumber;
    }

    /// <summary>
    /// 玩家规则状态。
    /// 仅允许 Core 同程序集结算代码替换，避免外层直接裁定生命、行动点或格挡。
    /// </summary>
    public PlayerCombatState Player { get; internal set; }

    /// <summary>
    /// 当前战斗牌堆。
    /// </summary>
    public CombatPiles Piles { get; }

    /// <summary>
    /// 当前敌人列表。
    /// </summary>
    public List<EnemyCombatState> Enemies { get; }

    /// <summary>
    /// 当前战斗阶段。
    /// </summary>
    public CombatPhase Phase { get; internal set; }

    /// <summary>
    /// 当前战斗结果。
    /// </summary>
    public CombatOutcome Outcome { get; internal set; }

    /// <summary>
    /// 当前回合数，从 1 开始。
    /// </summary>
    public int TurnNumber { get; internal set; }
}
