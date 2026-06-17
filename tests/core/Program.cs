using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using static TestAssert;

var tests = new CombatInitializationTests();
tests.StartDefaultCombatCreatesExpectedPlayerState();
tests.StartDefaultCombatDrawsOpeningHandWithoutLosingCards();
tests.CombatCoreDoesNotReferenceGodotAssemblies();

var playCardTests = new CombatPlayCardTests();
playCardTests.IceBladeDamagesEnemySpendsActionPointAndMovesToDiscard();
playCardTests.IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard();
playCardTests.IceBreathDrawsOneCardWithoutSpendingActionPoint();
playCardTests.WaterFlowDamagesEnemyAndAppliesFreeze();
playCardTests.InvalidPlayCardCommandIsRejectedWithoutChangingState();

var turnTests = new CombatTurnTests();
turnTests.EndTurnResolvesEnemyActionStartsNextPlayerTurnAndDrawsCards();
turnTests.NewPlayerTurnClearsPreviousBlockAfterEnemyAction();
turnTests.RefreshOutcomeMarksVictoryWhenAllEnemiesAreDefeated();
turnTests.RefreshOutcomeMarksDefeatWhenPlayerHealthIsZero();
turnTests.FixedSeedBattleCanReachVictoryThroughCoreRules();

var runtimeTests = new CombatRuntimeTests();
runtimeTests.StartDefaultCombatExposesReadableSnapshot();
runtimeTests.PlayCardRequestForwardsToCoreAndUpdatesSnapshot();
runtimeTests.EndTurnRequestForwardsToCoreAndUpdatesSnapshot();
runtimeTests.RejectedPlayCardRequestKeepsCoreRejectionReason();

Console.WriteLine("[CoreTests] Passed.");

internal sealed class CombatInitializationTests
{
    public void StartDefaultCombatCreatesExpectedPlayerState()
    {
        // Given 初始战斗开始
        // When Core 创建战斗状态
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 玩家拥有 60 最大生命值、3 行动点和 10 张初始牌组
        AssertEqual(60, state.Player.MaxHealth, "Player max health");
        AssertEqual(60, state.Player.Health, "Player current health");
        AssertEqual(3, state.Player.MaxActionPoints, "Player max action points");
        AssertEqual(3, state.Player.ActionPoints, "Player action points");
        AssertEqual(10, state.Piles.TotalCardCount, "Initial deck card count");

        AssertEqual(4, state.Piles.CountAll(CardIds.IceBlade), "Ice Blade count");
        AssertEqual(3, state.Piles.CountAll(CardIds.IceShield), "Ice Shield count");
        AssertEqual(2, state.Piles.CountAll(CardIds.IceBreath), "Ice Breath count");
        AssertEqual(1, state.Piles.CountAll(CardIds.WaterFlow), "Water Flow count");
    }

    public void StartDefaultCombatDrawsOpeningHandWithoutLosingCards()
    {
        // Given 初始战斗开始
        // When Core 抽起手牌
        var state = CombatStarter.StartDefault(seed: 21);

        // Then 手牌不超过 5 张，抽牌堆、手牌和弃牌堆总数保持一致
        AssertTrue(state.Piles.Hand.Count <= 5, "Opening hand should not exceed 5 cards.");
        AssertEqual(5, state.Piles.Hand.Count, "Opening hand count");
        AssertEqual(5, state.Piles.DrawPile.Count, "Draw pile count after opening draw");
        AssertEqual(0, state.Piles.DiscardPile.Count, "Discard pile count after opening draw");
        AssertEqual(10, state.Piles.TotalCardCount, "Total cards after opening draw");
    }

    public void CombatCoreDoesNotReferenceGodotAssemblies()
    {
        // Given Core 数据模型
        // When 编译测试工程
        var referencedAssemblies = typeof(CombatState).Assembly.GetReferencedAssemblies();

        // Then Core 不引用 Godot Node、Control、Resource、PackedScene、AudioStream 或 Texture2D 所在程序集
        AssertTrue(
            referencedAssemblies.All(assembly =>
                assembly.Name is null
                || !assembly.Name.StartsWith("Godot", StringComparison.OrdinalIgnoreCase)
            ),
            "Core assembly should not reference Godot assemblies."
        );
    }

}

internal sealed class CombatPlayCardTests
{
    public void IceBladeDamagesEnemySpendsActionPointAndMovesToDiscard()
    {
        // Given 玩家手中有冰刃且行动点足够
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
        var enemyId = state.Enemies[0].Id;
        var enemyHealth = state.Enemies[0].Health;

        // When 对合法敌人打出冰刃
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));

        // Then 行动点减少 1，敌人生命减少 6，冰刃进入弃牌堆
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(2, state.Player.ActionPoints, "Action points after Ice Blade");
        AssertEqual(enemyHealth - 6, state.Enemies[0].Health, "Enemy health after Ice Blade");
        AssertTrue(!state.Piles.Hand.Any(handCard => handCard.InstanceId == card.InstanceId), "Ice Blade should leave hand.");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Blade should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 6), "Missing damage event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PendingHeatChange && combatEvent.Amount == -3), "Missing pending heat event.");
    }

    public void IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard()
    {
        // Given 玩家手中有冰盾且行动点足够
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceShield);

        // When 打出冰盾
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 玩家护盾增加 8，行动点减少 1
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(2, state.Player.ActionPoints, "Action points after Ice Shield");
        AssertEqual(8, state.Player.Block, "Player block after Ice Shield");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Shield should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockGained && combatEvent.Amount == 8), "Missing block event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PendingHeatChange && combatEvent.Amount == -2), "Missing pending heat event.");
    }

    public void IceBreathDrawsOneCardWithoutSpendingActionPoint()
    {
        // Given 玩家手中有冰之呼吸
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBreath);
        var actionPoints = state.Player.ActionPoints;
        var handCount = state.Piles.Hand.Count;
        var drawPileCount = state.Piles.DrawPile.Count;

        // When 打出冰之呼吸
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 行动点不减少，并抽 1 张牌
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(actionPoints, state.Player.ActionPoints, "Action points after Ice Breath");
        AssertEqual(handCount, state.Piles.Hand.Count, "Hand count after Ice Breath plays and draws");
        AssertEqual(drawPileCount - 1, state.Piles.DrawPile.Count, "Draw pile count after Ice Breath");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Breath should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 1), "Missing draw event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PendingHeatChange && combatEvent.Amount == -5), "Missing pending heat event.");
    }

    public void WaterFlowDamagesEnemyAndAppliesFreeze()
    {
        // Given 玩家手中有水波流且目标合法
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.WaterFlow);
        var enemyId = state.Enemies[0].Id;
        var enemyHealth = state.Enemies[0].Health;

        // When 打出水波流
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));

        // Then 目标生命减少 4，并获得 1 层冻结
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(enemyHealth - 4, state.Enemies[0].Health, "Enemy health after Water Flow");
        AssertEqual(1, state.Enemies[0].FreezeStacks, "Enemy freeze after Water Flow");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Water Flow should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.FreezeApplied && combatEvent.Amount == 1), "Missing freeze event.");
    }

    public void InvalidPlayCardCommandIsRejectedWithoutChangingState()
    {
        // Given 行动点不足或目标非法
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
        var snapshot = CombatSnapshot.Capture(state);

        // When 尝试出牌
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, "missing_enemy"));

        // Then Core 拒绝命令，状态不改变，并返回明确拒绝原因
        AssertTrue(!result.Accepted, "Expected rejected command.");
        AssertEqual(CombatRejectionReason.InvalidTarget, result.RejectionReason, "Invalid target rejection");
        snapshot.AssertMatches(state);

        state.Player = state.Player with { ActionPoints = 0 };
        snapshot = CombatSnapshot.Capture(state);
        result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, state.Enemies[0].Id));

        AssertTrue(!result.Accepted, "Expected rejected command.");
        AssertEqual(CombatRejectionReason.NotEnoughActionPoints, result.RejectionReason, "Action point rejection");
        snapshot.AssertMatches(state);
    }

}

internal sealed class CombatTurnTests
{
    public void EndTurnResolvesEnemyActionStartsNextPlayerTurnAndDrawsCards()
    {
        // Given 玩家结束回合
        var state = CombatStarter.StartDefault(seed: 12);
        var startingHealth = state.Player.Health;
        var startingHandCount = state.Piles.Hand.Count;

        // When 敌人行动结算完成
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 进入下一玩家回合，行动点恢复为 3，并按规则抽牌
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(CombatPhase.PlayerTurn, state.Phase, "Phase after end turn");
        AssertEqual(CombatOutcome.InProgress, state.Outcome, "Outcome after end turn");
        AssertEqual(2, state.TurnNumber, "Turn number after end turn");
        AssertEqual(3, state.Player.ActionPoints, "Action points after next player turn starts");
        AssertEqual(startingHealth - 6, state.Player.Health, "Player health after heat rock worm attack");
        AssertEqual(5, state.Piles.Hand.Count, "Hand count after next player draw");
        AssertEqual(0, state.Piles.DrawPile.Count, "Draw pile after next player draw");
        AssertEqual(startingHandCount, state.Piles.DiscardPile.Count, "Discard pile after ending turn");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.EnemyAttackResolved && combatEvent.Amount == 6), "Missing enemy attack event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 5), "Missing next turn draw event.");
    }

    public void NewPlayerTurnClearsPreviousBlockAfterEnemyAction()
    {
        // Given 玩家有上一回合护盾
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Block = 8 };

        // When 新玩家回合开始
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 旧护盾按 F012 约定清空
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(60, state.Player.Health, "Player health after blocked attack");
        AssertEqual(0, state.Player.Block, "Block should clear at next player turn start");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockUsed && combatEvent.Amount == 6), "Missing block used event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockCleared && combatEvent.Amount == 2), "Missing block cleared event.");
    }

    public void RefreshOutcomeMarksVictoryWhenAllEnemiesAreDefeated()
    {
        // Given 所有敌人生命值小于等于 0
        var state = CombatStarter.StartDefault(seed: 12);
        state.Enemies[0] = state.Enemies[0] with { Health = 0 };

        // When 战斗状态刷新
        var result = CombatResolver.RefreshOutcome(state);

        // Then Core 标记战斗胜利
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Victory outcome");
        AssertEqual(CombatPhase.Complete, state.Phase, "Victory phase");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CombatEnded && combatEvent.TargetId == "victory"), "Missing victory event.");
    }

    public void RefreshOutcomeMarksDefeatWhenPlayerHealthIsZero()
    {
        // Given 玩家生命值小于等于 0
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Health = 0 };

        // When 战斗状态刷新
        var result = CombatResolver.RefreshOutcome(state);

        // Then Core 标记战斗失败或死亡流程待处理
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Defeat outcome");
        AssertEqual(CombatPhase.Complete, state.Phase, "Defeat phase");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CombatEnded && combatEvent.TargetId == "defeat"), "Missing defeat event.");
    }

    public void FixedSeedBattleCanReachVictoryThroughCoreRules()
    {
        // Given 一场固定种子战斗
        var state = CombatStarter.StartDefault(seed: 12);

        // When 连续通过 Core 出牌击败热岩虫
        while (state.Outcome == CombatOutcome.InProgress)
        {
            if (state.Player.ActionPoints == 0)
            {
                var endTurnResult = CombatResolver.EndPlayerTurn(state);
                AssertTrue(endTurnResult.Accepted, $"Expected accepted end turn, got {endTurnResult.RejectionReason}.");
            }

            var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
            var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, state.Enemies[0].Id));
            AssertTrue(result.Accepted, $"Expected accepted attack, got {result.RejectionReason}.");
        }

        // Then Core 标记战斗胜利
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Fixed battle outcome");
        AssertEqual(CombatPhase.Complete, state.Phase, "Fixed battle phase");
        AssertTrue(state.Enemies[0].Health <= 0, "Enemy should be defeated.");
    }
}

internal static class TestCombatHelpers
{
    public static CardInstance EnsureCardInHand(CombatState state, string cardId)
    {
        var handCard = state.Piles.Hand.FirstOrDefault(card => card.CardId == cardId);
        if (handCard is not null)
        {
            return handCard;
        }

        var drawCard = state.Piles.DrawPile.First(card => card.CardId == cardId);
        state.Piles.DrawPile.Remove(drawCard);
        state.Piles.Hand.Add(drawCard);
        return drawCard;
    }
}

internal sealed class CombatRuntimeTests
{
    public void StartDefaultCombatExposesReadableSnapshot()
    {
        // Given Runtime 开始默认战斗
        var runtime = new CombatRuntime();

        // When 请求状态快照
        var snapshot = runtime.StartDefaultCombat(seed: 12);

        // Then 可读取玩家生命、护盾、行动点、手牌、敌人生命和敌人意图
        AssertEqual(60, snapshot.Player.Health, "Runtime player health");
        AssertEqual(0, snapshot.Player.Block, "Runtime player block");
        AssertEqual(3, snapshot.Player.ActionPoints, "Runtime player action points");
        AssertEqual(5, snapshot.Hand.Count, "Runtime hand count");
        AssertEqual(1, snapshot.Enemies.Count, "Runtime enemy count");
        AssertEqual(24, snapshot.Enemies[0].Health, "Runtime enemy health");
        AssertEqual("attack", snapshot.Enemies[0].IntentId, "Runtime enemy intent id");
        AssertEqual(6, snapshot.Enemies[0].IntentDamage, "Runtime enemy intent damage");
    }

    public void PlayCardRequestForwardsToCoreAndUpdatesSnapshot()
    {
        // Given UI 或测试发出出牌请求
        var runtime = new CombatRuntime();
        var snapshot = runtime.StartDefaultCombat(seed: 12);
        var card = snapshot.Hand.First(handCard => handCard.CardId == CardIds.IceBlade);
        var enemy = snapshot.Enemies[0];

        // When Runtime 转发给 Core
        var result = runtime.PlayCard(card.InstanceId, enemy.Id);

        // Then 返回 Core 结算后的状态和事件
        AssertTrue(result.Accepted, $"Expected accepted runtime play card, got {result.RejectionReason}.");
        AssertEqual(2, result.Snapshot.Player.ActionPoints, "Runtime action points after play card");
        AssertEqual(18, result.Snapshot.Enemies[0].Health, "Runtime enemy health after play card");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 6), "Runtime should expose Core damage event.");
    }

    public void EndTurnRequestForwardsToCoreAndUpdatesSnapshot()
    {
        // Given Runtime 已开始默认战斗
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);

        // When Runtime 转发结束回合请求给 Core
        var result = runtime.EndTurn();

        // Then 返回 Core 结算后的状态和事件
        AssertTrue(result.Accepted, $"Expected accepted runtime end turn, got {result.RejectionReason}.");
        AssertEqual(2, result.Snapshot.TurnNumber, "Runtime turn number after end turn");
        AssertEqual(54, result.Snapshot.Player.Health, "Runtime player health after enemy action");
        AssertEqual(3, result.Snapshot.Player.ActionPoints, "Runtime action points after next turn");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.EnemyAttackResolved && combatEvent.Amount == 6), "Runtime should expose Core enemy attack event.");
    }

    public void RejectedPlayCardRequestKeepsCoreRejectionReason()
    {
        // Given Core 会拒绝请求
        var runtime = new CombatRuntime();
        var snapshot = runtime.StartDefaultCombat(seed: 12);
        var card = snapshot.Hand.First(handCard => handCard.CardId == CardIds.IceBlade);

        // When Runtime 收到结果
        var result = runtime.PlayCard(card.InstanceId, "missing_enemy");

        // Then 拒绝原因可被 UI 显示，不被 Runtime 改写为另一套规则
        AssertTrue(!result.Accepted, "Expected rejected runtime play card.");
        AssertEqual(CombatRejectionReason.InvalidTarget, result.RejectionReason, "Runtime rejection reason");
        AssertEqual(snapshot.Player.ActionPoints, result.Snapshot.Player.ActionPoints, "Runtime snapshot action points after rejection");
        AssertEqual(snapshot.Enemies[0].Health, result.Snapshot.Enemies[0].Health, "Runtime snapshot enemy health after rejection");
    }
}

internal static class TestAssert
{
    public static void AssertEqual<T>(T expected, T actual, string label)
    {
        if (EqualityComparer<T>.Default.Equals(expected, actual))
        {
            return;
        }

        throw new InvalidOperationException($"{label}: expected {expected}, got {actual}.");
    }

    public static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}

internal sealed record CombatSnapshot(
    int PlayerHealth,
    int PlayerBlock,
    int PlayerActionPoints,
    string Hand,
    string DrawPile,
    string DiscardPile,
    string Enemies
)
{
    public static CombatSnapshot Capture(CombatState state)
    {
        return new CombatSnapshot(
            state.Player.Health,
            state.Player.Block,
            state.Player.ActionPoints,
            SerializeCards(state.Piles.Hand),
            SerializeCards(state.Piles.DrawPile),
            SerializeCards(state.Piles.DiscardPile),
            string.Join("|", state.Enemies.Select(enemy => $"{enemy.Id}:{enemy.Health}:{enemy.Block}:{enemy.FreezeStacks}"))
        );
    }

    public void AssertMatches(CombatState state)
    {
        AssertEqual(this, Capture(state), "Combat state snapshot");
    }

    private static string SerializeCards(IEnumerable<CardInstance> cards)
    {
        return string.Join("|", cards.Select(card => $"{card.InstanceId}:{card.CardId}"));
    }
}
