using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Core.Config;
using EarthcoreEchoes.Game.Combat;
using static TestAssert;

var configTests = new GameplayConfigValidationTests();
configTests.DefaultGameplayConfigFilesAreValid();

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

var progressionTests = new RunProgressionTests();
progressionTests.DefaultProgressionStartsWithInitialDeckAndZeroGold();
progressionTests.GainGoldAddsGoldChangedEvent();
progressionTests.CombatRewardRequiresVictory();
progressionTests.CombatRewardGeneratesGoldAndThreeCandidates();
progressionTests.CombatRewardExcludesInitialDeckCards();
progressionTests.SteadyDescentIsRetiredFromObtainableCardPools();
progressionTests.ClaimRewardAddsCandidateToDeckAndPreventsRepeatClaim();
progressionTests.CombatRewardCannotBeGeneratedTwiceForSameVictory();
progressionTests.InvalidRewardChoiceKeepsDeckUnchanged();
progressionTests.EchoCardsEnterRewardPoolAtTwoRestraintEcho();
progressionTests.ShopVisitGeneratesThreeCardItems();
progressionTests.ShopVisitExcludesInitialDeckCards();
progressionTests.PurchaseShopCardSpendsGoldAddsDeckCardAndPreventsRepeatPurchase();
progressionTests.PurchaseShopCardRejectsInsufficientGoldWithoutChangingState();
progressionTests.UpgradeDeckCardSpendsGoldAndMarksInstance();
progressionTests.UpgradeDeckCardRejectsRepeatedUpgrade();
progressionTests.RemoveDeckCardSpendsGoldAndRemovesInstance();
progressionTests.RemoveDeckCardProtectsMinimumDeckSize();
progressionTests.ShopDarkCardGiftAddsDarkCardToDeck();
progressionTests.DeathRevivalAddsDarkCardToDeck();
progressionTests.AllCatalogCardsExposePlayablePreviewMetadata();
progressionTests.CombatRewardCandidatesExposePreviewMetadata();
progressionTests.CombatRewardOffersDifferentPrimaryArchetypes();

var playCardTests = new CombatPlayCardTests();
playCardTests.IceBladeDamagesEnemySpendsActionPointAndMovesToDiscard();
playCardTests.IceBladeConsumesOneFreezeStack();
playCardTests.IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard();
playCardTests.IceBreathDrawsOneCardWithoutSpendingActionPoint();
playCardTests.IceBreathGainsBlockWhenHeatCannotLower();
playCardTests.WaterFlowDamagesEnemyAndAppliesFreeze();
playCardTests.FrostSlashDoesNotConsumeFreeze();
playCardTests.ShatterIceKeepsBaseDamageWithoutConsumingFreeze();
playCardTests.ColdSurgeRewardsByHeatThreshold();
playCardTests.FrozenBloodLosesHealthAndReturnsActionPoints();
playCardTests.SteadyDescentGrantsHeatTierGold();
playCardTests.RecenterBreathDrawsThreeAndUsesNormalCooling();
playCardTests.LingeringColdEchoDealsActualCombatCoolingAsDamage();
playCardTests.StillnessEchoSkipsNextEnemyActionAndExhausts();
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

var runTests = new RunFlowTests();
runTests.DefaultRunStartsAtLayerOneHeatRockWorm();
runTests.RunCannotContinueBeforeEncounterCompleted();
runTests.CompletedEncounterAdvancesToNextScriptLayer();
runTests.FinaleRouteUsesPKeyTouchHistory();
runTests.StartRunEncounterGeneratesLayerEnemy();
runTests.CombatVictoryMarksRunCombatEncounterCompleted();
runTests.ShopLeaveMarksShopEncounterCompleted();
runTests.CrackedSupplyChestOptionsResolveAndRejectMissingIce();
runTests.TrappedExplorerAndSilentAltarOptionsResolve();
runTests.EnemySpecialBehaviorsResolveInCore();

var finaleTests = new FinaleTests();
finaleTests.EnterFinaleSelectsTrialForUntouchedRun();
finaleTests.EnterFinaleSelectsBossForTouchedRun();
finaleTests.EnterFinaleRejectsNonFinaleEncounter();
finaleTests.RejectingDeathPKeyDecidesDeathEnding();
finaleTests.BossGenerationUsesHeartMarkStrengths();
finaleTests.BossGenerationReadsDeathRevivalAndDarkCards();
finaleTests.BossRebirthRestoresHalfHealthOnce();
finaleTests.BorrowedColdRecoveryClearsBossFreeze();
finaleTests.TrialUsesEscalatingHeatScheduleAndReachesTrueEnding();
finaleTests.TrialEscalatingHeatCanTriggerHeatDeathWithoutCooling();
finaleTests.TouchingItDuringTrialDecidesIncompleteTruthEnding();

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
runtimeTests.RewardRequestsForwardToCoreAndUpdateProgressionSnapshot();
runtimeTests.ShopPurchaseUpgradeAndRemoveRequestsForwardToCore();
runtimeTests.FinaleRequestsForwardToCoreAndExposeTrialSnapshot();
runtimeTests.FinaleRequestsExposeBossSnapshot();
runtimeTests.FinaleBossDamageKeepsSnapshotHealthInSync();

var runFlowRuntimeTests = new RunFlowRuntimeTests();
runFlowRuntimeTests.UntouchedRunCanReachTrueEndingThroughNineLayerFlow();
runFlowRuntimeTests.TouchedRunCanDefeatBossAndReachIncompleteTruthEnding();
runFlowRuntimeTests.StartingNewRunResetsPreviousRunState();
runFlowRuntimeTests.RewardResolutionAutomaticallyContinuesToNextLayer();
runFlowRuntimeTests.EventResolutionAutomaticallyContinuesToNextLayer();
runFlowRuntimeTests.ShopLeaveAutomaticallyContinuesToNextLayer();
runFlowRuntimeTests.ShopPurchaseAutomaticallyLeavesAndContinuesToNextLayer();

var debugTests = new CombatDebugTests();
debugTests.DebugCloneIsIndependentFromOriginalState();
debugTests.DebugStateCommandsMutateThroughRuntimeSnapshot();
debugTests.DebugCheckpointRestoreReturnsToSavedState();
debugTests.DebugRunCommandsReachRewardNextLayerAndFinale();

Console.WriteLine("[CoreTests] Passed.");

internal sealed class GameplayConfigValidationTests
{
    public void DefaultGameplayConfigFilesAreValid()
    {
        // Given F023 已迁移出的默认玩法 JSON
        // When Core 运行配置一致性校验
        var result = GameplayConfigValidator.ValidateDefaultFiles();

        // Then 默认数据文件结构有效，且跨文件引用自洽
        AssertTrue(
            result.IsValid,
            "Default gameplay config should be valid: "
            + string.Join("; ", result.Issues.Select(issue => $"{issue.Source}: {issue.Message}"))
        );
    }
}

internal sealed class CombatInitializationTests
{
    public void StartDefaultCombatCreatesExpectedPlayerState()
    {
        // Given 初始战斗开始
        // When Core 创建战斗状态
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 玩家拥有 60 最大生命值、3 行动点和 10 张初始牌组
        AssertTrue(CombatStarter.IsPlayerDataFileLoaded, "Combat starter should load assets/data/gameplay/player.json.");
        AssertTrue(CombatStarter.IsEnemyDataFileLoaded, "Combat starter should load assets/data/gameplay/enemies.json.");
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
        AssertTrue(CombatHeatRules.IsDataFileLoaded, "Combat heat rules should load assets/data/gameplay/heat.json.");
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
        AssertEqual(8, state.Heat, "Heat after Ice Blade");
        AssertTrue(!state.Piles.Hand.Any(handCard => handCard.InstanceId == card.InstanceId), "Ice Blade should leave hand.");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Blade should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 6), "Missing damage event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -2), "Missing heat change event.");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.PendingHeatChange), "Ice Blade should not emit pending heat event after F013 hookup.");
    }

    public void IceBladeConsumesOneFreezeStack()
    {
        // Given 冰刃目标已有冻结
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 10;
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBlade);
        state.MutableEnemies[0] = state.Enemies[0] with { FreezeStacks = 2 };
        var enemyHealth = state.Enemies[0].Health;

        // When 打出冰刃
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, state.Enemies[0].Id));

        // Then 冰刃对冻结目标造成基础伤害，并消耗 1 层冻结
        AssertTrue(result.Accepted, $"Expected accepted frozen Ice Blade, got {result.RejectionReason}.");
        AssertEqual(enemyHealth - 6, state.Enemies[0].Health, "Enemy health after frozen Ice Blade");
        AssertEqual(1, state.Enemies[0].FreezeStacks, "Ice Blade should consume one freeze stack.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 6), "Missing frozen Ice Blade damage event.");
    }

    public void IceShieldGrantsBlockSpendsActionPointAndMovesToDiscard()
    {
        // Given 玩家手中有冰盾且行动点足够
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 3;
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceShield);

        // When 打出冰盾
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 玩家护盾增加 6，行动点减少 1
        AssertTrue(result.Accepted, $"Expected accepted command, got {result.RejectionReason}.");
        AssertEqual(2, state.Player.ActionPoints, "Action points after Ice Shield");
        AssertEqual(6, state.Player.Block, "Player block after Ice Shield");
        AssertEqual(1, state.Heat, "Heat after Ice Shield");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Shield should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockGained && combatEvent.Amount == 6), "Missing block event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -2), "Missing heat change event.");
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
        AssertEqual(2, state.Heat, "Heat after Ice Breath");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Ice Breath should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 1), "Missing draw event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == -6), "Missing heat change event.");
        AssertTrue(result.Events.All(combatEvent => combatEvent.Type != CombatEventType.PendingHeatChange), "Ice Breath should not emit pending heat event after F013 hookup.");
    }

    public void IceBreathGainsBlockWhenHeatCannotLower()
    {
        // Given 玩家低热时手中有冰之呼吸
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 0;
        var card = TestCombatHelpers.EnsureCardInHand(state, CardIds.IceBreath);

        // When 打出冰之呼吸
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 仍然抽牌，并因没有实际降热而获得 4 护盾
        AssertTrue(result.Accepted, $"Expected accepted low-heat Ice Breath, got {result.RejectionReason}.");
        AssertEqual(0, state.Heat, "Heat after low-heat Ice Breath");
        AssertEqual(4, state.Player.Block, "Ice Breath low-heat block");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.HeatChanged && combatEvent.Amount == 0), "Missing clamped Ice Breath heat event.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.BlockGained && combatEvent.Amount == 4), "Missing Ice Breath low-heat block event.");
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

    public void FrostSlashDoesNotConsumeFreeze()
    {
        // Given 冻结目标面前有一张奖励池攻击牌
        var state = CombatStarter.StartDefault(seed: 12);
        var card = new CardInstance("test_frost_slash", CardIds.FrostSlash);
        state.Piles.MutableHand.Add(card);
        state.MutableEnemies[0] = state.Enemies[0] with { FreezeStacks = 1 };
        var enemyId = state.Enemies[0].Id;
        var enemyHealth = state.Enemies[0].Health;

        // When 打出霜斩
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));

        // Then Core 结算基础伤害，并保留冻结层数
        AssertTrue(result.Accepted, $"Expected accepted Frost Slash, got {result.RejectionReason}.");
        AssertEqual(enemyHealth - 14, state.Enemies[0].Health, "Enemy health after frozen Frost Slash");
        AssertEqual(1, state.Enemies[0].FreezeStacks, "Frost Slash should not consume freeze.");
        AssertEqual(1, state.Player.ActionPoints, "Action points after Frost Slash");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Frost Slash should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 14), "Missing frozen Frost Slash damage event.");
    }

    public void ShatterIceKeepsBaseDamageWithoutConsumingFreeze()
    {
        // Given 冻结目标面前有碎冰
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 10;
        var card = new CardInstance("test_shatter_ice", CardIds.ShatterIce);
        state.Piles.MutableHand.Add(card);
        state.MutableEnemies[0] = state.Enemies[0] with { FreezeStacks = 1 };
        var enemyHealth = state.Enemies[0].Health;

        // When 打出碎冰
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 碎冰对冻结目标造成基础伤害，且不消耗冻结
        AssertTrue(result.Accepted, $"Expected accepted Shatter Ice, got {result.RejectionReason}.");
        AssertEqual(enemyHealth - 8, state.Enemies[0].Health, "Enemy health after frozen Shatter Ice");
        AssertEqual(1, state.Enemies[0].FreezeStacks, "Shatter Ice should not consume freeze.");
        AssertEqual(6, state.Heat, "Heat after Shatter Ice");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 8), "Missing frozen Shatter Ice damage event.");
    }

    public void ColdSurgeRewardsByHeatThreshold()
    {
        // Given 热值 50+ 时手中有寒潮
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 55;
        var card = new CardInstance("test_cold_surge", CardIds.ColdSurge);
        state.Piles.MutableHand.Add(card);
        var handCount = state.Piles.Hand.Count;
        var drawPileCount = state.Piles.DrawPile.Count;

        // When 打出寒潮
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 降低 25 热，同时抽 2 并返还 2 行动点
        AssertTrue(result.Accepted, $"Expected accepted Cold Surge, got {result.RejectionReason}.");
        AssertEqual(30, state.Heat, "Heat after Cold Surge");
        AssertEqual(3, state.Player.ActionPoints, "Cold Surge should refund 2 AP at 50+ heat");
        AssertEqual(handCount + 1, state.Piles.Hand.Count, "Hand count after Cold Surge");
        AssertEqual(drawPileCount - 2, state.Piles.DrawPile.Count, "Draw pile after Cold Surge");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 2), "Missing Cold Surge draw event.");
    }

    public void FrozenBloodLosesHealthAndReturnsActionPoints()
    {
        // Given 手中有冻血
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 50;
        var card = new CardInstance("test_frozen_blood", CardIds.FrozenBlood);
        state.Piles.MutableHand.Add(card);

        // When 打出冻血
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 降低 18 热，失去 4 生命，并返还 2 AP
        AssertTrue(result.Accepted, $"Expected accepted Frozen Blood, got {result.RejectionReason}.");
        AssertEqual(32, state.Heat, "Heat after Frozen Blood");
        AssertEqual(56, state.Player.Health, "Health after Frozen Blood");
        AssertEqual(4, state.Player.ActionPoints, "Frozen Blood should refund 2 AP after spending 1");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.PlayerDamaged && combatEvent.Amount == 4), "Missing Frozen Blood health loss event.");
    }

    public void SteadyDescentGrantsHeatTierGold()
    {
        // Given 热值 80+ 时手中有稳步下潜
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 85;
        var card = new CardInstance("test_steady_descent", CardIds.SteadyDescent);
        state.Piles.MutableHand.Add(card);

        // When 打出稳步下潜
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 按出牌前热值获得阶梯金币，并按 1 费普通降热
        AssertTrue(result.Accepted, $"Expected accepted Steady Descent, got {result.RejectionReason}.");
        AssertEqual(83, state.Heat, "Heat after Steady Descent");
        AssertEqual(10, state.Progression.Gold, "Steady Descent gold at 80+ heat");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.GoldChanged && combatEvent.Amount == 10), "Missing Steady Descent gold event.");
    }

    public void RecenterBreathDrawsThreeAndUsesNormalCooling()
    {
        // Given 手中有重整呼吸
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 10;
        var card = new CardInstance("test_recenter_breath", CardIds.RecenterBreath);
        state.Piles.MutableHand.Add(card);
        var handCount = state.Piles.Hand.Count;
        var drawPileCount = state.Piles.DrawPile.Count;

        // When 打出重整呼吸
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId));

        // Then 抽 3，并按 1 费普通降热，不再保留下一张降热加成
        AssertTrue(result.Accepted, $"Expected accepted Recenter Breath, got {result.RejectionReason}.");
        AssertEqual(8, state.Heat, "Heat after Recenter Breath");
        AssertEqual(handCount + 2, state.Piles.Hand.Count, "Hand count after Recenter Breath");
        AssertEqual(drawPileCount - 3, state.Piles.DrawPile.Count, "Draw pile after Recenter Breath");
        AssertEqual(0, state.PendingCoolingBonus, "Recenter Breath should not keep pending cooling bonus.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardDrawn && combatEvent.Amount == 3), "Missing Recenter Breath draw event.");
    }

    public void LingeringColdEchoDealsActualCombatCoolingAsDamage()
    {
        // Given 本场战斗中热值被实际降低过，且低热夹取只统计实际降低值
        var state = CombatStarter.StartDefault(seed: 12);
        state.Heat = 12;
        var cooling = CombatResolver.ChangeHeat(state, amount: -20, sourceId: "test_cooling");
        AssertTrue(cooling.Accepted, $"Expected accepted cooling, got {cooling.RejectionReason}.");

        var card = new CardInstance("test_lingering_cold_echo", CardIds.LingeringColdEcho);
        state.Piles.MutableHand.Add(card);
        var enemyId = state.Enemies[0].Id;
        var enemyHealth = state.Enemies[0].Health;

        // When 打出余寒回响
        var result = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));

        // Then 它按本场实际降热 12 点造成等量伤害
        AssertTrue(result.Accepted, $"Expected accepted Lingering Cold Echo, got {result.RejectionReason}.");
        AssertEqual(enemyHealth - 12, state.Enemies[0].Health, "Enemy health after Lingering Cold Echo");
        AssertTrue(state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Lingering Cold Echo should enter discard pile.");
        AssertTrue(result.Events.Any(combatEvent => combatEvent.Type == CombatEventType.DamageDealt && combatEvent.Amount == 12), "Missing Lingering Cold Echo damage event.");
    }

    public void StillnessEchoSkipsNextEnemyActionAndExhausts()
    {
        // Given 手中有静滞回响
        var state = CombatStarter.StartDefault(seed: 12);
        var card = new CardInstance("test_stillness_echo", CardIds.StillnessEcho);
        state.Piles.MutableHand.Add(card);
        var enemyId = state.Enemies[0].Id;
        var playerHealth = state.Player.Health;

        // When 打出静滞回响并结束回合
        var play = CombatResolver.PlayCard(state, new PlayCardCommand(card.InstanceId, enemyId));
        var endTurn = CombatResolver.EndPlayerTurn(state);

        // Then 该牌本场战斗内消耗，目标下一次行动被完整跳过
        AssertTrue(play.Accepted, $"Expected accepted Stillness Echo, got {play.RejectionReason}.");
        AssertTrue(endTurn.Accepted, $"Expected accepted turn end after Stillness Echo, got {endTurn.RejectionReason}.");
        AssertTrue(!state.Piles.Hand.Any(handCard => handCard.InstanceId == card.InstanceId), "Stillness Echo should leave hand.");
        AssertTrue(!state.Piles.DiscardPile.Any(discarded => discarded.InstanceId == card.InstanceId), "Stillness Echo should not enter discard pile.");
        AssertTrue(play.Events.Any(combatEvent => combatEvent.Type == CombatEventType.CardExhausted), "Missing Stillness Echo exhaust event.");
        AssertEqual(playerHealth, state.Player.Health, "Player health after skipped enemy action");
        AssertEqual(0, state.Enemies[0].FrozenTurnSkips, "Frozen turn skip should be consumed.");
        AssertTrue(endTurn.Events.Any(combatEvent => combatEvent.Type == CombatEventType.EnemyActionDelayed && combatEvent.TargetId == "frozen_turn"), "Missing frozen turn skip event.");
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
        AssertEqual(53, state.Heat, "Heat after turn start heat increase");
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

internal sealed class RunProgressionTests
{
    public void DefaultProgressionStartsWithInitialDeckAndZeroGold()
    {
        // Given 新局或默认验证状态
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 金币为首版默认值，长期牌组包含初始牌组卡牌实例
        AssertEqual(0, state.Progression.Gold, "Initial gold");
        AssertEqual(10, state.Progression.Deck.Count, "Initial run deck count");
        AssertEqual(4, state.Progression.Deck.Count(card => card.CardId == CardIds.IceBlade), "Initial run deck ice blade count");
        AssertTrue(state.Progression.Deck.Select(card => card.InstanceId).Distinct().Count() == state.Progression.Deck.Count, "Deck instance ids should be unique.");
    }

    public void GainGoldAddsGoldChangedEvent()
    {
        // Given 玩家金币为 0
        var state = CombatStarter.StartDefault(seed: 12);

        // When Core 结算获得金币
        var result = CombatResolver.GainGold(state, 25, "test_gold");

        // Then 金币增加并产出金币变化事件
        AssertTrue(result.Accepted, $"Expected accepted gold gain, got {result.RejectionReason}.");
        AssertEqual(25, state.Progression.Gold, "Gold after gain");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.GoldChanged && item.Amount == 25), "Missing gold changed event.");
    }

    public void CombatRewardRequiresVictory()
    {
        // Given 战斗尚未胜利
        var state = CombatStarter.StartDefault(seed: 12);

        // When 请求生成战斗奖励
        var result = CombatResolver.GenerateCombatReward(state, seed: 0);

        // Then Core 拒绝请求，金币和奖励状态不变
        AssertTrue(!result.Accepted, "Expected reward generation to be rejected before victory.");
        AssertEqual(CombatRejectionReason.NotCombatVictory, result.RejectionReason, "Reward before victory rejection");
        AssertEqual(0, state.Progression.Gold, "Gold after rejected reward");
        AssertTrue(!state.Progression.Reward.IsAvailable, "Reward should not become available before victory.");
    }

    public void CombatRewardGeneratesGoldAndThreeCandidates()
    {
        // Given 战斗胜利
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);

        // When Core 生成奖励
        var result = CombatResolver.GenerateCombatReward(state, seed: 0);

        // Then 玩家获得金币并看到 3 张奖励候选
        AssertTrue(RunProgressionRules.IsDataFileLoaded, "Run progression rules should load assets/data/gameplay/progression.json.");
        AssertTrue(result.Accepted, $"Expected accepted reward generation, got {result.RejectionReason}.");
        AssertEqual(RunProgressionRules.NormalCombatGoldReward, state.Progression.Gold, "Gold after reward");
        AssertTrue(state.Progression.Reward.IsAvailable, "Reward should be available.");
        AssertTrue(!state.Progression.Reward.IsClaimed, "Reward should start unclaimed.");
        AssertEqual(3, state.Progression.Reward.Candidates.Count, "Reward candidate count");
        AssertTrue(state.Progression.Reward.Candidates.All(item => CardCatalog.Get(item.CardId).Kind == CardKind.Normal), "Reward should start with normal cards.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.CombatRewardGenerated && item.Amount == 3), "Missing reward generated event.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.GoldChanged && item.Amount == RunProgressionRules.NormalCombatGoldReward), "Missing reward gold event.");
    }

    public void CombatRewardExcludesInitialDeckCards()
    {
        // Given 战斗胜利且玩家拥有默认初始牌组
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);
        var initialCardIds = state.Progression.Deck
            .Select(card => card.CardId)
            .Distinct()
            .ToHashSet();

        // When Core 生成战斗后的卡牌奖励
        var result = CombatResolver.GenerateCombatReward(state, seed: 0);

        // Then 奖励三选一不包含开局基础牌
        AssertTrue(result.Accepted, $"Expected accepted reward generation, got {result.RejectionReason}.");
        AssertEqual(3, state.Progression.Reward.Candidates.Count, "Reward candidate count");
        AssertTrue(
            state.Progression.Reward.Candidates.All(item => !initialCardIds.Contains(item.CardId)),
            "Reward should not offer initial deck cards."
        );
    }

    public void SteadyDescentIsRetiredFromObtainableCardPools()
    {
        // Given 稳步下潜仍保留卡牌定义和战斗效果实现
        var definition = CardCatalog.Get(CardIds.SteadyDescent);

        // Then 普通成长入口不再从奖励或商店卡池给出这张牌
        AssertEqual(CardIds.SteadyDescent, definition.Id, "Steady Descent definition should remain available.");
        AssertTrue(!CardCatalog.NormalCardIds.Contains(CardIds.SteadyDescent), "Normal card pool should not include Steady Descent.");
        AssertTrue(!CardCatalog.RewardNormalCardIds.Contains(CardIds.SteadyDescent), "Reward card pool should not include Steady Descent.");
        AssertTrue(!CardCatalog.ShopNormalCardIds.Contains(CardIds.SteadyDescent), "Shop card pool should not include Steady Descent.");
    }

    public void ClaimRewardAddsCandidateToDeckAndPreventsRepeatClaim()
    {
        // Given 已生成奖励候选
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);
        var reward = CombatResolver.GenerateCombatReward(state, seed: 0);
        AssertTrue(reward.Accepted, $"Expected accepted reward generation, got {reward.RejectionReason}.");
        var candidate = state.Progression.Reward.Candidates[0];
        var previousDeckCount = state.Progression.Deck.Count;

        // When 选择奖励候选之一
        var result = CombatResolver.ClaimCombatReward(state, candidate.CandidateId);

        // Then 该卡加入长期牌组，奖励不能重复领取
        AssertTrue(result.Accepted, $"Expected accepted reward claim, got {result.RejectionReason}.");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after reward claim");
        AssertTrue(state.Progression.Deck.Any(card => card.CardId == candidate.CardId), "Reward card should be in deck.");
        AssertTrue(state.Progression.Reward.IsClaimed, "Reward should be claimed.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.DeckCardAdded), "Missing deck card added event.");

        var repeat = CombatResolver.ClaimCombatReward(state, candidate.CandidateId);
        AssertTrue(!repeat.Accepted, "Expected repeat reward claim to be rejected.");
        AssertEqual(CombatRejectionReason.RewardAlreadyClaimed, repeat.RejectionReason, "Repeat reward claim rejection");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after repeat reward claim");
    }

    public void InvalidRewardChoiceKeepsDeckUnchanged()
    {
        // Given 已生成奖励候选
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);
        var reward = CombatResolver.GenerateCombatReward(state, seed: 0);
        AssertTrue(reward.Accepted, $"Expected accepted reward generation, got {reward.RejectionReason}.");
        var previousDeckCount = state.Progression.Deck.Count;

        // When 选择不在候选中的卡牌
        var result = CombatResolver.ClaimCombatReward(state, "missing_candidate");

        // Then Core 拒绝请求，牌组不变
        AssertTrue(!result.Accepted, "Expected invalid reward claim to be rejected.");
        AssertEqual(CombatRejectionReason.InvalidRewardChoice, result.RejectionReason, "Invalid reward choice rejection");
        AssertEqual(previousDeckCount, state.Progression.Deck.Count, "Deck count after invalid reward claim");
        AssertTrue(!state.Progression.Reward.IsClaimed, "Invalid choice should not claim reward.");
    }

    public void CombatRewardCannotBeGeneratedTwiceForSameVictory()
    {
        // Given 同一场战斗胜利已经生成并领取过奖励
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);
        var reward = CombatResolver.GenerateCombatReward(state, seed: 0);
        AssertTrue(reward.Accepted, $"Expected accepted reward generation, got {reward.RejectionReason}.");
        var claim = CombatResolver.ClaimCombatReward(state, state.Progression.Reward.Candidates[0].CandidateId);
        AssertTrue(claim.Accepted, $"Expected accepted reward claim, got {claim.RejectionReason}.");
        var goldAfterClaim = state.Progression.Gold;

        // When 再次请求生成奖励
        var repeat = CombatResolver.GenerateCombatReward(state, seed: 1);

        // Then Core 拒绝请求，避免重复刷金币和候选
        AssertTrue(!repeat.Accepted, "Expected repeated reward generation to be rejected.");
        AssertEqual(CombatRejectionReason.RewardAlreadyAvailable, repeat.RejectionReason, "Repeated reward generation rejection");
        AssertEqual(goldAfterClaim, state.Progression.Gold, "Gold after repeated reward generation");
    }

    public void EchoCardsEnterRewardPoolAtTwoRestraintEcho()
    {
        // Given 克制回响达到 2
        var state = CombatStarter.StartDefault(seed: 12);
        state.Temptation.RestraintEcho = 2;
        TestCombatHelpers.MarkVictory(state);

        // When 生成后续奖励候选
        var result = CombatResolver.GenerateCombatReward(state, seed: CardCatalog.RewardNormalCardIds.Count);

        // Then 回响卡牌可以进入候选池
        AssertTrue(result.Accepted, $"Expected accepted echo reward generation, got {result.RejectionReason}.");
        AssertTrue(state.Progression.Reward.Candidates.Any(item => CardCatalog.Get(item.CardId).Kind == CardKind.Echo), "Reward candidates should include echo cards after restraint unlock.");
    }

    public void ShopVisitGeneratesThreeCardItems()
    {
        // Given 玩家开始一次商店访问
        var state = CombatStarter.StartDefault(seed: 12);

        // When Core 打开商店
        var result = CombatResolver.BeginShopVisit(state);

        // Then 可读取 3 张普通卡商品、价格和购买状态
        AssertTrue(result.Accepted, $"Expected accepted shop begin, got {result.RejectionReason}.");
        AssertTrue(state.Progression.Shop.IsActive, "Shop should be active.");
        AssertEqual(3, state.Progression.Shop.Items.Count, "Shop item count");
        AssertTrue(state.Progression.Shop.Items.All(item => item.Price == RunProgressionRules.NormalCardPrice), "Shop normal card price");
        AssertTrue(state.Progression.Shop.Items.All(item => CardCatalog.Get(item.CardId).Kind == CardKind.Normal), "Shop should stock normal cards.");
        AssertTrue(state.Progression.Shop.Items.All(item => !item.IsPurchased), "Shop items should start unsold.");
    }

    public void ShopVisitExcludesInitialDeckCards()
    {
        // Given 玩家开始一次商店访问
        var state = CombatStarter.StartDefault(seed: 12);
        var initialCardIds = state.Progression.Deck
            .Select(card => card.CardId)
            .Distinct()
            .ToHashSet();

        // When Core 生成商店售卖卡牌
        var result = CombatResolver.BeginShopVisit(state);

        // Then 商店只售卖开局牌以外的普通卡，避免玩家花钱买到基础牌
        AssertTrue(result.Accepted, $"Expected accepted shop begin, got {result.RejectionReason}.");
        AssertEqual(3, state.Progression.Shop.Items.Count, "Shop item count");
        AssertTrue(
            state.Progression.Shop.Items.All(item => !initialCardIds.Contains(item.CardId)),
            "Shop should not stock initial deck cards."
        );
    }

    public void PurchaseShopCardSpendsGoldAddsDeckCardAndPreventsRepeatPurchase()
    {
        // Given 玩家金币足够且商店有普通卡商品
        var state = CombatStarter.StartDefault(seed: 12);
        var gold = CombatResolver.GainGold(state, RunProgressionRules.NormalCardPrice, "test_gold");
        AssertTrue(gold.Accepted, $"Expected accepted gold gain, got {gold.RejectionReason}.");
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop begin, got {begin.RejectionReason}.");
        var item = state.Progression.Shop.Items[0];
        var previousDeckCount = state.Progression.Deck.Count;

        // When 购买商店普通卡
        var result = CombatResolver.PurchaseShopCard(state, item.ItemId);

        // Then 金币减少，卡牌加入长期牌组，商品不可重复购买
        AssertTrue(result.Accepted, $"Expected accepted shop purchase, got {result.RejectionReason}.");
        AssertEqual(0, state.Progression.Gold, "Gold after shop purchase");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after shop purchase");
        AssertTrue(state.Progression.Deck.Any(card => card.CardId == item.CardId), "Purchased card should be in deck.");
        AssertTrue(state.Progression.Shop.Items[0].IsPurchased, "Shop item should be marked purchased.");

        var repeat = CombatResolver.PurchaseShopCard(state, item.ItemId);
        AssertTrue(!repeat.Accepted, "Expected repeat purchase to be rejected.");
        AssertEqual(CombatRejectionReason.ShopItemAlreadyPurchased, repeat.RejectionReason, "Repeat purchase rejection");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after repeat purchase");
    }

    public void PurchaseShopCardRejectsInsufficientGoldWithoutChangingState()
    {
        // Given 玩家金币不足且商店有普通卡商品
        var state = CombatStarter.StartDefault(seed: 12);
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop begin, got {begin.RejectionReason}.");
        var item = state.Progression.Shop.Items[0];
        var previousDeckCount = state.Progression.Deck.Count;

        // When 购买商店普通卡
        var result = CombatResolver.PurchaseShopCard(state, item.ItemId);

        // Then Core 拒绝请求，金币、牌组和商品状态不变
        AssertTrue(!result.Accepted, "Expected insufficient gold purchase to be rejected.");
        AssertEqual(CombatRejectionReason.NotEnoughGold, result.RejectionReason, "Insufficient gold purchase rejection");
        AssertEqual(0, state.Progression.Gold, "Gold after rejected purchase");
        AssertEqual(previousDeckCount, state.Progression.Deck.Count, "Deck count after rejected purchase");
        AssertTrue(!state.Progression.Shop.Items[0].IsPurchased, "Shop item should remain unsold.");
    }

    public void UpgradeDeckCardSpendsGoldAndMarksInstance()
    {
        // Given 玩家金币足够且目标卡未升级
        var state = CombatStarter.StartDefault(seed: 12);
        CombatResolver.GainGold(state, RunProgressionRules.UpgradePrice, "test_gold");
        CombatResolver.BeginShopVisit(state);
        var target = state.Progression.Deck[0];

        // When 升级目标卡牌
        var result = CombatResolver.UpgradeDeckCardInShop(state, target.InstanceId);

        // Then 金币减少，目标实例标记为已升级
        AssertTrue(result.Accepted, $"Expected accepted upgrade, got {result.RejectionReason}.");
        AssertEqual(0, state.Progression.Gold, "Gold after upgrade");
        var upgraded = state.Progression.FindDeckCard(target.InstanceId);
        AssertTrue(upgraded is not null && upgraded.IsUpgraded, "Target card should be upgraded.");
        AssertTrue(state.Progression.Shop.UpgradeUsed, "Shop upgrade should be marked used.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.DeckCardUpgraded), "Missing deck card upgraded event.");
    }

    public void UpgradeDeckCardRejectsRepeatedUpgrade()
    {
        // Given 目标卡已升级
        var state = CombatStarter.StartDefault(seed: 12);
        CombatResolver.GainGold(state, RunProgressionRules.UpgradePrice * 2, "test_gold");
        CombatResolver.BeginShopVisit(state);
        var target = state.Progression.Deck[0];
        var first = CombatResolver.UpgradeDeckCardInShop(state, target.InstanceId);
        AssertTrue(first.Accepted, $"Expected accepted first upgrade, got {first.RejectionReason}.");

        // When 再次升级
        var result = CombatResolver.UpgradeDeckCardInShop(state, target.InstanceId);

        // Then Core 拒绝请求，金币和牌组不变
        AssertTrue(!result.Accepted, "Expected repeat upgrade to be rejected.");
        AssertEqual(CombatRejectionReason.ShopUpgradeAlreadyUsed, result.RejectionReason, "Repeat upgrade rejection");
        AssertEqual(RunProgressionRules.UpgradePrice, state.Progression.Gold, "Gold after rejected repeat upgrade");
    }

    public void RemoveDeckCardSpendsGoldAndRemovesInstance()
    {
        // Given 玩家金币足够且牌组张数安全
        var state = CombatStarter.StartDefault(seed: 12);
        CombatResolver.GainGold(state, RunProgressionRules.RemovePrice, "test_gold");
        CombatResolver.BeginShopVisit(state);
        var target = state.Progression.Deck[0];
        var previousDeckCount = state.Progression.Deck.Count;

        // When 删除目标卡牌
        var result = CombatResolver.RemoveDeckCardInShop(state, target.InstanceId);

        // Then 金币减少，目标实例从长期牌组移除
        AssertTrue(result.Accepted, $"Expected accepted remove, got {result.RejectionReason}.");
        AssertEqual(0, state.Progression.Gold, "Gold after remove");
        AssertEqual(previousDeckCount - 1, state.Progression.Deck.Count, "Deck count after remove");
        AssertTrue(state.Progression.FindDeckCard(target.InstanceId) is null, "Removed card should be gone.");
        AssertTrue(state.Progression.Shop.RemoveUsed, "Shop remove should be marked used.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.DeckCardRemoved), "Missing deck card removed event.");
    }

    public void RemoveDeckCardProtectsMinimumDeckSize()
    {
        // Given 删除后会低于最小牌组张数
        var state = CombatStarter.StartDefault(seed: 12);
        while (state.Progression.Deck.Count > RunProgressionRules.MinimumDeckSize)
        {
            var card = state.Progression.Deck[0];
            state.Progression.TryRemoveCard(card.InstanceId, out _);
        }

        CombatResolver.GainGold(state, RunProgressionRules.RemovePrice, "test_gold");
        CombatResolver.BeginShopVisit(state);
        var target = state.Progression.Deck[0];

        // When 请求删除
        var result = CombatResolver.RemoveDeckCardInShop(state, target.InstanceId);

        // Then Core 拒绝请求
        AssertTrue(!result.Accepted, "Expected minimum deck remove to be rejected.");
        AssertEqual(CombatRejectionReason.DeckMinimumReached, result.RejectionReason, "Minimum deck remove rejection");
        AssertEqual(RunProgressionRules.MinimumDeckSize, state.Progression.Deck.Count, "Deck count after rejected minimum remove");
    }

    public void ShopDarkCardGiftAddsDarkCardToDeck()
    {
        // Given 玩家在商店选择暗黑卡馈赠
        var state = CombatStarter.StartDefault(seed: 12);
        var begin = CombatResolver.BeginShopVisit(state);
        AssertTrue(begin.Accepted, $"Expected accepted shop begin, got {begin.RejectionReason}.");
        var previousDeckCount = state.Progression.Deck.Count;

        // When Core 结算
        var result = CombatResolver.TouchPKeyInShop(state, ShopPKeyGift.DarkCard);

        // Then 地心印记 +1，长期牌组增加 1 张暗黑卡，并记录 Boss 回收
        AssertTrue(result.Accepted, $"Expected accepted dark shop gift, got {result.RejectionReason}.");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after dark shop gift");
        AssertTrue(CardCatalog.Get(state.Progression.Deck[^1].CardId).Kind == CardKind.Dark, "Dark shop gift should add dark card.");
        AssertEqual(1, state.Temptation.HeartMarks, "Heart marks after dark shop gift");
        AssertTrue(state.Temptation.BossRecoveryRecords.Any(record => record.Type == BossRecoveryRecordType.DarkCardGift), "Dark shop gift should record boss recovery.");
    }

    public void DeathRevivalAddsDarkCardToDeck()
    {
        // Given 玩家进入死亡入口
        var state = CombatStarter.StartDefault(seed: 12);
        state.Player = state.Player with { Health = 0 };
        var defeat = CombatResolver.RefreshOutcome(state);
        AssertTrue(defeat.Accepted, $"Expected accepted defeat refresh, got {defeat.RejectionReason}.");
        var previousDeckCount = state.Progression.Deck.Count;

        // When 死亡时触碰它
        var result = CombatResolver.ReviveFromDeathWithPKey(state);

        // Then 暗黑卡进入长期牌组
        AssertTrue(result.Accepted, $"Expected accepted death revival, got {result.RejectionReason}.");
        AssertEqual(previousDeckCount + 1, state.Progression.Deck.Count, "Deck count after death dark gift");
        AssertTrue(CardCatalog.Get(state.Progression.Deck[^1].CardId).Kind == CardKind.Dark, "Death revival should add dark card.");
    }

    public void AllCatalogCardsExposePlayablePreviewMetadata()
    {
        // Given 卡牌目录会进入奖励、商店或特殊馈赠池
        var definitions = CardCatalog.All.Values.ToList();

        // Then 每张可获得卡都必须能预览、能归入构筑方向，并拥有可执行战斗效果
        AssertTrue(CardCatalog.IsDataFileLoaded, "Card catalog should load assets/data/gameplay/cards.json.");
        AssertTrue(definitions.Count >= CardCatalog.NormalCardIds.Count, "Card catalog should include reward pool cards.");
        AssertTrue(definitions.All(card => card.IsCombatEffectImplemented), "All obtainable catalog cards should be playable in combat.");
        AssertTrue(definitions.All(card => !string.IsNullOrWhiteSpace(card.DescriptionKey)), "All catalog cards should expose a description key.");
        AssertTrue(definitions.All(card => card.Archetypes is { Count: > 0 }), "All catalog cards should expose at least one archetype.");
    }

    public void CombatRewardCandidatesExposePreviewMetadata()
    {
        // Given 战斗胜利后生成奖励
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);

        // When Core 生成三选一候选
        var result = CombatResolver.GenerateCombatReward(state, seed: 0);

        // Then 每张候选都能被 Runtime / HUD 展示完整卡牌预览
        AssertTrue(result.Accepted, $"Expected accepted reward generation, got {result.RejectionReason}.");
        AssertEqual(3, state.Progression.Reward.Candidates.Count, "Reward candidate count");
        foreach (var candidate in state.Progression.Reward.Candidates)
        {
            var definition = CardCatalog.Get(candidate.CardId);
            AssertTrue(definition.IsCombatEffectImplemented, $"Reward card should be playable: {candidate.CardId}.");
            AssertTrue(!string.IsNullOrWhiteSpace(definition.DescriptionKey), $"Reward card should expose description: {candidate.CardId}.");
            AssertTrue(definition.Archetypes.Count > 0, $"Reward card should expose archetypes: {candidate.CardId}.");
            AssertTrue(definition.Cost >= 0, $"Reward card should expose non-negative cost: {candidate.CardId}.");
        }
    }

    public void CombatRewardOffersDifferentPrimaryArchetypes()
    {
        // Given 普通奖励池包含攻击、防御、冻结、降热等不同构筑方向
        var state = CombatStarter.StartDefault(seed: 12);
        TestCombatHelpers.MarkVictory(state);

        // When 生成三选一奖励
        var result = CombatResolver.GenerateCombatReward(state, seed: 0);

        // Then 第一版奖励尽量避免三张同质卡，减少每局“都一样”的感觉
        AssertTrue(result.Accepted, $"Expected accepted reward generation, got {result.RejectionReason}.");
        var primaryArchetypes = state.Progression.Reward.Candidates
            .Select(candidate => CardCatalog.Get(candidate.CardId).Archetypes[0])
            .ToList();
        AssertEqual(3, primaryArchetypes.Distinct().Count(), "Reward primary archetype diversity");
    }
}

internal static class TestCombatHelpers
{
    public static void MarkVictory(CombatState state)
    {
        state.MutableEnemies[0] = state.Enemies[0] with { Health = 0 };
        var result = CombatResolver.RefreshOutcome(state);
        AssertTrue(result.Accepted, $"Expected accepted victory refresh, got {result.RejectionReason}.");
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Marked victory outcome");
    }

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

internal sealed class RunFlowTests
{
    public void DefaultRunStartsAtLayerOneHeatRockWorm()
    {
        // Given 新局开始
        var state = CombatStarter.StartDefault(seed: 12);

        // Then 当前层为浅层矿洞第 1 层热岩虫战斗
        AssertTrue(RunState.IsRunScriptDataFileLoaded, "Run state should load assets/data/gameplay/run_script.json.");
        AssertEqual(1, state.Run.CurrentLayer, "Initial run layer");
        AssertEqual(RunRegion.ShallowMine, state.Run.CurrentEncounter.Region, "Initial run region");
        AssertEqual(RunEncounterType.NormalCombat, state.Run.CurrentEncounter.Type, "Initial encounter type");
        AssertEqual(EnemyIds.HeatRockWorm, state.Run.CurrentEncounter.EnemyId, "Initial encounter enemy");
        AssertTrue(!state.Run.IsCurrentEncounterCompleted, "Initial encounter should be incomplete.");
    }

    public void RunCannotContinueBeforeEncounterCompleted()
    {
        // Given 当前遭遇未完成
        var state = CombatStarter.StartDefault(seed: 12);

        // When 请求继续下潜
        var result = CombatResolver.ContinueRun(state);

        // Then Core 拒绝，层数不变
        AssertTrue(!result.Accepted, "Expected continue to be rejected before encounter completion.");
        AssertEqual(CombatRejectionReason.RunEncounterNotCompleted, result.RejectionReason, "Continue rejection reason");
        AssertEqual(1, state.Run.CurrentLayer, "Layer after rejected continue");
    }

    public void CompletedEncounterAdvancesToNextScriptLayer()
    {
        // Given 当前遭遇已完成
        var state = CombatStarter.StartDefault(seed: 12);
        var complete = CombatResolver.CompleteCurrentRunEncounter(state);
        AssertTrue(complete.Accepted, $"Expected completion, got {complete.RejectionReason}.");

        // When 请求继续下潜
        var result = CombatResolver.ContinueRun(state);

        // Then 层数递增，并进入固定表第 2 层矿洞蝠
        AssertTrue(result.Accepted, $"Expected continue, got {result.RejectionReason}.");
        AssertEqual(2, state.Run.CurrentLayer, "Layer after continue");
        AssertEqual(EnemyIds.CaveBat, state.Run.CurrentEncounter.EnemyId, "Layer 2 enemy");
        AssertEqual(CombatHeatRules.HeatOnDepthEnter, state.Heat, "Depth heat after continue");
    }

    public void FinaleRouteUsesPKeyTouchHistory()
    {
        // Given 从未触碰它并抵达第 9 层
        var trialState = AdvanceToFinale(CombatStarter.StartDefault(seed: 12));

        // When 判断终局路线
        var trial = CombatResolver.DecideFinaleRoute(trialState);

        // Then 进入试炼
        AssertTrue(trial.Accepted, $"Expected trial route, got {trial.RejectionReason}.");
        AssertEqual(RunFinaleRoute.Trial, trialState.Run.FinaleRoute, "Untouched finale route");

        // Given 曾触碰它并抵达第 9 层
        var bossState = CombatStarter.StartDefault(seed: 12);
        bossState.Temptation.PKeyFirstCombatConfirmSeen = true;
        var touch = CombatResolver.RequestCombatPKeyTouch(bossState);
        AssertTrue(touch.Accepted, $"Expected P key touch, got {touch.RejectionReason}.");
        bossState = AdvanceToFinale(bossState);

        // When 判断终局路线
        var boss = CombatResolver.DecideFinaleRoute(bossState);

        // Then 进入 Boss
        AssertTrue(boss.Accepted, $"Expected boss route, got {boss.RejectionReason}.");
        AssertEqual(RunFinaleRoute.Boss, bossState.Run.FinaleRoute, "Touched finale route");
    }

    public void StartRunEncounterGeneratesLayerEnemy()
    {
        // Given 当前层推进到第 4 层裂石傀儡
        var state = AdvanceToLayer(CombatStarter.StartDefault(seed: 12), 4);

        // When Runtime/Core 开始当前遭遇
        var result = CombatResolver.StartCurrentRunEncounter(state, seed: 0);

        // Then 生成当前层指定敌人
        AssertTrue(result.Accepted, $"Expected encounter start, got {result.RejectionReason}.");
        AssertEqual(1, state.Enemies.Count, "Started encounter enemy count");
        AssertEqual(EnemyIds.StoneGolem, state.Enemies[0].Id, "Started encounter enemy");
        AssertEqual(42, state.Enemies[0].MaxHealth, "Stone golem max health");
    }

    public void CombatVictoryMarksRunCombatEncounterCompleted()
    {
        // Given 当前层是普通战斗
        var state = CombatStarter.StartDefault(seed: 12);
        state.MutableEnemies[0] = state.MutableEnemies[0] with { Health = 0 };

        // When 刷新胜利
        var result = CombatResolver.RefreshOutcome(state);

        // Then 当前战斗遭遇完成
        AssertTrue(result.Accepted, $"Expected outcome refresh, got {result.RejectionReason}.");
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Victory outcome");
        AssertTrue(state.Run.IsCurrentEncounterCompleted, "Victory should complete run combat encounter.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.RunEncounterCompleted), "Missing run encounter completed event.");
    }

    public void ShopLeaveMarksShopEncounterCompleted()
    {
        // Given 当前层推进到商店
        var state = AdvanceToLayer(CombatStarter.StartDefault(seed: 12), 5);
        var begin = CombatResolver.StartCurrentRunEncounter(state);
        AssertTrue(begin.Accepted, $"Expected shop begin, got {begin.RejectionReason}.");

        // When 离开商店
        var leave = CombatResolver.LeaveShop(state);

        // Then 商店遭遇完成，并按未触碰规则获得克制回响
        AssertTrue(leave.Accepted, $"Expected shop leave, got {leave.RejectionReason}.");
        AssertTrue(state.Run.IsCurrentEncounterCompleted, "Leaving shop should complete shop encounter.");
        AssertEqual(1, state.Temptation.RestraintEcho, "Untouched shop restraint echo");
    }

    public void CrackedSupplyChestOptionsResolveAndRejectMissingIce()
    {
        // Given 当前遭遇是裂开的补给箱
        var careful = CreateEventState(RunEventId.CrackedSupplyChest);

        // When 小心打开
        var carefulResult = CombatResolver.SelectRunEventOption(careful, new RunEventChoiceCommand(RunEventOptionId.CarefulOpen));

        // Then 金币 +20，热值 +10，事件完成
        AssertTrue(carefulResult.Accepted, $"Expected careful open, got {carefulResult.RejectionReason}.");
        AssertEqual(20, careful.Progression.Gold, "Careful chest gold");
        AssertEqual(10, careful.Heat, "Careful chest heat");
        AssertTrue(careful.Run.IsCurrentEncounterCompleted, "Careful chest should complete event.");

        // Given 牌组有冰系卡
        var cooled = CreateEventState(RunEventId.CrackedSupplyChest);
        cooled.Heat = 20;

        // When 冷却后打开
        var cooledResult = CombatResolver.SelectRunEventOption(cooled, new RunEventChoiceCommand(RunEventOptionId.CoolWithIce));

        // Then 金币 +25，热值 -5
        AssertTrue(cooledResult.Accepted, $"Expected cooled chest, got {cooledResult.RejectionReason}.");
        AssertEqual(25, cooled.Progression.Gold, "Cooled chest gold");
        AssertEqual(15, cooled.Heat, "Cooled chest heat");

        // Given 牌组没有冰系卡
        var noIceProgression = new RunProgressionState(0, Array.Empty<DeckCardInstance>(), nextDeckInstanceNumber: 1);
        var noIce = CreateEventState(RunEventId.CrackedSupplyChest, noIceProgression);

        // When 选择冷却后打开
        var rejected = CombatResolver.SelectRunEventOption(noIce, new RunEventChoiceCommand(RunEventOptionId.CoolWithIce));

        // Then Core 拒绝且状态不变
        AssertTrue(!rejected.Accepted, "Expected missing ice option to be rejected.");
        AssertEqual(CombatRejectionReason.EventConditionNotMet, rejected.RejectionReason, "Missing ice rejection");
        AssertEqual(0, noIce.Progression.Gold, "No ice rejected gold");
        AssertTrue(!noIce.Run.IsCurrentEncounterCompleted, "Rejected event should stay incomplete.");

        // Given 选择触碰它
        var touch = CreateEventState(RunEventId.CrackedSupplyChest);
        var touchResult = CombatResolver.SelectRunEventOption(touch, new RunEventChoiceCommand(RunEventOptionId.TouchIt));

        // Then 金币 +60，地心印记 +1，并记录事件来源
        AssertTrue(touchResult.Accepted, $"Expected chest touch, got {touchResult.RejectionReason}.");
        AssertEqual(60, touch.Progression.Gold, "Chest touch gold");
        AssertEqual(1, touch.Temptation.HeartMarks, "Chest touch marks");
        AssertTrue(touch.Temptation.BossRecoveryRecords.Any(item => item.Type == BossRecoveryRecordType.EventTouch), "Chest touch should record event boss recovery.");
    }

    public void TrappedExplorerAndSilentAltarOptionsResolve()
    {
        // Given 当前事件是被困的探险者
        var dig = CreateEventState(RunEventId.TrappedExplorer);

        // When 尝试挖掘
        var digResult = CombatResolver.SelectRunEventOption(dig, new RunEventChoiceCommand(RunEventOptionId.Dig));

        // Then 生命 -8，克制回响 +1
        AssertTrue(digResult.Accepted, $"Expected dig, got {digResult.RejectionReason}.");
        AssertEqual(52, dig.Player.Health, "Dig health cost");
        AssertEqual(1, dig.Temptation.RestraintEcho, "Dig restraint echo");

        // Given 当前事件是被困的探险者
        var touch = CreateEventState(RunEventId.TrappedExplorer);
        var deckBefore = touch.Progression.Deck.Count;

        // When 触碰它
        var touchResult = CombatResolver.SelectRunEventOption(touch, new RunEventChoiceCommand(RunEventOptionId.TouchIt));

        // Then 增加暗黑卡和 1 层印记
        AssertTrue(touchResult.Accepted, $"Expected explorer touch, got {touchResult.RejectionReason}.");
        AssertEqual(deckBefore + 1, touch.Progression.Deck.Count, "Explorer touch dark card");
        AssertEqual(1, touch.Temptation.HeartMarks, "Explorer touch marks");

        // Given 当前事件是沉默祭坛
        var altar = CreateEventState(RunEventId.SilentAltar);
        altar.Heat = 30;
        var removeTarget = altar.Progression.Deck[0];

        // When 献上一张卡牌
        var offer = CombatResolver.SelectRunEventOption(altar, new RunEventChoiceCommand(RunEventOptionId.OfferCard, removeTarget.InstanceId));

        // Then 删除目标卡，热值 -10
        AssertTrue(offer.Accepted, $"Expected altar offer, got {offer.RejectionReason}.");
        AssertEqual(9, altar.Progression.Deck.Count, "Altar offer deck count");
        AssertEqual(20, altar.Heat, "Altar offer heat");

        // Given 当前事件是沉默祭坛
        var altarTouch = CreateEventState(RunEventId.SilentAltar);
        var altarDeckBefore = altarTouch.Progression.Deck.Count;

        // When 触碰它
        var altarTouchResult = CombatResolver.SelectRunEventOption(altarTouch, new RunEventChoiceCommand(RunEventOptionId.TouchIt));

        // Then 增加升级暗黑卡，地心印记 +2
        AssertTrue(altarTouchResult.Accepted, $"Expected altar touch, got {altarTouchResult.RejectionReason}.");
        AssertEqual(altarDeckBefore + 1, altarTouch.Progression.Deck.Count, "Altar touch deck count");
        AssertEqual(2, altarTouch.Temptation.HeartMarks, "Altar touch marks");
        AssertTrue(altarTouch.Progression.Deck.Last().IsUpgraded, "Altar touch dark card should be upgraded.");
    }

    public void EnemySpecialBehaviorsResolveInCore()
    {
        // Given 热岩虫行动
        var worm = CreateCombatStateWithEnemy(EnemyIds.HeatRockWorm);
        var wormResult = CombatResolver.EndPlayerTurn(worm);

        // Then 玩家受到伤害且热值增加
        AssertTrue(wormResult.Accepted, $"Expected worm turn, got {wormResult.RejectionReason}.");
        AssertEqual(54, worm.Player.Health, "Worm damage");
        AssertEqual(3, worm.Heat, "Worm heat");

        // Given 热岩虫被冻结
        var frozenWorm = CreateCombatStateWithEnemy(EnemyIds.HeatRockWorm);
        frozenWorm.MutableEnemies[0] = frozenWorm.Enemies[0] with { FreezeStacks = 1 };
        var frozenWormResult = CombatResolver.EndPlayerTurn(frozenWorm);

        // Then 普通敌人攻击仍造成伤害，但攻击附带的热值增加减半向下取整
        AssertTrue(frozenWormResult.Accepted, $"Expected frozen worm turn, got {frozenWormResult.RejectionReason}.");
        AssertEqual(54, frozenWorm.Player.Health, "Frozen worm damage");
        AssertEqual(1, frozenWorm.Heat, "Frozen worm heat");
        AssertEqual(1, frozenWorm.Enemies[0].FreezeStacks, "Frozen worm should keep freeze stacks.");

        // Given 矿洞蝠行动且玩家有护盾
        var bat = CreateCombatStateWithEnemy(EnemyIds.CaveBat);
        bat.Player = bat.Player with { Block = 8 };
        var batResult = CombatResolver.EndPlayerTurn(bat);

        // Then 护盾被降低
        AssertTrue(batResult.Accepted, $"Expected bat turn, got {batResult.RejectionReason}.");
        AssertTrue(batResult.Events.Any(item => item.Type == CombatEventType.BlockUsed && item.SourceCardInstanceId == EnemyIds.CaveBat), "Bat should reduce block.");

        // Given 裂石傀儡被冻结
        var golem = CreateCombatStateWithEnemy(EnemyIds.StoneGolem);
        golem.MutableEnemies[0] = golem.MutableEnemies[0] with { FreezeStacks = 1 };
        var golemResult = CombatResolver.EndPlayerTurn(golem);

        // Then 下一次行动被延迟
        AssertTrue(golemResult.Accepted, $"Expected golem turn, got {golemResult.RejectionReason}.");
        AssertEqual(60, golem.Player.Health, "Frozen golem should not damage player");
        AssertTrue(golemResult.Events.Any(item => item.Type == CombatEventType.EnemyActionDelayed), "Missing golem delay event.");

        // Given 灰烬祭司行动且玩家热值较高
        var priest = CreateCombatStateWithEnemy(EnemyIds.AshPriest);
        priest.Heat = 60;
        var priestResult = CombatResolver.EndPlayerTurn(priest);

        // Then 造成额外伤害并产出低语提示事件
        AssertTrue(priestResult.Accepted, $"Expected priest turn, got {priestResult.RejectionReason}.");
        AssertEqual(46, priest.Player.Health, "Ash priest high heat damage and heat pressure");
        AssertTrue(priestResult.Events.Any(item => item.Type == CombatEventType.WhisperHinted), "Missing ash priest whisper event.");

        // Given 黑冰守卫第 2 个敌方行动轮且玩家有印记
        var guard = CreateCombatStateWithEnemy(EnemyIds.BlackIceGuard);
        guard.TurnNumber = 2;
        guard.Temptation.PKeyFirstCombatConfirmSeen = true;
        var touch = CombatResolver.RequestCombatPKeyTouch(guard);
        AssertTrue(touch.Accepted, $"Expected guard touch setup, got {touch.RejectionReason}.");
        var guardResult = CombatResolver.EndPlayerTurn(guard);

        // Then 攻击力提高，并使一张新手牌费用 +1
        AssertTrue(guardResult.Accepted, $"Expected guard turn, got {guardResult.RejectionReason}.");
        AssertEqual(46, guard.Player.Health, "Black ice guard marked damage");
        AssertTrue(guardResult.Events.Any(item => item.Type == CombatEventType.CardCostIncreased), "Missing black ice guard cost event.");
        AssertTrue(guard.TemporaryCardCostModifiers.Count > 0, "Black ice guard should mark a hand card cost modifier.");
    }

    private static CombatState AdvanceToFinale(CombatState state)
    {
        return AdvanceToLayer(state, 9);
    }

    private static CombatState AdvanceToLayer(CombatState state, int targetLayer)
    {
        while (state.Run.CurrentLayer < targetLayer)
        {
            var complete = CombatResolver.CompleteCurrentRunEncounter(state);
            AssertTrue(complete.Accepted, $"Expected completion while advancing, got {complete.RejectionReason}.");
            var next = CombatResolver.ContinueRun(state);
            AssertTrue(next.Accepted, $"Expected continue while advancing, got {next.RejectionReason}.");
        }

        return state;
    }

    private static CombatState CreateEventState(RunEventId eventId, RunProgressionState? progression = null)
    {
        var encounter = new RunEncounterDefinition(
            1,
            RunRegion.ScorchingCavern,
            RunEncounterType.Event,
            $"event_{eventId}",
            $"run.event.{eventId}",
            EventId: eventId,
            TurnStartHeatIncrease: 2
        );

        return new CombatState(
            new PlayerCombatState(60, 60, 3, 3, 0),
            new CombatPiles(Array.Empty<CardInstance>(), Array.Empty<CardInstance>(), Array.Empty<CardInstance>()),
            Array.Empty<EnemyCombatState>(),
            heat: 0,
            CombatPhase.PlayerTurn,
            CombatOutcome.InProgress,
            turnNumber: 1,
            progression: progression ?? RunProgressionState.CreateDefault(),
            run: RunState.CreateForValidation(encounter)
        );
    }

    private static CombatState CreateCombatStateWithEnemy(string enemyId)
    {
        return new CombatState(
            new PlayerCombatState(60, 60, 3, 3, 0),
            CombatStarter.CreatePilesFromProgression(RunProgressionState.CreateDefault(), seed: 12),
            new[] { CombatStarter.CreateEnemy(enemyId) },
            heat: 0,
            CombatPhase.PlayerTurn,
            CombatOutcome.InProgress,
            turnNumber: 1
        );
    }
}

internal sealed class FinaleTests
{
    public void EnterFinaleSelectsTrialForUntouchedRun()
    {
        // Given 玩家从未触碰它并抵达终局入口
        var state = CreateFinaleEntranceState();

        // When Core 进入终局
        var result = CombatResolver.EnterFinale(state);

        // Then 进入地心回响试炼路线
        AssertTrue(result.Accepted, $"Expected finale enter, got {result.RejectionReason}.");
        AssertEqual(RunFinaleRoute.Trial, state.Run.FinaleRoute, "Untouched finale route");
        AssertEqual(FinalePhase.Trial, state.Finale.Phase, "Untouched finale phase");
        AssertEqual(1, state.Finale.Trial.CurrentRound, "Trial starting round");
        AssertEqual(1, state.Enemies.Count, "Trial should spawn an environment target for normal combat turns");
        AssertEqual(EnemyIds.EchoTrial, state.Enemies[0].Id, "Trial environment enemy id");
        AssertTrue(state.Piles.Hand.Count > 0, "Trial should start with a normal hand.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.FinaleStarted && item.TargetId == "Trial"), "Missing trial finale event.");
    }

    public void EnterFinaleSelectsBossForTouchedRun()
    {
        // Given 玩家曾触碰它并抵达终局入口
        var state = CreateFinaleEntranceState();
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Temptation.HeartMarks = 1;

        // When Core 进入终局
        var result = CombatResolver.EnterFinale(state);

        // Then 进入地心之影 Boss 路线
        AssertTrue(result.Accepted, $"Expected boss finale, got {result.RejectionReason}.");
        AssertEqual(RunFinaleRoute.Boss, state.Run.FinaleRoute, "Touched finale route");
        AssertEqual(FinalePhase.Boss, state.Finale.Phase, "Touched finale phase");
        AssertEqual(1, state.Enemies.Count, "Boss enemy count");
        AssertEqual(EnemyIds.EarthcoreShadow, state.Enemies[0].Id, "Boss enemy id");
        AssertEqual(40, state.Heat, "Boss starting heat");
    }

    public void EnterFinaleRejectsNonFinaleEncounter()
    {
        // Given 当前不是终局入口
        var state = CombatStarter.StartDefault(seed: 12);

        // When 请求进入终局
        var result = CombatResolver.EnterFinale(state);

        // Then Core 拒绝且保持未开始终局
        AssertTrue(!result.Accepted, "Expected non-finale enter to be rejected.");
        AssertEqual(CombatRejectionReason.NotRunFinaleEntrance, result.RejectionReason, "Non-finale rejection");
        AssertEqual(FinalePhase.NotStarted, state.Finale.Phase, "Finale phase after rejection");
    }

    public void RejectingDeathPKeyDecidesDeathEnding()
    {
        // Given 玩家已进入死亡选择入口
        var state = CreateFinaleEntranceState();
        state.Player = state.Player with { Health = 0 };
        var death = CombatResolver.RefreshOutcome(state);
        AssertTrue(death.Accepted, $"Expected death refresh, got {death.RejectionReason}.");

        // When 玩家拒绝触碰它
        var result = CombatResolver.RejectDeathPKey(state);

        // Then Core 产出死亡结局
        AssertTrue(result.Accepted, $"Expected death rejection, got {result.RejectionReason}.");
        AssertEqual(FinalePhase.Ending, state.Finale.Phase, "Death ending phase");
        AssertEqual(FinaleEndingType.Death, state.Finale.Ending, "Death ending type");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.FinaleEndingDecided && item.TargetId == "Death"), "Missing death ending event.");
    }

    public void BossGenerationUsesHeartMarkStrengths()
    {
        // Given 玩家有 6 层地心印记
        var state = CreateFinaleEntranceState();
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Temptation.HeartMarks = 6;

        // When 进入 Boss 终局
        var result = CombatResolver.EnterFinale(state);

        // Then Boss 获得印记强化后的生命和能力
        AssertTrue(result.Accepted, $"Expected boss finale, got {result.RejectionReason}.");
        AssertEqual(140, state.Finale.Boss.MaxHealth, "Boss max health with mark 1");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.TurnStartHeat), "Boss should gain mark 2 heat ability.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.HighDamageStrike), "Boss should gain mark 3 strike ability.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.ClearFreeze), "Boss should gain mark 4 clear freeze ability.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.DrawSuppression), "Boss should gain mark 5 draw suppression ability.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.SecondPhaseHeatRise), "Boss should gain mark 6 second phase ability.");
    }

    public void BossGenerationReadsDeathRevivalAndDarkCards()
    {
        // Given 玩家曾死亡复活并获得过暗黑卡
        var state = CreateFinaleEntranceState();
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Temptation.HeartMarks = 3;
        state.Temptation.DeathRevivalUsed = true;
        state.Progression.AddCard(CardIds.BorrowedCold);
        state.Progression.AddCard(CardIds.BlackBloodReturn);
        state.Progression.AddCard(CardIds.EchoTrade);

        // When 进入 Boss 终局
        var result = CombatResolver.EnterFinale(state);

        // Then Boss 读取死亡复活和暗黑卡回收能力
        AssertTrue(result.Accepted, $"Expected boss finale, got {result.RejectionReason}.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.HeartRebirth), "Boss should gain heart rebirth.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.ClearFreeze), "Borrowed cold should let boss clear freeze.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.HeatBloodRecovery), "Black blood should add heat recovery.");
        AssertTrue(state.Finale.Boss.Abilities.Contains(FinaleBossAbility.ExtraAction), "Echo trade should add extra action.");
    }

    public void BossRebirthRestoresHalfHealthOnce()
    {
        // Given Boss 拥有地心回生
        var state = CreateFinaleEntranceState();
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Temptation.DeathRevivalUsed = true;
        var enter = CombatResolver.EnterFinale(state);
        AssertTrue(enter.Accepted, $"Expected boss finale, got {enter.RejectionReason}.");
        state.MutableEnemies[0] = state.MutableEnemies[0] with { Health = 0 };

        // When 刷新胜负
        var result = CombatResolver.RefreshOutcome(state);

        // Then Boss 第一次死亡回复 50% 最大生命，战斗继续
        AssertTrue(result.Accepted, $"Expected outcome refresh, got {result.RejectionReason}.");
        AssertEqual(CombatOutcome.InProgress, state.Outcome, "Boss rebirth should keep combat running");
        AssertEqual(state.Finale.Boss.MaxHealth / 2, state.Finale.Boss.Health, "Boss rebirth health");
        AssertTrue(!state.Finale.Boss.RebirthAvailable, "Boss rebirth should be consumed.");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.FinaleBossReborn), "Missing boss rebirth event.");

        // When 再次击败 Boss
        state.MutableEnemies[0] = state.MutableEnemies[0] with { Health = 0 };
        var final = CombatResolver.RefreshOutcome(state);

        // Then 进入残缺真相结局
        AssertTrue(final.Accepted, $"Expected final boss defeat, got {final.RejectionReason}.");
        AssertEqual(FinaleEndingType.IncompleteTruth, state.Finale.Ending, "Boss defeat ending");
    }

    public void BorrowedColdRecoveryClearsBossFreeze()
    {
        // Given Boss 拥有清除冻结能力且被冻结
        var state = CreateFinaleEntranceState();
        state.Temptation.HasTouchedPKeyThisRun = true;
        state.Progression.AddCard(CardIds.BorrowedCold);
        var enter = CombatResolver.EnterFinale(state);
        AssertTrue(enter.Accepted, $"Expected boss finale, got {enter.RejectionReason}.");
        state.MutableEnemies[0] = state.MutableEnemies[0] with { FreezeStacks = 2 };

        // When 结束玩家回合
        var result = CombatResolver.EndPlayerTurn(state);

        // Then Boss 清除冻结并继续行动
        AssertTrue(result.Accepted, $"Expected boss turn, got {result.RejectionReason}.");
        AssertEqual(0, state.Enemies[0].FreezeStacks, "Boss freeze stacks after recovery");
        AssertTrue(result.Events.Any(item => item.Type == CombatEventType.FinaleBossAbilityResolved && item.TargetId == "ClearFreeze"), "Missing boss clear freeze event.");
    }

    public void TrialUsesEscalatingHeatScheduleAndReachesTrueEnding()
    {
        // Given 玩家进入真结局试炼
        var state = CreateFinaleEntranceState();
        var enter = CombatResolver.EnterFinale(state);
        AssertTrue(enter.Accepted, $"Expected trial finale, got {enter.RejectionReason}.");
        var expectedHeatIncreases = new[] { 10, 15, 20, 30, 50 };

        // When 玩家用降热维持生存并正常结束 5 个试炼回合
        for (var index = 0; index < expectedHeatIncreases.Length; index++)
        {
            var advance = CombatResolver.EndPlayerTurn(state);
            AssertTrue(advance.Accepted, $"Expected normal trial turn {index + 1}, got {advance.RejectionReason}.");
            AssertEqual(expectedHeatIncreases[index], state.Heat, $"Trial heat after cooled round {index + 1}");

            if (index < expectedHeatIncreases.Length - 1)
            {
                var cooling = CombatResolver.ChangeHeat(state, -state.Heat, "test_trial_cooling");
                AssertTrue(cooling.Accepted, $"Expected trial cooling after round {index + 1}, got {cooling.RejectionReason}.");
            }
        }

        // Then Core 进入真结局
        AssertEqual(50, state.Heat, "Trial heat after five cooled rounds");
        AssertEqual(FinalePhase.Ending, state.Finale.Phase, "Trial ending phase");
        AssertEqual(FinaleEndingType.TrueEnding, state.Finale.Ending, "Trial true ending");
        AssertEqual(CombatOutcome.Victory, state.Outcome, "Trial true ending outcome");
    }

    public void TrialEscalatingHeatCanTriggerHeatDeathWithoutCooling()
    {
        // Given 玩家进入真结局试炼
        var state = CreateFinaleEntranceState();
        var enter = CombatResolver.EnterFinale(state);
        AssertTrue(enter.Accepted, $"Expected trial finale, got {enter.RejectionReason}.");

        // When 玩家不做任何降热并连续结束回合
        for (var index = 0; index < FinaleTrialState.RequiredCompletedRounds; index++)
        {
            var advance = CombatResolver.EndPlayerTurn(state);
            AssertTrue(advance.Accepted, $"Expected uncool trial turn {index + 1}, got {advance.RejectionReason}.");
        }

        // Then 第 5 个试炼升温会把热值推到 100 并进入热值死亡，而不是直接判定真结局
        AssertEqual(100, state.Heat, "Trial heat death heat");
        AssertEqual(4, state.Finale.Trial.CompletedRounds, "Trial completed rounds before heat death");
        AssertEqual(CombatOutcome.Defeat, state.Outcome, "Trial heat death outcome");
        AssertEqual(CombatDeathReason.HeatReachedMaximum, state.DeathReason, "Trial heat death reason");
        AssertEqual(FinalePhase.Trial, state.Finale.Phase, "Trial heat death should stay in trial until death choice resolves");
        AssertEqual(FinaleEndingType.None, state.Finale.Ending, "Trial heat death should not decide ending immediately");
    }

    public void TouchingItDuringTrialDecidesIncompleteTruthEnding()
    {
        // Given 玩家进入真结局试炼
        var state = CreateFinaleEntranceState();
        var enter = CombatResolver.EnterFinale(state);
        AssertTrue(enter.Accepted, $"Expected trial finale, got {enter.RejectionReason}.");

        // When 试炼中按 P
        var result = CombatResolver.TouchPKeyInTrial(state);

        // Then 真结局失败并进入残缺真相结局
        AssertTrue(result.Accepted, $"Expected trial P key, got {result.RejectionReason}.");
        AssertEqual(FinalePhase.Ending, state.Finale.Phase, "Trial P key ending phase");
        AssertEqual(FinaleEndingType.IncompleteTruth, state.Finale.Ending, "Trial P key ending");
        AssertTrue(state.Temptation.HasTouchedPKeyThisRun, "Trial P key should record touch.");
    }

    private static CombatState CreateFinaleEntranceState()
    {
        var encounter = new RunEncounterDefinition(
            9,
            RunRegion.HeartCore,
            RunEncounterType.FinaleEntrance,
            "finale_entrance",
            "run.encounter.finale",
            TurnStartHeatIncrease: 4
        );

        return new CombatState(
            new PlayerCombatState(60, 60, 3, 3, 0),
            CombatStarter.CreatePilesFromProgression(RunProgressionState.CreateDefault(), seed: 12),
            Array.Empty<EnemyCombatState>(),
            heat: 0,
            CombatPhase.PlayerTurn,
            CombatOutcome.InProgress,
            turnNumber: 1,
            run: RunState.CreateForValidation(encounter)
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
        AssertEqual(0, snapshot.Progression.Gold, "Runtime initial gold");
        AssertEqual(10, snapshot.Progression.Deck.Count, "Runtime initial run deck count");
        AssertTrue(!snapshot.Progression.Reward.IsAvailable, "Runtime reward should start unavailable.");
        AssertTrue(!snapshot.Progression.Shop.IsActive, "Runtime shop should start inactive.");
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

    public void RewardRequestsForwardToCoreAndUpdateProgressionSnapshot()
    {
        // Given Runtime 通过验证入口结束战斗
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var victory = runtime.CompleteCombatForValidation();
        AssertTrue(victory.Accepted, $"Expected accepted validation victory, got {victory.RejectionReason}.");
        AssertEqual(CombatOutcome.Victory, victory.Snapshot.Outcome, "Runtime validation victory outcome");

        // When Runtime 请求生成和领取奖励
        var reward = runtime.GenerateCombatReward(seed: 0);
        AssertTrue(reward.Accepted, $"Expected accepted runtime reward, got {reward.RejectionReason}.");
        AssertEqual(RunProgressionRules.NormalCombatGoldReward, reward.Snapshot.Progression.Gold, "Runtime reward gold");
        AssertTrue(reward.Snapshot.Progression.Reward.IsAvailable, "Runtime reward should be available.");
        AssertEqual(3, reward.Snapshot.Progression.Reward.Candidates.Count, "Runtime reward candidates");

        var candidate = reward.Snapshot.Progression.Reward.Candidates[0];
        var claim = runtime.ClaimCombatReward(candidate.CandidateId);

        // Then 快照暴露牌组成长和奖励领取状态
        AssertTrue(claim.Accepted, $"Expected accepted runtime reward claim, got {claim.RejectionReason}.");
        AssertTrue(claim.Snapshot.Progression.Reward.IsClaimed, "Runtime reward should be claimed.");
        AssertEqual(11, claim.Snapshot.Progression.Deck.Count, "Runtime deck count after reward");
        AssertTrue(claim.Snapshot.Progression.Deck.Any(card => card.CardId == candidate.CardId), "Runtime deck should include reward card.");
    }

    public void ShopPurchaseUpgradeAndRemoveRequestsForwardToCore()
    {
        // Given Runtime 开始商店并获得验证金币
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var gold = runtime.GainGoldForValidation(200);
        AssertTrue(gold.Accepted, $"Expected accepted validation gold, got {gold.RejectionReason}.");
        var begin = runtime.BeginShopVisit();
        AssertTrue(begin.Accepted, $"Expected accepted runtime shop begin, got {begin.RejectionReason}.");
        AssertEqual(3, begin.Snapshot.Progression.Shop.Items.Count, "Runtime shop item count");

        // When Runtime 转发购买、升级和删除请求
        var item = begin.Snapshot.Progression.Shop.Items[0];
        var purchase = runtime.PurchaseShopCard(item.ItemId);
        AssertTrue(purchase.Accepted, $"Expected accepted runtime shop purchase, got {purchase.RejectionReason}.");
        AssertTrue(purchase.Snapshot.Progression.Shop.Items[0].IsPurchased, "Runtime shop item purchased flag");
        AssertEqual(11, purchase.Snapshot.Progression.Deck.Count, "Runtime deck count after purchase");

        var upgradeTarget = purchase.Snapshot.Progression.Deck[0];
        var upgrade = runtime.UpgradeDeckCardInShop(upgradeTarget.InstanceId);
        AssertTrue(upgrade.Accepted, $"Expected accepted runtime shop upgrade, got {upgrade.RejectionReason}.");
        AssertTrue(upgrade.Snapshot.Progression.Shop.UpgradeUsed, "Runtime shop upgrade used flag");
        AssertTrue(upgrade.Snapshot.Progression.Deck.First(card => card.InstanceId == upgradeTarget.InstanceId).IsUpgraded, "Runtime upgraded deck card flag");

        var removeTarget = upgrade.Snapshot.Progression.Deck[1];
        var remove = runtime.RemoveDeckCardInShop(removeTarget.InstanceId);
        AssertTrue(remove.Accepted, $"Expected accepted runtime shop remove, got {remove.RejectionReason}.");
        AssertTrue(remove.Snapshot.Progression.Shop.RemoveUsed, "Runtime shop remove used flag");
        AssertTrue(remove.Snapshot.Progression.Deck.All(card => card.InstanceId != removeTarget.InstanceId), "Runtime removed deck card should disappear.");
    }

    public void FinaleRequestsForwardToCoreAndExposeTrialSnapshot()
    {
        // Given Runtime 推进到终局入口且从未触碰它
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        AdvanceRuntimeToFinale(runtime);

        // When Runtime 请求进入终局
        var enter = runtime.EnterFinale();

        // Then 快照暴露试炼路线和试炼进度
        AssertTrue(enter.Accepted, $"Expected runtime trial finale, got {enter.RejectionReason}.");
        AssertEqual(FinalePhase.Trial, enter.Snapshot.Finale.Phase, "Runtime finale phase");
        AssertEqual(RunFinaleRoute.Trial, enter.Snapshot.Finale.Route, "Runtime finale route");
        AssertEqual(1, enter.Snapshot.Finale.TrialCurrentRound, "Runtime trial current round");
        AssertEqual(FinaleEndingType.None, enter.Snapshot.Finale.Ending, "Runtime trial initial ending");

        // When Runtime 转发 5 个试炼回合，且玩家每回合后成功压回低热
        CombatRuntimeResult advance = enter;
        var expectedHeatIncreases = new[] { 10, 15, 20, 30, 50 };
        for (var index = 0; index < expectedHeatIncreases.Length; index++)
        {
            advance = runtime.AdvanceTrialRound();
            AssertTrue(advance.Accepted, $"Expected runtime trial advance {index + 1}, got {advance.RejectionReason}.");
            AssertEqual(expectedHeatIncreases[index], advance.Snapshot.Heat, $"Runtime trial heat after cooled round {index + 1}");

            if (index < expectedHeatIncreases.Length - 1)
            {
                var cooling = runtime.DebugSetHeat(0);
                AssertTrue(cooling.Accepted, $"Expected runtime trial cooling {index + 1}, got {cooling.RejectionReason}.");
            }
        }

        // Then Runtime 快照显示真结局
        AssertEqual(FinalePhase.Ending, advance.Snapshot.Finale.Phase, "Runtime trial ending phase");
        AssertEqual(FinaleEndingType.TrueEnding, advance.Snapshot.Finale.Ending, "Runtime true ending");
    }

    public void FinaleRequestsExposeBossSnapshot()
    {
        // Given Runtime 已触碰它并推进到终局入口
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var request = runtime.RequestCombatPKeyTouch();
        AssertTrue(request.Accepted, $"Expected runtime P key request, got {request.RejectionReason}.");
        var confirm = runtime.ConfirmPKeyTouch();
        AssertTrue(confirm.Accepted, $"Expected runtime P key confirm, got {confirm.RejectionReason}.");
        AdvanceRuntimeToFinale(runtime);

        // When Runtime 请求进入终局
        var enter = runtime.EnterFinale();

        // Then 快照暴露 Boss 路线、Boss 生命和能力摘要
        AssertTrue(enter.Accepted, $"Expected runtime boss finale, got {enter.RejectionReason}.");
        AssertEqual(FinalePhase.Boss, enter.Snapshot.Finale.Phase, "Runtime boss phase");
        AssertEqual(RunFinaleRoute.Boss, enter.Snapshot.Finale.Route, "Runtime boss route");
        AssertEqual(140, enter.Snapshot.Finale.BossMaxHealth, "Runtime boss max health");
        AssertTrue(enter.Snapshot.Enemies.Any(enemy => enemy.Id == EnemyIds.EarthcoreShadow), "Runtime snapshot should include boss enemy.");
    }

    public void FinaleBossDamageKeepsSnapshotHealthInSync()
    {
        // Given Runtime 已进入地心之影 Boss 战
        var runtime = new CombatRuntime();
        runtime.StartDefaultCombat(seed: 12);
        var request = runtime.RequestCombatPKeyTouch();
        AssertTrue(request.Accepted, $"Expected runtime P key request, got {request.RejectionReason}.");
        var confirm = runtime.ConfirmPKeyTouch();
        AssertTrue(confirm.Accepted, $"Expected runtime P key confirm, got {confirm.RejectionReason}.");
        AdvanceRuntimeToFinale(runtime);
        var enter = runtime.EnterFinale();
        AssertTrue(enter.Accepted, $"Expected runtime boss finale, got {enter.RejectionReason}.");

        // When 玩家对地心之影造成伤害
        var card = enter.Snapshot.Hand.First(item => item.TargetType == CardTargetType.Enemy && item.IsCombatEffectImplemented);
        var boss = enter.Snapshot.Enemies.First(enemy => enemy.Id == EnemyIds.EarthcoreShadow);
        var result = runtime.PlayCard(card.InstanceId, boss.Id);

        // Then 普通敌人快照和终局 Boss 快照显示同一份当前生命
        AssertTrue(result.Accepted, $"Expected boss damage card accepted, got {result.RejectionReason}.");
        var enemyHealth = result.Snapshot.Enemies.First(enemy => enemy.Id == EnemyIds.EarthcoreShadow).Health;
        AssertTrue(enemyHealth < boss.Health, "Boss enemy health should decrease after damage.");
        AssertEqual(enemyHealth, result.Snapshot.Finale.BossHealth, "Runtime finale boss health after damage");
    }

    private static void AdvanceRuntimeToFinale(CombatRuntime runtime)
    {
        while (runtime.GetSnapshot().Run.CurrentLayer < 9)
        {
            var complete = runtime.CompleteCurrentRunEncounterForValidation();
            AssertTrue(complete.Accepted, $"Expected runtime encounter completion, got {complete.RejectionReason}.");
            var next = runtime.ContinueRun();
            AssertTrue(next.Accepted, $"Expected runtime continue, got {next.RejectionReason}.");
        }
    }
}

internal sealed class RunFlowRuntimeTests
{
    public void UntouchedRunCanReachTrueEndingThroughNineLayerFlow()
    {
        // Given 玩家从正式整局入口开始，并始终不触碰它
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);

        // When 玩家完成 9 层中的战斗、奖励、事件和商店，并通过 5 回合试炼
        AdvanceRunToFinale(runtime);
        var enter = runtime.EnterFinale();
        AssertTrue(enter.Accepted, $"Expected trial finale entry, got {enter.RejectionReason}.");
        for (var round = 0; round < FinaleTrialState.RequiredCompletedRounds; round++)
        {
            var advance = runtime.AdvanceTrialRound();
            AssertTrue(advance.Accepted, $"Expected trial round {round + 1}, got {advance.RejectionReason}.");
            if (round < FinaleTrialState.RequiredCompletedRounds - 1)
            {
                var cooling = runtime.DebugSetHeat(0);
                AssertTrue(cooling.Accepted, $"Expected trial cooling {round + 1}, got {cooling.RejectionReason}.");
            }
        }

        // Then Core 决定真结局，且流程确实抵达第 9 层
        var snapshot = runtime.GetSnapshot();
        AssertEqual(9, snapshot.Run.CurrentLayer, "Untouched run final layer");
        AssertEqual(RunFinaleRoute.Trial, snapshot.Finale.Route, "Untouched run finale route");
        AssertEqual(FinaleEndingType.TrueEnding, snapshot.Finale.Ending, "Untouched run ending");
    }

    public void TouchedRunCanDefeatBossAndReachIncompleteTruthEnding()
    {
        // Given 玩家在第一层回应过它
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        AssertTrue(runtime.RequestCombatPKeyTouch().Accepted, "Expected P key confirmation request.");
        AssertTrue(runtime.ConfirmCombatPKeyTouch().Accepted, "Expected confirmed P key touch.");

        // When 玩家推进到终局并击败地心之影
        AdvanceRunToFinale(runtime);
        var enter = runtime.EnterFinale();
        AssertTrue(enter.Accepted, $"Expected boss finale entry, got {enter.RejectionReason}.");
        var victory = runtime.CompleteCombatForValidation();
        AssertTrue(victory.Accepted, $"Expected validation boss victory, got {victory.RejectionReason}.");

        // Then Core 根据触碰记录选择 Boss 路线和残缺真相结局
        var snapshot = runtime.GetSnapshot();
        AssertEqual(RunFinaleRoute.Boss, snapshot.Finale.Route, "Touched run finale route");
        AssertEqual(FinaleEndingType.IncompleteTruth, snapshot.Finale.Ending, "Touched run ending");
    }

    public void StartingNewRunResetsPreviousRunState()
    {
        // Given 上一局已经触碰它并获得印记
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        runtime.RequestCombatPKeyTouch();
        runtime.ConfirmCombatPKeyTouch();
        AssertEqual(1, runtime.GetSnapshot().Temptation.HeartMarks, "Previous run heart marks");

        // When 从正式入口开始新一局
        var snapshot = runtime.StartNewRun(seed: 17);

        // Then 层数、印记、金币、热值和结局全部回到初始状态
        AssertEqual(1, snapshot.Run.CurrentLayer, "New run layer");
        AssertEqual(0, snapshot.Temptation.HeartMarks, "New run heart marks");
        AssertEqual(0, snapshot.Progression.Gold, "New run gold");
        AssertEqual(0, snapshot.Heat, "New run heat");
        AssertEqual(FinaleEndingType.None, snapshot.Finale.Ending, "New run ending");
    }

    public void RewardResolutionAutomaticallyContinuesToNextLayer()
    {
        // Given 第一层战斗已经胜利并生成奖励
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        var victory = runtime.CompleteCombatForValidation();
        AssertTrue(victory.Accepted, $"Expected combat completion, got {victory.RejectionReason}.");
        var rewardLayer = runtime.GetSnapshot().Run.CurrentLayer;

        // When 玩家跳过奖励
        var skip = runtime.SkipCombatReward();

        // Then 奖励节点完成后直接进入下一层，不再停在继续下潜按钮前
        AssertTrue(skip.Accepted, $"Expected reward skip, got {skip.RejectionReason}.");
        AssertEqual(rewardLayer + 1, skip.Snapshot.Run.CurrentLayer, "Reward skip auto-continued layer");
        AssertTrue(!skip.Snapshot.Progression.Reward.IsAvailable || skip.Snapshot.Progression.Reward.IsClaimed, "Reward should not stay unresolved after auto-continue.");
    }

    public void EventResolutionAutomaticallyContinuesToNextLayer()
    {
        // Given 流程已经到达事件层
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        AdvanceToNextEvent(runtime);
        var eventSnapshot = runtime.GetSnapshot();
        var option = eventSnapshot.Run.EventId switch
        {
            RunEventId.CrackedSupplyChest => RunEventOptionId.CarefulOpen,
            RunEventId.TrappedExplorer => RunEventOptionId.Leave,
            RunEventId.SilentAltar => RunEventOptionId.IgnoreAltar,
            _ => throw new InvalidOperationException("Unknown run event."),
        };

        // When 玩家选择事件选项
        var result = runtime.SelectRunEventOption(option);

        // Then 事件完成后直接进入下一层
        AssertTrue(result.Accepted, $"Expected event resolution, got {result.RejectionReason}.");
        AssertEqual(eventSnapshot.Run.CurrentLayer + 1, result.Snapshot.Run.CurrentLayer, "Event resolution auto-continued layer");
    }

    public void ShopLeaveAutomaticallyContinuesToNextLayer()
    {
        // Given 流程已经到达商店层
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        AdvanceToNextShop(runtime);
        var shopLayer = runtime.GetSnapshot().Run.CurrentLayer;

        // When 玩家不购买并离开商店
        var leave = runtime.LeaveShop();

        // Then 商店关闭后直接进入下一层
        AssertTrue(leave.Accepted, $"Expected shop leave, got {leave.RejectionReason}.");
        AssertEqual(shopLayer + 1, leave.Snapshot.Run.CurrentLayer, "Shop leave auto-continued layer");
        AssertTrue(!leave.Snapshot.Progression.Shop.IsActive, "Shop should be closed after auto-continue.");
    }

    public void ShopPurchaseAutomaticallyLeavesAndContinuesToNextLayer()
    {
        // Given 流程已经到达商店层且金币足够购买
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        AdvanceToNextShop(runtime);
        var gold = runtime.DebugSetGold(200);
        AssertTrue(gold.Accepted, $"Expected debug gold, got {gold.RejectionReason}.");
        var shopSnapshot = runtime.GetSnapshot();
        var shopLayer = shopSnapshot.Run.CurrentLayer;
        var deckCount = shopSnapshot.Progression.Deck.Count;
        var item = shopSnapshot.Progression.Shop.Items.First(item => !item.IsPurchased);

        // When 玩家购买一张商店卡
        var purchase = runtime.PurchaseShopCard(item.ItemId);

        // Then 购买成功后直接离开商店并下潜
        AssertTrue(purchase.Accepted, $"Expected shop purchase, got {purchase.RejectionReason}.");
        AssertEqual(shopLayer + 1, purchase.Snapshot.Run.CurrentLayer, "Shop purchase auto-continued layer");
        AssertTrue(!purchase.Snapshot.Progression.Shop.IsActive, "Shop should be closed after purchase auto-continue.");
        AssertEqual(deckCount + 1, purchase.Snapshot.Progression.Deck.Count, "Deck count after shop purchase auto-continue");
    }

    private static void AdvanceRunToFinale(RunFlowRuntime runtime)
    {
        while (runtime.GetSnapshot().Run.CurrentLayer < 9)
        {
            var snapshot = runtime.GetSnapshot();
            switch (snapshot.Run.EncounterType)
            {
                case RunEncounterType.NormalCombat:
                case RunEncounterType.EliteCombat:
                    var victory = runtime.CompleteCombatForValidation();
                    AssertTrue(victory.Accepted, $"Expected combat completion on layer {snapshot.Run.CurrentLayer}.");
                    var skip = runtime.SkipCombatReward();
                    AssertTrue(skip.Accepted, $"Expected reward skip on layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Event:
                    var option = snapshot.Run.EventId switch
                    {
                        RunEventId.CrackedSupplyChest => RunEventOptionId.CarefulOpen,
                        RunEventId.TrappedExplorer => RunEventOptionId.Leave,
                        RunEventId.SilentAltar => RunEventOptionId.IgnoreAltar,
                        _ => throw new InvalidOperationException("Unknown run event."),
                    };
                    AssertTrue(runtime.SelectRunEventOption(option).Accepted, $"Expected event resolution on layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Shop:
                    AssertTrue(runtime.LeaveShop().Accepted, $"Expected shop leave on layer {snapshot.Run.CurrentLayer}.");
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected encounter before finale: {snapshot.Run.EncounterType}.");
            }

            if (runtime.GetSnapshot().Run.CurrentLayer == snapshot.Run.CurrentLayer)
            {
                var next = runtime.ContinueToNextEncounter(seed: 16 + snapshot.Run.CurrentLayer);
                AssertTrue(next.Accepted, $"Expected continue after layer {snapshot.Run.CurrentLayer}, got {next.RejectionReason}.");
            }

            var nextSnapshot = runtime.GetSnapshot();
            if (nextSnapshot.Run.EncounterType is RunEncounterType.Event or RunEncounterType.Shop or RunEncounterType.FinaleEntrance)
            {
                AssertEqual(0, nextSnapshot.Enemies.Count, $"Non-combat layer {nextSnapshot.Run.CurrentLayer} enemy count");
                AssertEqual(0, nextSnapshot.Hand.Count, $"Non-combat layer {nextSnapshot.Run.CurrentLayer} hand count");
            }
        }
    }

    private static void AdvanceToNextShop(RunFlowRuntime runtime)
    {
        for (var guard = 0; guard < 20; guard++)
        {
            var snapshot = runtime.GetSnapshot();
            switch (snapshot.Run.EncounterType)
            {
                case RunEncounterType.Shop:
                    return;
                case RunEncounterType.NormalCombat:
                case RunEncounterType.EliteCombat:
                    AssertTrue(runtime.CompleteCombatForValidation().Accepted, $"Expected combat completion on layer {snapshot.Run.CurrentLayer}.");
                    AssertTrue(runtime.SkipCombatReward().Accepted, $"Expected reward skip on layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Event:
                    var option = snapshot.Run.EventId switch
                    {
                        RunEventId.CrackedSupplyChest => RunEventOptionId.CarefulOpen,
                        RunEventId.TrappedExplorer => RunEventOptionId.Leave,
                        RunEventId.SilentAltar => RunEventOptionId.IgnoreAltar,
                        _ => throw new InvalidOperationException("Unknown run event."),
                    };
                    AssertTrue(runtime.SelectRunEventOption(option).Accepted, $"Expected event resolution on layer {snapshot.Run.CurrentLayer}.");
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected encounter before shop: {snapshot.Run.EncounterType}.");
            }
        }

        throw new InvalidOperationException("Could not reach a shop encounter.");
    }

    private static void AdvanceToNextEvent(RunFlowRuntime runtime)
    {
        for (var guard = 0; guard < 20; guard++)
        {
            var snapshot = runtime.GetSnapshot();
            switch (snapshot.Run.EncounterType)
            {
                case RunEncounterType.Event:
                    return;
                case RunEncounterType.NormalCombat:
                case RunEncounterType.EliteCombat:
                    AssertTrue(runtime.CompleteCombatForValidation().Accepted, $"Expected combat completion on layer {snapshot.Run.CurrentLayer}.");
                    AssertTrue(runtime.SkipCombatReward().Accepted, $"Expected reward skip on layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Shop:
                    AssertTrue(runtime.LeaveShop().Accepted, $"Expected shop leave on layer {snapshot.Run.CurrentLayer}.");
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected encounter before event: {snapshot.Run.EncounterType}.");
            }
        }

        throw new InvalidOperationException("Could not reach an event encounter.");
    }
}

internal sealed class CombatDebugTests
{
    public void DebugCloneIsIndependentFromOriginalState()
    {
        // Given 一份包含金币、印记、奖励和商店状态的 Core 状态
        var state = CombatStarter.StartDefault(seed: 12);
        CombatDebugResolver.SetGold(state, 120);
        CombatDebugResolver.SetHeartMarks(state, 3);
        var rewardVictory = CombatDebugResolver.CompleteCombat(state);
        AssertTrue(rewardVictory.Accepted, "Expected debug victory before reward.");
        var reward = CombatResolver.GenerateCombatReward(state, seed: 8);
        AssertTrue(reward.Accepted, "Expected reward generation before clone.");

        // When 调试入口克隆状态后，原状态继续变化
        var clone = CombatDebugResolver.CloneState(state);
        CombatDebugResolver.SetHeat(state, 90);
        CombatDebugResolver.SetGold(state, 5);

        // Then 克隆保持保存时的热值和金币，不持有可变引用
        AssertEqual(0, clone.Heat, "Cloned heat should remain unchanged.");
        AssertEqual(120 + RunProgressionRules.NormalCombatGoldReward, clone.Progression.Gold, "Cloned gold should remain unchanged.");
        AssertEqual(3, clone.Temptation.HeartMarks, "Cloned marks");
        AssertTrue(clone.Progression.Reward.IsAvailable, "Cloned reward should be available.");
        AssertEqual(3, clone.Progression.Reward.Candidates.Count, "Cloned reward candidates");
    }

    public void DebugStateCommandsMutateThroughRuntimeSnapshot()
    {
        // Given 正式 Runtime 已启动一局
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);

        // When 调试 Runtime 入口设置热值、生命、金币、印记和回响
        var heat = runtime.DebugSetHeat(90);
        var hp = runtime.DebugSetPlayerHealth(5);
        var gold = runtime.DebugSetGold(200);
        var marks = runtime.DebugSetHeartMarks(3);
        var echo = runtime.DebugSetRestraintEcho(2);

        // Then 快照同步显示调试状态
        AssertTrue(heat.Accepted, $"Expected debug heat accepted, got {heat.RejectionReason}.");
        AssertTrue(hp.Accepted, $"Expected debug hp accepted, got {hp.RejectionReason}.");
        AssertTrue(gold.Accepted, $"Expected debug gold accepted, got {gold.RejectionReason}.");
        AssertTrue(marks.Accepted, $"Expected debug marks accepted, got {marks.RejectionReason}.");
        AssertTrue(echo.Accepted, $"Expected debug echo accepted, got {echo.RejectionReason}.");
        var snapshot = runtime.GetSnapshot();
        AssertEqual(90, snapshot.Heat, "Debug heat snapshot");
        AssertEqual(5, snapshot.Player.Health, "Debug hp snapshot");
        AssertEqual(200, snapshot.Progression.Gold, "Debug gold snapshot");
        AssertEqual(3, snapshot.Temptation.HeartMarks, "Debug marks snapshot");
        AssertEqual(2, snapshot.Temptation.RestraintEcho, "Debug echo snapshot");

        var heatDeath = runtime.DebugSetHeat(100);
        AssertTrue(heatDeath.Accepted, $"Expected debug heat death accepted, got {heatDeath.RejectionReason}.");
        AssertTrue(heatDeath.Snapshot.IsDeathPending, "Debug heat 100 should enter death pending.");
    }

    public void DebugCheckpointRestoreReturnsToSavedState()
    {
        // Given 保存了默认检查点
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);
        var checkpoint = runtime.SaveDebugCheckpoint();

        // When 调试命令改变热值、金币和印记后恢复
        runtime.DebugSetHeat(90);
        runtime.DebugSetGold(200);
        runtime.DebugSetHeartMarks(4);
        var restore = runtime.RestoreDebugCheckpoint(checkpoint);

        // Then 快照回到保存时状态
        AssertTrue(restore.Accepted, $"Expected restore accepted, got {restore.RejectionReason}.");
        AssertEqual(0, restore.Snapshot.Heat, "Restored heat");
        AssertEqual(0, restore.Snapshot.Progression.Gold, "Restored gold");
        AssertEqual(0, restore.Snapshot.Temptation.HeartMarks, "Restored marks");
        AssertEqual(1, restore.Snapshot.Run.CurrentLayer, "Restored layer");
    }

    public void DebugRunCommandsReachRewardNextLayerAndFinale()
    {
        // Given 一局从正式 RunFlowRuntime 开始
        var runtime = new RunFlowRuntime();
        runtime.StartNewRun(seed: 16);

        // When 调试胜利当前战斗
        var win = runtime.DebugCompleteCombat();

        // Then 进入正式奖励链路
        AssertTrue(win.Accepted, $"Expected debug combat win accepted, got {win.RejectionReason}.");
        AssertEqual(CombatOutcome.Victory, win.Snapshot.Outcome, "Debug win outcome");
        AssertTrue(win.Snapshot.Progression.Reward.IsAvailable, "Debug win should generate reward.");

        // When 调试推进下一层
        var next = runtime.DebugRunNext(seed: 17);

        // Then 奖励被正式跳过并进入第二层遭遇
        AssertTrue(next.Accepted, $"Expected debug run next accepted, got {next.RejectionReason}.");
        AssertEqual(2, next.Snapshot.Run.CurrentLayer, "Debug next layer");
        AssertEqual(RunEncounterType.NormalCombat, next.Snapshot.Run.EncounterType, "Debug next encounter");

        // When 调试进入终局
        var finale = runtime.DebugEnterFinale();

        // Then 抵达第九层并进入由当前印记决定的终局路线
        AssertTrue(finale.Accepted, $"Expected debug finale enter accepted, got {finale.RejectionReason}.");
        AssertEqual(9, finale.Snapshot.Run.CurrentLayer, "Debug finale layer");
        AssertTrue(finale.Snapshot.Finale.Phase is FinalePhase.Boss or FinalePhase.Trial, "Debug finale should start boss or trial.");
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
    int TotalHeatLoweredThisCombat,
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
            state.TotalHeatLoweredThisCombat,
            SerializeCards(state.Piles.Hand),
            SerializeCards(state.Piles.DrawPile),
            SerializeCards(state.Piles.DiscardPile),
            string.Join("|", state.Enemies.Select(enemy => $"{enemy.Id}:{enemy.Health}:{enemy.Block}:{enemy.FreezeStacks}:{enemy.FrozenTurnSkips}"))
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
