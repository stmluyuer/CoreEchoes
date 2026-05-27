using Godot;

/**
 * 暂停流程冒烟验证入口。
 * 挂在 pause_flow_smoke_validation 场景根节点上，确认 Runtime 统一切换暂停状态、菜单显示和 Modal 取消优先级。
 */
public partial class PauseFlowSmokeValidation : Node
{
    private const string GameScenePath = "res://scenes/game_scene.tscn";

    public override void _Ready()
    {
        var sceneTree = GetTree();
        sceneTree.Paused = false;

        var gameScene = Instantiate<GameSceneController>(GameScenePath);
        AddChild(gameScene);

        var pauseMenu = gameScene.GetNodeOrNull<PauseMenu>(gameScene.PauseMenuPath);
        var hud = gameScene.GetNodeOrNull<HUD>(gameScene.HudPath);

        Assert(pauseMenu is not null, "Game scene is missing PauseMenu.");
        Assert(hud is not null, "Game scene is missing HUD.");
        Assert(!gameScene.IsPaused, "Game scene should start unpaused.");
        Assert(!sceneTree.Paused, "SceneTree should start unpaused.");
        Assert(!pauseMenu.Visible, "Pause menu should start closed.");

        gameScene._UnhandledInput(new InputEventAction { Action = InputActions.Pause, Pressed = true });
        Assert(gameScene.IsPaused, "Pause input should set Runtime paused state.");
        Assert(sceneTree.Paused, "Pause input should pause the SceneTree.");
        Assert(pauseMenu.Visible, "Pause input should open the pause menu.");

        gameScene._UnhandledInput(new InputEventAction { Action = InputActions.Pause, Pressed = true });
        Assert(!gameScene.IsPaused, "Pause input while paused should resume.");
        Assert(!sceneTree.Paused, "Resume should unpause the SceneTree.");
        Assert(!pauseMenu.Visible, "Resume should close the pause menu.");

        gameScene.RequestPause();
        Assert(gameScene.IsPaused, "RequestPause should set Runtime paused state.");
        hud.ShowModal("Confirm", "Cancel closes this modal only.");
        hud._UnhandledInput(new InputEventAction { Action = InputActions.Cancel, Pressed = true });
        Assert(!hud.IsModalOpen(), "Cancel should close an open HUD modal.");
        Assert(gameScene.IsPaused, "Closing a modal should not resume the paused game.");

        gameScene.RequestResume();
        Assert(!gameScene.IsPaused, "RequestResume should clear Runtime paused state.");
        Assert(!sceneTree.Paused, "RequestResume should unpause the SceneTree.");

        gameScene.QueueFree();
        GD.Print("[PauseFlowSmokeValidation] Passed.");
    }

    private static T Instantiate<T>(string scenePath)
        where T : Node
    {
        var packedScene = ResourceLoader.Load<PackedScene>(scenePath);
        Assert(packedScene is not null, $"Could not load PackedScene: {scenePath}");

        var instance = packedScene.Instantiate();
        Assert(instance is T, $"Scene root at {scenePath} should be {typeof(T).Name}, got {instance.GetType().Name}.");
        return (T)instance;
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        var sceneTree = (SceneTree)Engine.GetMainLoop();
        sceneTree.Paused = false;
        GD.PushError($"[PauseFlowSmokeValidation] {message}");
        sceneTree.Quit(1);
    }
}
