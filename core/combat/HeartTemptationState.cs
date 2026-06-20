using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// P 键待确认上下文。
/// 当前 F014 只需要战斗确认，后续试炼或事件若需要确认可继续扩展。
/// </summary>
public enum PKeyConfirmationContext
{
    /// <summary>
    /// 没有等待处理的 P 键确认。
    /// </summary>
    None,

    /// <summary>
    /// 战斗中第一次触碰它，等待玩家确认或取消。
    /// </summary>
    Combat
}

/// <summary>
/// 最终 Boss 可读取的回收记录类型。
/// F017 会基于这些结构化记录生成 Boss 能力或台词。
/// </summary>
public enum BossRecoveryRecordType
{
    /// <summary>
    /// 战斗中触碰它，Boss 可获得战斗强化。
    /// </summary>
    CombatTouch,

    /// <summary>
    /// 商店中触碰它，Boss 可获得商店馈赠相关强化。
    /// </summary>
    ShopTouch,

    /// <summary>
    /// 死亡时靠它复活，Boss 获得地心回生。
    /// </summary>
    DeathRevival,

    /// <summary>
    /// 获得暗黑卡的占位记录，后续由牌组成长和 Boss 回收功能细化。
    /// </summary>
    DarkCardGift,

    /// <summary>
    /// 事件中触碰它，Boss 可读取来源补台词或强化。
    /// </summary>
    EventTouch
}

/// <summary>
/// 商店中触碰它后选择的馈赠。
/// 正式商店 UI 和交易由 F015 接入，Core 先提供可测试规则入口。
/// </summary>
public enum ShopPKeyGift
{
    /// <summary>
    /// 获得一张暗黑卡牌；F014 先记录占位事件。
    /// </summary>
    DarkCard,

    /// <summary>
    /// 回复 25 点生命值。
    /// </summary>
    Heal,

    /// <summary>
    /// 清空当前热值。
    /// </summary>
    ClearHeat
}

/// <summary>
/// 一条 Boss 回收记录。
/// </summary>
/// <param name="Type">回收记录类型。</param>
/// <param name="SourceId">规则来源，例如 combat、shop 或 death_revival。</param>
/// <param name="TouchCount">产生记录时的本局触碰次数。</param>
public sealed record BossRecoveryRecord(
    BossRecoveryRecordType Type,
    string SourceId,
    int TouchCount
);

/// <summary>
/// 本局和当前验证流程中的 P 键诱惑状态。
/// 该类型只保存规则数据，不引用 Godot、UI、音频或场景对象。
/// </summary>
public sealed class HeartTemptationState
{
    private readonly List<BossRecoveryRecord> _bossRecoveryRecords;
    private readonly ReadOnlyCollection<BossRecoveryRecord> _bossRecoveryRecordsView;

    /// <summary>
    /// 创建默认诱惑状态。
    /// </summary>
    public HeartTemptationState()
    {
        _bossRecoveryRecords = new List<BossRecoveryRecord>();
        _bossRecoveryRecordsView = _bossRecoveryRecords.AsReadOnly();
    }

    /// <summary>
    /// 本局是否触碰过它。
    /// </summary>
    public bool HasTouchedPKeyThisRun { get; internal set; }

    /// <summary>
    /// 本局触碰它的次数。
    /// </summary>
    public int PKeyTouchCount { get; internal set; }

    /// <summary>
    /// 当前地心印记数量。
    /// </summary>
    public int HeartMarks { get; internal set; }

    /// <summary>
    /// 当前克制回响数量。
    /// </summary>
    public int RestraintEcho { get; internal set; }

    /// <summary>
    /// 是否曾通过它从死亡入口复活。
    /// </summary>
    public bool DeathRevivalUsed { get; internal set; }

    /// <summary>
    /// 是否已经看过战斗中第一次触碰它的确认提示。
    /// </summary>
    public bool PKeyFirstCombatConfirmSeen { get; internal set; }

    /// <summary>
    /// 当前等待处理的 P 键确认上下文。
    /// </summary>
    public PKeyConfirmationContext PendingPKeyConfirmation { get; internal set; }

    /// <summary>
    /// 当前是否处于商店访问中。
    /// F014 只用于规则钩子，正式商店流程由 F015 接入。
    /// </summary>
    public bool IsShopVisitActive { get; internal set; }

    /// <summary>
    /// 本次商店访问是否已经触碰过它。
    /// </summary>
    public bool HasTouchedPKeyThisShopVisit { get; internal set; }

    /// <summary>
    /// 是否已经拒绝死亡时的触碰，供后续结局路线读取。
    /// </summary>
    public bool DeathRejected { get; internal set; }

    /// <summary>
    /// Boss 回收记录，只能由 Core 规则追加。
    /// </summary>
    public IReadOnlyList<BossRecoveryRecord> BossRecoveryRecords => _bossRecoveryRecordsView;

    internal void AddBossRecoveryRecord(BossRecoveryRecordType type, string sourceId)
    {
        _bossRecoveryRecords.Add(new BossRecoveryRecord(type, sourceId, PKeyTouchCount));
    }

    internal void RestoreBossRecoveryRecords(IEnumerable<BossRecoveryRecord> records)
    {
        _bossRecoveryRecords.Clear();
        _bossRecoveryRecords.AddRange(records);
    }

    internal bool HasBossRecoveryRecord(BossRecoveryRecordType type)
    {
        return _bossRecoveryRecords.Any(record => record.Type == type);
    }
}
