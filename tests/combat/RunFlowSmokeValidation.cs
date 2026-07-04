using System;
using EarthcoreEchoes.Core.Combat;
using Godot;

/// <summary>
/// 正式 HUD 完整 Run 冒烟。
/// 使用验证入口快速结束战斗，其余奖励、事件、商店、下潜和终局都走正式流程按钮。
/// </summary>
public partial class RunFlowSmokeValidation : Control
{
    private const string BattleHudScenePath = "res://ui/combat/battle_hud.tscn";
    private const string ResultFileName = "run_flow_smoke_result.txt";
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
            GD.PushError($"[RunFlowSmokeValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private async System.Threading.Tasks.Task RunSmoke()
    {
        var packed = ResourceLoader.Load<PackedScene>(BattleHudScenePath);
        Assert(packed is not null, "Battle HUD scene is missing.");
        _hud = packed.Instantiate<BattleHud>();
        _hud.SetAnchorsPreset(LayoutPreset.FullRect);
        _hud.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_hud);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        // 全程克制路线：9 层流程必须通过正式 HUD 动作抵达真结局。
        _hud.StartNewRunForSmokeTest(16);
        await AdvanceHudToFinale(saveShopScreenshots: true);
        Assert(_hud.HasFlowActionForSmokeTest("enter_finale"), "Finale entrance action should be visible.");
        _hud.PressFlowActionForSmokeTest("enter_finale");
        Assert(_hud.SnapshotForSmokeTest.Finale.Route == RunFinaleRoute.Trial, "Untouched run should enter trial.");
        Assert(!_hud.HasFlowActionForSmokeTest("advance_trial"), "Trial should use normal combat controls instead of a hold-round action.");
        Assert(_hud.HandCardCount > 0, "Trial should expose normal hand cards.");
        for (var round = 0; round < FinaleTrialState.RequiredCompletedRounds; round++)
        {
            _hud.EndTurnForSmokeTest();
        }

        Assert(_hud.SnapshotForSmokeTest.Finale.Ending == FinaleEndingType.TrueEnding, "Untouched run should reach true ending.");
        Assert(_hud.HasFlowActionForSmokeTest("return_menu"), "Ending should expose return-to-menu action.");

        // 触碰路线：验证键盘 P 确认、Boss 路线和 Boss 胜利结局。
        _hud.StartNewRunForSmokeTest(17);
        _hud.RequestPKeyForSmokeTest();
        _hud.ConfirmPKeyForSmokeTest();
        Assert(_hud.SnapshotForSmokeTest.Temptation.HeartMarks == 1, "Confirmed P key should add one heart mark.");
        await AdvanceHudToFinale(saveShopScreenshots: false);
        _hud.PressFlowActionForSmokeTest("enter_finale");
        Assert(_hud.SnapshotForSmokeTest.Finale.Route == RunFinaleRoute.Boss, "Touched run should enter boss route.");
        _hud.CompleteCurrentCombatForRunSmokeTest();
        Assert(_hud.SnapshotForSmokeTest.Finale.Ending == FinaleEndingType.IncompleteTruth, "Boss victory should reach incomplete truth ending.");
        Assert(_hud.HandCardCount == 0, "Ending should hide combat hand cards to avoid misleading the next action.");

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "run_flow_ending_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(1280, 720), "run_flow_ending_1280x720.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "run_flow_ending_640x360.png");

        WriteResult("PASSED");
        GD.Print("[RunFlowSmokeValidation] Passed.");
        GetTree().Quit();
    }

    private async System.Threading.Tasks.Task AdvanceHudToFinale(bool saveShopScreenshots)
    {
        var shopScreenshotSaved = false;
        var eventScreenshotSaved = false;
        while (_hud.SnapshotForSmokeTest.Run.CurrentLayer < 9)
        {
            var snapshot = _hud.SnapshotForSmokeTest;
            switch (snapshot.Run.EncounterType)
            {
                case RunEncounterType.NormalCombat:
                case RunEncounterType.EliteCombat:
                    _hud.CompleteCurrentCombatForRunSmokeTest();
                    Assert(_hud.HasFlowActionForSmokeTest("skip_reward"), $"Reward action missing on layer {snapshot.Run.CurrentLayer}.");
                    _hud.PressFlowActionForSmokeTest("skip_reward");
                    Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer + 1, $"Reward should auto-continue after layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Event:
                    var action = snapshot.Run.EventId switch
                    {
                        RunEventId.CrackedSupplyChest => "event_careful",
                        RunEventId.TrappedExplorer => "event_leave",
                        RunEventId.SilentAltar => "event_ignore",
                        _ => throw new InvalidOperationException("Unknown event in default run."),
                    };
                    Assert(_hud.EventPageVisibleForSmokeTest, $"Event page should be visible on layer {snapshot.Run.CurrentLayer}.");
                    Assert(_hud.EventPageUsesExistingArtForSmokeTest, "Event page should use the project's existing event art.");
                    Assert(_hud.EventOptionsUseVerticalLayoutForSmokeTest, "Event options should use a vertical STS-style layout.");
                    Assert(_hud.EventOptionButtonCountForSmokeTest >= 2, "Event page should expose multiple event options.");
                    Assert(_hud.HasFlowActionForSmokeTest(action), $"Event action missing on layer {snapshot.Run.CurrentLayer}.");
                    if (saveShopScreenshots && !eventScreenshotSaved)
                    {
                        await SaveViewportScreenshot(new Vector2I(1920, 1080), "run_flow_event_1920x1080.png");
                        await SaveViewportScreenshot(new Vector2I(1280, 720), "run_flow_event_1280x720.png");
                        await SaveViewportScreenshot(new Vector2I(640, 360), "run_flow_event_640x360.png");
                        eventScreenshotSaved = true;
                    }
                    _hud.PressFlowActionForSmokeTest(action);
                    Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer + 1, $"Event should auto-continue after layer {snapshot.Run.CurrentLayer}.");
                    break;
                case RunEncounterType.Shop:
                    Assert(_hud.HasFlowActionForSmokeTest("leave_shop"), $"Shop leave missing on layer {snapshot.Run.CurrentLayer}.");
                    Assert(_hud.FlowActionCountForSmokeTest >= 4, "Shop should expose stock and leave actions.");
                    Assert(_hud.ShopCardsUseHandCardTemplateForSmokeTest, $"Shop stock should use card buttons on layer {snapshot.Run.CurrentLayer}.");
                    Assert(!_hud.HasFlowActionForSmokeTest("shop_upgrade"), $"Shop upgrade action should be hidden on layer {snapshot.Run.CurrentLayer}.");
                    Assert(!_hud.HasFlowActionForSmokeTest("shop_remove"), $"Shop remove action should be hidden on layer {snapshot.Run.CurrentLayer}.");
                    if (saveShopScreenshots && !shopScreenshotSaved)
                    {
                        await SaveViewportScreenshot(new Vector2I(1920, 1080), "run_flow_shop_1920x1080.png");
                        await SaveViewportScreenshot(new Vector2I(1280, 720), "run_flow_shop_1280x720.png");
                        await SaveViewportScreenshot(new Vector2I(640, 360), "run_flow_shop_640x360.png");
                        shopScreenshotSaved = true;
                    }
                    _hud.PressFlowActionForSmokeTest("leave_shop");
                    Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer + 1, $"Shop leave should auto-continue after layer {snapshot.Run.CurrentLayer}.");
                    break;
                default:
                    throw new InvalidOperationException($"Unexpected encounter before finale: {snapshot.Run.EncounterType}.");
            }

            if (_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer)
            {
                Assert(_hud.HasFlowActionForSmokeTest("continue_run"), $"Continue action missing after layer {snapshot.Run.CurrentLayer}.");
                _hud.PressFlowActionForSmokeTest("continue_run");
            }
        }
    }

    private async System.Threading.Tasks.Task SaveViewportScreenshot(Vector2I size, string fileName)
    {
        DisplayServer.WindowSetSize(size);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);
        var error = GetViewport().GetTexture().GetImage().SavePng($"{outputDirectory}/{fileName}");
        Assert(error == Error.Ok, $"Could not save screenshot {fileName}: {error}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);
        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }
}
