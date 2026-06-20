using System.Collections.Generic;
using System.Linq;
using EarthcoreEchoes.Core.Combat;

namespace EarthcoreEchoes.Game.Combat;

/// <summary>
/// 单局流程编排层。
/// 串联战斗、奖励、事件、商店、下潜和终局，但把所有玩法结果继续交给 Core 裁定。
/// </summary>
public sealed class RunFlowRuntime
{
    private readonly CombatRuntime _combatRuntime = new();

    /// <summary>
    /// Battle HUD 继续订阅底层战斗 Runtime 的只读快照。
    /// </summary>
    public CombatRuntime CombatRuntime => _combatRuntime;

    /// <summary>
    /// 开始一局全新的固定线性 Run。
    /// 每次调用都会创建全新 Core 状态，避免上一局数据残留。
    /// </summary>
    public CombatSnapshot StartNewRun(int seed = 0)
    {
        return _combatRuntime.StartDefaultCombat(seed);
    }

    public CombatSnapshot GetSnapshot()
    {
        return _combatRuntime.GetSnapshot();
    }

    public CombatRuntimeResult PlayCard(string cardInstanceId, string targetEnemyId = "")
    {
        return CompleteCombatStep(_combatRuntime.PlayCard(cardInstanceId, targetEnemyId));
    }

    public CombatRuntimeResult EndTurn()
    {
        var heatIncrease = GetSnapshot().Run.TurnStartHeatIncrease;
        return CompleteCombatStep(_combatRuntime.EndTurn(heatIncrease));
    }

    public CombatRuntimeResult RequestCombatPKeyTouch()
    {
        return _combatRuntime.RequestCombatPKeyTouch();
    }

    public CombatRuntimeResult ConfirmCombatPKeyTouch()
    {
        return _combatRuntime.ConfirmPKeyTouch();
    }

    public CombatRuntimeResult CancelCombatPKeyTouch()
    {
        return _combatRuntime.CancelPKeyTouch();
    }

    public CombatRuntimeResult ReviveFromDeathWithPKey()
    {
        return _combatRuntime.ReviveFromDeathWithPKey();
    }

    public CombatRuntimeResult RejectDeathPKey()
    {
        return _combatRuntime.RejectDeathPKey();
    }

    public CombatRuntimeResult ClaimCombatReward(string candidateId)
    {
        return _combatRuntime.ClaimCombatReward(candidateId);
    }

    public CombatRuntimeResult SkipCombatReward()
    {
        return _combatRuntime.SkipCombatReward();
    }

    public CombatRuntimeResult SelectRunEventOption(RunEventOptionId optionId, string deckCardInstanceId = "")
    {
        return _combatRuntime.SelectRunEventOption(optionId, deckCardInstanceId);
    }

    public CombatRuntimeResult PurchaseShopCard(string itemId)
    {
        return _combatRuntime.PurchaseShopCard(itemId);
    }

    public CombatRuntimeResult UpgradeDeckCardInShop(string deckCardInstanceId)
    {
        return _combatRuntime.UpgradeDeckCardInShop(deckCardInstanceId);
    }

    public CombatRuntimeResult RemoveDeckCardInShop(string deckCardInstanceId)
    {
        return _combatRuntime.RemoveDeckCardInShop(deckCardInstanceId);
    }

    public CombatRuntimeResult TouchPKeyInShop(ShopPKeyGift gift)
    {
        return _combatRuntime.TouchPKeyInShop(gift);
    }

    public CombatRuntimeResult LeaveShop()
    {
        return _combatRuntime.LeaveShop();
    }

    public CombatRuntimeResult EnterFinale()
    {
        return _combatRuntime.EnterFinale();
    }

    public CombatRuntimeResult AdvanceTrialRound()
    {
        return _combatRuntime.AdvanceTrialRound();
    }

    public CombatRuntimeResult TouchPKeyInTrial()
    {
        return _combatRuntime.TouchPKeyInTrial();
    }

    /// <summary>
    /// 完成当前步骤后进入下一层，并立即启动下一层对应的战斗、事件或商店入口。
    /// 层间热值若触发死亡，会停在死亡选择，不会被新遭遇覆盖。
    /// </summary>
    public CombatRuntimeResult ContinueToNextEncounter(int seed = 0)
    {
        var before = GetSnapshot();
        if (before.Run.EncounterType is RunEncounterType.NormalCombat or RunEncounterType.EliteCombat
            && before.Progression.Reward.IsAvailable
            && !before.Progression.Reward.IsClaimed)
        {
            return Rejected(CombatRejectionReason.InvalidRewardChoice);
        }

        var advance = _combatRuntime.ContinueRun();
        if (!advance.Accepted || advance.Snapshot.IsDeathPending)
        {
            return advance;
        }

        var start = _combatRuntime.StartCurrentRunEncounter(seed);
        return Merge(advance, start);
    }

    /// <summary>
    /// 自动验证专用：快速结束当前战斗，并复用正式奖励生成链路。
    /// 正式玩家入口不会调用该方法。
    /// </summary>
    public CombatRuntimeResult CompleteCombatForValidation()
    {
        return CompleteCombatStep(_combatRuntime.CompleteCombatForValidation());
    }

    private CombatRuntimeResult CompleteCombatStep(CombatRuntimeResult result)
    {
        if (!result.Accepted
            || result.Snapshot.Outcome != CombatOutcome.Victory
            || result.Snapshot.Finale.Phase is FinalePhase.Boss or FinalePhase.Ending
            || result.Snapshot.Run.EncounterType is not (RunEncounterType.NormalCombat or RunEncounterType.EliteCombat)
            || result.Snapshot.Progression.Reward.IsAvailable)
        {
            return result;
        }

        var reward = _combatRuntime.GenerateCombatReward(seed: result.Snapshot.Run.CurrentLayer);
        return Merge(result, reward);
    }

    private CombatRuntimeResult Rejected(CombatRejectionReason reason)
    {
        return new CombatRuntimeResult(
            false,
            reason,
            new List<CombatEvent>(),
            GetSnapshot()
        );
    }

    private static CombatRuntimeResult Merge(CombatRuntimeResult first, CombatRuntimeResult second)
    {
        if (!second.Accepted)
        {
            return second;
        }

        return new CombatRuntimeResult(
            first.Accepted && second.Accepted,
            CombatRejectionReason.None,
            first.Events.Concat(second.Events).ToList(),
            second.Snapshot
        );
    }
}
