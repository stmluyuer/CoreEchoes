using System;
using Godot;

/// <summary>
/// 最小战斗验证场景冒烟入口。
/// 加载 combat_validation_scene，确认 UI 只请求 Runtime，并能观察 Core 返回的状态与拒绝原因。
/// </summary>
public partial class CombatSceneSmokeValidation : Control
{
    private const string CombatScenePath = "res://scenes/combat_validation_scene.tscn";
    private CombatValidationController _controller;

    public override async void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);

        Assert(ResourceLoader.Exists(CombatScenePath, "PackedScene"), "Combat validation scene is missing.");

        var packedScene = ResourceLoader.Load<PackedScene>(CombatScenePath);
        Assert(packedScene is not null, $"Could not load PackedScene: {CombatScenePath}");

        var instance = packedScene.Instantiate();
        Assert(instance is CombatValidationController, "Combat validation scene root should be CombatValidationController.");

        var controller = (CombatValidationController)instance;
        _controller = controller;
        controller.SetAnchorsPreset(LayoutPreset.FullRect);
        controller.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(controller);

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        controller.RefreshResponsiveLayoutForSmokeTest();

        Assert(controller.HandButtonCount > 0, "Combat scene should create hand buttons.");
        Assert(
            controller.HandCodePlaceholderCount >= controller.HandButtonCount,
            "Combat scene should draw a code placeholder for every hand card."
        );
        Assert(controller.HandTextureArtworkCount == 0, "Combat scene hand cards should not bind artwork textures.");
        Assert(controller.CodeDrawnBackdropCount >= 1, "Combat validation scene should use a code-drawn background.");
        Assert(controller.CodeDrawnPortraitCount >= 2, "Combat validation scene should draw player and enemy placeholders.");
        Assert(controller.PlayerStatusText.Contains("HP 60/60"), "Combat scene should show player health.");
        Assert(controller.EnemyStatusText.Contains("HP 24/24"), "Combat scene should show enemy health.");
        Assert(controller.EnemyStatusText.Contains("Intent attack 6"), "Combat scene should show enemy intent.");
        Assert(controller.HeatStatusText.Contains("Heat 0/100"), "Combat scene should show initial heat.");
        Assert(controller.HeatStatusText.Contains("Stage Low"), "Combat scene should show low heat stage.");
        Assert(controller.HeatDangerText.Contains("stable"), "Combat scene should show stable heat danger text.");
        Assert(controller.DeathStatusText.Contains("Death pending: no"), "Combat scene should show idle death handoff state.");
        Assert(controller.TemptationStatusText.Contains("Marks 0 / Echo 0"), "Combat scene should show initial temptation status.");
        Assert(controller.PKeyHintText.Contains("press P"), "Combat scene should show P key hint.");
        Assert(controller.ProgressionStatusText.Contains("Gold 0"), "Combat scene should show initial gold.");
        Assert(controller.ProgressionStatusText.Contains("Deck 10"), "Combat scene should show initial run deck.");
        Assert(controller.RewardStatusText.Contains("Reward: none"), "Combat scene should show empty reward state.");
        Assert(controller.ShopStatusText.Contains("Shop: closed"), "Combat scene should show closed shop state.");
        Assert(controller.RunStatusText.Contains("Layer 1"), "Combat scene should show initial run layer.");
        Assert(controller.RunStatusText.Contains("Battle heat_rock_worm"), "Combat scene should show initial run encounter.");
        Assert(controller.FinaleStatusText.Contains("not started"), "Combat scene should show idle finale state.");

        controller.RequestPKeyForSmokeTest();
        Assert(controller.PKeyHintText.Contains("confirm Combat"), "First P key request should show confirmation state.");
        Assert(controller.TemptationStatusText.Contains("P touches 0"), "P key confirmation should not grant touch yet.");
        Assert(controller.TemptationStatusText.Contains("Marks 0 / Echo 0"), "P key confirmation should not grant marks yet.");

        controller.CancelPKeyForSmokeTest();
        Assert(controller.PKeyHintText.Contains("press P"), "P key cancel should clear confirmation hint.");
        Assert(controller.TemptationStatusText.Contains("P touches 0"), "P key cancel should not touch it.");
        Assert(controller.FeedbackText.Contains("PKeyConfirmationCanceled"), "P key cancel should show Core cancel event.");

        controller.StartCombat(12);
        controller.RequestPKeyForSmokeTest();
        controller.ConfirmPKeyForSmokeTest();
        Assert(controller.PKeyHintText.Contains("press P"), "P key confirm should clear confirmation hint.");
        Assert(controller.TemptationStatusText.Contains("P touches 1"), "P key confirm should increment touch count.");
        Assert(controller.TemptationStatusText.Contains("Marks 1 / Echo 0"), "P key confirm should show one heart mark.");
        Assert(controller.TemptationStatusText.Contains("Boss records 1"), "P key confirm should show combat boss record.");
        Assert(controller.FeedbackText.Contains("HeartMarkChanged"), "P key confirm should expose heart mark event.");

        controller.DragFirstEnemyCardToEnemyForSmokeTest();
        Assert(!controller.DragPreviewVisible, "Accepted drag play should clear the drag preview.");
        Assert(controller.PlayerStatusText.Contains("AP 2/3"), "Dragging a card to enemy should refresh action points.");
        Assert(controller.EnemyStatusText.Contains("HP 18/24"), "Dragging Ice Blade to enemy should refresh enemy health.");

        controller.StartCombat(12);
        controller.DragFirstEnemyCardToInvalidAreaForSmokeTest();
        Assert(!controller.DragPreviewVisible, "Invalid drag release should clear the drag preview.");
        Assert(controller.FeedbackText.Contains("Drag cancelled"), "Invalid drag release should show understandable feedback.");
        Assert(controller.EnemyStatusText.Contains("HP 24/24"), "Invalid drag release should not change enemy health.");

        controller.PlayFirstCardForSmokeTest();
        Assert(controller.PlayerStatusText.Contains("AP 2/3"), "Click fallback should still refresh action points.");
        Assert(controller.EnemyStatusText.Contains("HP 18/24"), "Click fallback should still refresh enemy health.");

        controller.PlayFirstCardWithInvalidTargetForSmokeTest();
        Assert(controller.FeedbackText.Contains("InvalidTarget"), "Invalid play should show Core rejection reason.");

        controller.EndTurnForSmokeTest();
        Assert(controller.PlayerStatusText.Contains("Turn 2"), "Ending turn should refresh turn number.");

        controller.StartCombat(12);
        controller.ApplyDepthHeatForSmokeTest();
        Assert(controller.HeatStatusText.Contains("Heat 8/100"), "Depth heat should refresh heat display.");
        Assert(controller.FeedbackText.Contains("HeatChanged"), "Depth heat should expose Core heat event in feedback.");

        controller.StartCombatWithIceBreathForSmokeTest();
        controller.ApplyDepthHeatForSmokeTest();
        controller.PlayFirstIceBreathForSmokeTest();
        Assert(controller.HeatStatusText.Contains("Heat 3/100"), "Ice Breath should refresh cooled heat display.");
        Assert(controller.FeedbackText.Contains("HeatChanged:-5"), "Ice Breath should expose cooling event in feedback.");

        controller.StartCombat(12);
        controller.EndTurnWithHeatForSmokeTest();
        Assert(controller.PlayerStatusText.Contains("Turn 2"), "Heated end turn should still advance the turn.");
        Assert(controller.HeatStatusText.Contains("Heat 7/100"), "Heated end turn should show turn-start and enemy heat increase.");

        controller.StartCombat(12);
        for (var index = 0; index < 7; index++)
        {
            controller.ApplyDepthHeatForSmokeTest();
        }
        Assert(controller.HeatStatusText.Contains("Stage Medium"), "Medium heat stage should be visible.");
        Assert(controller.HeatDangerText.Contains("medium heat"), "Medium heat danger text should be visible.");

        controller.StartCombat(12);
        for (var index = 0; index < 10; index++)
        {
            controller.ApplyDepthHeatForSmokeTest();
        }
        Assert(controller.HeatStatusText.Contains("Stage High"), "High heat stage should be visible.");
        Assert(controller.HeatDangerText.Contains("high heat"), "High heat danger text should be visible.");

        controller.StartCombat(12);
        for (var index = 0; index < 13; index++)
        {
            controller.ApplyDepthHeatForSmokeTest();
        }
        Assert(controller.HeatStatusText.Contains("Heat 100/100"), "Heat death should clamp heat display to 100.");
        Assert(controller.HeatStatusText.Contains("Stage Death"), "Heat death stage should be visible.");
        Assert(controller.DeathStatusText.Contains("Death pending: yes"), "Death pending prompt should be visible.");
        Assert(controller.DeathStatusText.Contains("HeatReachedMaximum"), "Heat death reason should be visible.");

        controller.ReviveWithPKeyForSmokeTest();
        Assert(controller.DeathStatusText.Contains("Death pending: no"), "P key revival should clear death pending prompt.");
        Assert(controller.HeatStatusText.Contains("Heat 30/100"), "P key revival should set heat to 30.");
        Assert(controller.TemptationStatusText.Contains("Marks 3 / Echo 0"), "P key revival should show three heart marks.");
        Assert(controller.TemptationStatusText.Contains("Boss records 2"), "P key revival should show death revival and dark card records.");

        controller.StartCombat(12);
        controller.ApplyDepthHeatForSmokeTest();
        controller.BeginShopForSmokeTest();
        Assert(controller.PKeyHintText.Contains("Shop: it waits"), "Shop visit should show restraint hint before touch.");
        controller.ShopClearHeatGiftForSmokeTest();
        Assert(controller.HeatStatusText.Contains("Heat 0/100"), "Shop clear heat gift should clear heat display.");
        Assert(controller.TemptationStatusText.Contains("Marks 1 / Echo 0"), "Shop gift should show one heart mark.");
        Assert(controller.PKeyHintText.Contains("Shop: it answered"), "Shop touch should show no echo hint.");
        controller.LeaveShopForSmokeTest();
        Assert(controller.TemptationStatusText.Contains("Marks 1 / Echo 0"), "Touched shop leave should not grant restraint echo.");

        controller.StartCombat(12);
        controller.BeginShopForSmokeTest();
        controller.LeaveShopForSmokeTest();
        Assert(controller.TemptationStatusText.Contains("Marks 0 / Echo 1"), "Untouched shop leave should grant restraint echo.");

        controller.StartCombat(12);
        controller.EventRestraintForSmokeTest();
        Assert(controller.TemptationStatusText.Contains("Marks 0 / Echo 1"), "Event refusal should grant restraint echo.");

        controller.StartCombat(12);
        controller.CompleteCombatForRewardSmokeTest();
        Assert(controller.PlayerStatusText.Contains("HP 60/60"), "Validation victory should leave player readable.");
        controller.GenerateRewardForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Gold 30"), "Combat reward should grant gold.");
        Assert(controller.RewardStatusText.Contains("Reward: open"), "Combat reward should show open reward choices.");
        controller.ClaimFirstRewardForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Deck 11"), "Claimed reward should add a deck card.");
        Assert(controller.RewardStatusText.Contains("Reward: claimed"), "Claimed reward should be marked claimed.");
        Assert(controller.FeedbackText.Contains("CombatRewardClaimed"), "Reward claim should expose Core reward event.");

        controller.StartCombat(12);
        controller.GrantShopGoldForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Gold 200"), "Validation gold should be visible before shop actions.");
        controller.BeginShopForSmokeTest();
        Assert(controller.ShopStatusText.Contains("Shop: open"), "Shop should open through Runtime.");
        Assert(controller.ShopStatusText.Contains("Cards 3/3"), "Shop should show three card items.");
        controller.BuyFirstShopCardForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Deck 11"), "Buying a shop card should add a deck card.");
        Assert(controller.ProgressionStatusText.Contains("Gold 170"), "Buying a shop card should spend gold.");
        Assert(controller.ShopStatusText.Contains("Cards 2/3"), "Purchased shop card should no longer be available.");
        controller.UpgradeFirstDeckCardForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Gold 120"), "Upgrading should spend gold.");
        Assert(controller.ProgressionStatusText.Contains("Upgraded 1"), "Upgrading should mark a deck card.");
        Assert(controller.ShopStatusText.Contains("Upgrade used"), "Shop should show upgrade service as used.");
        controller.RemoveSecondDeckCardForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Gold 80"), "Removing should spend gold.");
        Assert(controller.ProgressionStatusText.Contains("Deck 10"), "Removing should remove a deck card after the purchase.");
        Assert(controller.ShopStatusText.Contains("Remove used"), "Shop should show remove service as used.");
        controller.ShopDarkGiftForSmokeTest();
        Assert(controller.ProgressionStatusText.Contains("Deck 11"), "Dark shop gift should add a dark card.");
        Assert(controller.TemptationStatusText.Contains("Marks 1 / Echo 0"), "Dark shop gift should add one heart mark.");
        Assert(controller.PKeyHintText.Contains("Shop: it answered"), "Dark shop gift should mark this shop as touched.");

        controller.StartCombat(12);
        controller.CompleteRunEncounterForSmokeTest();
        Assert(controller.RunStatusText.Contains("Done"), "Completing a run encounter should update run status.");
        controller.ContinueRunForSmokeTest();
        Assert(controller.RunStatusText.Contains("Layer 2"), "Continuing run should advance to layer 2.");
        Assert(controller.RunStatusText.Contains("Battle cave_bat"), "Layer 2 should show cave bat encounter.");
        Assert(controller.HeatStatusText.Contains("Heat 8/100"), "Continuing run should apply depth heat.");
        controller.StartRunEncounterForSmokeTest();
        Assert(controller.EnemyStatusText.Contains("HP 18/18"), "Starting layer 2 encounter should spawn cave bat.");
        controller.CompleteRunEncounterForSmokeTest();
        controller.ContinueRunForSmokeTest();
        Assert(controller.RunStatusText.Contains("Layer 3"), "Continuing run should advance to event layer.");
        Assert(controller.RunStatusText.Contains("Event CrackedSupplyChest"), "Layer 3 should show cracked supply chest event.");
        controller.SelectCarefulEventForSmokeTest();
        Assert(controller.RunStatusText.Contains("Done"), "Resolving event should complete the run event.");
        Assert(controller.ProgressionStatusText.Contains("Gold 20"), "Careful chest event should grant gold through Runtime.");
        Assert(controller.HeatStatusText.Contains("Heat 26/100"), "Careful chest event should add heat after two dives.");

        controller.StartCombat(12);
        AdvanceRunToFinale(controller);
        Assert(controller.RunStatusText.Contains("Layer 9"), "Run should reach finale entrance.");
        Assert(controller.RunStatusText.Contains("Finale Entrance"), "Run should show finale entrance.");
        controller.DecideFinaleRouteForSmokeTest();
        Assert(controller.FinaleStatusText.Contains("Finale: Trial"), "Untouched finale should enter trial.");
        for (var index = 0; index < 5; index++)
        {
            controller.EndTurnForSmokeTest();
        }
        Assert(controller.FinaleStatusText.Contains("TrueEnding"), "Trial should reach true ending after five rounds.");
        Assert(controller.FeedbackText.Contains("FinaleEndingDecided"), "Trial ending should expose finale ending event.");

        controller.StartCombat(12);
        controller.RequestPKeyForSmokeTest();
        controller.ConfirmPKeyForSmokeTest();
        AdvanceRunToFinale(controller);
        controller.DecideFinaleRouteForSmokeTest();
        Assert(controller.FinaleStatusText.Contains("Finale: Boss"), "Touched finale should enter boss route.");
        Assert(controller.FinaleStatusText.Contains("HP 140/140"), "One heart mark should increase boss health.");
        Assert(controller.EnemyStatusText.Contains("HP 140/140"), "Boss enemy should be visible in combat status.");

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "combat_validation_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "combat_validation_640x360.png");

        controller.QueueFree();
        GD.Print("[CombatSceneSmokeValidation] Passed.");
        GetTree().Quit();
    }

    private static void AdvanceRunToFinale(CombatValidationController controller)
    {
        for (var layer = 1; layer < 9; layer++)
        {
            controller.CompleteRunEncounterForSmokeTest();
            controller.ContinueRunForSmokeTest();
        }
    }

    private async System.Threading.Tasks.Task SaveViewportScreenshot(Vector2I size, string fileName)
    {
        DisplayServer.WindowSetSize(size);
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        _controller.SetAnchorsPreset(LayoutPreset.FullRect);
        _controller.SetOffsetsPreset(LayoutPreset.FullRect);
        _controller.RefreshResponsiveLayoutForSmokeTest();
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        var outputPath = $"{outputDirectory}/{fileName}";
        var result = GetViewport().GetTexture().GetImage().SavePng(outputPath);
        Assert(result == Error.Ok, $"Could not save screenshot: {outputPath}. Error={result}");
        GD.Print($"[CombatSceneSmokeValidation] Screenshot saved: {outputPath}");
    }

    private void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[CombatSceneSmokeValidation] {message}");
        GetTree().Quit(1);
        throw new InvalidOperationException(message);
    }
}
