using System;
using EarthcoreEchoes.Core.Combat;
using Godot;

/// <summary>
/// 正式战斗 HUD 首版冒烟验证。
/// 覆盖快照展示、P 键鼠标 / 键盘边界和中文低语首版表现。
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
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);

        Assert(ResourceLoader.Exists(BattleHudScenePath, "PackedScene"), "Battle HUD scene is missing.");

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

        var snapshot = _hud.StartDefaultCombatForSmokeTest(12);
        Assert(snapshot.Outcome == CombatOutcome.InProgress, "Default combat should start.");
        Assert(_hud.PlayerStatusText.Contains("HP 60/60"), "HUD should show player health.");
        Assert(_hud.PlayerStatusText.Contains("护盾 0"), "HUD should show player block.");
        Assert(_hud.HeatStatusText.Contains("热值 0/100"), "HUD should show initial heat.");
        Assert(_hud.ActionStatusText.Contains("AP 3/3"), "HUD should show action points.");
        Assert(_hud.EnemyStatusText.Contains("HP 24/24"), "HUD should show enemy health.");
        Assert(_hud.EnemyStatusText.Contains("Intent attack 6"), "HUD should show enemy intent.");
        Assert(_hud.HandCardCount > 0, "HUD should create hand cards.");
        Assert(!_hud.HeartMarkVisible, "HUD should hide heart marks before first touch.");
        Assert(!_hud.RestraintEchoVisible, "HUD should hide restraint echo before it is gained.");
        Assert(_hud.PKeyHintText.Contains("键盘 P"), "HUD should show keyboard P hint.");
        Assert(_hud.WhisperText.Contains("角落"), "HUD should show idle whisper.");

        _hud.ClickPKeyForSmokeTest();
        Assert(_hud.FeedbackText.Contains("鼠标"), "Mouse click on P key should only show a warning.");
        Assert(!_hud.HeartMarkVisible, "Mouse click on P key should not grant marks.");

        _hud.RequestPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("等待确认"), "Keyboard P should request Core confirmation.");
        Assert(_hud.FeedbackText.Contains("PKeyConfirmationRequested"), "Keyboard P should expose Core confirmation event.");
        Assert(!_hud.HeartMarkVisible, "Confirmation prompt should not grant marks yet.");

        _hud.CancelPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("键盘 P"), "Cancel should return to keyboard P hint.");
        Assert(_hud.FeedbackText.Contains("PKeyConfirmationCanceled"), "Cancel should expose Core cancel event.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.RequestPKeyForSmokeTest();
        Assert(_hud.PKeyHintText.Contains("等待确认"), "Fresh combat should request first P key confirmation.");
        _hud.ConfirmPKeyForSmokeTest();
        Assert(_hud.HeartMarkVisible, "Confirmed P key touch should show heart marks.");
        Assert(_hud.FeedbackText.Contains("HeartMarkChanged"), "Confirmed P key touch should expose heart mark event.");

        _hud.StartDefaultCombatForSmokeTest(12);
        for (var index = 0; index < 9; index++)
        {
            _hud.ApplyRuntimeResultForSmokeTestApplyDepthHeat();
        }

        Assert(_hud.HeatStatusText.Contains("热值 72/100"), "HUD should show high heat after depth heat.");
        Assert(_hud.WhisperText.Contains("太热"), "High heat should show Chinese whisper.");
        Assert(_hud.PKeyDangerVisible, "High heat should push P key into danger style.");

        _hud.StartDefaultCombatForSmokeTest(12);
        _hud.BeginAndLeaveShopForSmokeTest();
        Assert(_hud.RestraintEchoVisible, "Leaving shop untouched should show restraint echo.");
        Assert(_hud.WhisperText.Contains("冷蓝"), "Restraint echo should show Chinese echo whisper.");

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "battle_hud_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(1280, 720), "battle_hud_1280x720.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "battle_hud_640x360.png");

        _hud.QueueFree();
        WriteResult("PASSED");
        GD.Print("[BattleHudSmokeValidation] Passed.");
        GetTree().Quit();
    }

    private async System.Threading.Tasks.Task SaveViewportScreenshot(Vector2I size, string fileName)
    {
        DisplayServer.WindowSetSize(size);
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        _hud.SetAnchorsPreset(LayoutPreset.FullRect);
        _hud.SetOffsetsPreset(LayoutPreset.FullRect);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        var outputPath = $"{outputDirectory}/{fileName}";
        var result = GetViewport().GetTexture().GetImage().SavePng(outputPath);
        Assert(result == Error.Ok, $"Could not save screenshot: {outputPath}. Error={result}");
        GD.Print($"[BattleHudSmokeValidation] Screenshot saved: {outputPath}");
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
