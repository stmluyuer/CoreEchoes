using System;
using System.Linq;
using EarthcoreEchoes.Core.Combat;
using Godot;

/// <summary>
/// 正式战斗 HUD 首版冒烟验证。
/// 覆盖快照展示、P 键鼠标 / 键盘边界和中英文低语表现。
/// </summary>
public partial class BattleHudSmokeValidation : Control
{
    private const string BattleHudScenePath = "res://ui/combat/battle_hud.tscn";
    private const string ResultFileName = "battle_hud_smoke_result.txt";
    private BattleHud _hud;

    public override async void _Ready()
    {
        try
        {
            await RunSmoke();
        }
        catch (Exception exception)
        {
            WriteResult($"FAILED\n{exception}");
            GD.PushError($"[BattleHudSmokeValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private async System.Threading.Tasks.Task RunSmoke()
    {
        LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.EnglishLanguage });

        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);

        var manifestValidation = PresentationManifestValidator.ValidateDefaultManifests();
        Assert(
            manifestValidation.IsValid,
            "Presentation manifests should reference existing resources: "
            + string.Join("; ", manifestValidation.Issues.Select(issue => $"{issue.Source}: {issue.Message}"))
        );
        Assert(ResourceLoader.Exists(BattleHudScenePath, "PackedScene"), "Battle HUD scene is missing.");
        Assert(ResourceLoader.Exists(BattleHud.EndTurnControlScenePath, "PackedScene"), "Independent end-turn control scene is missing.");
        Assert(FileAccess.FileExists(BattleHud.CombatArtManifestPath), "Combat art manifest is missing.");

        var packedScene = ResourceLoader.Load<PackedScene>(BattleHudScenePath);
        Assert(packedScene is not null, $"Could not load PackedScene: {BattleHudScenePath}");

        var instance = packedScene.Instantiate();
        Assert(instance is BattleHud, "Battle HUD scene root should be BattleHud.");

        _hud = (BattleHud)instance;
        _hud.SetAnchorsPreset(LayoutPreset.FullRect);
        _hud.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_hud);

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Assert(_hud.IsCombatArtManifestLoaded, "Battle HUD should load combat_art_manifest.json.");

        var snapshot = _hud.StartDefaultCombatForSmokeTest(12);
        Assert(snapshot.Outcome == CombatOutcome.InProgress, "Default combat should start.");
        Assert(_hud.PlayerStatusText.Contains("HP 60/60"), $"HUD should show player health. Actual='{_hud.PlayerStatusText}'");
        Assert(_hud.ShieldStatusText.Contains("Block 0"), $"HUD should show localized player block. Actual='{_hud.ShieldStatusText}'");
        Assert(_hud.HeatStatusText.Contains("Heat 0/100"), "HUD should show localized initial heat.");
        Assert(_hud.ActionStatusText.Contains("⌛ 3"), $"HUD should show action points in the top resource bar. Actual='{_hud.ActionStatusText}'");
        Assert(_hud.EnemyStatusText.Contains("HP 24/24"), "HUD should show enemy health.");
        Assert(_hud.EnemyStatusText.Contains("Intent Attack 6"), "HUD should show localized enemy intent.");
        Assert(!_hud.FeedbackVisibleForSmokeTest, "HUD should keep the left feedback log hidden in the main battle view.");
        Assert(_hud.PlayerVitalBarsMatchSnapshotForSmokeTest, "HUD player vital bars should reflect the Runtime snapshot.");
        Assert(_hud.HandCardCount > 0, "HUD should create hand cards.");
        Assert(_hud.HandCardUsesTemplateForSmokeTest, "HUD hand cards should be instantiated from their PackedScene template.");
        Assert(_hud.AllIllustrationSlotsUseCodeDrawingForSmokeTest, "HUD backgrounds, enemies and P-key should use code drawing.");
        Assert(_hud.VisibleIllustrationTextureCountForSmokeTest == 0, "HUD should not bind illustration textures.");
        Assert(
            _hud.VisibleCodeDrawnCardPlaceholderCountForSmokeTest == _hud.HandCardCount,
            "HUD should draw one code placeholder for every visible hand card."
        );
        Assert(_hud.VisibleCardArtworkTextureCountForSmokeTest == 0, "HUD hand cards should not bind artwork textures.");
        Assert(_hud.EnemyPanelUsesTemplateForSmokeTest, "HUD enemy panels should be instantiated from their PackedScene template.");
        Assert(_hud.EnemyPanelUsesPortraitLayoutForSmokeTest, "HUD enemies should use a large portrait with a floating information plate.");
        Assert(_hud.EnemyPanelInformationClearsPortraitForSmokeTest, "HUD enemy information plate should sit below the portrait without overlap.");
        Assert(_hud.EnemyAttackIntentIconVisibleForSmokeTest, "HUD enemy attack intents should show the generated attack icon with damage text.");
        Assert(_hud.EnemyHealthBarMatchesSnapshotForSmokeTest, "HUD enemy health bars should reflect the Runtime snapshot.");
        Assert(_hud.EnemyHealthBarsRespectAdaptiveWidthCapForSmokeTest, "Enemy health bars should adapt to max health without exceeding double width.");
        Assert(_hud.ThreeEnemyPortraitLayoutFitsNarrowViewportForSmokeTest, "HUD should scale three portrait-style enemies into a 640-wide battlefield.");
        Assert(_hud.HandUsesFanLayoutForSmokeTest, "HUD hand should use a fan layout container.");
        Assert(_hud.EndTurnControlUsesIndependentSceneForSmokeTest, "End-turn control should be instantiated from its own PackedScene.");
        Assert(_hud.EndTurnControlDetachedFromActionColumnForSmokeTest, "End-turn control should be docked outside BottomActionRow HBox/VBox layout ownership.");
        Assert(_hud.EndTurnDockParentIsFreeControlForSmokeTest, "End-turn dock should be a direct child of a free Control root, not a Container-managed node.");
        Assert(_hud.EndTurnControlInputButtonAvailableForSmokeTest, "End-turn control should expose a native Button hit target.");
        Assert(_hud.EndTurnControlReadyForSmokeTest, "End-turn control should be ready and clickable during the player's turn.");
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Assert(_hud.HandFanCardsCenteredForSmokeTest, "HUD hand fan should reflow against the realized HandFan size before player input.");
        Assert(_hud.HandFanRotatedCardCountForSmokeTest >= 2, "HUD hand fan should rotate outer cards.");
        _hud.HoverFirstCardForSmokeTest();
        Assert(_hud.HandHoverActiveForSmokeTest, "Hovering a hand card should lift it above the fan and bring it to the front.");
        Assert(_hud.HandCardSelectionGlowVisibleForSmokeTest, "Hovering a hand card should show the selection glow shader layer.");
        _hud.BeginFirstCardDragForSmokeTest();
        Assert(_hud.DragPreviewVisibleForSmokeTest, "Pressing a card should immediately start a drag preview.");
        Assert(_hud.DragPreviewUsesHandCardTemplateForSmokeTest, "Drag preview should reuse the hand card template so dragged state matches the card face.");
        Assert(_hud.DragPreviewSelectionGlowVisibleForSmokeTest, "Drag preview should keep the selected card glow visible.");
        Assert(!_hud.HandHoverActiveForSmokeTest, "Starting a drag from a hovered hand card should clear the hover state.");
        _hud.CancelCardDragForSmokeTest();
        Assert(!_hud.DragPreviewVisibleForSmokeTest, "Cancelled drag should clear the card preview.");
        _hud.DragFirstEnemyCardOverEnemyForSmokeTest();
        Assert(_hud.DragPreviewVisibleForSmokeTest, "Dragging over an enemy should keep the held card preview visible.");
        Assert(_hud.DragPreviewPlayableForSmokeTest, "Dragging an enemy-target card over an enemy should mark the drop as playable.");
        Assert(_hud.EnemyTargetHighlightedForSmokeTest, "Dragging over an enemy should highlight that target.");
        _hud.CancelCardDragForSmokeTest();
        Assert(_hud.ActiveBackgroundVisualIdForSmokeTest == "region.shallow_mine", "HUD should draw the shallow mine background by stable ID.");
        Assert(_hud.VisibleEnemyVisualIdsForSmokeTest.Contains("heat_rock_worm"), "HUD should draw the heat rock worm placeholder by stable ID.");
        Assert(_hud.ActivePKeyVisualIdForSmokeTest == "safe", "HUD should draw the safe P-key state by stable ID.");
        LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.ChineseLanguage });
        _hud.AdvanceToBossFinaleForSmokeTest();
        Assert(_hud.VisibleEnemyNamesForSmokeTest.Contains("地心之影"), "Boss finale enemy name should use Chinese localization.");
        Assert(_hud.EnemyHealthBarsRespectAdaptiveWidthCapForSmokeTest, "Boss health bar should grow with max health without exceeding double width.");
        LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.EnglishLanguage });
        _hud.StartDefaultCombatForSmokeTest(12);
        Assert(_hud.SceneAuthoredStaticTextureCountForSmokeTest >= 3, "HUD should keep structural scene-authored HUD textures.");
        Assert(_hud.UsesGeneratedCardFrameForSmokeTest, "HUD should use generated O17 card frame assets.");
        Assert(_hud.DeckPreviewOverlayUsesSceneForSmokeTest, "Deck preview overlay should be instantiated from its scene.");
        Assert(!_hud.HeartMarkVisible, "HUD should hide heart marks before first touch.");
        Assert(!_hud.RestraintEchoVisible, "HUD should hide restraint echo before it is gained.");
        Assert(_hud.PKeyHintText.Contains("Keyboard P"), "HUD should show localized keyboard P hint.");
        Assert(_hud.PKeyControlsDetachedFromBottomActionRowForSmokeTest, "P-key controls should be docked outside BottomActionRow HBox/VBox layout ownership.");
        Assert(_hud.PKeyDockParentIsFreeControlForSmokeTest, "P-key dock should be a direct child of a free Control root, not a Container-managed node.");
        Assert(_hud.PKeyLabelInsideButtonForSmokeTest, "P-key label should sit inside an enlarged P-key button.");
        Assert(_hud.WhisperText.Contains("corner"), "HUD should show localized idle whisper.");

        _hud.StartDefaultCombatWithCardForSmokeTest(CardIds.StillnessEcho);
        Assert(_hud.VisibleStillnessEchoCardUsesDissolveMaterialForSmokeTest, "Stillness Echo card art should use the dissolve shader material.");
        snapshot = _hud.StartDefaultCombatForSmokeTest(12);

        var firstDeckCardId = snapshot.Progression.Deck[0].InstanceId;
        await ResizeViewport(new Vector2I(640, 360));
        Assert(_hud.EndTurnControlFitsViewportForSmokeTest, "End-turn control should remain inside a 640x360 viewport.");
        Assert(_hud.EndTurnControlDoesNotOverlapPKeyForSmokeTest, "End-turn control should not overlap the P-key controls.");
        Assert(_hud.EndTurnControlDoesNotOverlapHandForSmokeTest, "End-turn control should stay above the hand fan instead of being hidden by cards.");
        _hud.OpenDeckPreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Deck preview should open above the battle HUD.");
        Assert(_hud.DeckPreviewCardCountForSmokeTest == snapshot.Progression.Deck.Count, "Deck preview should show every long-term deck instance.");
        Assert(_hud.DeckPreviewCardsUseHandCardTemplateForSmokeTest, "Deck preview cards should reuse the hand card PackedScene template.");
        Assert(
            _hud.VisibleCodeDrawnCardPlaceholderCountForSmokeTest >= _hud.DeckPreviewCardCountForSmokeTest,
            "Deck preview should render card artwork placeholders through code."
        );
        Assert(_hud.VisibleCardArtworkTextureCountForSmokeTest == 0, "Deck preview should not bind artwork textures.");
        Assert(_hud.DeckPreviewColumnCountForSmokeTest >= 2, "Deck preview should use a responsive multi-column grid.");
        Assert(_hud.DeckPreviewPrimarySortForSmokeTest == "Obtained", "Deck preview should default to obtained order.");
        Assert(_hud.DeckPreviewFirstCardInstanceIdForSmokeTest == firstDeckCardId, "Obtained order should preserve the Runtime deck order.");
        _hud.SortDeckPreviewForSmokeTest("Cost");
        Assert(_hud.DeckPreviewPrimarySortForSmokeTest == "Cost", "Most recently used sort should become primary.");
        _hud.SortDeckPreviewForSmokeTest("Cost");
        Assert(_hud.DeckPreviewPrimarySortForSmokeTest == "Cost", "Repeated sort should keep the same primary field while reversing direction.");
        _hud.OpenFirstDeckPreviewDetailForSmokeTest();
        Assert(_hud.DeckPreviewDetailOpenForSmokeTest, "Deck preview should open a read-only card detail layer.");
        Assert(_hud.DeckPreviewDetailPanelFitsViewportForSmokeTest, "Deck preview detail panel should fit inside the viewport.");
        await SaveViewportScreenshot(new Vector2I(640, 360), "battle_hud_deck_detail_640x360.png");
        var firstDetailCardId = _hud.DeckPreviewDetailCardInstanceIdForSmokeTest;
        _hud.ShowNextDeckPreviewDetailForSmokeTest();
        Assert(_hud.DeckPreviewDetailCardInstanceIdForSmokeTest != firstDetailCardId, "Detail layer should navigate to the next visible card.");
        _hud.ShowPreviousDeckPreviewDetailForSmokeTest();
        Assert(_hud.DeckPreviewDetailCardInstanceIdForSmokeTest == firstDetailCardId, "Detail layer should navigate back to the previous visible card.");
        _hud.ToggleDeckPreviewUpgradePreviewForSmokeTest();
        Assert(_hud.DeckPreviewUpgradePreviewForSmokeTest, "Upgrade preview toggle should only change the local detail presentation.");
        _hud.CloseDeckPreviewDetailForSmokeTest();
        Assert(!_hud.DeckPreviewDetailOpenForSmokeTest, "Closing card details should leave the deck preview overlay open.");
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Deck preview should remain open after closing card details.");
        _hud.CloseDeckPreviewForSmokeTest();
        Assert(!_hud.DeckPreviewOpenForSmokeTest, "Deck preview should close without changing combat state.");
        Assert(_hud.SnapshotForSmokeTest.Progression.Deck.Count == snapshot.Progression.Deck.Count, "Deck preview sorting should not mutate the Runtime deck.");
        await ResizeViewport(new Vector2I(1920, 1080));
        _hud.OpenDrawPilePreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Draw pile preview should open from the battle HUD.");
        Assert(_hud.DeckPreviewContextForSmokeTest == "DrawPile", "Draw pile preview should use the draw pile context.");
        Assert(_hud.DeckPreviewCardCountForSmokeTest == snapshot.DrawPile.Count, "Draw pile preview should show the public draw pile collection.");
        Assert(_hud.DeckPreviewCardsUseHandCardTemplateForSmokeTest, "Draw pile preview cards should reuse the hand card PackedScene template.");
        Assert(_hud.DeckPreviewPrimarySortForSmokeTest != "Obtained", "Draw pile preview should not expose obtained-order sorting.");
        _hud.OpenFirstDeckPreviewDetailForSmokeTest();
        Assert(_hud.DeckPreviewDetailOpenForSmokeTest, "Draw pile preview should reuse the card detail layer.");
        _hud.CloseDeckPreviewForSmokeTest();
        _hud.OpenDiscardPilePreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Discard pile preview should open from the battle HUD.");
        Assert(_hud.DeckPreviewContextForSmokeTest == "DiscardPile", "Discard pile preview should use the discard pile context.");
        Assert(_hud.DeckPreviewCardCountForSmokeTest == snapshot.DiscardPile.Count, "Discard pile preview should support empty discard snapshots.");
        _hud.CloseDeckPreviewForSmokeTest();

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.UpgradeFirstDeckCardForSmokeTest();
        var upgradedCardId = _hud.SnapshotForSmokeTest.Progression.Deck.First(card => card.IsUpgraded).InstanceId;
        _hud.OpenDeckPreviewForSmokeTest();
        Assert(_hud.DeckPreviewFirstCardInstanceIdForSmokeTest == upgradedCardId, "Deck preview should keep upgraded deck instances visible in obtained order.");
        _hud.OpenFirstDeckPreviewDetailForSmokeTest();
        Assert(_hud.DeckPreviewDetailBodyForSmokeTest.Contains("Upgraded"), "Deck preview details should show upgraded card state.");
        _hud.CloseDeckPreviewForSmokeTest();
        _hud.StartDefaultCombatForSmokeTest(12);

        var pausedSnapshot = _hud.SnapshotForSmokeTest;
        _hud.ToggleHudPauseForSmokeTest();
        Assert(_hud.HudPausedForSmokeTest, "Battle HUD pause should enter a paused UI state.");
        Assert(_hud.EndTurnControlDisabledForSmokeTest, "End-turn control should be disabled while the Battle HUD is paused.");
        _hud.OpenDeckPreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Deck preview should open while the Battle HUD is paused.");
        _hud.CloseDeckPreviewForSmokeTest();
        _hud.EndTurnForSmokeTest();
        _hud.RequestPKeyForSmokeTest();
        Assert(_hud.SnapshotForSmokeTest.TurnNumber == pausedSnapshot.TurnNumber, "Paused deck preview flow should not advance turns.");
        Assert(_hud.SnapshotForSmokeTest.Player.ActionPoints == pausedSnapshot.Player.ActionPoints, "Paused deck preview flow should not spend AP.");
        Assert(_hud.SnapshotForSmokeTest.Temptation.HeartMarks == pausedSnapshot.Temptation.HeartMarks, "Paused deck preview flow should not touch the P key.");
        _hud.ToggleHudPauseForSmokeTest();
        Assert(!_hud.HudPausedForSmokeTest, "Battle HUD pause should resume after toggling.");

        _hud.ClickPKeyForSmokeTest();
        Assert(_hud.FeedbackText.Contains("mouse"), "Mouse click on P key should only show a localized warning.");
        Assert(!_hud.HeartMarkVisible, "Mouse click on P key should not grant marks.");

        _hud.RequestPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("Awaiting confirmation"), "Keyboard P should request Core confirmation.");
        Assert(_hud.FeedbackText.Contains("PKeyConfirmationRequested"), "Keyboard P should expose Core confirmation event.");
        Assert(!_hud.HeartMarkVisible, "Confirmation prompt should not grant marks yet.");

        _hud.CancelPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("Keyboard P"), "Cancel should return to keyboard P hint.");
        Assert(_hud.FeedbackText.Contains("PKeyConfirmationCanceled"), "Cancel should expose Core cancel event.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.RequestPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("Awaiting confirmation"), "Fresh combat should request first P key confirmation.");
        _hud.ConfirmPKeyForSmokeTest();
        Assert(_hud.HeartMarkVisible, "Confirmed P key touch should show heart marks.");
        Assert(_hud.MarkEdgeVisible, "Confirmed P key touch should show mark edge feedback.");
        Assert(_hud.FeedbackText.Contains("HeartMarkChanged"), "Confirmed P key touch should expose heart mark event.");
        Assert(
            _hud.LastAudioRequestIdForSmokeTest == "touch_it_moment",
            $"P key touch should request touch-it SFX, got '{_hud.LastAudioRequestIdForSmokeTest}'."
        );

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.DragFirstEnemyCardToEnemyForSmokeTest();
        Assert(!_hud.DragPreviewVisibleForSmokeTest, "Accepted drag play should clear the card preview.");
        Assert(_hud.ActionStatusText.Contains("⌛ 2"), "Dragging an enemy card to an enemy should refresh action points.");
        Assert(_hud.EnemyStatusText.Contains("HP 18/24"), "Dragging Ice Blade to an enemy should damage the enemy.");
        Assert(_hud.EnemyHealthBarMatchesSnapshotForSmokeTest, "Enemy health bars should refresh after damage is resolved.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "ice_attack", "Ice attack card should request ice attack SFX.");

        _hud.StartDefaultCombatWithCardForSmokeTest(CardIds.WaterFlow);
        _hud.PlayCardForSmokeTest(CardIds.WaterFlow);
        Assert(_hud.EnemyStatusText.Contains("Freeze x1"), $"Playing Water Flow should show freeze status. Actual='{_hud.EnemyStatusText}'");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "freeze_apply", "Freeze card should request freeze apply SFX.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.DragFirstEnemyCardToInvalidAreaForSmokeTest();
        Assert(!_hud.DragPreviewVisibleForSmokeTest, "Invalid drag release should clear the card preview.");
        Assert(
            _hud.FeedbackText.Contains("Drag cancelled") || _hud.FeedbackText.Contains("cancel", StringComparison.OrdinalIgnoreCase),
            $"Invalid drag release should show a clear cancellation. Actual='{_hud.FeedbackText}'"
        );
        Assert(_hud.EnemyStatusText.Contains("HP 24/24"), "Invalid drag release should not damage the enemy.");

        _hud.StartDefaultCombatWithNoActionPointsAndEnemyCardForSmokeTest();
        var noActionPointEnemyStatus = _hud.EnemyStatusText;
        Assert(_hud.ActionStatusText.Contains("⌛ 0"), "Smoke setup should spend all action points before the no-AP drag check.");
        Assert(_hud.HandCardUnaffordableCostGrayForSmokeTest, "No-AP hand cards with positive costs should show their cost number in gray.");
        _hud.DragFirstEnemyCardTowardEnemyForSmokeTest();
        Assert(_hud.DragPreviewVisibleForSmokeTest, "No-AP drag should still show the held card preview.");
        Assert(_hud.DragPreviewLimitedForSmokeTest, "No-AP drag should only move a short distance away from the hand.");
        Assert(_hud.DragPreviewCannotPlayForSmokeTest, "No-AP drag should show the cannot-play drag tint.");
        Assert(!_hud.EnemyTargetHighlightedForSmokeTest, "No-AP drag should not enter target-highlight mode.");
        _hud.ReleaseCurrentCardDragOnEnemyForSmokeTest();
        Assert(!_hud.DragPreviewVisibleForSmokeTest, "No-AP release should rebound and clear the held card preview.");
        Assert(_hud.FeedbackText.Contains("Not enough action points"), "No-AP rebound should keep a clear cannot-play reason.");
        Assert(_hud.ActionStatusText.Contains("⌛ 0"), "No-AP rebound should not restore or spend action points.");
        Assert(_hud.EnemyStatusText == noActionPointEnemyStatus, "No-AP rebound should not damage the enemy.");

        _hud.StartDefaultCombatWithCardForSmokeTest(CardIds.IceShield);
        _hud.DragCardToBattlefieldForSmokeTest(CardIds.IceShield);
        Assert(!_hud.DragPreviewVisibleForSmokeTest, "Self card drag play should clear the card preview.");
        Assert(_hud.ShieldStatusText.Contains("Block 6"), "Dragging Ice Shield to the battlefield should grant block.");
        Assert(_hud.ActionStatusText.Contains("⌛ 2"), "Dragging Ice Shield to the battlefield should spend AP.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "ice_shield", "Ice Shield should request shield SFX.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.PlayFirstCardForSmokeTest();
        Assert(_hud.ActionStatusText.Contains("⌛ 2"), "Clicking first card should refresh action points.");
        Assert(_hud.EnemyStatusText.Contains("HP 18/24"), "Clicking first enemy card should damage the enemy.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "ice_attack", "Accepted attack card should request combat attack audio.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.PlayFirstCardWithInvalidTargetForSmokeTest();
        Assert(_hud.FeedbackText.Contains("InvalidTarget"), "Invalid target should show Core rejection feedback.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == AudioManager.UiCancelId, "Rejected request should request UI cancel audio.");

        _hud.EndTurnForSmokeTest();
        Assert(_hud.PlayerStatusText.Contains("HP 54/60"), "Ending turn should show enemy damage through Runtime.");
        Assert(_hud.PlayerDamageShakeTriggeredForSmokeTest, "Player damage should trigger the HUD hit shake.");
        Assert(_hud.LastPlayerDamageShakeAmplitudeForSmokeTest >= 8.0f, "Player damage shake should use a noticeable minimum amplitude.");
        Assert(_hud.LastPlayerDamageShakeAmplitudeForSmokeTest <= 18.0f, "Player damage shake should stay within the designed readable range.");
        Assert(_hud.ActionStatusText.Contains("⌛ 3"), "Ending turn should start the next player turn.");

        _hud.ApplyLowHealthSnapshotForSmokeTest();
        Assert(_hud.LowHealthEdgeVisible, "Low health snapshot should show low health edge.");
        Assert(_hud.WhisperText.Contains("breath"), "Low health snapshot should show localized low health whisper.");

        _hud.StartDefaultCombatForSmokeTest(12);
        for (var index = 0; index < 9; index++)
        {
            _hud.ApplyRuntimeResultForSmokeTestApplyDepthHeat();
        }

        Assert(_hud.HeatStatusText.Contains("Heat 72/100"), "HUD should show high heat after depth heat.");
        Assert(_hud.WhisperText.Contains("hot"), "High heat should show localized whisper.");
        Assert(_hud.PKeyDangerVisible, "High heat should push P key into danger style.");
        Assert(_hud.ActivePKeyVisualIdForSmokeTest == "high_risk", "High heat should draw the high-risk P-key state.");
        Assert(_hud.HeatEdgeVisible, "High heat should show heat edge feedback.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "heat_rise", "Depth heat should request heat rise SFX.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.BeginAndLeaveShopForSmokeTest();
        Assert(_hud.RestraintEchoVisible, "Leaving shop untouched should show restraint echo.");
        Assert(_hud.EchoEdgeVisible, "Restraint echo should show cold blue edge feedback.");
        Assert(_hud.WhisperText.Contains("blue"), "Restraint echo should show localized echo whisper.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "restraint_echo_gain", "Leaving shop untouched should request restraint echo SFX.");

        _hud.StartNewRunForSmokeTest(12);
        _hud.CompleteCurrentCombatForRunSmokeTest();
        Assert(_hud.ProgressStatusText.Contains("Reward: Available"), "Reward state should be visible in formal HUD.");
        Assert(_hud.ProgressStatusText.Contains("Gold 30"), "Reward state should show reward gold.");
        Assert(_hud.RewardSelectionVisibleForSmokeTest, "Reward choices should open in the STS-style centered reward selection overlay.");
        Assert(_hud.RewardSelectionCardCountForSmokeTest == 3, "Reward selection overlay should show three large card choices.");
        Assert(_hud.RewardSelectionCardsUseHandCardTemplateForSmokeTest, "Reward selection cards should reuse the hand card PackedScene template.");
        await SaveViewportScreenshot(new Vector2I(1280, 720), "battle_hud_reward_selection_1280x720.png");
        Assert(_hud.HasFlowActionForSmokeTest("reward_reward_1"), "Reward card 1 should be exposed as a flow action.");
        Assert(_hud.HasFlowActionForSmokeTest("reward_reward_2"), "Reward card 2 should be exposed as a flow action.");
        Assert(_hud.HasFlowActionForSmokeTest("reward_reward_3"), "Reward card 3 should be exposed as a flow action.");
        var rewardText = _hud.GetFlowActionTextForSmokeTest("reward_reward_1");
        Assert(rewardText.Contains("Cost"), "Reward card preview should show cost.");
        Assert(rewardText.Contains("Target") || rewardText.Contains("No Target"), "Reward card preview should show target information.");
        Assert(rewardText.Contains("Attack") || rewardText.Contains("攻击") || rewardText.Contains("Freeze") || rewardText.Contains("冻结") || rewardText.Contains("Block") || rewardText.Contains("格挡"), "Reward card preview should show archetype information.");
        Assert(rewardText.Contains("Deal") || rewardText.Contains("造成") || rewardText.Contains("Gain") || rewardText.Contains("获得") || rewardText.Contains("Lower") || rewardText.Contains("热值"), "Reward card preview should show effect text.");
        var rewardCandidateCount = _hud.SnapshotForSmokeTest.Progression.Reward.Candidates.Count;
        _hud.OpenDeckPreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Reward state should allow opening the deck preview.");
        _hud.CloseDeckPreviewForSmokeTest();
        Assert(_hud.SnapshotForSmokeTest.Progression.Reward.IsAvailable, "Closing deck preview during reward should keep reward available.");
        Assert(!_hud.SnapshotForSmokeTest.Progression.Reward.IsClaimed, "Closing deck preview during reward should not claim the reward.");
        Assert(_hud.SnapshotForSmokeTest.Progression.Reward.Candidates.Count == rewardCandidateCount, "Closing deck preview during reward should preserve candidates.");

		_hud.StartDefaultCombatForSmokeTest(12);
		_hud.BeginShopForSmokeTest();
		Assert(_hud.ProgressStatusText.Contains("Miner's Lamp Shop"), "Shop state should be presented as an in-world shop.");
		Assert(_hud.ProgressStatusText.Contains("Choose one card"), "Shop state should explain the one-pick shelf flow.");
		Assert(_hud.LastAudioRequestIdForSmokeTest == "shop_open", "Opening shop should request shop open SFX.");
		Assert(_hud.ShopCardsUseHandCardTemplateForSmokeTest, "Shop stock should reuse the hand card PackedScene template.");
		Assert(!_hud.HasFlowActionForSmokeTest("shop_upgrade"), "Shop should no longer expose an upgrade action.");
		Assert(!_hud.HasFlowActionForSmokeTest("shop_remove"), "Shop should no longer expose a remove-card action.");
		Assert(_hud.GetFlowActionTextForSmokeTest("leave_shop").Contains("Skip Purchase"), "Shop leave should be a secondary skip-purchase action.");
        var shopGold = _hud.SnapshotForSmokeTest.Progression.Gold;
        var availableShopItems = _hud.SnapshotForSmokeTest.Progression.Shop.Items.Count(item => !item.IsPurchased);
        _hud.OpenDeckPreviewForSmokeTest();
        Assert(_hud.DeckPreviewOpenForSmokeTest, "Shop state should allow opening the deck preview.");
        _hud.CloseDeckPreviewForSmokeTest();
        Assert(_hud.SnapshotForSmokeTest.Progression.Shop.IsActive, "Closing deck preview during shop should keep the shop open.");
        Assert(_hud.SnapshotForSmokeTest.Progression.Gold == shopGold, "Closing deck preview during shop should not spend gold.");
        Assert(_hud.SnapshotForSmokeTest.Progression.Shop.Items.Count(item => !item.IsPurchased) == availableShopItems, "Closing deck preview during shop should not buy items.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.AdvanceToTrialFinaleForSmokeTest();
        Assert(_hud.ProgressStatusText.Contains("Finale: Trial"), "Trial finale should be visible in formal HUD.");
        Assert(_hud.HandCardCount > 0, "Trial finale should expose normal hand cards.");
        Assert(!_hud.HasFlowActionForSmokeTest("advance_trial"), "Trial finale should not expose the old hold-round flow action.");
        Assert(_hud.ActiveBackgroundVisualIdForSmokeTest == "region.heart_core", "Trial finale should draw the earthcore background state.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "true_trial_echo", "Trial finale should request trial BGM.");
        _hud.AdvanceTrialToTrueEndingForSmokeTest();
        Assert(_hud.ProgressStatusText.Contains("Ending: TrueEnding"), "True ending should be visible in formal HUD.");
        Assert(_hud.ActiveBackgroundVisualIdForSmokeTest == "ending.true", "True ending should draw its ending background state.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "ending_true_stinger", "True ending should request true ending sting.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.AdvanceToBossFinaleForSmokeTest();
        Assert(_hud.ProgressStatusText.Contains("Finale: Boss"), "Boss finale should be visible in formal HUD.");
        Assert(_hud.VisibleEnemyVisualIdsForSmokeTest.Contains("boss.earthcore_shadow"), "Boss finale should draw the earthcore shadow placeholder.");
        Assert(_hud.LastAudioRequestIdForSmokeTest == "boss_debt_reclaim", "Boss finale should request boss BGM.");

        LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.ChineseLanguage });
        _hud.StartDefaultCombatForSmokeTest(12);
        Assert(_hud.ShieldStatusText.Contains("护盾 0"), "HUD should still support Chinese block text.");
        Assert(_hud.HeatStatusText.Contains("热值 0/100"), "HUD should still support Chinese heat text.");
        Assert(_hud.EnemyStatusText.Contains("意图 攻击 6"), "HUD should show Chinese enemy intent.");
        Assert(_hud.PKeyHintText.Contains("键盘 P"), "HUD should still support Chinese P key hint.");
        Assert(_hud.WhisperText.Contains("角落"), "HUD should still support Chinese whisper.");

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "battle_hud_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(1280, 720), "battle_hud_1280x720.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "battle_hud_640x360.png");

        _hud.StartNewRunForSmokeTest(12);
        Assert(_hud.DebugCommandToggleVisibleForSmokeTest, "Debug command toggle should be visible in editor/debug HUD runs.");
        Assert(_hud.DebugCommandButtonCountForSmokeTest >= 14, "Debug command panel should expose the basic button command set.");
        _hud.ToggleDebugCommandPanelForSmokeTest();
        Assert(_hud.DebugCommandPanelVisibleForSmokeTest, "Debug command panel should open from the HUD toggle.");
        var debugInitialDeckCount = _hud.SnapshotForSmokeTest.Progression.Deck.Count;
        _hud.PressDebugCommandForSmokeTest("snapshot_save");
        Assert(_hud.DebugCommandStatusForSmokeTest.Contains("checkpoint saved"), "Debug panel should save a Runtime checkpoint.");
        _hud.PressDebugCommandForSmokeTest("deck_add_frost");
        Assert(_hud.SnapshotForSmokeTest.Progression.Deck.Count == debugInitialDeckCount + 1, "Debug panel should add a deck card through Runtime.");
        _hud.PressDebugCommandForSmokeTest("mark_add");
        Assert(_hud.SnapshotForSmokeTest.Temptation.HeartMarks == 1, "Debug panel should add a heart mark through Runtime.");
        _hud.PressDebugCommandForSmokeTest("echo_add");
        Assert(_hud.SnapshotForSmokeTest.Temptation.RestraintEcho == 1, "Debug panel should add restraint echo through Runtime.");
        _hud.PressDebugCommandForSmokeTest("shop_open");
        Assert(_hud.SnapshotForSmokeTest.Progression.Shop.IsActive, "Debug panel should open the shop through Runtime.");
        _hud.PressDebugCommandForSmokeTest("snapshot_restore");
        Assert(_hud.SnapshotForSmokeTest.Progression.Deck.Count == debugInitialDeckCount, "Debug panel should restore the checkpoint deck state.");
        Assert(!_hud.SnapshotForSmokeTest.Progression.Shop.IsActive, "Debug panel checkpoint restore should close the debug-opened shop.");
        _hud.PressDebugCommandForSmokeTest("combat_win");
        Assert(_hud.SnapshotForSmokeTest.Progression.Reward.IsAvailable, "Debug panel combat win should enter the reward chain.");
        _hud.PressDebugCommandForSmokeTest("run_next");
        Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == 2, "Debug panel run next should advance to the next layer.");
        _hud.PressDebugCommandForSmokeTest("finale_enter");
        Assert(_hud.SnapshotForSmokeTest.Finale.Phase is FinalePhase.Boss or FinalePhase.Trial, "Debug panel should enter the finale route through Runtime.");
        _hud.ToggleDebugCommandPanelForSmokeTest();
        Assert(!_hud.DebugCommandPanelVisibleForSmokeTest, "Debug command panel should close from the HUD toggle.");

        _hud.QueueFree();
        WriteResult("PASSED");
        GD.Print("[BattleHudSmokeValidation] Passed.");
        GetTree().Quit();
    }

    private async System.Threading.Tasks.Task SaveViewportScreenshot(Vector2I size, string fileName)
    {
        await ResizeViewport(size);

        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        var outputPath = $"{outputDirectory}/{fileName}";
        var result = GetViewport().GetTexture().GetImage().SavePng(outputPath);
        Assert(result == Error.Ok, $"Could not save screenshot: {outputPath}. Error={result}");
        GD.Print($"[BattleHudSmokeValidation] Screenshot saved: {outputPath}");
    }

    private async System.Threading.Tasks.Task ResizeViewport(Vector2I size)
    {
        DisplayServer.WindowSetSize(size);
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        _hud.SetAnchorsPreset(LayoutPreset.FullRect);
        _hud.SetOffsetsPreset(LayoutPreset.FullRect);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[BattleHudSmokeValidation] {message}");
        GetTree().Quit(1);
        throw new InvalidOperationException(message);
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }
}
