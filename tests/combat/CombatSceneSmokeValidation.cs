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
            controller.HandCardArtCount >= controller.HandButtonCount,
            "Combat scene should show card artwork for every hand card."
        );
        Assert(controller.PlayerStatusText.Contains("HP 60/60"), "Combat scene should show player health.");
        Assert(controller.EnemyStatusText.Contains("HP 24/24"), "Combat scene should show enemy health.");
        Assert(controller.EnemyStatusText.Contains("Intent attack 6"), "Combat scene should show enemy intent.");
        Assert(controller.HeatStatusText.Contains("Heat 0/100"), "Combat scene should show initial heat.");
        Assert(controller.HeatStatusText.Contains("Stage Low"), "Combat scene should show low heat stage.");
        Assert(controller.HeatDangerText.Contains("stable"), "Combat scene should show stable heat danger text.");
        Assert(controller.DeathStatusText.Contains("Death pending: no"), "Combat scene should show idle death handoff state.");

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
        Assert(controller.HeatStatusText.Contains("Heat 4/100"), "Heated end turn should show turn-start heat increase.");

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

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "combat_validation_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "combat_validation_640x360.png");

        controller.QueueFree();
        GD.Print("[CombatSceneSmokeValidation] Passed.");
        GetTree().Quit();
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
