using System.Collections.Generic;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 玩家打牌意图命令。
/// Runtime/UI 只能提交卡牌实例和目标 ID，实际合法性与效果由 Core 统一裁定。
/// </summary>
/// <param name="CardInstanceId">要打出的手牌实例 ID。</param>
/// <param name="TargetEnemyId">目标敌人 ID；无目标卡牌保持空字符串。</param>
public sealed record PlayCardCommand(string CardInstanceId, string TargetEnemyId = "");

public sealed record RunEventChoiceCommand(RunEventOptionId OptionId, string DeckCardInstanceId = "");

/// <summary>
/// Core 拒绝战斗命令的原因。
/// UI 可以用它做反馈，但不能在 UI 层复刻最终裁定。
/// </summary>
public enum CombatRejectionReason
{
    /// <summary>
    /// 命令已被接受，没有拒绝原因。
    /// </summary>
    None,

    /// <summary>
    /// 战斗已胜利、失败或进入完成阶段。
    /// </summary>
    CombatAlreadyEnded,

    /// <summary>
    /// 当前不是玩家可操作阶段。
    /// </summary>
    NotPlayerTurn,

    /// <summary>
    /// 指定卡牌实例不在当前手牌中。
    /// </summary>
    CardNotInHand,

    /// <summary>
    /// 目标缺失、死亡或与卡牌目标类型不匹配。
    /// </summary>
    InvalidTarget,

    /// <summary>
    /// 玩家当前行动点不足以支付卡牌费用。
    /// </summary>
    NotEnoughActionPoints,

    /// <summary>
    /// 当前没有等待处理的 P 键确认。
    /// </summary>
    NoPendingPKeyConfirmation,

    /// <summary>
    /// 当前没有进入死亡选择入口，不能执行死亡复活或拒绝死亡。
    /// </summary>
    NoDeathPending,

    /// <summary>
    /// 当前没有处于商店访问流程。
    /// </summary>
    NotInShop,

    /// <summary>
    /// 当前已经处于商店访问流程。
    /// </summary>
    ShopVisitAlreadyActive,

    NotCombatVictory,

    RewardAlreadyAvailable,

    RewardNotAvailable,

    RewardAlreadyClaimed,

    InvalidRewardChoice,

    NotEnoughGold,

    ShopItemNotFound,

    ShopItemAlreadyPurchased,

    DeckCardNotFound,

    DeckMinimumReached,

    CardAlreadyUpgraded,

    ShopUpgradeAlreadyUsed,

    ShopRemoveAlreadyUsed,

    CardEffectNotImplemented,

    RunEncounterNotCompleted,

    RunEncounterAlreadyCompleted,

    RunAtFinalLayer,

    NotRunFinaleEntrance,

    NotFinaleTrial,

    NotRunCombatEncounter,

    NotRunEvent,

    InvalidRunEventOption,

    EventConditionNotMet
}

/// <summary>
/// 战斗规则事件类型。
/// 事件用于 Runtime、UI、测试和日志观察规则结算结果，不作为新的权威状态源。
/// </summary>
public enum CombatEventType
{
    /// <summary>
    /// 玩家行动点被消耗。
    /// </summary>
    ActionPointsSpent,

    /// <summary>
    /// 对敌人造成伤害。
    /// </summary>
    DamageDealt,

    /// <summary>
    /// 玩家获得格挡。
    /// </summary>
    BlockGained,

    /// <summary>
    /// 抽牌事件。
    /// </summary>
    CardDrawn,

    /// <summary>
    /// 对敌人施加冻结层数。
    /// </summary>
    FreezeApplied,

    /// <summary>
    /// F012 期间的热值变化占位事件。
    /// F013 接入后初始冰系卡牌不再产出该事件，保留枚举便于兼容历史日志或临时调试。
    /// </summary>
    PendingHeatChange,

    /// <summary>
    /// 热值已经通过统一规则入口变更。
    /// Amount 记录夹取后的实际变化量。
    /// </summary>
    HeatChanged,

    /// <summary>
    /// 热值达到 100，进入死亡入口。
    /// F014 接入前先作为明确的失败来源事件。
    /// </summary>
    HeatDeathTriggered,

    /// <summary>
    /// 单张打出的卡牌进入弃牌堆。
    /// </summary>
    CardDiscarded,

    /// <summary>
    /// 单张打出的卡牌本场战斗内被消耗，不进入弃牌堆。
    /// </summary>
    CardExhausted,

    /// <summary>
    /// 回合结束时丢弃整手牌。
    /// </summary>
    HandDiscarded,

    /// <summary>
    /// 敌人攻击意图已经结算。
    /// </summary>
    EnemyAttackResolved,

    /// <summary>
    /// 玩家格挡抵消了伤害。
    /// </summary>
    BlockUsed,

    /// <summary>
    /// 玩家回合开始时清空上一轮格挡。
    /// </summary>
    BlockCleared,

    /// <summary>
    /// 玩家生命值受到伤害。
    /// </summary>
    PlayerDamaged,

    /// <summary>
    /// 新回合开始。
    /// </summary>
    TurnStarted,

    /// <summary>
    /// 战斗进入胜利或失败。
    /// </summary>
    CombatEnded,

    /// <summary>
    /// 战斗中第一次触碰它，Core 请求玩家确认。
    /// </summary>
    PKeyConfirmationRequested,

    /// <summary>
    /// 玩家取消了等待中的 P 键确认。
    /// </summary>
    PKeyConfirmationCanceled,

    /// <summary>
    /// 玩家触碰了它。
    /// </summary>
    PKeyTouched,

    /// <summary>
    /// 玩家生命值回复。
    /// </summary>
    PlayerHealed,

    /// <summary>
    /// 地心印记变化。
    /// </summary>
    HeartMarkChanged,

    /// <summary>
    /// 克制回响变化。
    /// </summary>
    RestraintEchoChanged,

    /// <summary>
    /// Boss 回收记录已写入。
    /// </summary>
    BossRecoveryRecorded,

    /// <summary>
    /// 暗黑卡馈赠占位记录已写入。
    /// </summary>
    DarkCardGiftRecorded,

    /// <summary>
    /// 玩家通过它从死亡入口复活。
    /// </summary>
    DeathRevived,

    /// <summary>
    /// 玩家拒绝死亡时触碰它。
    /// </summary>
    DeathRejected,

    /// <summary>
    /// 商店访问开始。
    /// </summary>
    ShopVisitStarted,

    /// <summary>
    /// 商店访问结束。
    /// </summary>
    ShopVisitEnded,

    GoldChanged,

    DeckCardAdded,

    DeckCardRemoved,

    DeckCardUpgraded,

    CombatRewardGenerated,

    CombatRewardClaimed,

    CombatRewardSkipped,

    ShopStockGenerated,

    ShopItemPurchased,

    RunStarted,

    RunAdvanced,

    RunEncounterStarted,

    RunEncounterCompleted,

    RunFinaleRouteDecided,

    FinaleStarted,

    FinaleBossReborn,

    FinaleBossAbilityResolved,

    FinaleTrialRoundAdvanced,

    FinaleEndingDecided,

    RunEventResolved,

    EnemyActionDelayed,

    WhisperHinted,

    CardCostIncreased
}

/// <summary>
/// 一条战斗规则事件。
/// Amount 的含义由事件类型决定，例如伤害值、抽牌数、冻结层数或回合号。
/// </summary>
/// <param name="Type">事件类型。</param>
/// <param name="SourceCardInstanceId">触发事件的卡牌实例 ID；非卡牌来源可为空。</param>
/// <param name="TargetId">事件目标 ID；无目标事件可为空。</param>
/// <param name="Amount">事件数值。</param>
public sealed record CombatEvent(
    CombatEventType Type,
    string SourceCardInstanceId,
    string TargetId,
    int Amount
);

/// <summary>
/// Core 命令执行结果。
/// 成功时携带结算事件，失败时只携带拒绝原因并保持状态不应被修改。
/// </summary>
public sealed class CombatCommandResult
{
    /// <summary>
    /// 创建一条命令结果。
    /// </summary>
    /// <param name="accepted">命令是否被接受。</param>
    /// <param name="rejectionReason">命令被拒绝时的原因。</param>
    /// <param name="events">命令产生的规则事件。</param>
    public CombatCommandResult(
        bool accepted,
        CombatRejectionReason rejectionReason,
        IReadOnlyList<CombatEvent> events
    )
    {
        Accepted = accepted;
        RejectionReason = rejectionReason;
        Events = events.ToList().AsReadOnly();
    }

    /// <summary>
    /// 命令是否被 Core 接受并结算。
    /// </summary>
    public bool Accepted { get; }

    /// <summary>
    /// 命令被拒绝时的原因；命令成功时为 None。
    /// </summary>
    public CombatRejectionReason RejectionReason { get; }

    /// <summary>
    /// 命令结算产生的事件列表。
    /// 返回可枚举列表，便于测试直接断言事件顺序。
    /// </summary>
    public IReadOnlyList<CombatEvent> Events { get; }

    /// <summary>
    /// 创建一条拒绝结果。
    /// </summary>
    /// <param name="reason">拒绝原因。</param>
    /// <returns>不携带事件的拒绝结果。</returns>
    public static CombatCommandResult Rejected(CombatRejectionReason reason)
    {
        return new CombatCommandResult(false, reason, new List<CombatEvent>());
    }

    /// <summary>
    /// 创建一条成功结果。
    /// </summary>
    /// <param name="events">成功结算产生的事件。</param>
    /// <returns>成功命令结果。</returns>
    public static CombatCommandResult AcceptedWith(IReadOnlyList<CombatEvent> events)
    {
        return new CombatCommandResult(true, CombatRejectionReason.None, events);
    }
}
