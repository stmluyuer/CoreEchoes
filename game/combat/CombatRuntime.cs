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
			state.Piles.Hand.Select(CreateCardSnapshot).ToList(),
			state.Piles.DrawPile.Count,
			state.Piles.DiscardPile.Count,
			state.Enemies.Select(CreateEnemySnapshot).ToList()
		);
	}

	private static CardCombatSnapshot CreateCardSnapshot(CardInstance card)
	{
		var definition = CardCatalog.Get(card.CardId);
		return new CardCombatSnapshot(
			card.InstanceId,
			card.CardId,
			definition.NameKey,
			definition.Cost,
			definition.TargetType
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
			enemy.Intent.Id,
			enemy.Intent.Damage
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
/// <param name="Enemies">敌人状态快照列表。</param>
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
	IReadOnlyList<EnemyCombatSnapshot> Enemies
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
/// <param name="Cost">打出卡牌需要的行动点。</param>
/// <param name="TargetType">卡牌目标类型。</param>
public sealed record CardCombatSnapshot(
	string InstanceId,
	string CardId,
	string NameKey,
	int Cost,
	CardTargetType TargetType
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
/// <param name="IntentId">敌人当前意图 ID。</param>
/// <param name="IntentDamage">敌人当前意图显示的伤害值。</param>
public sealed record EnemyCombatSnapshot(
	string Id,
	string NameKey,
	int MaxHealth,
	int Health,
	int Block,
	int FreezeStacks,
	string IntentId,
	int IntentDamage
);
