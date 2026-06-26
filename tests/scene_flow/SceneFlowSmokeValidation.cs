using Godot;

/**
 * 场景流冒烟验证入口。
 * 挂在 scene_flow_smoke_validation 场景根节点上，确认路由路径、主菜单和正式战斗场景的关键节点可加载。
 */
public partial class SceneFlowSmokeValidation : Node
{
    public override void _Ready()
    {
        AssertScenePath(SceneRoute.MainMenu, SceneRouter.MainMenuScenePath);
        AssertScenePath(SceneRoute.Combat, SceneRouter.CombatScenePath);
        Assert(
            SceneRouter.GetScenePath(SceneRoute.Combat) == SceneRouter.StartGameScenePath,
            "Start game should point to the formal combat scene."
        );
        AssertMissingScenePathIsRejected();

        var mainMenu = Instantiate<MainMenu>(SceneRouter.MainMenuScenePath);
        Assert(
            mainMenu.GetNodeOrNull<Button>(mainMenu.StartButtonPath) is not null,
            "Main menu is missing StartButton."
        );
        mainMenu.QueueFree();

        var combatScene = Instantiate<CombatSceneController>(SceneRouter.CombatScenePath);
        Assert(
            combatScene.GetNodeOrNull<BattleHud>(combatScene.BattleHudPath) is not null,
            "Combat scene is missing BattleHud."
        );
        Assert(
            combatScene.GetNodeOrNull<Button>(combatScene.ReturnButtonPath) is not null,
            "Combat scene is missing ReturnToMenuButton."
        );
        AddChild(combatScene);
        Assert(combatScene.HasStartedCombatForSmokeTest, "Combat scene should start default combat on ready.");
        Assert(
            combatScene.PlayerStatusTextForSmokeTest.Contains("HP 60/60"),
            "Combat scene should feed the formal HUD with a default combat snapshot."
        );
        combatScene.QueueFree();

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
