using System;
using System.Collections.Generic;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 战斗规则结算器。
/// 负责校验玩家命令、修改 CombatState，并产出规则事件；不依赖 Godot、UI 或音频表现。
/// </summary>
public static class CombatResolver
{
    private const string DepthEnterHeatSourceId = "depth_enter_heat";
    private const string TurnStartHeatSourceId = "turn_start_heat";
    private const string HeatPressureSourceId = "heat_pressure";
    private const string CombatPKeySourceId = "p_key_combat";
    private const string DeathRevivalSourceId = "p_key_death_revival";
    private const string DeathRejectSourceId = "p_key_death_reject";
    private const string ShopGiftSourceId = "p_key_shop";
    private const string ShopLeaveSourceId = "shop_leave_restraint";
    private const string EventRestraintSourceId = "event_restraint";
    private const string RewardSourceId = "combat_reward";
    private const string ShopPurchaseSourceId = "shop_purchase";
    private const string ShopUpgradeSourceId = "shop_upgrade";
    private const string ShopRemoveSourceId = "shop_remove";
    private const string FinaleSourceId = "finale";
    private const string FinaleTrialSourceId = "finale_trial";
    private const string FinaleBossSourceId = "earthcore_shadow";
    private static readonly int[] FinaleTrialTurnStartHeatIncreases = { 10, 15, 20, 30, 50 };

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
        var cardCost = GetCardCost(state, card);
        var targetIndex = FindTargetIndex(state, definition, command.TargetEnemyId);
        if (targetIndex is null && definition.TargetType == CardTargetType.Enemy)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.InvalidTarget);
        }

        if (definition.TargetType != CardTargetType.Enemy && !string.IsNullOrWhiteSpace(command.TargetEnemyId))
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.InvalidTarget);
        }

        if (state.Player.ActionPoints < cardCost)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotEnoughActionPoints);
        }

        if (!definition.IsCombatEffectImplemented)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CardEffectNotImplemented);
        }

        var events = new List<CombatEvent>();
        SpendActionPoints(state, cardCost, card, events);
        state.Piles.MutableHand.Remove(card);

        // 只有通过全部前置校验后才真正应用效果，保证拒绝命令不会留下半截状态。
        ApplyEffect(state, definition, card, targetIndex, events);

        if (ShouldExhaustAfterPlay(definition))
        {
            events.Add(new CombatEvent(CombatEventType.CardExhausted, card.InstanceId, string.Empty, 1));
        }
        else
        {
            state.Piles.MutableDiscardPile.Add(card);
            events.Add(new CombatEvent(CombatEventType.CardDiscarded, card.InstanceId, string.Empty, 1));
        }

        events.AddRange(RefreshOutcome(state).Events);

        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 结束玩家回合并结算敌人行动。
    /// 第一版采用同步结算：弃手牌、敌人行动、刷新胜负，然后进入下一玩家回合。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>回合结束流程产生的规则事件。</returns>
    public static CombatCommandResult EndPlayerTurn(CombatState state, int playerTurnHeatIncrease = 0)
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
        state.MutablePendingCoolingBonus = 0;

        state.Phase = CombatPhase.EnemyTurn;
        ResolveEnemyActions(state, events);
        events.AddRange(RefreshOutcome(state).Events);

        if (state.Outcome == CombatOutcome.InProgress)
        {
            StartNextPlayerTurn(state, events, playerTurnHeatIncrease);
            events.AddRange(RefreshOutcome(state).Events);
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 统一变更热值。
    /// 所有升温和降温都应经过该入口夹取，并在达到 100 时进入死亡入口。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <param name="amount">热值变化量，正数升温，负数降温。</param>
    /// <param name="sourceId">规则来源 ID，可为卡牌实例、层间结算或调试来源。</param>
    /// <returns>热值结算事件。</returns>
    public static CombatCommandResult ChangeHeat(CombatState state, int amount, string sourceId = "")
    {
        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        var events = new List<CombatEvent>();
        ChangeHeat(state, amount, sourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 结算进入新层时的固定升温。
    /// Runtime 只调用该入口，不重复实现 +8、夹取或死亡判断。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>层间升温产生的规则事件。</returns>
    public static CombatCommandResult ApplyDepthHeat(CombatState state)
    {
        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        var events = new List<CombatEvent>();
        ChangeHeat(state, CombatHeatRules.HeatOnDepthEnter, DepthEnterHeatSourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 战斗中请求触碰它。
    /// 第一次只进入确认待处理，确认提示看过后后续战斗触碰会直接结算。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>P 键请求事件或结算事件。</returns>
    public static CombatCommandResult RequestCombatPKeyTouch(CombatState state)
    {
        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        if (state.Phase != CombatPhase.PlayerTurn)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotPlayerTurn);
        }

        if (!state.Temptation.PKeyFirstCombatConfirmSeen)
        {
            state.Temptation.PKeyFirstCombatConfirmSeen = true;
            state.Temptation.PendingPKeyConfirmation = PKeyConfirmationContext.Combat;
            return CombatCommandResult.AcceptedWith(new[]
            {
                new CombatEvent(CombatEventType.PKeyConfirmationRequested, CombatPKeySourceId, "combat", 1)
            });
        }

        var events = new List<CombatEvent>();
        ResolveCombatPKeyTouch(state, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 确认等待中的战斗 P 键触碰。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>确认后的馈赠结算事件。</returns>
    public static CombatCommandResult ConfirmPKeyTouch(CombatState state)
    {
        if (state.Temptation.PendingPKeyConfirmation != PKeyConfirmationContext.Combat)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NoPendingPKeyConfirmation);
        }

        if (state.Outcome != CombatOutcome.InProgress || state.Phase == CombatPhase.Complete)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CombatAlreadyEnded);
        }

        state.Temptation.PendingPKeyConfirmation = PKeyConfirmationContext.None;
        var events = new List<CombatEvent>();
        ResolveCombatPKeyTouch(state, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 取消等待中的 P 键确认，不结算任何收益或代价。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>取消确认事件。</returns>
    public static CombatCommandResult CancelPKeyTouch(CombatState state)
    {
        if (state.Temptation.PendingPKeyConfirmation == PKeyConfirmationContext.None)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NoPendingPKeyConfirmation);
        }

        var previousContext = state.Temptation.PendingPKeyConfirmation;
        state.Temptation.PendingPKeyConfirmation = PKeyConfirmationContext.None;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.PKeyConfirmationCanceled, CombatPKeySourceId, previousContext.ToString(), 1)
        });
    }

    /// <summary>
    /// 死亡入口中触碰它并复活。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>死亡馈赠结算事件。</returns>
    public static CombatCommandResult ReviveFromDeathWithPKey(CombatState state)
    {
        if (!state.IsDeathPending)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NoDeathPending);
        }

        var events = new List<CombatEvent>();
        var revivedHealth = (int)Math.Floor(state.Player.MaxHealth * 0.6);
        var healed = Math.Max(0, revivedHealth - state.Player.Health);
        if (healed > 0)
        {
            events.Add(new CombatEvent(CombatEventType.PlayerHealed, DeathRevivalSourceId, string.Empty, healed));
        }

        var heatChange = 30 - state.Heat;
        state.Player = state.Player with
        {
            Health = revivedHealth,
            ActionPoints = state.Player.MaxActionPoints,
            Block = 0
        };
        state.Heat = CombatHeatRules.ClampHeat(30);
        events.Add(new CombatEvent(CombatEventType.HeatChanged, DeathRevivalSourceId, string.Empty, heatChange));

        state.Outcome = CombatOutcome.InProgress;
        state.Phase = CombatPhase.PlayerTurn;
        state.DeathReason = CombatDeathReason.None;
        state.Temptation.DeathRevivalUsed = true;
        state.Temptation.DeathRejected = false;
        RegisterPKeyTouch(state, DeathRevivalSourceId, events);
        AddHeartMarks(state, 3, DeathRevivalSourceId, events);
        RecordBossRecovery(state, BossRecoveryRecordType.DeathRevival, DeathRevivalSourceId, events);
        RecordBossRecovery(state, BossRecoveryRecordType.DarkCardGift, DeathRevivalSourceId, events);
        AddDeckCard(state, CardCatalog.DarkCardIds[0], DeathRevivalSourceId, events);
        events.Add(new CombatEvent(CombatEventType.DarkCardGiftRecorded, DeathRevivalSourceId, "death_revival", 1));
        events.Add(new CombatEvent(CombatEventType.DeathRevived, DeathRevivalSourceId, string.Empty, 1));

        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 死亡入口中拒绝触碰它。
    /// </summary>
    /// <param name="state">当前战斗权威状态。</param>
    /// <returns>拒绝死亡馈赠事件。</returns>
    public static CombatCommandResult RejectDeathPKey(CombatState state)
    {
        if (!state.IsDeathPending)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NoDeathPending);
        }

        state.Temptation.DeathRejected = true;
        var events = new List<CombatEvent>
        {
            new CombatEvent(CombatEventType.DeathRejected, DeathRejectSourceId, state.DeathReason.ToString(), 1)
        };
        DecideEnding(state, FinaleEndingType.Death, DeathRejectSourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 开始一次商店访问，用于记录本次离店时是否克制。
    /// </summary>
    /// <param name="state">当前战斗或本局权威状态。</param>
    /// <returns>商店访问开始事件。</returns>
    public static CombatCommandResult BeginShopVisit(CombatState state)
    {
        if (state.Temptation.IsShopVisitActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.ShopVisitAlreadyActive);
        }

        state.Temptation.IsShopVisitActive = true;
        state.Temptation.HasTouchedPKeyThisShopVisit = false;
        state.Progression.Shop.IsActive = true;
        state.Progression.Shop.UpgradeUsed = false;
        state.Progression.Shop.RemoveUsed = false;
        state.Progression.Shop.SetItems(CreateShopItems(seed: state.TurnNumber));
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.ShopVisitStarted, ShopGiftSourceId, string.Empty, 1),
            new CombatEvent(CombatEventType.ShopStockGenerated, ShopGiftSourceId, string.Empty, state.Progression.Shop.Items.Count)
        });
    }

    /// <summary>
    /// 商店中触碰它并选择一个馈赠。
    /// </summary>
    /// <param name="state">当前战斗或本局权威状态。</param>
    /// <param name="gift">玩家选择的商店馈赠。</param>
    /// <returns>商店馈赠结算事件。</returns>
    public static CombatCommandResult TouchPKeyInShop(CombatState state, ShopPKeyGift gift)
    {
        if (!state.Temptation.IsShopVisitActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotInShop);
        }

        var events = new List<CombatEvent>();
        RegisterPKeyTouch(state, ShopGiftSourceId, events);
        state.Temptation.HasTouchedPKeyThisShopVisit = true;

        switch (gift)
        {
            case ShopPKeyGift.ClearHeat:
                SetHeat(state, 0, ShopGiftSourceId, events);
                break;
            case ShopPKeyGift.Heal:
                HealPlayer(state, amount: 25, ShopGiftSourceId, events);
                break;
            case ShopPKeyGift.DarkCard:
                AddDeckCard(state, CardCatalog.DarkCardIds[0], ShopGiftSourceId, events);
                RecordBossRecovery(state, BossRecoveryRecordType.DarkCardGift, ShopGiftSourceId, events);
                events.Add(new CombatEvent(CombatEventType.DarkCardGiftRecorded, ShopGiftSourceId, "shop", 1));
                break;
            default:
                throw new InvalidOperationException($"No shop P key gift resolver for gift: {gift}.");
        }

        AddHeartMarks(state, 1, ShopGiftSourceId, events);
        RecordBossRecovery(state, BossRecoveryRecordType.ShopTouch, ShopGiftSourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 离开商店。若本次商店没有触碰它，则获得 1 点克制回响。
    /// </summary>
    /// <param name="state">当前战斗或本局权威状态。</param>
    /// <returns>离店事件，可能包含克制回响变化。</returns>
    public static CombatCommandResult LeaveShop(CombatState state)
    {
        if (!state.Temptation.IsShopVisitActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotInShop);
        }

        var events = new List<CombatEvent>();
        if (!state.Temptation.HasTouchedPKeyThisShopVisit)
        {
            AddRestraintEcho(state, 1, ShopLeaveSourceId, events);
        }

        state.Temptation.IsShopVisitActive = false;
        state.Temptation.HasTouchedPKeyThisShopVisit = false;
        state.Progression.Shop.Clear();
        if (state.Run.CurrentEncounter.Type == RunEncounterType.Shop)
        {
            state.Run.IsCurrentEncounterCompleted = true;
            events.Add(new CombatEvent(CombatEventType.RunEncounterCompleted, state.Run.CurrentEncounter.EncounterId, string.Empty, state.Run.CurrentLayer));
        }

        events.Add(new CombatEvent(CombatEventType.ShopVisitEnded, ShopLeaveSourceId, string.Empty, 1));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult GainGold(CombatState state, int amount, string sourceId = "")
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Gold gain cannot be negative.");
        }

        var events = new List<CombatEvent>();
        AddGold(state, amount, sourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult GenerateCombatReward(CombatState state, int seed = 0)
    {
        if (state.Outcome != CombatOutcome.Victory)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotCombatVictory);
        }

        if (state.Progression.Reward.IsAvailable)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RewardAlreadyAvailable);
        }

        var events = new List<CombatEvent>();
        state.Progression.Reward.IsAvailable = true;
        state.Progression.Reward.IsClaimed = false;
        state.Progression.Reward.GoldAmount = RunProgressionRules.NormalCombatGoldReward;
        state.Progression.Reward.SetCandidates(CreateRewardCandidates(state, seed));
        AddGold(state, state.Progression.Reward.GoldAmount, RewardSourceId, events);
        events.Add(new CombatEvent(
            CombatEventType.CombatRewardGenerated,
            RewardSourceId,
            string.Empty,
            state.Progression.Reward.Candidates.Count
        ));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult ClaimCombatReward(CombatState state, string candidateId)
    {
        if (!state.Progression.Reward.IsAvailable)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RewardNotAvailable);
        }

        if (state.Progression.Reward.IsClaimed)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RewardAlreadyClaimed);
        }

        var candidate = state.Progression.Reward.Candidates.FirstOrDefault(item => item.CandidateId == candidateId);
        if (candidate is null)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.InvalidRewardChoice);
        }

        var events = new List<CombatEvent>();
        AddDeckCard(state, candidate.CardId, RewardSourceId, events);
        state.Progression.Reward.IsClaimed = true;
        events.Add(new CombatEvent(CombatEventType.CombatRewardClaimed, RewardSourceId, candidate.CardId, 1));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult SkipCombatReward(CombatState state)
    {
        if (!state.Progression.Reward.IsAvailable)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RewardNotAvailable);
        }

        if (state.Progression.Reward.IsClaimed)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RewardAlreadyClaimed);
        }

        state.Progression.Reward.IsClaimed = true;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.CombatRewardSkipped, RewardSourceId, string.Empty, 1)
        });
    }

    public static CombatCommandResult PurchaseShopCard(CombatState state, string itemId)
    {
        if (!state.Temptation.IsShopVisitActive || !state.Progression.Shop.IsActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotInShop);
        }

        var itemIndex = state.Progression.Shop.Items.ToList().FindIndex(item => item.ItemId == itemId);
        if (itemIndex < 0)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.ShopItemNotFound);
        }

        var item = state.Progression.Shop.Items[itemIndex];
        if (item.IsPurchased)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.ShopItemAlreadyPurchased);
        }

        var events = new List<CombatEvent>();
        if (!TrySpendGold(state, item.Price, ShopPurchaseSourceId, events))
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotEnoughGold);
        }

        AddDeckCard(state, item.CardId, ShopPurchaseSourceId, events);
        state.Progression.Shop.ReplaceItem(itemIndex, item with { IsPurchased = true });
        events.Add(new CombatEvent(CombatEventType.ShopItemPurchased, ShopPurchaseSourceId, item.CardId, item.Price));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult UpgradeDeckCardInShop(CombatState state, string deckCardInstanceId)
    {
        if (!state.Temptation.IsShopVisitActive || !state.Progression.Shop.IsActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotInShop);
        }

        if (state.Progression.Shop.UpgradeUsed)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.ShopUpgradeAlreadyUsed);
        }

        var target = state.Progression.FindDeckCard(deckCardInstanceId);
        if (target is null)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.DeckCardNotFound);
        }

        if (target.IsUpgraded)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.CardAlreadyUpgraded);
        }

        var events = new List<CombatEvent>();
        if (!TrySpendGold(state, RunProgressionRules.UpgradePrice, ShopUpgradeSourceId, events))
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotEnoughGold);
        }

        state.Progression.TryUpgradeCard(deckCardInstanceId, out var upgraded);
        state.Progression.Shop.UpgradeUsed = true;
        events.Add(new CombatEvent(CombatEventType.DeckCardUpgraded, ShopUpgradeSourceId, upgraded.CardId, RunProgressionRules.UpgradePrice));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult RemoveDeckCardInShop(CombatState state, string deckCardInstanceId)
    {
        if (!state.Temptation.IsShopVisitActive || !state.Progression.Shop.IsActive)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotInShop);
        }

        if (state.Progression.Shop.RemoveUsed)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.ShopRemoveAlreadyUsed);
        }

        if (state.Progression.FindDeckCard(deckCardInstanceId) is null)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.DeckCardNotFound);
        }

        if (state.Progression.Deck.Count <= RunProgressionRules.MinimumDeckSize)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.DeckMinimumReached);
        }

        var events = new List<CombatEvent>();
        if (!TrySpendGold(state, RunProgressionRules.RemovePrice, ShopRemoveSourceId, events))
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotEnoughGold);
        }

        state.Progression.TryRemoveCard(deckCardInstanceId, out var removed);
        state.Progression.Shop.RemoveUsed = true;
        events.Add(new CombatEvent(CombatEventType.DeckCardRemoved, ShopRemoveSourceId, removed.CardId, RunProgressionRules.RemovePrice));
        return CombatCommandResult.AcceptedWith(events);
    }

    /// <summary>
    /// 事件中拒绝地心帮助，获得克制回响。
    /// 具体事件内容和选项由 F016 接入。
    /// </summary>
    /// <param name="state">当前战斗或本局权威状态。</param>
    /// <param name="sourceId">事件来源 ID。</param>
    /// <returns>克制回响变化事件。</returns>
    public static CombatCommandResult GainRestraintEchoFromEvent(CombatState state, string sourceId = EventRestraintSourceId)
    {
        var events = new List<CombatEvent>();
        AddRestraintEcho(state, 1, sourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult StartCurrentRunEncounter(CombatState state, int seed = 0)
    {
        var encounter = state.Run.CurrentEncounter;
        var events = new List<CombatEvent>();

        if (encounter.Type is RunEncounterType.NormalCombat or RunEncounterType.EliteCombat)
        {
            state.Piles = CombatStarter.CreatePilesFromProgression(state.Progression, seed);
            state.MutableEnemies.Clear();
            state.MutableEnemies.Add(CombatStarter.CreateEnemy(encounter.EnemyId));
            state.Player = state.Player with
            {
                ActionPoints = state.Player.MaxActionPoints,
                Block = 0
            };
            state.MutableTemporaryCardCostModifiers.Clear();
            state.Phase = CombatPhase.PlayerTurn;
            state.Outcome = CombatOutcome.InProgress;
            state.DeathReason = CombatDeathReason.None;
            state.TotalHeatLoweredThisCombat = 0;
            state.TurnNumber = 1;
        }
        else if (encounter.Type == RunEncounterType.Shop && !state.Temptation.IsShopVisitActive)
        {
            ClearCombatPresentationState(state);
            var shopResult = BeginShopVisit(state);
            if (!shopResult.Accepted)
            {
                return shopResult;
            }

            events.AddRange(shopResult.Events);
        }
        else if (encounter.Type is RunEncounterType.Event or RunEncounterType.FinaleEntrance)
        {
            ClearCombatPresentationState(state);
        }

        events.Add(new CombatEvent(CombatEventType.RunEncounterStarted, encounter.EncounterId, encounter.EnemyId, state.Run.CurrentLayer));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult CompleteCurrentRunEncounter(CombatState state)
    {
        if (state.Run.IsCurrentEncounterCompleted)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RunEncounterAlreadyCompleted);
        }

        state.Run.IsCurrentEncounterCompleted = true;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.RunEncounterCompleted, state.Run.CurrentEncounter.EncounterId, string.Empty, state.Run.CurrentLayer)
        });
    }

    public static CombatCommandResult ContinueRun(CombatState state)
    {
        if (!state.Run.IsCurrentEncounterCompleted)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RunEncounterNotCompleted);
        }

        if (state.Run.IsAtFinalLayer)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RunAtFinalLayer);
        }

        var events = new List<CombatEvent>();
        state.Run.CurrentLayer++;
        state.Run.IsCurrentEncounterCompleted = false;
        state.Progression.Reward.Clear();
        ApplyRunDepthHeat(state, events);
        var encounter = state.Run.CurrentEncounter;
        events.Add(new CombatEvent(CombatEventType.RunAdvanced, encounter.EncounterId, encounter.EnemyId, state.Run.CurrentLayer));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult DecideFinaleRoute(CombatState state)
    {
        if (state.Run.CurrentEncounter.Type != RunEncounterType.FinaleEntrance)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotRunFinaleEntrance);
        }

        state.Run.FinaleRoute = state.Temptation.HasTouchedPKeyThisRun
            ? RunFinaleRoute.Boss
            : RunFinaleRoute.Trial;
        return CombatCommandResult.AcceptedWith(new[]
        {
            new CombatEvent(CombatEventType.RunFinaleRouteDecided, state.Run.CurrentEncounter.EncounterId, state.Run.FinaleRoute.ToString(), state.Run.CurrentLayer)
        });
    }

    public static CombatCommandResult EnterFinale(CombatState state)
    {
        if (state.Run.CurrentEncounter.Type != RunEncounterType.FinaleEntrance)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotRunFinaleEntrance);
        }

        var routeResult = DecideFinaleRoute(state);
        if (!routeResult.Accepted)
        {
            return routeResult;
        }

        var events = new List<CombatEvent>(routeResult.Events);
        state.Finale.Route = state.Run.FinaleRoute;
        if (state.Finale.Route == RunFinaleRoute.Boss)
        {
            StartFinaleBoss(state, events);
        }
        else
        {
            StartFinaleTrial(state, events);
        }

        events.Add(new CombatEvent(CombatEventType.FinaleStarted, FinaleSourceId, state.Finale.Route.ToString(), state.Run.CurrentLayer));
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult AdvanceTrialRound(CombatState state)
    {
        if (state.Finale.Phase != FinalePhase.Trial)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotFinaleTrial);
        }

        return EndPlayerTurn(state);
    }

    public static CombatCommandResult TouchPKeyInTrial(CombatState state)
    {
        if (state.Finale.Phase != FinalePhase.Trial)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotFinaleTrial);
        }

        var events = new List<CombatEvent>();
        RegisterPKeyTouch(state, FinaleTrialSourceId, events);
        DecideEnding(state, FinaleEndingType.IncompleteTruth, FinaleTrialSourceId, events);
        return CombatCommandResult.AcceptedWith(events);
    }

    public static CombatCommandResult SelectRunEventOption(CombatState state, RunEventChoiceCommand command)
    {
        var encounter = state.Run.CurrentEncounter;
        if (encounter.Type != RunEncounterType.Event)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.NotRunEvent);
        }

        if (state.Run.IsCurrentEncounterCompleted)
        {
            return CombatCommandResult.Rejected(CombatRejectionReason.RunEncounterAlreadyCompleted);
        }

        var events = new List<CombatEvent>();
        var accepted = encounter.EventId switch
        {
            RunEventId.CrackedSupplyChest => ResolveCrackedSupplyChest(state, command, events),
            RunEventId.TrappedExplorer => ResolveTrappedExplorer(state, command, events),
            RunEventId.SilentAltar => ResolveSilentAltar(state, command, events),
            _ => CombatRejectionReason.InvalidRunEventOption
        };

        if (accepted != CombatRejectionReason.None)
        {
            return CombatCommandResult.Rejected(accepted);
        }

        state.Run.IsCurrentEncounterCompleted = true;
        events.Add(new CombatEvent(CombatEventType.RunEventResolved, encounter.EncounterId, command.OptionId.ToString(), state.Run.CurrentLayer));
        events.Add(new CombatEvent(CombatEventType.RunEncounterCompleted, encounter.EncounterId, string.Empty, state.Run.CurrentLayer));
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

        SyncFinaleBossHealthFromEnemy(state);

        if (state.Player.Health <= 0)
        {
            state.Outcome = CombatOutcome.Defeat;
            state.Phase = CombatPhase.Complete;
            state.DeathReason = CombatDeathReason.PlayerHealthDepleted;
            events.Add(new CombatEvent(CombatEventType.CombatEnded, string.Empty, "defeat", 1));
            return CombatCommandResult.AcceptedWith(events);
        }

        if (state.Enemies.All(enemy => enemy.Health <= 0) && state.Finale.Phase != FinalePhase.Trial)
        {
            if (TryResolveBossRebirth(state, events))
            {
                return CombatCommandResult.AcceptedWith(events);
            }

            state.Outcome = CombatOutcome.Victory;
            state.Phase = CombatPhase.Complete;
            state.DeathReason = CombatDeathReason.None;
            events.Add(new CombatEvent(CombatEventType.CombatEnded, string.Empty, "victory", 1));
            if (state.Finale.Phase == FinalePhase.Boss)
            {
                DecideEnding(state, FinaleEndingType.IncompleteTruth, FinaleBossSourceId, events);
            }

            if (state.Run.CurrentEncounter.Type is RunEncounterType.NormalCombat or RunEncounterType.EliteCombat)
            {
                state.Run.IsCurrentEncounterCompleted = true;
                events.Add(new CombatEvent(CombatEventType.RunEncounterCompleted, state.Run.CurrentEncounter.EncounterId, string.Empty, state.Run.CurrentLayer));
            }
        }

        return CombatCommandResult.AcceptedWith(events);
    }

    private static CombatRejectionReason ResolveCrackedSupplyChest(
        CombatState state,
        RunEventChoiceCommand command,
        List<CombatEvent> events
    )
    {
        switch (command.OptionId)
        {
            case RunEventOptionId.CarefulOpen:
                AddGold(state, 20, "event_cracked_supply_chest", events);
                ChangeHeat(state, 10, "event_cracked_supply_chest", events);
                return CombatRejectionReason.None;
            case RunEventOptionId.CoolWithIce:
                if (!HasIceCardInDeck(state))
                {
                    return CombatRejectionReason.EventConditionNotMet;
                }

                AddGold(state, 25, "event_cracked_supply_chest", events);
                ChangeHeat(state, -5, "event_cracked_supply_chest", events);
                return CombatRejectionReason.None;
            case RunEventOptionId.TouchIt:
                AddGold(state, 60, "event_cracked_supply_chest_touch", events);
                RegisterEventPKeyTouch(state, "event_cracked_supply_chest_touch", 1, addDarkCard: false, upgradeDarkCard: false, events);
                return CombatRejectionReason.None;
            default:
                return CombatRejectionReason.InvalidRunEventOption;
        }
    }

    private static CombatRejectionReason ResolveTrappedExplorer(
        CombatState state,
        RunEventChoiceCommand command,
        List<CombatEvent> events
    )
    {
        switch (command.OptionId)
        {
            case RunEventOptionId.Dig:
                DealDamageToPlayer(state, "event_trapped_explorer", 8, events);
                AddRestraintEcho(state, 1, "event_trapped_explorer", events);
                return CombatRejectionReason.None;
            case RunEventOptionId.Leave:
                return CombatRejectionReason.None;
            case RunEventOptionId.TouchIt:
                RegisterEventPKeyTouch(state, "event_trapped_explorer_touch", 1, addDarkCard: true, upgradeDarkCard: false, events);
                return CombatRejectionReason.None;
            default:
                return CombatRejectionReason.InvalidRunEventOption;
        }
    }

    private static CombatRejectionReason ResolveSilentAltar(
        CombatState state,
        RunEventChoiceCommand command,
        List<CombatEvent> events
    )
    {
        switch (command.OptionId)
        {
            case RunEventOptionId.IgnoreAltar:
                AddRestraintEcho(state, 1, "event_silent_altar", events);
                return CombatRejectionReason.None;
            case RunEventOptionId.OfferCard:
                if (string.IsNullOrWhiteSpace(command.DeckCardInstanceId)
                    || state.Progression.FindDeckCard(command.DeckCardInstanceId) is null)
                {
                    return CombatRejectionReason.DeckCardNotFound;
                }

                if (state.Progression.Deck.Count <= RunProgressionRules.MinimumDeckSize)
                {
                    return CombatRejectionReason.DeckMinimumReached;
                }

                state.Progression.TryRemoveCard(command.DeckCardInstanceId, out var removed);
                events.Add(new CombatEvent(CombatEventType.DeckCardRemoved, "event_silent_altar", removed.CardId, 0));
                ChangeHeat(state, -10, "event_silent_altar", events);
                return CombatRejectionReason.None;
            case RunEventOptionId.TouchIt:
                RegisterEventPKeyTouch(state, "event_silent_altar_touch", 2, addDarkCard: true, upgradeDarkCard: true, events);
                return CombatRejectionReason.None;
            default:
                return CombatRejectionReason.InvalidRunEventOption;
        }
    }

    private static void RegisterEventPKeyTouch(
        CombatState state,
        string sourceId,
        int heartMarks,
        bool addDarkCard,
        bool upgradeDarkCard,
        List<CombatEvent> events
    )
    {
        RegisterPKeyTouch(state, sourceId, events);
        AddHeartMarks(state, heartMarks, sourceId, events);
        RecordBossRecovery(state, BossRecoveryRecordType.EventTouch, sourceId, events);

        if (!addDarkCard)
        {
            return;
        }

        var card = AddDeckCard(state, CardCatalog.DarkCardIds[0], sourceId, events);
        if (upgradeDarkCard && state.Progression.TryUpgradeCard(card.InstanceId, out var upgraded))
        {
            events.Add(new CombatEvent(CombatEventType.DeckCardUpgraded, sourceId, upgraded.CardId, 0));
        }

        RecordBossRecovery(state, BossRecoveryRecordType.DarkCardGift, sourceId, events);
        events.Add(new CombatEvent(CombatEventType.DarkCardGiftRecorded, sourceId, "event", 1));
    }

    private static bool HasIceCardInDeck(CombatState state)
    {
        return state.Progression.Deck.Any(card => card.CardId is
            CardIds.IceBlade
            or CardIds.IceShield
            or CardIds.IceBreath
            or CardIds.WaterFlow
            or CardIds.FrostSlash
            or CardIds.ShatterIce
            or CardIds.FrostArmor
            or CardIds.ColdEntanglement
            or CardIds.ColdSurge
            or CardIds.FrozenBlood
        );
    }

    private static void ApplyRunDepthHeat(CombatState state, List<CombatEvent> events)
    {
        var previousHeat = state.Heat;
        state.Heat = CombatHeatRules.ClampHeat(previousHeat + CombatHeatRules.HeatOnDepthEnter);
        events.Add(new CombatEvent(CombatEventType.HeatChanged, DepthEnterHeatSourceId, string.Empty, state.Heat - previousHeat));

        if (state.Heat < CombatHeatRules.MaxHeat)
        {
            return;
        }

        state.Outcome = CombatOutcome.Defeat;
        state.Phase = CombatPhase.Complete;
        state.DeathReason = CombatDeathReason.HeatReachedMaximum;
        events.Add(new CombatEvent(CombatEventType.HeatDeathTriggered, DepthEnterHeatSourceId, "heat", state.Heat));
        events.Add(new CombatEvent(CombatEventType.CombatEnded, DepthEnterHeatSourceId, "heat_death", 1));
    }

    // 热值夹取和死亡入口集中在这里，避免卡牌、层间和事件各写一套上下限判断。
    private static void ChangeHeat(
        CombatState state,
        int amount,
        string sourceId,
        List<CombatEvent> events
    )
    {
        var previousHeat = state.Heat;
        var nextHeat = CombatHeatRules.ClampHeat(previousHeat + amount);
        var actualChange = nextHeat - previousHeat;

        state.Heat = nextHeat;
        events.Add(new CombatEvent(CombatEventType.HeatChanged, sourceId, string.Empty, actualChange));
        if (actualChange < 0 && IsCombatActive(state))
        {
            state.TotalHeatLoweredThisCombat += -actualChange;
        }

        if (nextHeat < CombatHeatRules.MaxHeat || state.Outcome != CombatOutcome.InProgress)
        {
            return;
        }

        state.Outcome = CombatOutcome.Defeat;
        state.Phase = CombatPhase.Complete;
        state.DeathReason = CombatDeathReason.HeatReachedMaximum;
        events.Add(new CombatEvent(CombatEventType.HeatDeathTriggered, sourceId, "heat", nextHeat));
        events.Add(new CombatEvent(CombatEventType.CombatEnded, sourceId, "heat_death", 1));
    }

    private static void ResolveCombatPKeyTouch(CombatState state, List<CombatEvent> events)
    {
        RegisterPKeyTouch(state, CombatPKeySourceId, events);
        ChangeHeat(state, amount: -35, CombatPKeySourceId, events);
        HealPlayer(state, amount: 15, CombatPKeySourceId, events);
        DrawCards(state, CombatPKeySourceId, count: 2, events);
        AddHeartMarks(state, 1, CombatPKeySourceId, events);
        RecordBossRecovery(state, BossRecoveryRecordType.CombatTouch, CombatPKeySourceId, events);
    }

    private static void RegisterPKeyTouch(CombatState state, string sourceId, List<CombatEvent> events)
    {
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Temptation.PKeyTouchCount++;
        events.Add(new CombatEvent(CombatEventType.PKeyTouched, sourceId, string.Empty, state.Temptation.PKeyTouchCount));
    }

    private static void AddGold(CombatState state, int amount, string sourceId, List<CombatEvent> events)
    {
        if (amount <= 0)
        {
            return;
        }

        state.Progression.Gold += amount;
        events.Add(new CombatEvent(CombatEventType.GoldChanged, sourceId, string.Empty, amount));
    }

    private static bool TrySpendGold(CombatState state, int amount, string sourceId, List<CombatEvent> events)
    {
        if (state.Progression.Gold < amount)
        {
            return false;
        }

        state.Progression.Gold -= amount;
        events.Add(new CombatEvent(CombatEventType.GoldChanged, sourceId, string.Empty, -amount));
        return true;
    }

    private static DeckCardInstance AddDeckCard(
        CombatState state,
        string cardId,
        string sourceId,
        List<CombatEvent> events
    )
    {
        var card = state.Progression.AddCard(cardId);
        events.Add(new CombatEvent(CombatEventType.DeckCardAdded, sourceId, card.CardId, 1));
        return card;
    }

    private static void AddHeartMarks(CombatState state, int amount, string sourceId, List<CombatEvent> events)
    {
        state.Temptation.HeartMarks += amount;
        events.Add(new CombatEvent(CombatEventType.HeartMarkChanged, sourceId, string.Empty, amount));
    }

    private static void AddRestraintEcho(CombatState state, int amount, string sourceId, List<CombatEvent> events)
    {
        state.Temptation.RestraintEcho += amount;
        events.Add(new CombatEvent(CombatEventType.RestraintEchoChanged, sourceId, string.Empty, amount));
    }

    private static void RecordBossRecovery(
        CombatState state,
        BossRecoveryRecordType type,
        string sourceId,
        List<CombatEvent> events
    )
    {
        state.Temptation.AddBossRecoveryRecord(type, sourceId);
        events.Add(new CombatEvent(CombatEventType.BossRecoveryRecorded, sourceId, type.ToString(), 1));
    }

    private static void HealPlayer(CombatState state, int amount, string sourceId, List<CombatEvent> events)
    {
        var previousHealth = state.Player.Health;
        var nextHealth = Math.Min(state.Player.MaxHealth, previousHealth + amount);
        var actualHeal = nextHealth - previousHealth;
        state.Player = state.Player with { Health = nextHealth };

        if (actualHeal > 0)
        {
            events.Add(new CombatEvent(CombatEventType.PlayerHealed, sourceId, string.Empty, actualHeal));
        }
    }

    private static void SetHeat(CombatState state, int heat, string sourceId, List<CombatEvent> events)
    {
        var previousHeat = state.Heat;
        state.Heat = CombatHeatRules.ClampHeat(heat);
        events.Add(new CombatEvent(CombatEventType.HeatChanged, sourceId, string.Empty, state.Heat - previousHeat));
    }

    private static IReadOnlyList<RewardCardCandidate> CreateRewardCandidates(CombatState state, int seed)
    {
        var pool = CreateRewardPool(state);
        return PickRewardCardIds(pool, seed, RunProgressionRules.RewardCardChoiceCount)
            .Select((cardId, index) => new RewardCardCandidate($"reward_{index + 1}", cardId))
            .ToList();
    }

    private static IReadOnlyList<string> CreateRewardPool(CombatState state)
    {
        var pool = CardCatalog.RewardNormalCardIds.ToList();
        if (state.Temptation.RestraintEcho >= RunProgressionRules.EchoUnlockRestraintEcho)
        {
            pool.AddRange(CardCatalog.EchoCardIds);
        }

        return pool;
    }

    private static IReadOnlyList<ShopCardItem> CreateShopItems(int seed)
    {
        return PickCardIds(CardCatalog.ShopNormalCardIds, seed, count: 3)
            .Select((cardId, index) => new ShopCardItem(
                $"shop_card_{index + 1}",
                cardId,
                RunProgressionRules.NormalCardPrice
            ))
            .ToList();
    }

    private static IReadOnlyList<string> PickCardIds(IReadOnlyList<string> pool, int seed, int count)
    {
        if (pool.Count == 0)
        {
            return Array.Empty<string>();
        }

        var startIndex = Math.Abs(seed) % pool.Count;
        var result = new List<string>();
        for (var offset = 0; offset < count; offset++)
        {
            result.Add(pool[(startIndex + offset) % pool.Count]);
        }

        return result;
    }

    private static IReadOnlyList<string> PickRewardCardIds(IReadOnlyList<string> pool, int seed, int count)
    {
        if (pool.Count == 0)
        {
            return Array.Empty<string>();
        }

        var startIndex = Math.Abs(seed) % pool.Count;
        var result = new List<string>();
        var usedPrimaryArchetypes = new HashSet<CardArchetype>();

        for (var offset = 0; offset < pool.Count && result.Count < count; offset++)
        {
            var cardId = pool[(startIndex + offset) % pool.Count];
            var primaryArchetype = GetPrimaryArchetype(cardId);
            if (usedPrimaryArchetypes.Contains(primaryArchetype))
            {
                continue;
            }

            result.Add(cardId);
            usedPrimaryArchetypes.Add(primaryArchetype);
        }

        for (var offset = 0; offset < pool.Count && result.Count < count; offset++)
        {
            var cardId = pool[(startIndex + offset) % pool.Count];
            if (result.Contains(cardId))
            {
                continue;
            }

            result.Add(cardId);
        }

        return result;
    }

    private static CardArchetype GetPrimaryArchetype(string cardId)
    {
        var archetypes = CardCatalog.Get(cardId).Archetypes;
        return archetypes.Count > 0 ? archetypes[0] : CardArchetype.Attack;
    }

    private static int GetCardCost(CombatState state, CardInstance card)
    {
        var definition = CardCatalog.Get(card.CardId);
        var modifier = state.TemporaryCardCostModifiers.TryGetValue(card.InstanceId, out var value) ? value : 0;
        return Math.Max(0, definition.Cost + modifier);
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

        var targetIndex = state.MutableEnemies.FindIndex(enemy => enemy.Id == targetEnemyId && enemy.Health > 0);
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
                ConsumeFreeze(state, targetIndex.Value, stacks: 1);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.FrostSlash:
                DealDamage(state, targetIndex!.Value, card, damage: 14, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.ShatterIce:
                DealDamageToAllEnemies(state, card, baseDamage: 8, frozenMultiplier: 1, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.IceShield:
                GainBlock(state, card, block: 6, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.FrostArmor:
                GainBlock(state, card, block: 15, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.ColdEntanglement:
                GainBlock(state, card, block: 8, events);
                ApplyFreezeToAllEnemies(state, card, stacks: 1, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.IceBreath:
                DrawCards(state, card.InstanceId, count: 1, events);
                if (ChangeHeatFromCard(state, amount: -6, card, events) == 0)
                {
                    GainBlock(state, card, block: 4, events);
                }
                break;
            case CardIds.ColdSurge:
                var heatBeforeColdSurge = state.Heat;
                ChangeHeatFromCard(state, amount: -25, card, events);
                if (heatBeforeColdSurge >= 50)
                {
                    DrawCards(state, card.InstanceId, count: 2, events);
                    GainActionPoints(state, amount: 2);
                }
                else if (heatBeforeColdSurge >= 30)
                {
                    DrawCards(state, card.InstanceId, count: 1, events);
                    GainActionPoints(state, amount: 1);
                }

                break;
            case CardIds.FrozenBlood:
                ChangeHeatFromCard(state, amount: -18, card, events);
                LosePlayerHealth(state, card.InstanceId, amount: 4, events);
                GainActionPoints(state, amount: 2);
                break;
            case CardIds.SteadyDescent:
                var heatBeforeSteadyDescent = state.Heat;
                ApplyNormalCardCooling(state, definition, card, events);
                AddGold(state, GetSteadyDescentGold(heatBeforeSteadyDescent), card.InstanceId, events);
                break;
            case CardIds.RecenterBreath:
                DrawCards(state, card.InstanceId, count: 3, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.WaterFlow:
                DealDamage(state, targetIndex!.Value, card, damage: 4, events);
                ApplyFreeze(state, targetIndex.Value, card, stacks: 1, events);
                ApplyNormalCardCooling(state, definition, card, events);
                break;
            case CardIds.HeartClaw:
                DealDamage(state, targetIndex!.Value, card, damage: 18, events);
                ChangeHeatFromCard(state, amount: 10, card, events);
                break;
            case CardIds.BlackBloodReturn:
                HealPlayer(state, amount: (int)Math.Floor(state.Heat * 0.4f), card.InstanceId, events);
                ReducePlayerMaxHealth(state, amount: 2, card.InstanceId, events);
                break;
            case CardIds.BorrowedCold:
                ChangeHeatFromCard(state, amount: -40, card, events);
                DrawCards(state, card.InstanceId, count: 1, events);
                AddHeartMarks(state, amount: 1, card.InstanceId, events);
                RecordBossRecovery(state, BossRecoveryRecordType.DarkCardGift, card.InstanceId, events);
                break;
            case CardIds.EchoTrade:
                DrawCards(state, card.InstanceId, count: 4, events);
                GainActionPoints(state, amount: 1);
                RecordBossRecovery(state, BossRecoveryRecordType.DarkCardGift, card.InstanceId, events);
                break;
            case CardIds.CalmEcho:
                ChangeHeatFromCard(state, amount: -4, card, events);
                if (!state.Temptation.HasTouchedPKeyThisRun)
                {
                    DrawCards(state, card.InstanceId, count: 1, events);
                }

                break;
            case CardIds.GuardHeart:
                GainBlock(state, card, block: state.Temptation.HeartMarks == 0 ? 15 : 10, events);
                break;
            case CardIds.SurfaceMemory:
                var neverTouched = !state.Temptation.HasTouchedPKeyThisRun;
                ChangeHeatFromCard(state, amount: neverTouched ? -24 : -12, card, events);
                HealPlayer(state, amount: neverTouched ? 10 : 5, card.InstanceId, events);
                break;
            case CardIds.LingeringColdEcho:
                DealDamage(state, targetIndex!.Value, card, damage: state.TotalHeatLoweredThisCombat, events);
                break;
            case CardIds.StillnessEcho:
                ApplyFrozenTurnSkip(state, targetIndex!.Value, card, events);
                break;
            default:
                throw new InvalidOperationException($"No combat effect resolver for card id: {definition.Id}.");
        }
    }

    private static bool ShouldExhaustAfterPlay(CardDefinition definition)
    {
        return definition.Id == CardIds.StillnessEcho;
    }

    private static int ApplyNormalCardCooling(
        CombatState state,
        CardDefinition definition,
        CardInstance card,
        List<CombatEvent> events
    )
    {
        if (definition.Kind != CardKind.Normal)
        {
            return 0;
        }

        var amount = definition.Cost <= 1 ? -2 : -4;
        return ChangeHeatFromCard(state, amount, card, events);
    }

    private static int ChangeHeatFromCard(
        CombatState state,
        int amount,
        CardInstance card,
        List<CombatEvent> events
    )
    {
        var previousHeat = state.Heat;
        var adjustedAmount = amount;
        if (amount < 0 && state.PendingCoolingBonus > 0)
        {
            adjustedAmount -= state.PendingCoolingBonus;
            state.MutablePendingCoolingBonus = 0;
        }

        ChangeHeat(state, adjustedAmount, card.InstanceId, events);
        return state.Heat - previousHeat;
    }

    private static int GetSteadyDescentGold(int heat)
    {
        if (heat > 90)
        {
            return 20;
        }

        if (heat > 80)
        {
            return 10;
        }

        if (heat > 50)
        {
            return 5;
        }

        return 3;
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
        var enemy = state.MutableEnemies[targetIndex];
        var nextHealth = enemy.Health - damage;
        if (enemy.Id == EnemyIds.EchoTrial)
        {
            nextHealth = Math.Max(1, nextHealth);
        }

        state.MutableEnemies[targetIndex] = enemy with { Health = nextHealth };
        events.Add(new CombatEvent(CombatEventType.DamageDealt, card.InstanceId, enemy.Id, damage));
    }

    private static void DealDamageToAllEnemies(
        CombatState state,
        CardInstance card,
        int baseDamage,
        int frozenMultiplier,
        List<CombatEvent> events
    )
    {
        for (var index = 0; index < state.MutableEnemies.Count; index++)
        {
            var enemy = state.MutableEnemies[index];
            if (enemy.Health <= 0)
            {
                continue;
            }

            var damage = enemy.FreezeStacks > 0 ? baseDamage * frozenMultiplier : baseDamage;
            var nextHealth = enemy.Health - damage;
            if (enemy.Id == EnemyIds.EchoTrial)
            {
                nextHealth = Math.Max(1, nextHealth);
            }

            state.MutableEnemies[index] = enemy with { Health = nextHealth };
            events.Add(new CombatEvent(CombatEventType.DamageDealt, card.InstanceId, enemy.Id, damage));
        }
    }

    private static void ConsumeFreeze(CombatState state, int targetIndex, int stacks)
    {
        var enemy = state.MutableEnemies[targetIndex];
        if (enemy.FreezeStacks <= 0 || stacks <= 0)
        {
            return;
        }

        state.MutableEnemies[targetIndex] = enemy with
        {
            FreezeStacks = Math.Max(0, enemy.FreezeStacks - stacks)
        };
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

    private static void GainActionPoints(CombatState state, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        state.Player = state.Player with { ActionPoints = state.Player.ActionPoints + amount };
    }

    // 玩家结束回合时弃掉当前手牌，避免跨回合保留未打出的牌。
    private static void DiscardHand(CombatState state, List<CombatEvent> events)
    {
        var discardCount = state.Piles.Hand.Count;
        if (discardCount <= 0)
        {
            return;
        }

        state.Piles.MutableDiscardPile.AddRange(state.Piles.Hand);
        state.Piles.MutableHand.Clear();
        events.Add(new CombatEvent(CombatEventType.HandDiscarded, string.Empty, string.Empty, discardCount));
    }

    // 只结算仍存活敌人的意图，已击败敌人不再造成伤害。
    private static void ResolveEnemyActions(CombatState state, List<CombatEvent> events)
    {
        foreach (var enemy in state.Enemies.Where(enemy => enemy.Health > 0).ToList())
        {
            ResolveEnemyAttack(state, enemy, events);
        }
    }

    // 敌人伤害先消耗玩家格挡，剩余部分才扣生命；特殊敌人行为也集中在这里裁定。
    private static void ResolveEnemyAttack(
        CombatState state,
        EnemyCombatState enemy,
        List<CombatEvent> events
    )
    {
        if (enemy.Id == EnemyIds.EarthcoreShadow
            && enemy.FreezeStacks > 0
            && state.Finale.Boss.HasAbility(FinaleBossAbility.ClearFreeze))
        {
            var index = state.MutableEnemies.FindIndex(item => item.Id == enemy.Id);
            enemy = enemy with { FreezeStacks = 0 };
            state.MutableEnemies[index] = enemy;
            events.Add(new CombatEvent(CombatEventType.FinaleBossAbilityResolved, enemy.Id, "ClearFreeze", 1));
        }

        if (enemy.FrozenTurnSkips > 0)
        {
            var index = state.MutableEnemies.FindIndex(item => item.Id == enemy.Id);
            state.MutableEnemies[index] = enemy with { FrozenTurnSkips = enemy.FrozenTurnSkips - 1 };
            events.Add(new CombatEvent(CombatEventType.EnemyActionDelayed, enemy.Id, "frozen_turn", 1));
            return;
        }

        if (enemy.Id == EnemyIds.StoneGolem && enemy.FreezeStacks > 0)
        {
            var index = state.MutableEnemies.FindIndex(item => item.Id == enemy.Id);
            state.MutableEnemies[index] = enemy with { FreezeStacks = enemy.FreezeStacks - 1 };
            events.Add(new CombatEvent(CombatEventType.EnemyActionDelayed, enemy.Id, "freeze", 1));
            return;
        }

        var damage = enemy.Intent.Damage;
        if (enemy.Id == EnemyIds.AshPriest && state.Heat >= CombatHeatRules.MediumHeatStart)
        {
            damage += 5;
            events.Add(new CombatEvent(CombatEventType.WhisperHinted, enemy.Id, "heat", state.Heat));
        }

        if (enemy.Id == EnemyIds.BlackIceGuard && state.Temptation.HeartMarks > 0)
        {
            damage += 4;
        }

        if (enemy.Id == EnemyIds.EarthcoreShadow && state.Finale.Boss.HasAbility(FinaleBossAbility.HighDamageStrike))
        {
            damage += 6;
        }

        if (enemy.Id == EnemyIds.CaveBat && state.Player.Block > 0)
        {
            var shredded = Math.Min(4, state.Player.Block);
            state.Player = state.Player with { Block = state.Player.Block - shredded };
            events.Add(new CombatEvent(CombatEventType.BlockUsed, enemy.Id, "shred", shredded));
        }

        DealDamageToPlayer(state, sourceId: enemy.Id, damage, events);
        events.Add(new CombatEvent(CombatEventType.EnemyAttackResolved, enemy.Id, string.Empty, damage));

        if (enemy.Id == EnemyIds.HeatRockWorm)
        {
            var heatIncrease = enemy.FreezeStacks > 0 ? 1 : 3;
            ChangeHeat(state, heatIncrease, enemy.Id, events);
        }
    }

    // 下一玩家回合统一恢复行动点并抽基础手牌，保证回合入口状态一致。
    private static void StartNextPlayerTurn(
        CombatState state,
        List<CombatEvent> events,
        int playerTurnHeatIncrease
    )
    {
        state.TurnNumber++;
        state.Phase = CombatPhase.PlayerTurn;

        ApplyTurnStartHeat(state, playerTurnHeatIncrease, events);
        ApplyFinaleBossTurnStartHeat(state, events);
        if (state.Outcome != CombatOutcome.InProgress)
        {
            return;
        }

        ApplyFinaleTrialTurnStartHeat(state, events);
        if (state.Outcome != CombatOutcome.InProgress)
        {
            return;
        }

        ApplyHeatPressureDamage(state, events);
        if (state.Player.Health <= 0)
        {
            return;
        }

        CompleteFinaleTrialRound(state, events);
        if (state.Outcome != CombatOutcome.InProgress)
        {
            return;
        }

        ClearBlockAtPlayerTurnStart(state, events);
        state.MutableTemporaryCardCostModifiers.Clear();
        state.MutablePendingCoolingBonus = 0;
        state.Player = state.Player with { ActionPoints = state.Player.MaxActionPoints };
        DrawCards(state, string.Empty, GetPlayerTurnDrawCount(state), events);
        ApplyBlackIceGuardCostTax(state, events);
        events.Add(new CombatEvent(CombatEventType.TurnStarted, string.Empty, "player", state.TurnNumber));
    }

    private static void ApplyFinaleTrialTurnStartHeat(CombatState state, List<CombatEvent> events)
    {
        if (state.Finale.Phase != FinalePhase.Trial)
        {
            return;
        }

        var roundIndex = Math.Clamp(state.Finale.Trial.CurrentRound - 1, 0, FinaleTrialTurnStartHeatIncreases.Length - 1);
        ChangeHeat(state, FinaleTrialTurnStartHeatIncreases[roundIndex], FinaleTrialSourceId, events);
    }

    private static void CompleteFinaleTrialRound(CombatState state, List<CombatEvent> events)
    {
        if (state.Finale.Phase != FinalePhase.Trial)
        {
            return;
        }

        state.Finale.Trial.CompletedRounds++;
        events.Add(new CombatEvent(
            CombatEventType.FinaleTrialRoundAdvanced,
            FinaleTrialSourceId,
            string.Empty,
            state.Finale.Trial.CompletedRounds
        ));

        if (state.Finale.Trial.CompletedRounds >= FinaleTrialState.RequiredCompletedRounds)
        {
            DecideEnding(state, FinaleEndingType.TrueEnding, FinaleTrialSourceId, events);
        }
        else
        {
            state.Finale.Trial.CurrentRound++;
        }
    }

    private static void ApplyBlackIceGuardCostTax(CombatState state, List<CombatEvent> events)
    {
        if (!state.Enemies.Any(enemy => enemy.Id == EnemyIds.BlackIceGuard && enemy.Health > 0))
        {
            return;
        }

        if ((state.TurnNumber - 1) % 2 != 0 || state.Piles.Hand.Count == 0)
        {
            return;
        }

        var target = state.Piles.Hand[0];
        state.MutableTemporaryCardCostModifiers[target.InstanceId] = 1;
        events.Add(new CombatEvent(CombatEventType.CardCostIncreased, EnemyIds.BlackIceGuard, target.InstanceId, 1));
    }

    // F013 先接收调用方给出的区域热度；具体区域分布留给 F016。
    private static void ApplyTurnStartHeat(
        CombatState state,
        int playerTurnHeatIncrease,
        List<CombatEvent> events
    )
    {
        var heatIncrease = CombatHeatRules.ClampTurnStartHeatIncrease(playerTurnHeatIncrease);
        if (heatIncrease <= 0)
        {
            return;
        }

        ChangeHeat(state, heatIncrease, TurnStartHeatSourceId, events);
    }

    // 热值阶段伤害按普通伤害处理：先消耗格挡，剩余部分扣生命。
    private static void ApplyHeatPressureDamage(CombatState state, List<CombatEvent> events)
    {
        var damage = state.HeatStage switch
        {
            HeatStage.Medium => CombatHeatRules.MediumHeatDamage,
            HeatStage.High => CombatHeatRules.HighHeatDamage,
            _ => 0
        };

        if (damage <= 0)
        {
            return;
        }

        DealDamageToPlayer(state, HeatPressureSourceId, damage, events);
    }

    // 高热阶段基础抽牌数 -1，且抽牌数不能低于 0。
    private static int GetPlayerTurnDrawCount(CombatState state)
    {
        var penalty = state.HeatStage == HeatStage.High ? CombatHeatRules.HighHeatDrawPenalty : 0;
        if (state.Finale.Phase == FinalePhase.Boss
            && state.Finale.Boss.HasAbility(FinaleBossAbility.DrawSuppression)
            && state.TurnNumber % 3 == 0)
        {
            penalty++;
        }

        return System.Math.Max(0, CombatStarter.OpeningHandSize - penalty);
    }

    // 玩家受到普通伤害时先扣格挡，剩余部分扣生命。
    private static void DealDamageToPlayer(
        CombatState state,
        string sourceId,
        int damage,
        List<CombatEvent> events
    )
    {
        var blockUsed = System.Math.Min(state.Player.Block, damage);
        var healthDamage = damage - blockUsed;

        if (blockUsed > 0)
        {
            state.Player = state.Player with { Block = state.Player.Block - blockUsed };
            events.Add(new CombatEvent(CombatEventType.BlockUsed, sourceId, string.Empty, blockUsed));
        }

        if (healthDamage > 0)
        {
            state.Player = state.Player with { Health = state.Player.Health - healthDamage };
            events.Add(new CombatEvent(CombatEventType.PlayerDamaged, sourceId, string.Empty, healthDamage));
        }
    }

    private static void LosePlayerHealth(
        CombatState state,
        string sourceId,
        int amount,
        List<CombatEvent> events
    )
    {
        if (amount <= 0)
        {
            return;
        }

        var actualLoss = Math.Min(state.Player.Health, amount);
        state.Player = state.Player with { Health = state.Player.Health - actualLoss };
        if (actualLoss > 0)
        {
            events.Add(new CombatEvent(CombatEventType.PlayerDamaged, sourceId, "life_loss", actualLoss));
        }
    }

    private static void ReducePlayerMaxHealth(
        CombatState state,
        int amount,
        string sourceId,
        List<CombatEvent> events
    )
    {
        if (amount <= 0)
        {
            return;
        }

        var nextMaxHealth = Math.Max(1, state.Player.MaxHealth - amount);
        var nextHealth = Math.Min(state.Player.Health, nextMaxHealth);
        state.Player = state.Player with
        {
            MaxHealth = nextMaxHealth,
            Health = nextHealth
        };
        events.Add(new CombatEvent(CombatEventType.PlayerDamaged, sourceId, "max_health", amount));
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
            state.Piles.MutableDrawPile.RemoveAt(0);
            state.Piles.MutableHand.Add(drawnCard);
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

        state.Piles.MutableDrawPile.AddRange(state.Piles.DiscardPile);
        state.Piles.MutableDiscardPile.Clear();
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
        var enemy = state.MutableEnemies[targetIndex];
        state.MutableEnemies[targetIndex] = enemy with { FreezeStacks = enemy.FreezeStacks + stacks };
        events.Add(new CombatEvent(CombatEventType.FreezeApplied, card.InstanceId, enemy.Id, stacks));
    }

    private static void ApplyFrozenTurnSkip(
        CombatState state,
        int targetIndex,
        CardInstance card,
        List<CombatEvent> events
    )
    {
        var enemy = state.MutableEnemies[targetIndex];
        state.MutableEnemies[targetIndex] = enemy with { FrozenTurnSkips = enemy.FrozenTurnSkips + 1 };
        events.Add(new CombatEvent(CombatEventType.FreezeApplied, card.InstanceId, enemy.Id, 1));
    }

    private static void SyncFinaleBossHealthFromEnemy(CombatState state)
    {
        if (state.Finale.Phase != FinalePhase.Boss)
        {
            return;
        }

        var bossEnemy = state.Enemies.FirstOrDefault(enemy => enemy.Id == EnemyIds.EarthcoreShadow);
        if (bossEnemy is null)
        {
            return;
        }

        state.Finale.Boss.Health = bossEnemy.Health;
    }

    private static void ApplyFreezeToAllEnemies(
        CombatState state,
        CardInstance card,
        int stacks,
        List<CombatEvent> events
    )
    {
        for (var index = 0; index < state.MutableEnemies.Count; index++)
        {
            if (state.MutableEnemies[index].Health <= 0)
            {
                continue;
            }

            ApplyFreeze(state, index, card, stacks, events);
        }
    }

    private static void StartFinaleBoss(CombatState state, List<CombatEvent> events)
    {
        var boss = CreateFinaleBoss(state);
        state.Finale.Phase = FinalePhase.Boss;
        state.Finale.Ending = FinaleEndingType.None;
        state.Finale.Boss = boss;
        state.Finale.Trial = new FinaleTrialState();

        var intentDamage = boss.HasAbility(FinaleBossAbility.HighDamageStrike) ? 18 : 12;
        state.MutableEnemies.Clear();
        state.Piles = CombatStarter.CreatePilesFromProgression(state.Progression, seed: state.Run.CurrentLayer);
        state.MutableEnemies.Add(new EnemyCombatState(
            EnemyIds.EarthcoreShadow,
            "enemy.earthcore_shadow.name",
            boss.MaxHealth,
            boss.Health,
            Block: 0,
            FreezeStacks: 0,
            new EnemyIntent("shadow_strike", intentDamage)
        ));
        state.Heat = CombatHeatRules.ClampHeat(40);
        state.Phase = CombatPhase.PlayerTurn;
        state.Outcome = CombatOutcome.InProgress;
        state.DeathReason = CombatDeathReason.None;
        state.TotalHeatLoweredThisCombat = 0;
        state.TurnNumber = 1;
        state.Player = state.Player with
        {
            ActionPoints = state.Player.MaxActionPoints,
            Block = 0
        };
        events.Add(new CombatEvent(CombatEventType.HeatChanged, FinaleBossSourceId, string.Empty, state.Heat));
    }

    private static FinaleBossState CreateFinaleBoss(CombatState state)
    {
        var maxHealth = 120;
        var abilities = new List<FinaleBossAbility>();
        var marks = state.Temptation.HeartMarks;
        if (marks >= 1)
        {
            maxHealth += 20;
        }

        if (marks >= 2)
        {
            abilities.Add(FinaleBossAbility.TurnStartHeat);
        }

        if (marks >= 3)
        {
            abilities.Add(FinaleBossAbility.HighDamageStrike);
        }

        if (marks >= 4)
        {
            abilities.Add(FinaleBossAbility.ClearFreeze);
        }

        if (marks >= 5)
        {
            abilities.Add(FinaleBossAbility.DrawSuppression);
        }

        if (marks >= 6)
        {
            abilities.Add(FinaleBossAbility.SecondPhaseHeatRise);
        }

        if (state.Temptation.DeathRevivalUsed
            || state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.DeathRevival))
        {
            abilities.Add(FinaleBossAbility.HeartRebirth);
        }

        foreach (var card in state.Progression.Deck)
        {
            switch (card.CardId)
            {
                case CardIds.HeartClaw:
                    abilities.Add(FinaleBossAbility.HighDamageStrike);
                    break;
                case CardIds.BlackBloodReturn:
                    abilities.Add(FinaleBossAbility.HeatBloodRecovery);
                    break;
                case CardIds.BorrowedCold:
                    abilities.Add(FinaleBossAbility.ClearFreeze);
                    break;
                case CardIds.EchoTrade:
                    abilities.Add(FinaleBossAbility.ExtraAction);
                    break;
            }
        }

        return new FinaleBossState(maxHealth, abilities);
    }

    private static void StartFinaleTrial(CombatState state, List<CombatEvent> events)
    {
        state.Finale.Phase = FinalePhase.Trial;
        state.Finale.Ending = FinaleEndingType.None;
        state.Finale.Boss = new FinaleBossState(1, Array.Empty<FinaleBossAbility>());
        state.Finale.Trial = new FinaleTrialState();
        state.MutableEnemies.Clear();
        state.Piles = CombatStarter.CreatePilesFromProgression(state.Progression, seed: state.Run.CurrentLayer);
        state.MutableEnemies.Add(CombatStarter.CreateEnemy(EnemyIds.EchoTrial));
        state.Heat = CombatHeatRules.MinHeat;
        state.Phase = CombatPhase.PlayerTurn;
        state.Outcome = CombatOutcome.InProgress;
        state.DeathReason = CombatDeathReason.None;
        state.TotalHeatLoweredThisCombat = 0;
        state.TurnNumber = 1;
        state.Player = state.Player with
        {
            ActionPoints = state.Player.MaxActionPoints,
            Block = 0
        };
        events.Add(new CombatEvent(CombatEventType.WhisperHinted, FinaleTrialSourceId, "trial", 1));
    }

    // 非战斗层不应残留上一场战斗的敌人、手牌或胜负表现。
    private static void ClearCombatPresentationState(CombatState state)
    {
        state.Piles = new CombatPiles(
            Array.Empty<CardInstance>(),
            Array.Empty<CardInstance>(),
            Array.Empty<CardInstance>()
        );
        state.MutableEnemies.Clear();
        state.MutableTemporaryCardCostModifiers.Clear();
        state.Player = state.Player with
        {
            ActionPoints = state.Player.MaxActionPoints,
            Block = 0
        };
        state.Phase = CombatPhase.Complete;
        state.Outcome = CombatOutcome.InProgress;
        state.DeathReason = CombatDeathReason.None;
        state.TotalHeatLoweredThisCombat = 0;
        state.TurnNumber = 1;
    }

    private static bool IsCombatActive(CombatState state)
    {
        return state.Outcome == CombatOutcome.InProgress
            && state.Phase is CombatPhase.PlayerTurn or CombatPhase.EnemyTurn
            && state.Enemies.Any(enemy => enemy.Health > 0);
    }

    private static bool TryResolveBossRebirth(CombatState state, List<CombatEvent> events)
    {
        if (state.Finale.Phase != FinalePhase.Boss || !state.Finale.Boss.RebirthAvailable)
        {
            return false;
        }

        var bossIndex = state.MutableEnemies.FindIndex(enemy => enemy.Id == EnemyIds.EarthcoreShadow);
        if (bossIndex < 0 || state.MutableEnemies[bossIndex].Health > 0)
        {
            return false;
        }

        var revivedHealth = state.Finale.Boss.MaxHealth / 2;
        state.Finale.Boss.Health = revivedHealth;
        state.Finale.Boss.RebirthAvailable = false;
        var revived = state.MutableEnemies[bossIndex] with { Health = revivedHealth };
        state.MutableEnemies[bossIndex] = revived;
        events.Add(new CombatEvent(CombatEventType.FinaleBossReborn, FinaleBossSourceId, string.Empty, revivedHealth));
        return true;
    }

    private static void ApplyFinaleBossTurnStartHeat(CombatState state, List<CombatEvent> events)
    {
        if (state.Finale.Phase != FinalePhase.Boss)
        {
            return;
        }

        if (state.Finale.Boss.HasAbility(FinaleBossAbility.TurnStartHeat))
        {
            ChangeHeat(state, 3, FinaleBossSourceId, events);
        }

        if (state.Finale.Boss.HasAbility(FinaleBossAbility.SecondPhaseHeatRise))
        {
            ChangeHeat(state, 4, FinaleBossSourceId, events);
        }
    }

    private static void DecideEnding(
        CombatState state,
        FinaleEndingType ending,
        string sourceId,
        List<CombatEvent> events
    )
    {
        state.Finale.Phase = FinalePhase.Ending;
        state.Finale.Ending = ending;
        state.Phase = CombatPhase.Complete;
        state.Outcome = ending == FinaleEndingType.Death
            ? CombatOutcome.Defeat
            : CombatOutcome.Victory;
        events.Add(new CombatEvent(CombatEventType.FinaleEndingDecided, sourceId, ending.ToString(), 1));
    }

}
