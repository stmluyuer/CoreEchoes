using System.Collections.Generic;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 战斗规则结算器。
/// 负责校验玩家命令、修改 CombatState，并产出规则事件；不依赖 Godot、UI 或音频表现。
/// </summary>
public static class CombatResolver
{
    /// <summary>
    /// 尝试打出一张手牌。
    /// 会依次校验战斗状态、回合阶段、手牌、目标和行动点，全部通过后才修改状态。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <param name="command">玩家打牌意图。</param>
    /// <returns>命令是否成功，以及结算产生的规则事件。</returns>
    public static CombatCommandResult PlayCard(CombatState state, PlayCardCommand command)
    {
        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        if (state.Phase != CombatPhase.PlayerTurn)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotPlayerTurn);
        }

        var card = state.Piles.Hand.FirstOrDefault(handCard => handCard.InstanceId == command.CardInstanceId);
        if (card is null)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CardNotInHand);
        }

        var definition = CardCatalog.Get(card.CardId);
        var targetIndex = FindTargetIndex(state, definition, command.TargetEnemyId);
        if (targetIndex is null && definition.TargetType == CardTargetType.Enemy)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.InvalidTarget);
        }

        if (definition.TargetType != CardTargetType.Enemy && !string.IsNullOrWhiteSpace(command.TargetEnemyId))
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.InvalidTarget);
        }

        if (state.Player.ActionPoints < definition.Cost)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotEnoughActionPoints);
        }

        var events = new List<CombatEvent>();
        SpendActionPoints(state, definition.Cost, card, events);
        state.Piles.Hand.Remove(card);

        // 只有通过全部前置校验后才真正应用效果，保证拒绝命令不会留下半截状态。
        ApplyEffect(state, definition, card, targetIndex, events);

        state.Piles.DiscardPile.Add(card);
        events.Add(new CombatEvent(CombatEventType.CardDiscarded, card.InstanceId, string.Empty, 1));
        events.AddRange(RefreshOutcome(state).Events);

        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 结束玩家回合并结算敌人行动。
    /// 第一版采用同步结算：弃手牌、敌人行动、刷新胜负，然后进入下一玩家回合。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>回合结束流程产生的规则事件。</returns>
    public static CombatCommandResult EndPlayerTurn(CombatState state)
    {
        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        if (state.Phase != CombatPhase.PlayerTurn)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotPlayerTurn);
        }

        var events = new List<CombatEvent>();
        DiscardHand(state, events);

        state.Phase = CombatPhase.EnemyTurn;
        ResolveEnemyActions(state, events);
        events.AddRange(RefreshOutcome(state).Events);

        if (state.Outcome == CombatOutcome.InProgress)
        {
            StartNextPlayerTurn(state, events);
            events.AddRange(RefreshOutcome(state).Events);
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 根据当前生命状态刷新战斗胜负。
    /// 可在单张卡牌或回合结算后重复调用，已结束战斗不会重复产出结束事件。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>可能包含 CombatEnded 的规则事件。</returns>
    public static CombatCommandResult RefreshOutcome(CombatState state)
    {
        var events = new List<CombatEvent>();

        if (state.Outcome != CombatOutcome.InProgress)
        {
            return CombatCommandResult.AcceptedWith(events);
        }

        if (state.Player.Health <= 0)
        {
            state.Outcome = CombatOutcome.Defeat;
            state.Phase = CombatPhase.Complete;
            events.Add(new CombatEvent(CombatEventType.CombatEnded, string.Empty, "defeat", 1));
            return CombatCommandResult.AcceptedWith(events);
        }

        if (state.Enemies.All(enemy => enemy.Health <= 0))
        {
            state.Outcome = CombatOutcome.Victory;
            state.Phase = CombatPhase.Complete;
            events.Add(new CombatEvent(CombatEventType.CombatEnded, string.Empty, "victory", 1));
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    // 目标查找集中在这里，保证敌人卡不能命中空目标或已死亡敌人。
    private static int? FindTargetIndex(
        CombatState state,
        CardDefinition definition,
        string targetEnemyId
    )
    {
        if (definition.TargetType != CardTargetType.Enemy)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(targetEnemyId))
        {
            return null;
        }

        var targetIndex = state.Enemies.FindIndex(enemy => enemy.Id == targetEnemyId && enemy.Health > 0);
        return targetIndex >= 0 ? targetIndex : null;
    }

    // 行动点消耗只在费用大于 0 时产出事件，0 费卡保持事件列表干净。
    private static void SpendActionPoints(
        CombatState state,
        int cost,
        CardInstance card,
        List<CombatEvent> events
    )
    {
        if (cost <= 0)
        {
            return;
        }

        state.Player = state.Player with { ActionPoints = state.Player.ActionPoints - cost };
        events.Add(new CombatEvent(CombatEventType.ActionPointsSpent, card.InstanceId, string.Empty, cost));
    }

    // 第一版按具体卡牌 ID 分派效果，方便把策划数值直接落到测试可验证的路径上。
    private static void ApplyEffect(
        CombatState state,
        CardDefinition definition,
        CardInstance card,
        int? targetIndex,
        List<CombatEvent> events
    )
    {
        switch (definition.Id)
        {
            case CardIds.IceBlade:
                DealDamage(state, targetIndex!.Value, card, damage: 6, events);
                AddPendingHeatEvent(card, amount: -3, events);
                break;
            case CardIds.IceShield:
                GainBlock(state, card, block: 8, events);
                AddPendingHeatEvent(card, amount: -2, events);
                break;
            case CardIds.IceBreath:
                DrawCards(state, card.InstanceId, count: 1, events);
                AddPendingHeatEvent(card, amount: -5, events);
                break;
            case CardIds.WaterFlow:
                DealDamage(state, targetIndex!.Value, card, damage: 4, events);
                ApplyFreeze(state, targetIndex.Value, card, stacks: 1, events);
                break;
        }
    }

    // 伤害第一版直接扣敌人生命，敌人格挡规则后续需要时再接入。
    private static void DealDamage(
        CombatState state,
        int targetIndex,
        CardInstance card,
        int damage,
        List<CombatEvent> events
    )
    {
        var enemy = state.Enemies[targetIndex];
        var nextHealth = enemy.Health - damage;
        state.Enemies[targetIndex] = enemy with { Health = nextHealth };
        events.Add(new CombatEvent(CombatEventType.DamageDealt, card.InstanceId, enemy.Id, damage));
    }

    // 格挡累加到玩家状态，实际抵消伤害发生在敌人攻击结算中。
    private static void GainBlock(
        CombatState state,
        CardInstance card,
        int block,
        List<CombatEvent> events
    )
    {
        state.Player = state.Player with { Block = state.Player.Block + block };
        events.Add(new CombatEvent(CombatEventType.BlockGained, card.InstanceId, string.Empty, block));
    }

    // 玩家结束回合时弃掉当前手牌，避免跨回合保留未打出的牌。
    private static void DiscardHand(CombatState state, List<CombatEvent> events)
    {
        var discardCount = state.Piles.Hand.Count;
        if (discardCount <= 0)
        {
            return;
        }

        state.Piles.DiscardPile.AddRange(state.Piles.Hand);
        state.Piles.Hand.Clear();
        events.Add(new CombatEvent(CombatEventType.HandDiscarded, string.Empty, string.Empty, discardCount));
    }

    // 只结算仍存活敌人的意图，已击败敌人不再造成伤害。
    private static void ResolveEnemyActions(CombatState state, List<CombatEvent> events)
    {
        foreach (var enemy in state.Enemies.Where(enemy => enemy.Health > 0))
        {
            ResolveEnemyAttack(state, enemy, events);
        }
    }

    // 敌人伤害先消耗玩家格挡，剩余部分才扣生命。
    private static void ResolveEnemyAttack(
        CombatState state,
        EnemyCombatState enemy,
        List<CombatEvent> events
    )
    {
        var damage = enemy.Intent.Damage;
        var blockUsed = System.Math.Min(state.Player.Block, damage);
        var healthDamage = damage - blockUsed;

        if (blockUsed > 0)
        {
            state.Player = state.Player with { Block = state.Player.Block - blockUsed };
            events.Add(new CombatEvent(CombatEventType.BlockUsed, enemy.Id, string.Empty, blockUsed));
        }

        if (healthDamage > 0)
        {
            state.Player = state.Player with { Health = state.Player.Health - healthDamage };
            events.Add(new CombatEvent(CombatEventType.PlayerDamaged, enemy.Id, string.Empty, healthDamage));
        }

        events.Add(new CombatEvent(CombatEventType.EnemyAttackResolved, enemy.Id, string.Empty, damage));
    }

    // 下一玩家回合统一恢复行动点并抽基础手牌，保证回合入口状态一致。
    private static void StartNextPlayerTurn(CombatState state, List<CombatEvent> events)
    {
        ClearBlockAtPlayerTurnStart(state, events);
        state.TurnNumber++;
        state.Phase = CombatPhase.PlayerTurn;
        state.Player = state.Player with { ActionPoints = state.Player.MaxActionPoints };
        DrawCards(state, string.Empty, CombatStarter.OpeningHandSize, events);
        events.Add(new CombatEvent(CombatEventType.TurnStarted, string.Empty, "player", state.TurnNumber));
    }

    // F012 固定采用“玩家回合开始清空上一回合格挡”的规则。
    private static void ClearBlockAtPlayerTurnStart(CombatState state, List<CombatEvent> events)
    {
        if (state.Player.Block <= 0)
        {
            return;
        }

        var cleared = state.Player.Block;
        state.Player = state.Player with { Block = 0 };
        events.Add(new CombatEvent(CombatEventType.BlockCleared, string.Empty, string.Empty, cleared));
    }

    // 抽牌堆为空时先回收弃牌堆；若仍无牌可抽，则提前结束本次抽牌。
    private static void DrawCards(
        CombatState state,
        string sourceId,
        int count,
        List<CombatEvent> events
    )
    {
        var drawn = 0;
        while (drawn < count)
        {
            if (state.Piles.DrawPile.Count == 0)
            {
                RecycleDiscardIntoDrawPile(state);
            }

            if (state.Piles.DrawPile.Count == 0)
            {
                break;
            }

            var drawnCard = state.Piles.DrawPile[0];
            state.Piles.DrawPile.RemoveAt(0);
            state.Piles.Hand.Add(drawnCard);
            drawn++;
        }

        if (drawn > 0)
        {
            events.Add(new CombatEvent(CombatEventType.CardDrawn, sourceId, string.Empty, drawn));
        }
    }

    // 第一版回收弃牌堆时不重新洗牌，保持测试稳定；后续可在这里接入洗牌策略。
    private static void RecycleDiscardIntoDrawPile(CombatState state)
    {
        if (state.Piles.DiscardPile.Count == 0)
        {
            return;
        }

        state.Piles.DrawPile.AddRange(state.Piles.DiscardPile);
        state.Piles.DiscardPile.Clear();
    }

    // 冻结当前只记录层数，具体敌人意图削弱或跳过行动留给后续切片扩展。
    private static void ApplyFreeze(
        CombatState state,
        int targetIndex,
        CardInstance card,
        int stacks,
        List<CombatEvent> events
    )
    {
        var enemy = state.Enemies[targetIndex];
        state.Enemies[targetIndex] = enemy with { FreezeStacks = enemy.FreezeStacks + stacks };
        events.Add(new CombatEvent(CombatEventType.FreezeApplied, card.InstanceId, enemy.Id, stacks));
    }

    // 热值系统尚未接入，先用事件保留卡牌降热事实，避免把 F013 规则提前写进 F012。
    private static void AddPendingHeatEvent(CardInstance card, int amount, List<CombatEvent> events)
    {
        events.Add(new CombatEvent(CombatEventType.PendingHeatChange, card.InstanceId, string.Empty, amount));
    }
}
