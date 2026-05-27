using Godot;

/**
 * 场景切换路由工具。
 * 由菜单、游戏场景控制器等 Runtime/UI 边界调用，统一校验 PackedScene 路径后再请求 Godot 切场景。
 */
public static class SceneRouter
{
    public const string MainMenuScenePath = "res://scenes/main_menu.tscn";
    public const string GameScenePath = "res://scenes/game_scene.tscn";

    public static string GetScenePath(SceneRoute route)
    {
        return route switch
        {
            SceneRoute.MainMenu => MainMenuScenePath,
            SceneRoute.Game => GameScenePath,
            _ => string.Empty,
        };
    }

    public static bool SceneExists(string scenePath)
    {
        return !string.IsNullOrWhiteSpace(scenePath)
            && ResourceLoader.Exists(scenePath, "PackedScene");
    }

    public static Error RequestStartGame(Node requester)
    {
        return ChangeTo(requester, GameScenePath);
    }

    public static Error RequestMainMenu(Node requester)
    {
        return ChangeTo(requester, MainMenuScenePath);
    }

    public static Error ChangeTo(Node requester, string scenePath)
    {
        if (requester is null)
        {
            GD.PushError("[SceneRouter] Cannot change scene without a requester node.");
            return Error.InvalidParameter;
        }

        if (!SceneExists(scenePath))
        {
            GD.PushError($"[SceneRouter] Scene path does not exist or is not a PackedScene: {scenePath}");
            return Error.FileNotFound;
        }

        // 只通过调用节点所在的 SceneTree 发起切换，避免静态工具持有 Godot 节点状态。
        var sceneTree = requester.GetTree();
        if (sceneTree is null)
        {
            GD.PushError("[SceneRouter] Requester is not attached to a SceneTree.");
            return Error.Unconfigured;
        }

        var result = sceneTree.ChangeSceneToFile(scenePath);
        if (result == Error.Ok)
        {
            GD.Print($"[SceneRouter] Change scene requested: {scenePath}");
            return result;
        }

        GD.PushError($"[SceneRouter] Failed to change scene to {scenePath}. Error={result}");
        return result;
    }
}
