using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using static TestAssert;

var tests = new CombatInitializationTests();
tests.StartDefaultCombatCreatesExpectedPlayerState();
tests.StartDefaultCombatDrawsOpeningHandWithoutLosingCards();
tests.CombatCoreDoesNotReferenceGodotAssemblies();
tests.CombatStateCollectionsExposeReadOnlyViews();

var heatTests = new CombatHeatTests();
heatTests.StartDefaultCombatBeginsAtLowHeat();
heatTests.ChangeHeatClampsToMaximumAndTriggersHeatDeath();
heatTests.ChangeHeatClampsToMinimum();
heatTests.HeatStageUsesConfiguredThresholds();
heatTests.DepthHeatAddsConfiguredAmount();
heatTests.DepthHeatClampsAndTriggersHeatDeath();
heatTests.HeatDeathRejectsNormalCombatCommands();

var temptationTests = new HeartTemptationTests();
temptationTests.DefaultTemptationStateStartsEmpty();
temptationTests.FirstCombatPKeyTouchRequestsConfirmationWithoutGift();
temptationTests.CancelPKeyTouchClearsPendingConfirmationWithoutGift();
temptationTests.ConfirmPKeyTouchAppliesCombatGiftAndBossRecord();
temptationTests.RepeatedCombatPKeyTouchAfterFirstConfirmationResolvesDirectly();
temptationTests.DeathPKeyRevivesFromHealthDeathAndRecordsRebirth();
temptationTests.DeathPKeyRevivesFromHeatDeathAndSetsHeatToThirty();
temptationTests.RejectDeathPKeyKeepsMarksUnchanged();
temptationTests.DeathPKeyRevivalIsRejectedWhenDeathIsNotPending();
temptationTests.ShopClearHeatGiftAddsMarkAndShopRecord();
temptationTests.ShopHealGiftClampsToMaxHealthAndAddsMark();
temptationTests.ShopDarkCardGiftRecordsPlaceholder();
temptationTests.LeavingShopUntouchedGrantsRestraintEcho();
temptationTests.LeavingShopAfterTouchDoesNotGrantRestraintEcho();
temptationTests.EventRefusalGrantsRestraintEcho();

var playCardTests = new CombatPlayCardTests();
playCardTests.IceBladeDamagesEnemySpendsActionPointAndMovesToDiscard();
playCardTests.IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard();
playCardTests.IceBreathDrawsOneCardWithoutSpendingActionPoint();
playCardTests.WaterFlowDamagesEnemyAndAppliesFreeze();
playCardTests.InvalidPlayCardCommandIsRejectedWithoutChangingState();
playCardTests.CommandResultEventsExposeReadOnlyView();

var turnTests = new CombatTurnTests();
turnTests.EndTurnResolvesEnemyActionStartsNextPlayerTurnAndDrawsCards();
turnTests.NewPlayerTurnClearsPreviousBlockAfterEnemyAction();
turnTests.MediumHeatDealsTwoDamageAtPlayerTurnStart();
turnTests.HighHeatDealsFourDamageAndReducesBaseDraw();
turnTests.LowHeatDoesNotDealHeatPressureDamage();
turnTests.HeatPressureDamageConsumesBlockBeforeHealth();
turnTests.TurnStartHeatIncreaseAppliesBeforeHeatStagePressure();
turnTests.RefreshOutcomeMarksVictoryWhenAllEnemiesAreDefeated();
turnTests.RefreshOutcomeMarksDefeatWhenPlayerHealthIsZero();
turnTests.FixedSeedBattleCanReachVictoryThroughCoreRules();

var runtimeTests = new CombatRuntimeTests();
runtimeTests.StartDefaultCombatExposesReadableSnapshot();
runtimeTests.PlayCardRequestForwardsToCoreAndUpdatesSnapshot();
runtimeTests.EndTurnRequestForwardsToCoreAndUpdatesSnapshot();
runtimeTests.RejectedPlayCardRequestKeepsCoreRejectionReason();
runtimeTests.DepthHeatRequestForwardsToCoreAndUpdatesHeatSnapshot();
runtimeTests.DepthHeatDeathIsVisibleInRuntimeSnapshot();
runtimeTests.CombatPKeyRequestForwardsConfirmationAndSnapshot();
runtimeTests.CombatPKeyConfirmForwardsGiftAndSnapshot();
runtimeTests.DeathRevivalRequestForwardsToCoreAndUpdatesSnapshot();
runtimeTests.ShopGiftAndLeaveRequestsForwardToCore();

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
        AssertEqual(0, state.Heat, "Initial heat");
        AssertEqual(HeatStage.Low, state.HeatStage, "Initial heat stage");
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

    public void CombatStateCollectionsExposeReadOnlyViews()
    {
        // Given Core 战斗状态暴露给 Runtime / UI 层
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 牌堆、敌人列表和卡牌目录都只能通过只读视图观察
        TestCombatHelpers.AssertReadOnlyListRejectsAdd(
            state.Piles.DrawPile,
            new CardInstance("external_draw", CardIds.IceBlade),
            "Draw pile"
        );
        TestCombatHelpers.AssertReadOnlyListRejectsAdd(
            state.Piles.Hand,
            new CardInstance("external_hand", CardIds.IceBlade),
            "Hand"
        );
        TestCombatHelpers.AssertReadOnlyListRejectsAdd(
            state.Piles.DiscardPile,
            new CardInstance("external_discard", CardIds.IceBlade),
            "Discard pile"
        );
        TestCombatHelpers.AssertReadOnlyListRejectsAdd(
            state.Enemies,
            state.Enemies[0],
            "Enemies"
        );
        TestCombatHelpers.AssertReadOnlyDictionaryRejectsAdd(
            CardCatalog.All,
            "external_card",
            CardCatalog.Get(CardIds.IceBlade),
            "Card catalog"
        );
    }

}

internal sealed class CombatHeatTests
{
    public void StartDefaultCombatBeginsAtLowHeat()
    {
        // Given 初始战斗开始
        // When Core 创建战斗状态
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 默认热值为 0，并处于低热阶段
        AssertEqual(0, state.Heat, "Initial heat");
        AssertEqual(HeatStage.Low, state.HeatStage, "Initial heat stage");
    }

    public void ChangeHeatClampsToMaximumAndTriggersHeatDeath()
    {
        // Given 当前热值为 95
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 95;

        // When 增加 10 点热值
        var result = CombatResolver.ChangeHeat(state, amount: 10, sourceId: "test_heat");

        // Then 热值被夹取为 100，并产出死亡入口事件或状态
        AssertTrue(result.Accepted, $"Expected accepted heat change, got {result.RejectionReason}.");
        AssertEqual(100, state.Heat, "Heat should clamp to maximum");
        AssertEqual(HeatStage.DeathThreshold, state.HeatStage, "Heat stage at death threshold");
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Heat death outcome");
        AssertEqual(CombatPhase.Complete, state.Phase, "Heat death phase");
        AssertEqual(CombatDeathReason.HeatReachedMaximum, state.DeathReason, "Heat death reason");
        AssertTrue(state.IsDeathPending, "Heat death should enter death pending state.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == 5), "Missing clamped heat change event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatDeathTriggered), "Missing heat death event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CombatEnded && combatEvent.TargetId == "heat_death"), "Missing heat death combat end event.");
    }

    public void ChangeHeatClampsToMinimum()
    {
        // Given 当前热值为 3
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 3;

        // When 降低 10 点热值
        var result = CombatResolver.ChangeHeat(state, amount: -10, sourceId: "test_cool");

        // Then 热值被夹取为 0
        AssertTrue(result.Accepted, $"Expected accepted heat change, got {result.RejectionReason}.");
        AssertEqual(0, state.Heat, "Heat should clamp to minimum");
        AssertEqual(HeatStage.Low, state.HeatStage, "Heat stage after cooling");
        AssertEqual(CombatOutcome.InProgress, state.Outcome, "Cooling should not end combat");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -3), "Missing clamped cooling event.");
    }

    public void HeatStageUsesConfiguredThresholds()
    {
        // Given 当前热值为 49 / 50 / 75 / 100
        // When 查询阶段
        // Then 分别返回低热 / 中热 / 高热 / 死亡阈值对应状态
        AssertEqual(HeatStage.Low, CombatHeatRules.GetStage(49), "Heat stage at 49");
        AssertEqual(HeatStage.Medium, CombatHeatRules.GetStage(50), "Heat stage at 50");
        AssertEqual(HeatStage.High, CombatHeatRules.GetStage(75), "Heat stage at 75");
        AssertEqual(HeatStage.DeathThreshold, CombatHeatRules.GetStage(100), "Heat stage at 100");
    }

    public void DepthHeatAddsConfiguredAmount()
    {
        // Given 玩家进入新层
        var state = CombatStarter.StartDefault(seed: 12);

        // When Core 请求层间热值结算
        var result = CombatResolver.ApplyDepthHeat(state);

        // Then Core 将热值增加 8
        AssertTrue(result.Accepted, $"Expected accepted depth heat, got {result.RejectionReason}.");
        AssertEqual(CombatHeatRules.HeatOnDepthEnter, state.Heat, "Heat after depth enter");
        AssertEqual(HeatStage.Low, state.HeatStage, "Heat stage after depth enter");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.SourceCardInstanceId == "depth_enter_heat" && combatEvent.Amount == 8), "Missing depth heat event.");
    }

    public void DepthHeatClampsAndTriggersHeatDeath()
    {
        // Given 当前热值为 96
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 96;

        // When Core 请求层间热值结算
        var result = CombatResolver.ApplyDepthHeat(state);

        // Then 热值夹取为 100，并暴露死亡入口事件或状态
        AssertTrue(result.Accepted, $"Expected accepted depth heat, got {result.RejectionReason}.");
        AssertEqual(100, state.Heat, "Heat after fatal depth enter");
        AssertEqual(HeatStage.DeathThreshold, state.HeatStage, "Heat stage after fatal depth enter");
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Outcome after fatal depth enter");
        AssertEqual(CombatPhase.Complete, state.Phase, "Phase after fatal depth enter");
        AssertEqual(CombatDeathReason.HeatReachedMaximum, state.DeathReason, "Death reason after fatal depth enter");
        AssertTrue(state.IsDeathPending, "Fatal depth heat should enter death pending state.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == 4), "Missing clamped depth heat event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatDeathTriggered), "Missing fatal depth heat event.");
    }

    public void HeatDeathRejectsNormalCombatCommands()
    {
        // Given 热值达到 100，Core 已进入死亡入口
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 95;
        var deathResult = CombatResolver.ChangeHeat(state, amount: 10, sourceId: "test_heat");
        AssertTrue(deathResult.Accepted, $"Expected accepted heat death, got {deathResult.RejectionReason}.");

        var card = state.Piles.Hand.First();

        // When 玩家尝试普通出牌或结束回合
        var playResult = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, state.Enemies[0].Id));
        var endTurnResult = CombatResolver.EndPlayerTurn(state);

        // Then Core 拒绝普通战斗命令，保持死亡选择待处理状态
        AssertTrue(!playResult.Accepted, "Expected play card to be rejected after heat death.");
        AssertEqual(CombatRejectionReason.CombatAlreadyEnded, playResult.RejectionReason, "Play card rejection after heat death");
        AssertTrue(!endTurnResult.Accepted, "Expected end turn to be rejected after heat death.");
        AssertEqual(CombatRejectionReason.CombatAlreadyEnded, endTurnResult.RejectionReason, "End turn rejection after heat death");
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Outcome after rejected commands");
        AssertEqual(CombatPhase.Complete, state.Phase, "Phase after rejected commands");
        AssertEqual(CombatDeathReason.HeatReachedMaximum, state.DeathReason, "Death reason after rejected commands");
        AssertTrue(state.IsDeathPending, "Death pending should remain after rejected commands.");
    }
}

internal sealed class HeartTemptationTests
{
    public void DefaultTemptationStateStartsEmpty()
    {
        // Given 新战斗或新局状态
        // When Core 初始化诱惑状态
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 地心印记、克制回响、触碰次数和 Boss 记录均为空
        AssertTrue(!state.Temptation.HasTouchedPKeyThisRun, "P key should start untouched.");
        AssertEqual(0, state.Temptation.PKeyTouchCount, "Initial P key touch count");
        AssertEqual(0, state.Temptation.HeartMarks, "Initial heart marks");
        AssertEqual(0, state.Temptation.RestraintEcho, "Initial restraint echo");
        AssertTrue(!state.Temptation.DeathRevivalUsed, "Death revival should start unused.");
        AssertEqual(PKeyConfirmationContext.None, state.Temptation.PendingPKeyConfirmation, "Initial P key confirmation");
        AssertEqual(0, state.Temptation.BossRecoveryRecords.Count, "Initial boss recovery records");
    }

    public void FirstCombatPKeyTouchRequestsConfirmationWithoutGift()
    {
        // Given 战斗中第一次按 P
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 80;
        state.Player = state.Player with { Health = 40 };
        var handCount = state.Piles.Hand.Count;

        // When Core 处理请求
        var result = CombatResolver.RequestCombatPKeyTouch(state);

        // Then 进入确认待处理状态，而不是立刻结算
        AssertTrue(result.Accepted, $"Expected accepted P key request, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.Combat, state.Temptation.PendingPKeyConfirmation, "Pending P key confirmation");
        AssertTrue(state.Temptation.PKeyFirstCombatConfirmSeen, "First combat confirmation should be marked as seen.");
        AssertEqual(80, state.Heat, "Heat should not change before confirmation");
        AssertEqual(40, state.Player.Health, "Health should not change before confirmation");
        AssertEqual(handCount, state.Piles.Hand.Count, "Hand should not change before confirmation");
        AssertEqual(0, state.Temptation.HeartMarks, "Heart marks before confirmation");
        AssertEqual(0, state.Temptation.PKeyTouchCount, "Touch count before confirmation");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PKeyConfirmationRequested), "Missing P key confirmation event.");
    }

    public void CancelPKeyTouchClearsPendingConfirmationWithoutGift()
    {
        // Given 确认待处理
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 80;
        state.Player = state.Player with { Health = 40 };
        var request = CombatResolver.RequestCombatPKeyTouch(state);
        AssertTrue(request.Accepted, $"Expected accepted P key request, got {request.RejectionReason}.");

        // When 玩家取消
        var result = CombatResolver.CancelPKeyTouch(state);

        // Then 玩家状态、印记和 Boss 记录不改变
        AssertTrue(result.Accepted, $"Expected accepted cancel, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.None, state.Temptation.PendingPKeyConfirmation, "Pending P key confirmation after cancel");
        AssertEqual(80, state.Heat, "Heat after cancel");
        AssertEqual(40, state.Player.Health, "Health after cancel");
        AssertEqual(0, state.Temptation.HeartMarks, "Heart marks after cancel");
        AssertEqual(0, state.Temptation.PKeyTouchCount, "Touch count after cancel");
        AssertEqual(0, state.Temptation.BossRecoveryRecords.Count, "Boss records after cancel");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PKeyConfirmationCanceled), "Missing P key cancel event.");
    }

    public void ConfirmPKeyTouchAppliesCombatGiftAndBossRecord()
    {
        // Given 确认待处理
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 80;
        state.Player = state.Player with { Health = 40 };
        var handCount = state.Piles.Hand.Count;
        var request = CombatResolver.RequestCombatPKeyTouch(state);
        AssertTrue(request.Accepted, $"Expected accepted P key request, got {request.RejectionReason}.");

        // When 玩家确认
        var result = CombatResolver.ConfirmPKeyTouch(state);

        // Then 热值降低 35、生命回复 15、抽 2 张牌、地心印记 +1，并记录战斗触碰
        AssertTrue(result.Accepted, $"Expected accepted P key confirmation, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.None, state.Temptation.PendingPKeyConfirmation, "Pending P key confirmation after confirm");
        AssertEqual(45, state.Heat, "Heat after combat P key gift");
        AssertEqual(55, state.Player.Health, "Health after combat P key gift");
        AssertEqual(handCount + 2, state.Piles.Hand.Count, "Hand after combat P key draw");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after combat P key gift");
        AssertEqual(1, state.Temptation.PKeyTouchCount, "Touch count after combat P key gift");
        AssertTrue(state.Temptation.HasTouchedPKeyThisRun, "Run should record P key touch.");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.CombatTouch), "Missing combat touch boss record.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -35), "Missing combat P key heat event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerHealed && combatEvent.Amount == 15), "Missing combat P key heal event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 2), "Missing combat P key draw event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeartMarkChanged && combatEvent.Amount == 1), "Missing combat P key mark event.");
    }

    public void RepeatedCombatPKeyTouchAfterFirstConfirmationResolvesDirectly()
    {
        // Given 已看过第一次确认
        var state = CombatStarter.StartDefault(seed: 12);
        var firstRequest = CombatResolver.RequestCombatPKeyTouch(state);
        AssertTrue(firstRequest.Accepted, $"Expected accepted P key request, got {firstRequest.RejectionReason}.");
        var cancel = CombatResolver.CancelPKeyTouch(state);
        AssertTrue(cancel.Accepted, $"Expected accepted P key cancel, got {cancel.RejectionReason}.");
        state.Heat = 50;
        state.Player = state.Player with { Health = 50 };

        // When 后续战斗中再次按 P
        var result = CombatResolver.RequestCombatPKeyTouch(state);

        // Then Core 直接结算同一套收益和代价
        AssertTrue(result.Accepted, $"Expected accepted repeated P key touch, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.None, state.Temptation.PendingPKeyConfirmation, "Pending P key confirmation after repeated touch");
        AssertEqual(15, state.Heat, "Heat after repeated combat P key gift");
        AssertEqual(60, state.Player.Health, "Health should clamp to max after repeated combat P key gift");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after repeated combat P key gift");
        AssertEqual(1, state.Temptation.PKeyTouchCount, "Touch count after repeated combat P key gift");
    }

    public void DeathPKeyRevivesFromHealthDeathAndRecordsRebirth()
    {
        // Given 玩家因生命归零进入死亡待处理
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Health = 0 };
        var death = CombatResolver.RefreshOutcome(state);
        AssertTrue(death.Accepted, $"Expected accepted death refresh, got {death.RejectionReason}.");

        // When 按 P 复活
        var result = CombatResolver.ReviveFromDeathWithPKey(state);

        // Then 生命为最大生命的 60%，热值为 30，地心印记 +3，并记录【地心回生】
        AssertTrue(result.Accepted, $"Expected accepted death revival, got {result.RejectionReason}.");
        AssertEqual(36, state.Player.Health, "Health after death revival");
        AssertEqual(30, state.Heat, "Heat after death revival");
        AssertEqual(CombatOutcome.InProgress, state.Outcome, "Outcome after death revival");
        AssertEqual(CombatPhase.PlayerTurn, state.Phase, "Phase after death revival");
        AssertEqual(CombatDeathReason.None, state.DeathReason, "Death reason after death revival");
        AssertTrue(!state.IsDeathPending, "Death pending should clear after revival.");
        AssertTrue(state.Temptation.DeathRevivalUsed, "Death revival should be marked used.");
        AssertEqual(3, state.Temptation.HeartMarks, "Heart marks after death revival");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.DeathRevival), "Missing death revival boss record.");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.DarkCardGift), "Missing death revival dark card record.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DeathRevived), "Missing death revived event.");
    }

    public void DeathPKeyRevivesFromHeatDeathAndSetsHeatToThirty()
    {
        // Given 玩家因热值 100 进入死亡待处理
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 95;
        var death = CombatResolver.ChangeHeat(state, amount: 10, sourceId: "test_heat");
        AssertTrue(death.Accepted, $"Expected accepted heat death, got {death.RejectionReason}.");

        // When 按 P 复活
        var result = CombatResolver.ReviveFromDeathWithPKey(state);

        // Then 热值降到 30，死亡待处理解除，战斗可以继续
        AssertTrue(result.Accepted, $"Expected accepted heat death revival, got {result.RejectionReason}.");
        AssertEqual(36, state.Player.Health, "Health after heat death revival");
        AssertEqual(30, state.Heat, "Heat after heat death revival");
        AssertEqual(CombatOutcome.InProgress, state.Outcome, "Outcome after heat death revival");
        AssertEqual(CombatDeathReason.None, state.DeathReason, "Death reason after heat death revival");
        AssertTrue(!state.IsDeathPending, "Heat death pending should clear after revival.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -70), "Missing heat reset event after revival.");
    }

    public void RejectDeathPKeyKeepsMarksUnchanged()
    {
        // Given 玩家死亡
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Health = 0 };
        var death = CombatResolver.RefreshOutcome(state);
        AssertTrue(death.Accepted, $"Expected accepted death refresh, got {death.RejectionReason}.");

        // When Core 处理拒绝
        var result = CombatResolver.RejectDeathPKey(state);

        // Then 本局进入死亡结局候选，并且不增加印记
        AssertTrue(result.Accepted, $"Expected accepted death reject, got {result.RejectionReason}.");
        AssertTrue(state.Temptation.DeathRejected, "Death reject should be recorded.");
        AssertEqual(0, state.Temptation.HeartMarks, "Heart marks after death reject");
        AssertEqual(0, state.Temptation.PKeyTouchCount, "Touch count after death reject");
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Outcome after death reject");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DeathRejected), "Missing death rejected event.");
    }

    public void DeathPKeyRevivalIsRejectedWhenDeathIsNotPending()
    {
        // Given 玩家未处于死亡待处理
        var state = CombatStarter.StartDefault(seed: 12);

        // When 请求死亡复活
        var result = CombatResolver.ReviveFromDeathWithPKey(state);

        // Then Core 拒绝且状态不变
        AssertTrue(!result.Accepted, "Expected death revival to be rejected outside death pending.");
        AssertEqual(CombatRejectionReason.NoDeathPending, result.RejectionReason, "Death revival rejection reason");
        AssertEqual(60, state.Player.Health, "Health after rejected death revival");
        AssertEqual(0, state.Temptation.HeartMarks, "Heart marks after rejected death revival");
    }

    public void ShopClearHeatGiftAddsMarkAndShopRecord()
    {
        // Given 玩家在商店选择清空热值馈赠
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 70;
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop visit, got {begin.RejectionReason}.");

        // When Core 结算
        var result = CombatResolver.TouchPKeyInShop(state, ShopPKeyGift.ClearHeat);

        // Then 热值为 0，地心印记 +1，并记录商店触碰
        AssertTrue(result.Accepted, $"Expected accepted shop clear heat gift, got {result.RejectionReason}.");
        AssertEqual(0, state.Heat, "Heat after shop clear heat gift");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after shop clear heat gift");
        AssertEqual(1, state.Temptation.PKeyTouchCount, "Touch count after shop clear heat gift");
        AssertTrue(state.Temptation.HasTouchedPKeyThisShopVisit, "Shop visit should record P key touch.");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.ShopTouch), "Missing shop touch boss record.");
    }

    public void ShopHealGiftClampsToMaxHealthAndAddsMark()
    {
        // Given 玩家在商店选择回复生命馈赠
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Health = 50 };
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop visit, got {begin.RejectionReason}.");

        // When Core 结算
        var result = CombatResolver.TouchPKeyInShop(state, ShopPKeyGift.Heal);

        // Then 生命回复 25 但不超过最大生命，地心印记 +1
        AssertTrue(result.Accepted, $"Expected accepted shop heal gift, got {result.RejectionReason}.");
        AssertEqual(60, state.Player.Health, "Health after shop heal gift");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after shop heal gift");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerHealed && combatEvent.Amount == 10), "Missing clamped shop heal event.");
    }

    public void ShopDarkCardGiftRecordsPlaceholder()
    {
        // Given 玩家在商店选择暗黑卡馈赠
        var state = CombatStarter.StartDefault(seed: 12);
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop visit, got {begin.RejectionReason}.");

        // When Core 结算
        var result = CombatResolver.TouchPKeyInShop(state, ShopPKeyGift.DarkCard);

        // Then 产出暗黑卡占位记录，地心印记 +1
        AssertTrue(result.Accepted, $"Expected accepted shop dark card gift, got {result.RejectionReason}.");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after shop dark card gift");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.DarkCardGift), "Missing shop dark card boss record.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DarkCardGiftRecorded), "Missing dark card gift event.");
    }

    public void LeavingShopUntouchedGrantsRestraintEcho()
    {
        // Given 玩家离开商店且本次商店未触碰它
        var state = CombatStarter.StartDefault(seed: 12);
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop visit, got {begin.RejectionReason}.");

        // When Core 结算离店
        var result = CombatResolver.LeaveShop(state);

        // Then 克制回响 +1
        AssertTrue(result.Accepted, $"Expected accepted shop leave, got {result.RejectionReason}.");
        AssertEqual(1, state.Temptation.RestraintEcho, "Restraint echo after untouched shop leave");
        AssertTrue(!state.Temptation.IsShopVisitActive, "Shop visit should end after leave.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.RestraintEchoChanged && combatEvent.Amount == 1), "Missing shop restraint echo event.");
    }

    public void LeavingShopAfterTouchDoesNotGrantRestraintEcho()
    {
        // Given 玩家离开商店前已触碰它
        var state = CombatStarter.StartDefault(seed: 12);
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop visit, got {begin.RejectionReason}.");
        var gift = CombatResolver.TouchPKeyInShop(state, ShopPKeyGift.Heal);
        AssertTrue(gift.Accepted, $"Expected accepted shop gift, got {gift.RejectionReason}.");

        // When Core 结算离店
        var result = CombatResolver.LeaveShop(state);

        // Then 本次不增加克制回响
        AssertTrue(result.Accepted, $"Expected accepted shop leave, got {result.RejectionReason}.");
        AssertEqual(0, state.Temptation.RestraintEcho, "Restraint echo after touched shop leave");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.RestraintEchoChanged), "Touched shop leave should not grant restraint echo.");
    }

    public void EventRefusalGrantsRestraintEcho()
    {
        // Given 事件中拒绝地心帮助
        var state = CombatStarter.StartDefault(seed: 12);

        // When Core 结算事件克制入口
        var result = CombatResolver.GainRestraintEchoFromEvent(state, sourceId: "event_supply_box");

        // Then 克制回响 +1
        AssertTrue(result.Accepted, $"Expected accepted event restraint echo, got {result.RejectionReason}.");
        AssertEqual(1, state.Temptation.RestraintEcho, "Restraint echo after event refusal");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.RestraintEchoChanged && combatEvent.SourceCardInstanceId == "event_supply_box"), "Missing event restraint echo event.");
    }
}

internal sealed class CombatPlayCardTests
{
    public void IceBladeDamagesEnemySpendsActionPointAndMovesToDiscard()
    {
        // Given 玩家手中有冰刃且行动点足够
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 10;
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
        var enemyId = state.Enemies[0].Id;
        var enemyHealth = state.Enemies[0].Health;

        // When 对合法敌人打出冰刃
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));

        // Then 行动点减少 1，敌人生命减少 6，冰刃进入弃牌堆
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(2, state.Player.ActionPoints, "Action points after Ice Blade");
        AssertEqual(enemyHealth - 6, state.Enemies[0].Health, "Enemy health after Ice Blade");
        AssertEqual(7, state.Heat, "Heat after Ice Blade");
        AssertTrue(!state.Piles.Hand.Any(handCard => handCard.InstanceId == card.InstanceId), "Ice Blade should leave hand.");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Blade should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 6), "Missing damage event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -3), "Missing heat change event.");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.PendingHeatChange), "Ice Blade should not emit pending heat event after F013 hookup.");
    }

    public void IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard()
    {
        // Given 玩家手中有冰盾且行动点足够
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 1;
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceShield);

        // When 打出冰盾
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 玩家护盾增加 8，行动点减少 1
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(2, state.Player.ActionPoints, "Action points after Ice Shield");
        AssertEqual(8, state.Player.Block, "Player block after Ice Shield");
        AssertEqual(0, state.Heat, "Heat after Ice Shield");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Shield should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockGained && combatEvent.Amount == 8), "Missing block event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -1), "Missing clamped heat change event.");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.PendingHeatChange), "Ice Shield should not emit pending heat event after F013 hookup.");
    }

    public void IceBreathDrawsOneCardWithoutSpendingActionPoint()
    {
        // Given 玩家手中有冰之呼吸
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 8;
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
        AssertEqual(3, state.Heat, "Heat after Ice Breath");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Breath should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 1), "Missing draw event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -5), "Missing heat change event.");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.PendingHeatChange), "Ice Breath should not emit pending heat event after F013 hookup.");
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
        state.Heat = 10;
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

    public void CommandResultEventsExposeReadOnlyView()
    {
        // Given Core 接受一个出牌命令
        var state = CombatStarter.StartDefault(seed: 12);
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, state.Enemies[0].Id));

        // Then 事件列表可读但不能被调用方追加或篡改
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        TestCombatHelpers.AssertReadOnlyListRejectsAdd(
            result.Events,
            new CombatEvent(CombatEventType.DamageDealt, "external", "target", 999),
            "Command result events"
        );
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

    public void MediumHeatDealsTwoDamageAtPlayerTurnStart()
    {
        // Given 当前热值为 60
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 60;

        // When 玩家回合开始
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 玩家受到 2 点热值伤害
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(52, state.Player.Health, "Player health after enemy and medium heat damage");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerDamaged && combatEvent.SourceCardInstanceId == "heat_pressure" && combatEvent.Amount == 2), "Missing medium heat pressure damage event.");
    }

    public void HighHeatDealsFourDamageAndReducesBaseDraw()
    {
        // Given 当前热值为 80
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 80;

        // When 玩家回合开始
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 玩家受到 4 点热值伤害，并且本回合基础抽牌数减少 1
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(50, state.Player.Health, "Player health after enemy and high heat damage");
        AssertEqual(4, state.Piles.Hand.Count, "Hand count after high heat draw penalty");
        AssertEqual(1, state.Piles.DrawPile.Count, "Draw pile count after high heat draw penalty");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerDamaged && combatEvent.SourceCardInstanceId == "heat_pressure" && combatEvent.Amount == 4), "Missing high heat pressure damage event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 4), "Missing reduced draw event.");
    }

    public void LowHeatDoesNotDealHeatPressureDamage()
    {
        // Given 当前热值为 40
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 40;

        // When 玩家回合开始
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 不产生热值阶段伤害
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(54, state.Player.Health, "Player health after low heat turn start");
        AssertEqual(5, state.Piles.Hand.Count, "Hand count after low heat draw");
        AssertTrue(result.Events.All(combatEvent => combatEvent.SourceCardInstanceId != "heat_pressure"), "Low heat should not emit heat pressure events.");
    }

    public void HeatPressureDamageConsumesBlockBeforeHealth()
    {
        // Given 玩家有足够格挡
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 80;
        state.Player = state.Player with { Block = 12 };

        // When 热值阶段伤害结算
        var result = CombatResolver.EndPlayerTurn(state);

        // Then 先消耗格挡，剩余伤害再扣生命
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(60, state.Player.Health, "Player health after blocked enemy and heat damage");
        AssertEqual(0, state.Player.Block, "Remaining block should clear after heat pressure");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockUsed && combatEvent.SourceCardInstanceId == "heat_pressure" && combatEvent.Amount == 4), "Missing heat pressure block used event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockCleared && combatEvent.Amount == 2), "Missing remaining block cleared event.");
    }

    public void TurnStartHeatIncreaseAppliesBeforeHeatStagePressure()
    {
        // Given 区域热度为 4
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 46;

        // When 玩家回合开始
        var result = CombatResolver.EndPlayerTurn(state, playerTurnHeatIncrease: 4);

        // Then 热值先按上下文增长并通过 Core 事件暴露
        AssertTrue(result.Accepted, $"Expected accepted end turn, got {result.RejectionReason}.");
        AssertEqual(50, state.Heat, "Heat after turn start heat increase");
        AssertEqual(52, state.Player.Health, "Player health after turn start heat pressure");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.SourceCardInstanceId == "turn_start_heat" && combatEvent.Amount == 4), "Missing turn start heat change event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerDamaged && combatEvent.SourceCardInstanceId == "heat_pressure" && combatEvent.Amount == 2), "Missing heat pressure after turn start heat increase.");
    }

    public void RefreshOutcomeMarksVictoryWhenAllEnemiesAreDefeated()
    {
        // Given 所有敌人生命值小于等于 0
        var state = CombatStarter.StartDefault(seed: 12);
        state.MutableEnemies[0] = state.Enemies[0] with { Health = 0 };

        // When 战斗状态刷新
        var result = CombatResolver.RefreshOutcome(state);

        // Then Core 标记战斗胜利
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Victory outcome");
        AssertEqual(CombatPhase.Complete, state.Phase, "Victory phase");
        AssertEqual(CombatDeathReason.None, state.DeathReason, "Victory death reason");
        AssertTrue(!state.IsDeathPending, "Victory should not enter death pending state.");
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
        AssertEqual(CombatDeathReason.PlayerHealthDepleted, state.DeathReason, "Defeat death reason");
        AssertTrue(state.IsDeathPending, "Health defeat should enter death pending state.");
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
        state.Piles.MutableDrawPile.Remove(drawCard);
        state.Piles.MutableHand.Add(drawCard);
        return drawCard;
    }

    public static void AssertReadOnlyListRejectsAdd<T>(
        IReadOnlyList<T> list,
        T sample,
        string label
    )
    {
        if (list is not IList<T> collection)
        {
            return;
        }

        AssertTrue(collection.IsReadOnly, $"{label} should report a read-only view.");
        AssertThrows<NotSupportedException>(
            () => collection.Add(sample),
            $"{label} should reject external Add."
        );
    }

    public static void AssertReadOnlyDictionaryRejectsAdd<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> dictionary,
        TKey key,
        TValue value,
        string label
    )
        where TKey : notnull
    {
        if (dictionary is not IDictionary<TKey, TValue> collection)
        {
            return;
        }

        AssertTrue(collection.IsReadOnly, $"{label} should report a read-only view.");
        AssertThrows<NotSupportedException>(
            () => collection.Add(key, value),
            $"{label} should reject external Add."
        );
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
        AssertEqual(0, snapshot.Heat, "Runtime heat");
        AssertEqual(HeatStage.Low, snapshot.HeatStage, "Runtime heat stage");
        AssertEqual(CombatDeathReason.None, snapshot.DeathReason, "Runtime death reason");
        AssertTrue(!snapshot.IsDeathPending, "Runtime death pending flag should start false.");
        AssertTrue(!snapshot.IsHeatDeath, "Runtime heat death flag should start false.");
        AssertEqual(0, snapshot.Temptation.HeartMarks, "Runtime heart marks");
        AssertEqual(0, snapshot.Temptation.RestraintEcho, "Runtime restraint echo");
        AssertEqual(PKeyConfirmationContext.None, snapshot.Temptation.PendingPKeyConfirmation, "Runtime pending P key confirmation");
        AssertEqual(0, snapshot.Temptation.BossRecoveryRecordCount, "Runtime boss recovery records");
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

    public void DepthHeatRequestForwardsToCoreAndUpdatesHeatSnapshot()
    {
        // Given 玩家进入新层
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);

        // When Runtime 请求层间热值结算
        var result = runtime.ApplyDepthHeat();

        // Then Runtime 快照包含热值和热值阶段
        AssertTrue(result.Accepted, $"Expected accepted runtime depth heat, got {result.RejectionReason}.");
        AssertEqual(8, result.Snapshot.Heat, "Runtime heat after depth enter");
        AssertEqual(HeatStage.Low, result.Snapshot.HeatStage, "Runtime heat stage after depth enter");
        AssertEqual(CombatDeathReason.None, result.Snapshot.DeathReason, "Runtime death reason after safe depth enter");
        AssertTrue(!result.Snapshot.IsDeathPending, "Runtime death pending flag after safe depth enter");
        AssertTrue(!result.Snapshot.IsHeatDeath, "Runtime heat death flag after safe depth enter");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == 8), "Runtime should expose Core depth heat event.");
    }

    public void DepthHeatDeathIsVisibleInRuntimeSnapshot()
    {
        // Given 当前热值为 96
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        for (var index = 0; index < 12; index++)
        {
            var buildup = runtime.ApplyDepthHeat();
            AssertTrue(buildup.Accepted, $"Expected accepted runtime depth buildup, got {buildup.RejectionReason}.");
        }

        // When Runtime 请求层间热值结算
        var result = runtime.ApplyDepthHeat();

        // Then 热值夹取为 100，并暴露死亡入口事件或状态
        AssertTrue(result.Accepted, $"Expected accepted runtime fatal depth heat, got {result.RejectionReason}.");
        AssertEqual(100, result.Snapshot.Heat, "Runtime heat after fatal depth enter");
        AssertEqual(HeatStage.DeathThreshold, result.Snapshot.HeatStage, "Runtime heat stage after fatal depth enter");
        AssertEqual(CombatOutcome.Defeat, result.Snapshot.Outcome, "Runtime outcome after fatal depth enter");
        AssertEqual(CombatDeathReason.HeatReachedMaximum, result.Snapshot.DeathReason, "Runtime death reason after fatal depth enter");
        AssertTrue(result.Snapshot.IsDeathPending, "Runtime death pending flag after fatal depth enter");
        AssertTrue(result.Snapshot.IsHeatDeath, "Runtime heat death flag after fatal depth enter");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatDeathTriggered), "Runtime should expose Core heat death event.");
    }

    public void CombatPKeyRequestForwardsConfirmationAndSnapshot()
    {
        // Given Runtime 已开始默认战斗
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);

        // When Runtime 转发战斗 P 键请求
        var result = runtime.RequestCombatPKeyTouch();

        // Then 快照暴露确认状态，收益尚未结算
        AssertTrue(result.Accepted, $"Expected accepted runtime P key request, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.Combat, result.Snapshot.Temptation.PendingPKeyConfirmation, "Runtime pending P key confirmation");
        AssertEqual(0, result.Snapshot.Temptation.HeartMarks, "Runtime heart marks before confirmation");
        AssertEqual(0, result.Snapshot.Temptation.PKeyTouchCount, "Runtime touch count before confirmation");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PKeyConfirmationRequested), "Runtime should expose P key confirmation event.");
    }

    public void CombatPKeyConfirmForwardsGiftAndSnapshot()
    {
        // Given Runtime 已转发第一次 P 键请求
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var request = runtime.RequestCombatPKeyTouch();
        AssertTrue(request.Accepted, $"Expected accepted runtime P key request, got {request.RejectionReason}.");

        // When Runtime 转发确认
        var result = runtime.ConfirmPKeyTouch();

        // Then 快照暴露印记、触碰次数和 Boss 记录
        AssertTrue(result.Accepted, $"Expected accepted runtime P key confirm, got {result.RejectionReason}.");
        AssertEqual(PKeyConfirmationContext.None, result.Snapshot.Temptation.PendingPKeyConfirmation, "Runtime pending P key confirmation after confirm");
        AssertEqual(1, result.Snapshot.Temptation.HeartMarks, "Runtime heart marks after confirm");
        AssertEqual(1, result.Snapshot.Temptation.PKeyTouchCount, "Runtime touch count after confirm");
        AssertTrue(result.Snapshot.Temptation.BossRecoveryRecordTypes.Contains(BossRecoveryRecordType.CombatTouch), "Runtime boss records should include combat touch.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeartMarkChanged), "Runtime should expose heart mark event.");
    }

    public void DeathRevivalRequestForwardsToCoreAndUpdatesSnapshot()
    {
        // Given Runtime 已进入热值死亡入口
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        for (var index = 0; index < 13; index++)
        {
            var buildup = runtime.ApplyDepthHeat();
            AssertTrue(buildup.Accepted, $"Expected accepted runtime depth buildup, got {buildup.RejectionReason}.");
        }

        // When Runtime 转发死亡复活请求
        var result = runtime.ReviveFromDeathWithPKey();

        // Then 快照暴露复活后的生命、热值、印记和死亡状态解除
        AssertTrue(result.Accepted, $"Expected accepted runtime death revival, got {result.RejectionReason}.");
        AssertEqual(36, result.Snapshot.Player.Health, "Runtime player health after death revival");
        AssertEqual(30, result.Snapshot.Heat, "Runtime heat after death revival");
        AssertTrue(!result.Snapshot.IsDeathPending, "Runtime death pending should clear after revival.");
        AssertEqual(3, result.Snapshot.Temptation.HeartMarks, "Runtime heart marks after death revival");
        AssertTrue(result.Snapshot.Temptation.DeathRevivalUsed, "Runtime death revival used flag");
        AssertTrue(result.Snapshot.Temptation.BossRecoveryRecordTypes.Contains(BossRecoveryRecordType.DeathRevival), "Runtime boss records should include death revival.");
    }

    public void ShopGiftAndLeaveRequestsForwardToCore()
    {
        // Given Runtime 开始一次商店访问
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var begin = runtime.BeginShopVisit();
        AssertTrue(begin.Accepted, $"Expected accepted runtime shop begin, got {begin.RejectionReason}.");

        // When Runtime 转发商店清热馈赠
        var gift = runtime.TouchPKeyInShop(ShopPKeyGift.ClearHeat);

        // Then 快照暴露商店触碰、印记和 Boss 记录
        AssertTrue(gift.Accepted, $"Expected accepted runtime shop gift, got {gift.RejectionReason}.");
        AssertTrue(gift.Snapshot.Temptation.HasTouchedPKeyThisShopVisit, "Runtime shop visit should record touch.");
        AssertEqual(1, gift.Snapshot.Temptation.HeartMarks, "Runtime heart marks after shop gift");
        AssertTrue(gift.Snapshot.Temptation.BossRecoveryRecordTypes.Contains(BossRecoveryRecordType.ShopTouch), "Runtime boss records should include shop touch.");

        // When 离开已触碰的商店
        var leave = runtime.LeaveShop();

        // Then 本次不增加克制回响
        AssertTrue(leave.Accepted, $"Expected accepted runtime shop leave, got {leave.RejectionReason}.");
        AssertEqual(0, leave.Snapshot.Temptation.RestraintEcho, "Runtime restraint echo after touched shop leave");

        // Given 另一场商店未触碰它
        runtime.StartDefaultCombat(seed: 12);
        var untouchedBegin = runtime.BeginShopVisit();
        AssertTrue(untouchedBegin.Accepted, $"Expected accepted runtime untouched shop begin, got {untouchedBegin.RejectionReason}.");

        // When 离店
        var untouchedLeave = runtime.LeaveShop();

        // Then 获得克制回响
        AssertTrue(untouchedLeave.Accepted, $"Expected accepted runtime untouched shop leave, got {untouchedLeave.RejectionReason}.");
        AssertEqual(1, untouchedLeave.Snapshot.Temptation.RestraintEcho, "Runtime restraint echo after untouched shop leave");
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

    public static void AssertThrows<TException>(Action action, string label)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"{label}: expected {typeof(TException).Name}.");
    }
}

internal sealed record CombatSnapshot(
    int PlayerHealth,
    int PlayerBlock,
    int PlayerActionPoints,
    int Heat,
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
            state.Heat,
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
