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

    public CombatDebugCheckpoint SaveDebugCheckpoint()
    {
        return _combatRuntime.SaveDebugCheckpoint();
    }

    public CombatRuntimeResult RestoreDebugCheckpoint(CombatDebugCheckpoint checkpoint)
    {
        return _combatRuntime.RestoreDebugCheckpoint(checkpoint);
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
        return ContinueAfterNodeCompletion(_combatRuntime.ClaimCombatReward(candidateId));
    }

    public CombatRuntimeResult SkipCombatReward()
    {
        return ContinueAfterNodeCompletion(_combatRuntime.SkipCombatReward());
    }

    public CombatRuntimeResult SelectRunEventOption(RunEventOptionId optionId, string deckCardInstanceId = "")
    {
        return ContinueAfterNodeCompletion(_combatRuntime.SelectRunEventOption(optionId, deckCardInstanceId));
    }

    public CombatRuntimeResult PurchaseShopCard(string itemId)
    {
        var purchase = _combatRuntime.PurchaseShopCard(itemId);
        if (!purchase.Accepted)
        {
            return purchase;
        }

        var leave = _combatRuntime.LeaveShop();
        return ContinueAfterNodeCompletion(Merge(purchase, leave));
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
        var touch = _combatRuntime.TouchPKeyInShop(gift);
        if (!touch.Accepted)
        {
            return touch;
        }

        var leave = _combatRuntime.LeaveShop();
        return ContinueAfterNodeCompletion(Merge(touch, leave));
    }

    public CombatRuntimeResult LeaveShop()
    {
        return ContinueAfterNodeCompletion(_combatRuntime.LeaveShop());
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

    public CombatRuntimeResult DebugSetHeat(int heat)
    {
        return _combatRuntime.DebugSetHeat(heat);
    }

    public CombatRuntimeResult DebugSetPlayerHealth(int health)
    {
        return _combatRuntime.DebugSetPlayerHealth(health);
    }

    public CombatRuntimeResult DebugSetGold(int gold)
    {
        return _combatRuntime.DebugSetGold(gold);
    }

    public CombatRuntimeResult DebugSetHeartMarks(int marks)
    {
        return _combatRuntime.DebugSetHeartMarks(marks);
    }

    public CombatRuntimeResult DebugSetRestraintEcho(int echo)
    {
        return _combatRuntime.DebugSetRestraintEcho(echo);
    }

    public CombatRuntimeResult DebugTouchPKey()
    {
        var request = _combatRuntime.RequestCombatPKeyTouch();
        if (!request.Accepted || request.Snapshot.Temptation.PendingPKeyConfirmation != PKeyConfirmationContext.Combat)
        {
            return request;
        }

        return Merge(request, _combatRuntime.ConfirmPKeyTouch());
    }

    public CombatRuntimeResult DebugCompleteCombat()
    {
        return CompleteCombatStep(_combatRuntime.DebugCompleteCombat());
    }

    public CombatRuntimeResult DebugResetCombat(int seed = 0)
    {
        return _combatRuntime.StartCurrentRunEncounter(seed);
    }

    public CombatRuntimeResult DebugRunNext(int seed = 0)
    {
        var snapshot = GetSnapshot();
        if (snapshot.Progression.Reward.IsAvailable && !snapshot.Progression.Reward.IsClaimed)
        {
            var skip = _combatRuntime.SkipCombatReward();
            if (!skip.Accepted)
            {
                return skip;
            }

            snapshot = skip.Snapshot;
        }

        if (!snapshot.Run.IsCurrentEncounterCompleted)
        {
            var complete = CompleteEncounterForDebug(snapshot);
            if (!complete.Accepted)
            {
                return complete;
            }

            if (complete.Snapshot.Run.CurrentLayer != snapshot.Run.CurrentLayer || complete.Snapshot.IsDeathPending)
            {
                return complete;
            }
        }

        return ContinueToNextEncounter(seed);
    }

    public CombatRuntimeResult DebugEnterFinale()
    {
        var snapshot = GetSnapshot();
        while (snapshot.Run.CurrentLayer < 9)
        {
            var next = DebugRunNext(seed: snapshot.Run.CurrentLayer + 100);
            if (!next.Accepted)
            {
                return next;
            }

            snapshot = next.Snapshot;
        }

        if (!snapshot.Run.IsCurrentEncounterCompleted)
        {
            var complete = _combatRuntime.CompleteCurrentRunEncounterForValidation();
            if (!complete.Accepted)
            {
                return complete;
            }
        }

        return _combatRuntime.EnterFinale();
    }

    public CombatRuntimeResult DebugGenerateReward(int seed = 0)
    {
        var snapshot = GetSnapshot();
        if (snapshot.Outcome != CombatOutcome.Victory)
        {
            var complete = _combatRuntime.DebugCompleteCombat();
            if (!complete.Accepted)
            {
                return complete;
            }
        }

        return _combatRuntime.GenerateCombatReward(seed);
    }

    public CombatRuntimeResult DebugOpenShop(int seed = 0)
    {
        var snapshot = GetSnapshot();
        if (snapshot.Progression.Shop.IsActive)
        {
            return new CombatRuntimeResult(
                true,
                CombatRejectionReason.None,
                new List<CombatEvent>(),
                snapshot
            );
        }

        return _combatRuntime.BeginShopVisit();
    }

    public CombatRuntimeResult DebugAddDeckCard(string cardId)
    {
        return _combatRuntime.DebugAddDeckCard(cardId);
    }

    public CombatRuntimeResult DebugKillAllEnemies()
    {
        return CompleteCombatStep(_combatRuntime.DebugCompleteCombat());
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

    private CombatRuntimeResult ContinueAfterNodeCompletion(CombatRuntimeResult result)
    {
        if (!result.Accepted || result.Snapshot.IsDeathPending)
        {
            return result;
        }

        var seed = 16 + result.Snapshot.Run.CurrentLayer;
        return Merge(result, ContinueToNextEncounter(seed));
    }

    private CombatRuntimeResult CompleteEncounterForDebug(CombatSnapshot snapshot)
    {
        switch (snapshot.Run.EncounterType)
        {
            case RunEncounterType.NormalCombat:
            case RunEncounterType.EliteCombat:
                var victory = DebugCompleteCombat();
                if (!victory.Accepted)
                {
                    return victory;
                }

                return victory.Snapshot.Progression.Reward.IsAvailable && !victory.Snapshot.Progression.Reward.IsClaimed
                    ? _combatRuntime.SkipCombatReward()
                    : victory;
            case RunEncounterType.Event:
                return SelectRunEventOption(snapshot.Run.EventId switch
                {
                    RunEventId.CrackedSupplyChest => RunEventOptionId.CarefulOpen,
                    RunEventId.TrappedExplorer => RunEventOptionId.Leave,
                    RunEventId.SilentAltar => RunEventOptionId.IgnoreAltar,
                    _ => RunEventOptionId.Leave
                });
            case RunEncounterType.Shop:
                return snapshot.Progression.Shop.IsActive
                    ? _combatRuntime.LeaveShop()
                    : _combatRuntime.CompleteCurrentRunEncounterForValidation();
            case RunEncounterType.FinaleEntrance:
                return _combatRuntime.CompleteCurrentRunEncounterForValidation();
            default:
                return _combatRuntime.CompleteCurrentRunEncounterForValidation();
        }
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
