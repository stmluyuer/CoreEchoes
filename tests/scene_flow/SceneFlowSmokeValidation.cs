using Godot;

/**
 * 场景流冒烟验证入口。
 * 挂在 scene_flow_smoke_validation 场景根节点上，确认路由路径、主菜单和游戏占位场景的关键节点可加载。
 */
public partial class SceneFlowSmokeValidation : Node
{
    public override void _Ready()
    {
        AssertScenePath(SceneRoute.MainMenu, SceneRouter.MainMenuScenePath);
        AssertScenePath(SceneRoute.Game, SceneRouter.GameScenePath);
        AssertMissingScenePathIsRejected();

        var mainMenu = Instantiate<MainMenu>(SceneRouter.MainMenuScenePath);
        Assert(
            mainMenu.GetNodeOrNull<Button>(mainMenu.StartButtonPath) is not null,
            "Main menu is missing StartButton."
        );
        mainMenu.QueueFree();

        var gameScene = Instantiate<GameSceneController>(SceneRouter.GameScenePath);
        Assert(
            gameScene.GetNodeOrNull<Button>("CanvasLayer/Overlay/ReturnToMenuButton") is not null,
            "Game scene is missing ReturnToMenuButton."
        );
        Assert(gameScene.GetNodeOrNull<HUD>("CanvasLayer/Overlay/HUD") is not null, "Game scene is missing HUD.");
        Assert(
            gameScene.GetNodeOrNull<PauseMenu>("CanvasLayer/Overlay/PauseMenu") is not null,
            "Game scene is missing PauseMenu."
        );
        gameScene.QueueFree();

        GD.Print("[SceneFlowSmokeValidation] Passed.");
    }

    private void AssertScenePath(SceneRoute route, string expectedPath)
    {
        Assert(SceneRouter.GetScenePath(route) == expectedPath, $"Route {route} points to the wrong scene.");
        Assert(SceneRouter.SceneExists(expectedPath), $"Scene path is missing or not a PackedScene: {expectedPath}");
    }

    private void AssertMissingScenePathIsRejected()
    {
        Assert(
            !SceneRouter.SceneExists("res://scenes/missing_scene.tscn"),
            "Missing scene path should not pass SceneRouter.SceneExists."
        );
    }

    private static T Instantiate<T>(string scenePath)
        where T : Node
    {
        // 加载并实例化目标场景根节点，验证脚本绑定和根节点类型是否符合预期。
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

        GD.PushError($"[SceneFlowSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
