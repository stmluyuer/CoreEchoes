using System;
using System.Collections.Generic;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 开发期调试规则入口。
/// 只供 Runtime 调试命令调用，用于构造状态和检查点；正式玩法规则仍走 CombatResolver。
/// </summary>
public static class CombatDebugResolver
{
    public const int MinGold = 0;
    public const int MaxGold = 999;
    public const int MinMarks = 0;
    public const int MaxMarks = 9;
    private const string DebugSourceId = "debug_mutation";

    public static CombatState CloneState(CombatState state)
    {
        var clone = new CombatState(
            state.Player,
            ClonePiles(state.Piles),
            state.Enemies.ToList(),
            state.Heat,
            state.Phase,
            state.Outcome,
            state.TurnNumber,
            state.DeathReason,
            CloneTemptation(state.Temptation),
            CloneProgression(state.Progression),
            CloneRun(state.Run),
            CloneFinale(state.Finale)
        );

        foreach (var item in state.TemporaryCardCostModifiers)
        {
            clone.MutableTemporaryCardCostModifiers[item.Key] = item.Value;
        }

        clone.TotalHeatLoweredThisCombat = state.TotalHeatLoweredThisCombat;
        return clone;
    }

    public static CombatCommandResult SetHeat(CombatState state, int heat)
    {
        if (heat < CombatHeatRules.MinHeat || heat > CombatHeatRules.MaxHeat)
        {
            throw new ArgumentOutOfRangeException(nameof(heat), "Heat must be between 0 and 100.");
        }

        var previous = state.Heat;
        state.Heat = heat;
        var events = new List<CombatEvent>
        {
            new(CombatEventType.HeatChanged, DebugSourceId, string.Empty, heat - previous)
        };

        if (heat >= CombatHeatRules.MaxHeat)
        {
            state.Outcome = CombatOutcome.Defeat;
            state.Phase = CombatPhase.Complete;
            state.DeathReason = CombatDeathReason.HeatReachedMaximum;
            events.Add(new CombatEvent(CombatEventType.HeatDeathTriggered, DebugSourceId, "heat", heat));
            events.Add(new CombatEvent(CombatEventType.CombatEnded, DebugSourceId, "heat_death", 1));
        }
        else if (state.DeathReason == CombatDeathReason.HeatReachedMaximum)
        {
            state.Outcome = CombatOutcome.InProgress;
            state.Phase = CombatPhase.PlayerTurn;
            state.DeathReason = CombatDeathReason.None;
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult SetPlayerHealth(CombatState state, int health)
    {
        if (health < 0 || health > state.Player.MaxHealth)
        {
            throw new ArgumentOutOfRangeException(nameof(health), $"HP must be between 0 and {state.Player.MaxHealth}.");
        }

        var previous = state.Player.Health;
        state.Player = state.Player with { Health = health };
        var events = new List<CombatEvent>();
        var delta = health - previous;
        if (delta > 0)
        {
            events.Add(new CombatEvent(CombatEventType.PlayerHealed, DebugSourceId, string.Empty, delta));
        }
        else if (delta < 0)
        {
            events.Add(new CombatEvent(CombatEventType.PlayerDamaged, DebugSourceId, string.Empty, -delta));
        }

        if (health <= 0)
        {
            state.Outcome = CombatOutcome.Defeat;
            state.Phase = CombatPhase.Complete;
            state.DeathReason = CombatDeathReason.PlayerHealthDepleted;
            events.Add(new CombatEvent(CombatEventType.CombatEnded, DebugSourceId, "defeat", 1));
        }
        else if (state.DeathReason == CombatDeathReason.PlayerHealthDepleted)
        {
            state.Outcome = CombatOutcome.InProgress;
            state.Phase = CombatPhase.PlayerTurn;
            state.DeathReason = CombatDeathReason.None;
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult SetGold(CombatState state, int gold)
    {
        if (gold is < MinGold or > MaxGold)
        {
            throw new ArgumentOutOfRangeException(nameof(gold), "Gold must be between 0 and 999.");
        }

        var previous = state.Progression.Gold;
        state.Progression.Gold = gold;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.GoldChanged, DebugSourceId, string.Empty, gold - previous)
        });
    }

    public static CombatCommandResult SetHeartMarks(CombatState state, int marks)
    {
        if (marks is < MinMarks or > MaxMarks)
        {
            throw new ArgumentOutOfRangeException(nameof(marks), "P key marks must be between 0 and 9.");
        }

        var previous = state.Temptation.HeartMarks;
        state.Temptation.HeartMarks = marks;
        if (marks > 0)
        {
            state.Temptation.HasTouchedPKeyThisRun = true;
            state.Temptation.PKeyTouchCount = Math.Max(state.Temptation.PKeyTouchCount, marks);
        }

        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.HeartMarkChanged, DebugSourceId, string.Empty, marks - previous)
        });
    }

    public static CombatCommandResult SetRestraintEcho(CombatState state, int echo)
    {
        if (echo is < 0 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(echo), "Restraint echo must be between 0 and 9.");
        }

        var previous = state.Temptation.RestraintEcho;
        state.Temptation.RestraintEcho = echo;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.RestraintEchoChanged, DebugSourceId, string.Empty, echo - previous)
        });
    }

    public static CombatCommandResult CompleteCombat(CombatState state)
    {
        foreach (var enemy in state.MutableEnemies.ToList())
        {
            var index = state.MutableEnemies.FindIndex(item => item.Id == enemy.Id);
            state.MutableEnemies[index] = enemy with { Health = 0 };
        }

        return CombatResolver.RefreshOutcome(state);
    }

    public static CombatCommandResult AddDeckCard(CombatState state, string cardId)
    {
        _ = CardCatalog.Get(cardId);
        var events = new List<CombatEvent>();
        var card = state.Progression.AddCard(cardId);
        events.Add(new CombatEvent(CombatEventType.DeckCardAdded, DebugSourceId, card.CardId, 1));
        return CombatCommandResult.AcceptedWith(events);
    }

    private static CombatPiles ClonePiles(CombatPiles piles)
    {
        return new CombatPiles(
            piles.DrawPile.ToList(),
            piles.Hand.ToList(),
            piles.DiscardPile.ToList()
        );
    }

    private static HeartTemptationState CloneTemptation(HeartTemptationState temptation)
    {
        var clone = new HeartTemptationState
        {
            HasTouchedPKeyThisRun = temptation.HasTouchedPKeyThisRun,
            PKeyTouchCount = temptation.PKeyTouchCount,
            HeartMarks = temptation.HeartMarks,
            RestraintEcho = temptation.RestraintEcho,
            DeathRevivalUsed = temptation.DeathRevivalUsed,
            PKeyFirstCombatConfirmSeen = temptation.PKeyFirstCombatConfirmSeen,
            PendingPKeyConfirmation = temptation.PendingPKeyConfirmation,
            IsShopVisitActive = temptation.IsShopVisitActive,
            HasTouchedPKeyThisShopVisit = temptation.HasTouchedPKeyThisShopVisit,
            DeathRejected = temptation.DeathRejected
        };
        clone.RestoreBossRecoveryRecords(temptation.BossRecoveryRecords);
        return clone;
    }

    private static RunProgressionState CloneProgression(RunProgressionState progression)
    {
        var clone = new RunProgressionState(
            progression.Gold,
            progression.Deck.ToList(),
            progression.NextDeckInstanceNumber
        );
        clone.Reward.IsAvailable = progression.Reward.IsAvailable;
        clone.Reward.IsClaimed = progression.Reward.IsClaimed;
        clone.Reward.GoldAmount = progression.Reward.GoldAmount;
        clone.Reward.SetCandidates(progression.Reward.Candidates);
        clone.Shop.IsActive = progression.Shop.IsActive;
        clone.Shop.UpgradeUsed = progression.Shop.UpgradeUsed;
        clone.Shop.RemoveUsed = progression.Shop.RemoveUsed;
        clone.Shop.SetItems(progression.Shop.Items);
        return clone;
    }

    private static RunState CloneRun(RunState run)
    {
        var clone = new RunState(run.Script.ToList(), run.CurrentLayer, run.IsCurrentEncounterCompleted)
        {
            FinaleRoute = run.FinaleRoute
        };
        return clone;
    }

    private static FinaleState CloneFinale(FinaleState finale)
    {
        var boss = new FinaleBossState(finale.Boss.MaxHealth, finale.Boss.Abilities)
        {
            Health = finale.Boss.Health,
            RebirthAvailable = finale.Boss.RebirthAvailable
        };

        return new FinaleState
        {
            Phase = finale.Phase,
            Ending = finale.Ending,
            Route = finale.Route,
            Boss = boss,
            Trial = new FinaleTrialState
            {
                CurrentRound = finale.Trial.CurrentRound,
                CompletedRounds = finale.Trial.CompletedRounds
            }
        };
    }
}

public sealed record CombatDebugCheckpoint(CombatState State);
