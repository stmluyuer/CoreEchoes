using System;
using EarthcoreEchoes.Core.Combat;
using Godot;

/// <summary>
/// 按钮式调试面板冒烟验证。
/// 只覆盖开发期 HUD 面板入口和现有 Runtime debug target 转发，不验证正式 HUD 全量视觉。
/// </summary>
public partial class DebugCommandPanelSmokeValidation : Control
{
    private const string BattleHudScenePath = "res://ui/combat/battle_hud.tscn";
    private const string ResultFileName = "debug_command_panel_smoke_result.txt";

    public override async void _Ready()
    {
        try
        {
            await RunSmoke();
        }
        catch (Exception exception)
        {
            WriteResult($"FAILED\n{exception}");
            GD.PushError($"[DebugCommandPanelSmokeValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private async System.Threading.Tasks.Task RunSmoke()
    {
        LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.EnglishLanguage });
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);

        var packedScene = ResourceLoader.Load<PackedScene>(BattleHudScenePath);
        Assert(packedScene is not null, $"Could not load PackedScene: {BattleHudScenePath}");
        var hud = packedScene.Instantiate<BattleHud>();
        Assert(hud is not null, "Battle HUD scene root should be BattleHud.");
        hud.SetAnchorsPreset(LayoutPreset.FullRect);
        hud.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(hud);

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        hud.StartNewRunForSmokeTest(12);
        Assert(hud.DebugCommandToggleVisibleForSmokeTest, "Debug command toggle should be visible in editor/debug HUD runs.");
        Assert(hud.DebugCommandButtonCountForSmokeTest >= 14, "Debug command panel should expose the basic button command set.");
        hud.ToggleDebugCommandPanelForSmokeTest();
        Assert(hud.DebugCommandPanelVisibleForSmokeTest, "Debug command panel should open from the HUD toggle.");

        var initialDeckCount = hud.SnapshotForSmokeTest.Progression.Deck.Count;
        hud.PressDebugCommandForSmokeTest("snapshot_save");
        Assert(hud.DebugCommandStatusForSmokeTest.Contains("checkpoint saved"), "Debug panel should save a Runtime checkpoint.");

        hud.PressDebugCommandForSmokeTest("deck_add_frost");
        Assert(hud.SnapshotForSmokeTest.Progression.Deck.Count == initialDeckCount + 1, "Debug panel should add a deck card through Runtime.");
        hud.PressDebugCommandForSmokeTest("mark_add");
        Assert(hud.SnapshotForSmokeTest.Temptation.HeartMarks == 1, "Debug panel should add a heart mark through Runtime.");
        hud.PressDebugCommandForSmokeTest("echo_add");
        Assert(hud.SnapshotForSmokeTest.Temptation.RestraintEcho == 1, "Debug panel should add restraint echo through Runtime.");
        hud.PressDebugCommandForSmokeTest("shop_open");
        Assert(hud.SnapshotForSmokeTest.Progression.Shop.IsActive, "Debug panel should open the shop through Runtime.");

        hud.PressDebugCommandForSmokeTest("snapshot_restore");
        Assert(hud.SnapshotForSmokeTest.Progression.Deck.Count == initialDeckCount, "Debug panel should restore the checkpoint deck state.");
        Assert(!hud.SnapshotForSmokeTest.Progression.Shop.IsActive, "Debug panel checkpoint restore should close the debug-opened shop.");

        hud.PressDebugCommandForSmokeTest("combat_win");
        Assert(hud.SnapshotForSmokeTest.Progression.Reward.IsAvailable, "Debug panel combat win should enter the reward chain.");
        hud.PressDebugCommandForSmokeTest("run_next");
        Assert(hud.SnapshotForSmokeTest.Run.CurrentLayer == 2, "Debug panel run next should advance to the next layer.");
        hud.PressDebugCommandForSmokeTest("finale_enter");
        Assert(hud.SnapshotForSmokeTest.Finale.Phase is FinalePhase.Boss or FinalePhase.Trial, "Debug panel should enter the finale route through Runtime.");

        hud.ToggleDebugCommandPanelForSmokeTest();
        Assert(!hud.DebugCommandPanelVisibleForSmokeTest, "Debug command panel should close from the HUD toggle.");

        hud.QueueFree();
        WriteResult("PASSED");
        GD.Print("[DebugCommandPanelSmokeValidation] Passed.");
        GetTree().Quit();
    }

    private void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[DebugCommandPanelSmokeValidation] {message}");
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
