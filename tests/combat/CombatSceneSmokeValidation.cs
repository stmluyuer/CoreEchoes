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

        Assert(controller.HandButtonCount > 0, "Combat scene should create hand buttons.");
        Assert(
            controller.HandCardArtCount >= controller.HandButtonCount,
            "Combat scene should show card artwork for every hand card."
        );
        Assert(controller.PlayerStatusText.Contains("HP 60/60"), "Combat scene should show player health.");
        Assert(controller.EnemyStatusText.Contains("HP 24/24"), "Combat scene should show enemy health.");
        Assert(controller.EnemyStatusText.Contains("Intent attack 6"), "Combat scene should show enemy intent.");

        controller.PlayFirstCardForSmokeTest();
        Assert(controller.PlayerStatusText.Contains("AP 2/3"), "Playing a card should refresh action points.");
        Assert(controller.EnemyStatusText.Contains("HP 18/24"), "Playing Ice Blade should refresh enemy health.");

        controller.PlayFirstCardWithInvalidTargetForSmokeTest();
        Assert(controller.FeedbackText.Contains("InvalidTarget"), "Invalid play should show Core rejection reason.");

        controller.EndTurnForSmokeTest();
        Assert(controller.PlayerStatusText.Contains("Turn 2"), "Ending turn should refresh turn number.");

        await SaveViewportScreenshot(new Vector2I(1920, 1080), "combat_validation_1920x1080.png");
        await SaveViewportScreenshot(new Vector2I(640, 360), "combat_validation_640x360.png");

        controller.QueueFree();
        GD.Print("[CombatSceneSmokeValidation] Passed.");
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
    }
}
