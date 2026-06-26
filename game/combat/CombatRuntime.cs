using System;
using System.Collections.Generic;
using System.Linq;
using EarthcoreEchoes.Core.Combat;

namespace EarthcoreEchoes.Game.Combat;

/// <summary>
/// 战斗 Runtime 接入层。
/// 负责持有当前战斗状态、转发玩家请求给 Core，并向 Godot/UI 层发布只读快照。
/// </summary>
public sealed class CombatRuntime
{
	// 当前权威战斗状态由 Core 类型承载，Runtime 只保存引用并负责调度请求。
	private CombatState _state = null!;
	private bool _hasActiveCombat;

	/// <summary>
	/// 战斗快照变化事件。
	/// UI 或调试面板监听该事件刷新表现，不应反向修改 Core 状态。
	/// </summary>
	public event Action<CombatSnapshot> SnapshotChanged = delegate { };

	/// <summary>
	/// 启动一场默认战斗。
	/// 当前用于 F012 最小可运行切片，正式流程接入后可替换为外部传入遭遇配置。
	/// </summary>
	/// <param name="seed">用于创建默认战斗的随机种子。</param>
	/// <returns>战斗开始后的首个只读快照。</returns>
	public CombatSnapshot StartDefaultCombat(int seed = 0)
	{
		_state = CombatStarter.StartDefault(seed);
		_hasActiveCombat = true;

		var snapshot = CreateSnapshot(_state);
		SnapshotChanged(snapshot);
		return snapshot;
	}

	public CombatDebugCheckpoint SaveDebugCheckpoint()
	{
		return new CombatDebugCheckpoint(CombatDebugResolver.CloneState(GetState()));
	}

	public CombatRuntimeResult RestoreDebugCheckpoint(CombatDebugCheckpoint checkpoint)
	{
		if (checkpoint is null)
		{
			throw new ArgumentNullException(nameof(checkpoint));
		}

		_state = CombatDebugResolver.CloneState(checkpoint.State);
		_hasActiveCombat = true;
		var result = new CombatCommandResult(
			true,
			CombatRejectionReason.None,
			new[] { new CombatEvent(CombatEventType.WhisperHinted, "debug_mutation", "snapshot_restore", 1) }
		);
		return CreateResult(result);
	}

	public CombatRuntimeResult DebugSetHeat(int heat)
	{
		return CreateResult(CombatDebugResolver.SetHeat(GetState(), heat));
	}

	public CombatRuntimeResult DebugSetPlayerHealth(int health)
	{
		return CreateResult(CombatDebugResolver.SetPlayerHealth(GetState(), health));
	}

	public CombatRuntimeResult DebugSetGold(int gold)
	{
		return CreateResult(CombatDebugResolver.SetGold(GetState(), gold));
	}

	public CombatRuntimeResult DebugSetHeartMarks(int marks)
	{
		return CreateResult(CombatDebugResolver.SetHeartMarks(GetState(), marks));
	}

	public CombatRuntimeResult DebugSetRestraintEcho(int echo)
	{
		return CreateResult(CombatDebugResolver.SetRestraintEcho(GetState(), echo));
	}

	public CombatRuntimeResult DebugCompleteCombat()
	{
		return CreateResult(CombatDebugResolver.CompleteCombat(GetState()));
	}

	public CombatRuntimeResult DebugAddDeckCard(string cardId)
	{
		return CreateResult(CombatDebugResolver.AddDeckCard(GetState(), cardId));
	}

	/// <summary>
	/// 获取当前战斗快照。
	/// </summary>
	/// <returns>从 Core 状态映射出的只读快照。</returns>
	public CombatSnapshot GetSnapshot()
	{
		return CreateSnapshot(GetState());
	}

	/// <summary>
	/// 请求打出一张牌。
	/// Runtime 只组装命令并转交 Core，是否接受和具体结算由 Core 决定。
	/// </summary>
	/// <param name="cardInstanceId">要打出的手牌实例 ID。</param>
	/// <param name="targetEnemyId">目标敌人 ID；无目标卡可留空。</param>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult PlayCard(string cardInstanceId, string targetEnemyId = "")
	{
		var state = GetState();
		var result = CombatResolver.PlayCard(state, new PlayCardCommand(cardInstanceId, targetEnemyId));
		return CreateResult(result);
	}

	/// <summary>
	/// 请求结束玩家回合。
	/// Runtime 不直接推进敌人行动或胜负，只交给 Core 统一结算。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult EndTurn(int playerTurnHeatIncrease = 0)
	{
		var state = GetState();
		var result = CombatResolver.EndPlayerTurn(state, playerTurnHeatIncrease);
		return CreateResult(result);
	}

	/// <summary>
	/// 请求结算进入新层的热值增长。
	/// Runtime 只转发请求，+8、夹取、阶段和死亡入口都由 Core 裁定。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult ApplyDepthHeat()
	{
		var state = GetState();
		var result = CombatResolver.ApplyDepthHeat(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult StartCurrentRunEncounter(int seed = 0)
	{
		var state = GetState();
		var result = CombatResolver.StartCurrentRunEncounter(state, seed);
		return CreateResult(result);
	}

	public CombatRuntimeResult CompleteCurrentRunEncounterForValidation()
	{
		var state = GetState();
		var result = CombatResolver.CompleteCurrentRunEncounter(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult ContinueRun()
	{
		var state = GetState();
		var result = CombatResolver.ContinueRun(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult SelectRunEventOption(RunEventOptionId optionId, string deckCardInstanceId = "")
	{
		var state = GetState();
		var result = CombatResolver.SelectRunEventOption(state, new RunEventChoiceCommand(optionId, deckCardInstanceId));
		return CreateResult(result);
	}

	public CombatRuntimeResult DecideFinaleRoute()
	{
		var state = GetState();
		var result = CombatResolver.DecideFinaleRoute(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult EnterFinale()
	{
		var state = GetState();
		var result = CombatResolver.EnterFinale(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult AdvanceTrialRound()
	{
		var state = GetState();
		var result = CombatResolver.AdvanceTrialRound(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult TouchPKeyInTrial()
	{
		var state = GetState();
		var result = CombatResolver.TouchPKeyInTrial(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 验证场景专用：将当前最小战斗推进到胜利，用于检查战斗后奖励链路。
	/// 正式下潜流程接入后应由战斗结算自然进入奖励。
	/// </summary>
	/// <returns>Core 刷新胜利后的快照。</returns>
	public CombatRuntimeResult CompleteCombatForValidation()
	{
		var state = GetState();
		foreach (var enemy in state.MutableEnemies.ToList())
		{
			var index = state.MutableEnemies.FindIndex(item => item.Id == enemy.Id);
			state.MutableEnemies[index] = enemy with { Health = 0 };
		}

		var result = CombatResolver.RefreshOutcome(state);
		return CreateResult(result);
	}

	public CombatRuntimeResult GainGoldForValidation(int amount)
	{
		var state = GetState();
		var result = CombatResolver.GainGold(state, amount, "validation_gold");
		return CreateResult(result);
	}

	public CombatRuntimeResult GenerateCombatReward(int seed = 0)
	{
		var state = GetState();
		var result = CombatResolver.GenerateCombatReward(state, seed);
		return CreateResult(result);
	}

	public CombatRuntimeResult ClaimCombatReward(string candidateId)
	{
		var state = GetState();
		var result = CombatResolver.ClaimCombatReward(state, candidateId);
		return CreateResult(result);
	}

	public CombatRuntimeResult SkipCombatReward()
	{
		var state = GetState();
		var result = CombatResolver.SkipCombatReward(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 请求在战斗中触碰它。
	/// 是否进入确认、是否结算收益都由 Core 裁定。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult RequestCombatPKeyTouch()
	{
		var state = GetState();
		var result = CombatResolver.RequestCombatPKeyTouch(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 确认等待中的 P 键触碰。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult ConfirmPKeyTouch()
	{
		var state = GetState();
		var result = CombatResolver.ConfirmPKeyTouch(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 取消等待中的 P 键触碰确认。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult CancelPKeyTouch()
	{
		var state = GetState();
		var result = CombatResolver.CancelPKeyTouch(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 死亡入口中通过它复活。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult ReviveFromDeathWithPKey()
	{
		var state = GetState();
		var result = CombatResolver.ReviveFromDeathWithPKey(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 死亡入口中拒绝触碰它。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult RejectDeathPKey()
	{
		var state = GetState();
		var result = CombatResolver.RejectDeathPKey(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 开始一次商店访问，用于后续馈赠或离店克制回响。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult BeginShopVisit()
	{
		var state = GetState();
		var result = CombatResolver.BeginShopVisit(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 商店中触碰它并选择馈赠。
	/// </summary>
	/// <param name="gift">商店馈赠选项。</param>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult TouchPKeyInShop(ShopPKeyGift gift)
	{
		var state = GetState();
		var result = CombatResolver.TouchPKeyInShop(state, gift);
		return CreateResult(result);
	}

	public CombatRuntimeResult PurchaseShopCard(string itemId)
	{
		var state = GetState();
		var result = CombatResolver.PurchaseShopCard(state, itemId);
		return CreateResult(result);
	}

	public CombatRuntimeResult UpgradeDeckCardInShop(string deckCardInstanceId)
	{
		var state = GetState();
		var result = CombatResolver.UpgradeDeckCardInShop(state, deckCardInstanceId);
		return CreateResult(result);
	}

	public CombatRuntimeResult RemoveDeckCardInShop(string deckCardInstanceId)
	{
		var state = GetState();
		var result = CombatResolver.RemoveDeckCardInShop(state, deckCardInstanceId);
		return CreateResult(result);
	}

	/// <summary>
	/// 离开商店，未触碰它时由 Core 发放克制回响。
	/// </summary>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult LeaveShop()
	{
		var state = GetState();
		var result = CombatResolver.LeaveShop(state);
		return CreateResult(result);
	}

	/// <summary>
	/// 事件中拒绝地心帮助，获得克制回响。
	/// </summary>
	/// <param name="sourceId">事件来源 ID。</param>
	/// <returns>Core 结算结果和结算后的快照。</returns>
	public CombatRuntimeResult GainRestraintEchoFromEvent(string sourceId)
	{
		var state = GetState();
		var result = CombatResolver.GainRestraintEchoFromEvent(state, sourceId);
		return CreateResult(result);
	}

	// 每次 Core 命令后都发布快照，保证 UI 看到的是同一状态源映射出的结果。
	private CombatRuntimeResult CreateResult(CombatCommandResult result)
	{
		var snapshot = CreateSnapshot(_state);
		SnapshotChanged(snapshot);
		return new CombatRuntimeResult(
			result.Accepted,
			result.RejectionReason,
			result.Events,
			snapshot
		);
	}

	// 防止 UI 在战斗启动前误发请求，让调用错误尽早暴露。
	private CombatState GetState()
	{
		if (!_hasActiveCombat)
		{
			throw new InvalidOperationException("Combat has not started.");
		}

		return _state;
	}

	// 将 Core 内部状态裁剪成表现层可读快照，避免 UI 直接依赖可变状态对象。
	private static CombatSnapshot CreateSnapshot(CombatState state)
	{
		return new CombatSnapshot(
			state.TurnNumber,
			state.Phase,
			state.Outcome,
			state.Heat,
			state.HeatStage,
			state.DeathReason,
			state.IsDeathPending,
			state.DeathReason == CombatDeathReason.HeatReachedMaximum,
			new PlayerCombatSnapshot(
				state.Player.MaxHealth,
				state.Player.Health,
				state.Player.Block,
				state.Player.MaxActionPoints,
				state.Player.ActionPoints
			),
			state.Piles.Hand.Select(card => CreateCardSnapshot(state, card)).ToList(),
			state.Piles.DrawPile.Count,
			state.Piles.DiscardPile.Count,
			CreatePilePreview(state.Piles.DrawPile, hideDrawOrder: true),
			CreatePilePreview(state.Piles.DiscardPile, hideDrawOrder: false),
			state.Enemies.Select(CreateEnemySnapshot).ToList(),
			CreateTemptationSnapshot(state.Temptation),
			CreateProgressionSnapshot(state.Progression),
			CreateRunSnapshot(state.Run),
			CreateFinaleSnapshot(state.Finale)
		);
	}

	private static RunSnapshot CreateRunSnapshot(RunState run)
	{
		var encounter = run.CurrentEncounter;
		return new RunSnapshot(
			run.CurrentLayer,
			encounter.Region,
			encounter.Type,
			encounter.EncounterId,
			encounter.NameKey,
			encounter.EnemyId,
			encounter.EventId,
			encounter.TurnStartHeatIncrease,
			run.IsCurrentEncounterCompleted,
			run.FinaleRoute
		);
	}

	private static FinaleSnapshot CreateFinaleSnapshot(FinaleState finale)
	{
		return new FinaleSnapshot(
			finale.Phase,
			finale.Route,
			finale.Ending,
			finale.Boss.MaxHealth,
			finale.Boss.Health,
			finale.Boss.RebirthAvailable,
			finale.Boss.Abilities.ToList(),
			finale.Trial.CurrentRound,
			finale.Trial.CompletedRounds,
			FinaleTrialState.RequiredCompletedRounds
		);
	}

	private static CardCombatSnapshot CreateCardSnapshot(CombatState state, CardInstance card)
	{
		var definition = CardCatalog.Get(card.CardId);
		var modifier = state.TemporaryCardCostModifiers.TryGetValue(card.InstanceId, out var value) ? value : 0;
		return new CardCombatSnapshot(
			card.InstanceId,
			card.CardId,
			definition.NameKey,
			definition.DescriptionKey,
			Math.Max(0, definition.Cost + modifier),
			definition.TargetType,
			definition.Kind,
			definition.Archetypes,
			definition.IsCombatEffectImplemented
		);
	}

	private static EnemyCombatSnapshot CreateEnemySnapshot(EnemyCombatState enemy)
	{
		return new EnemyCombatSnapshot(
			enemy.Id,
			enemy.NameKey,
			enemy.MaxHealth,
			enemy.Health,
			enemy.Block,
			enemy.FreezeStacks,
			enemy.FrozenTurnSkips,
			enemy.Intent.Id,
			enemy.Intent.Damage
		);
	}

	private static TemptationSnapshot CreateTemptationSnapshot(HeartTemptationState temptation)
	{
		return new TemptationSnapshot(
			temptation.HasTouchedPKeyThisRun,
			temptation.PKeyTouchCount,
			temptation.HeartMarks,
			temptation.RestraintEcho,
			temptation.DeathRevivalUsed,
			temptation.DeathRejected,
			temptation.PKeyFirstCombatConfirmSeen,
			temptation.PendingPKeyConfirmation,
			temptation.IsShopVisitActive,
			temptation.HasTouchedPKeyThisShopVisit,
			temptation.BossRecoveryRecords.Count,
			temptation.BossRecoveryRecords.Select(record => record.Type).ToList()
		);
	}

	private static RunProgressionSnapshot CreateProgressionSnapshot(RunProgressionState progression)
	{
		return new RunProgressionSnapshot(
			progression.Gold,
			progression.Deck.Select(CreateDeckCardSnapshot).ToList(),
			new CombatRewardSnapshot(
				progression.Reward.IsAvailable,
				progression.Reward.IsClaimed,
				progression.Reward.GoldAmount,
				progression.Reward.Candidates.Select(CreateRewardCandidateSnapshot).ToList()
			),
			new ShopSnapshot(
				progression.Shop.IsActive,
				progression.Shop.UpgradeUsed,
				progression.Shop.RemoveUsed,
				progression.Shop.Items.Select(CreateShopItemSnapshot).ToList()
			)
		);
	}

	private static DeckCardSnapshot CreateDeckCardSnapshot(DeckCardInstance card)
	{
		var definition = CardCatalog.Get(card.CardId);
		return new DeckCardSnapshot(
			card.InstanceId,
			card.CardId,
			definition.NameKey,
			definition.DescriptionKey,
			definition.Kind,
			definition.Cost,
			definition.TargetType,
			definition.Archetypes,
			definition.IsCombatEffectImplemented,
			card.IsUpgraded
		);
	}

	private static IReadOnlyList<DeckCardSnapshot> CreatePilePreview(
		IReadOnlyList<CardInstance> cards,
		bool hideDrawOrder
	)
	{
		IEnumerable<CardInstance> visibleCards = hideDrawOrder
			? cards.OrderBy(card => card.CardId, StringComparer.Ordinal).ThenBy(card => card.InstanceId, StringComparer.Ordinal)
			: cards;
		return visibleCards.Select(CreatePileCardSnapshot).ToList();
	}

	private static DeckCardSnapshot CreatePileCardSnapshot(CardInstance card)
	{
		var definition = CardCatalog.Get(card.CardId);
		return new DeckCardSnapshot(
			card.InstanceId,
			card.CardId,
			definition.NameKey,
			definition.DescriptionKey,
			definition.Kind,
			definition.Cost,
			definition.TargetType,
			definition.Archetypes,
			definition.IsCombatEffectImplemented,
			false
		);
	}

	private static RewardCandidateSnapshot CreateRewardCandidateSnapshot(RewardCardCandidate candidate)
	{
		var definition = CardCatalog.Get(candidate.CardId);
		return new RewardCandidateSnapshot(
			candidate.CandidateId,
			candidate.CardId,
			definition.NameKey,
			definition.DescriptionKey,
			definition.Kind,
			definition.Cost,
			definition.TargetType,
			definition.Archetypes,
			definition.IsCombatEffectImplemented
		);
	}

	private static ShopCardItemSnapshot CreateShopItemSnapshot(ShopCardItem item)
	{
		var definition = CardCatalog.Get(item.CardId);
		return new ShopCardItemSnapshot(
			item.ItemId,
			item.CardId,
			definition.NameKey,
			definition.DescriptionKey,
			definition.Kind,
			definition.Cost,
			definition.TargetType,
			definition.Archetypes,
			definition.IsCombatEffectImplemented,
			item.Price,
			item.IsPurchased
		);
	}
}

/// <summary>
/// Runtime 命令执行结果。
/// 同时携带 Core 返回的事件和命令后快照，便于 UI 做反馈和刷新。
/// </summary>
/// <param name="Accepted">命令是否被 Core 接受。</param>
/// <param name="RejectionReason">命令被拒绝时的原因。</param>
/// <param name="Events">命令产生的 Core 事件。</param>
/// <param name="Snapshot">命令执行后的战斗快照。</param>
public sealed record CombatRuntimeResult(
	bool Accepted,
	CombatRejectionReason RejectionReason,
	IReadOnlyList<CombatEvent> Events,
	CombatSnapshot Snapshot
);

/// <summary>
/// 战斗表现层快照。
/// 只包含 UI 和调试面板需要展示的只读字段，不暴露 Core 可变状态。
/// </summary>
/// <param name="TurnNumber">当前回合数。</param>
/// <param name="Phase">当前战斗阶段。</param>
/// <param name="Outcome">当前战斗结果。</param>
/// <param name="Heat">当前热值。</param>
/// <param name="HeatStage">当前热值阶段。</param>
/// <param name="DeathReason">当前死亡入口来源。</param>
/// <param name="IsDeathPending">是否已经进入死亡选择待处理入口。</param>
/// <param name="IsHeatDeath">是否已经进入热值触发的死亡入口。</param>
/// <param name="Player">玩家战斗状态快照。</param>
/// <param name="Hand">当前手牌快照。</param>
/// <param name="DrawPileCount">抽牌堆剩余数量。</param>
/// <param name="DiscardPileCount">弃牌堆数量。</param>
/// <param name="DrawPile">抽牌堆只读预览；使用稳定展示顺序，不代表未来抽牌顺序。</param>
/// <param name="DiscardPile">弃牌堆只读预览。</param>
/// <param name="Enemies">敌人状态快照列表。</param>
/// <param name="Temptation">P 键诱惑状态快照。</param>
public sealed record CombatSnapshot(
	int TurnNumber,
	CombatPhase Phase,
	CombatOutcome Outcome,
	int Heat,
	HeatStage HeatStage,
	CombatDeathReason DeathReason,
	bool IsDeathPending,
	bool IsHeatDeath,
	PlayerCombatSnapshot Player,
	IReadOnlyList<CardCombatSnapshot> Hand,
	int DrawPileCount,
	int DiscardPileCount,
	IReadOnlyList<DeckCardSnapshot> DrawPile,
	IReadOnlyList<DeckCardSnapshot> DiscardPile,
	IReadOnlyList<EnemyCombatSnapshot> Enemies,
	TemptationSnapshot Temptation,
	RunProgressionSnapshot Progression,
	RunSnapshot Run,
	FinaleSnapshot Finale
);

public sealed record RunSnapshot(
	int CurrentLayer,
	RunRegion Region,
	RunEncounterType EncounterType,
	string EncounterId,
	string NameKey,
	string EnemyId,
	RunEventId EventId,
	int TurnStartHeatIncrease,
	bool IsCurrentEncounterCompleted,
	RunFinaleRoute FinaleRoute
);

public sealed record FinaleSnapshot(
	FinalePhase Phase,
	RunFinaleRoute Route,
	FinaleEndingType Ending,
	int BossMaxHealth,
	int BossHealth,
	bool BossRebirthAvailable,
	IReadOnlyList<FinaleBossAbility> BossAbilities,
	int TrialCurrentRound,
	int TrialCompletedRounds,
	int TrialRequiredRounds
);

public sealed record RunProgressionSnapshot(
	int Gold,
	IReadOnlyList<DeckCardSnapshot> Deck,
	CombatRewardSnapshot Reward,
	ShopSnapshot Shop
);

public sealed record DeckCardSnapshot(
	string InstanceId,
	string CardId,
	string NameKey,
	string DescriptionKey,
	CardKind Kind,
	int Cost,
	CardTargetType TargetType,
	IReadOnlyList<CardArchetype> Archetypes,
	bool IsCombatEffectImplemented,
	bool IsUpgraded
);

public sealed record CombatRewardSnapshot(
	bool IsAvailable,
	bool IsClaimed,
	int GoldAmount,
	IReadOnlyList<RewardCandidateSnapshot> Candidates
);

public sealed record RewardCandidateSnapshot(
	string CandidateId,
	string CardId,
	string NameKey,
	string DescriptionKey,
	CardKind Kind,
	int Cost,
	CardTargetType TargetType,
	IReadOnlyList<CardArchetype> Archetypes,
	bool IsCombatEffectImplemented
);

public sealed record ShopSnapshot(
	bool IsActive,
	bool UpgradeUsed,
	bool RemoveUsed,
	IReadOnlyList<ShopCardItemSnapshot> Items
);

public sealed record ShopCardItemSnapshot(
	string ItemId,
	string CardId,
	string NameKey,
	string DescriptionKey,
	CardKind Kind,
	int Cost,
	CardTargetType TargetType,
	IReadOnlyList<CardArchetype> Archetypes,
	bool IsCombatEffectImplemented,
	int Price,
	bool IsPurchased
);

/// <summary>
/// P 键诱惑状态快照。
/// Runtime 只映射 Core 状态，UI 不应根据该快照自行裁定收益或代价。
/// </summary>
/// <param name="HasTouchedPKeyThisRun">本局是否触碰过它。</param>
/// <param name="PKeyTouchCount">本局触碰它的次数。</param>
/// <param name="HeartMarks">当前地心印记数量。</param>
/// <param name="RestraintEcho">当前克制回响数量。</param>
/// <param name="DeathRevivalUsed">是否曾通过它复活。</param>
/// <param name="DeathRejected">是否拒绝过死亡时触碰它。</param>
/// <param name="PKeyFirstCombatConfirmSeen">是否看过战斗第一次确认。</param>
/// <param name="PendingPKeyConfirmation">等待中的 P 键确认上下文。</param>
/// <param name="IsShopVisitActive">是否处于商店访问中。</param>
/// <param name="HasTouchedPKeyThisShopVisit">本次商店是否触碰过它。</param>
/// <param name="BossRecoveryRecordCount">Boss 回收记录数量。</param>
/// <param name="BossRecoveryRecordTypes">Boss 回收记录类型摘要。</param>
public sealed record TemptationSnapshot(
	bool HasTouchedPKeyThisRun,
	int PKeyTouchCount,
	int HeartMarks,
	int RestraintEcho,
	bool DeathRevivalUsed,
	bool DeathRejected,
	bool PKeyFirstCombatConfirmSeen,
	PKeyConfirmationContext PendingPKeyConfirmation,
	bool IsShopVisitActive,
	bool HasTouchedPKeyThisShopVisit,
	int BossRecoveryRecordCount,
	IReadOnlyList<BossRecoveryRecordType> BossRecoveryRecordTypes
);

/// <summary>
/// 玩家战斗状态快照。
/// </summary>
/// <param name="MaxHealth">玩家最大生命。</param>
/// <param name="Health">玩家当前生命。</param>
/// <param name="Block">玩家当前格挡。</param>
/// <param name="MaxActionPoints">玩家最大行动点。</param>
/// <param name="ActionPoints">玩家当前行动点。</param>
public sealed record PlayerCombatSnapshot(
	int MaxHealth,
	int Health,
	int Block,
	int MaxActionPoints,
	int ActionPoints
);

/// <summary>
/// 手牌中的卡牌快照。
/// </summary>
/// <param name="InstanceId">本局战斗中的卡牌实例 ID。</param>
/// <param name="CardId">卡牌定义 ID。</param>
/// <param name="NameKey">卡牌名称本地化 key。</param>
/// <param name="DescriptionKey">卡牌效果描述本地化 key。</param>
/// <param name="Cost">打出卡牌需要的行动点。</param>
/// <param name="TargetType">卡牌目标类型。</param>
public sealed record CardCombatSnapshot(
	string InstanceId,
	string CardId,
	string NameKey,
	string DescriptionKey,
	int Cost,
	CardTargetType TargetType,
	CardKind Kind,
	IReadOnlyList<CardArchetype> Archetypes,
	bool IsCombatEffectImplemented
);

/// <summary>
/// 敌人战斗状态快照。
/// </summary>
/// <param name="Id">敌人实例 ID。</param>
/// <param name="NameKey">敌人名称本地化 key。</param>
/// <param name="MaxHealth">敌人最大生命。</param>
/// <param name="Health">敌人当前生命。</param>
/// <param name="Block">敌人当前格挡。</param>
/// <param name="FreezeStacks">敌人当前冻结层数。</param>
/// <param name="FrozenTurnSkips">敌人完整跳过下次行动的剩余次数。</param>
/// <param name="IntentId">敌人当前意图 ID。</param>
/// <param name="IntentDamage">敌人当前意图显示的伤害值。</param>
public sealed record EnemyCombatSnapshot(
	string Id,
	string NameKey,
	int MaxHealth,
	int Health,
	int Block,
	int FreezeStacks,
	int FrozenTurnSkips,
	string IntentId,
	int IntentDamage
);
