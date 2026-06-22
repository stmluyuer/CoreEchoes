using Godot;

/// <summary>
/// 场景切换路由工具。
/// 由菜单、游戏场景控制器等 Runtime/UI 边界调用，统一校验 PackedScene 路径后再请求 Godot 切场景。
/// </summary>
public static class SceneRouter
{
    /// <summary>
    /// 当前项目默认主菜单场景路径。
    /// </summary>
    public const string MainMenuScenePath = "res://scenes/main_menu.tscn";

    /// <summary>
    /// 当前通用游戏占位场景路径；不代表正式战斗场景入口。
    /// </summary>
    public const string GameScenePath = "res://scenes/game_scene.tscn";

    /// <summary>
    /// 当前正式战斗场景路径。
    /// </summary>
    public const string CombatScenePath = "res://scenes/combat_scene.tscn";

    /// <summary>
    /// 主菜单开始游戏当前进入的正式玩法入口。
    /// </summary>
    public const string StartGameScenePath = CombatScenePath;

    /// <summary>
    /// 将语义路由转换为 Godot 场景路径。
    /// </summary>
    /// <param name="route">调用方希望进入的场景语义。</param>
    /// <returns>返回已知场景路径；未知路由返回空字符串，交给后续校验处理。</returns>
    public static string GetScenePath(SceneRoute route)
    {
        return route switch
        {
            SceneRoute.MainMenu => MainMenuScenePath,
            SceneRoute.Game => GameScenePath,
            SceneRoute.Combat => CombatScenePath,
            _ => string.Empty,
        };
    }

    /// <summary>
    /// 检查路径是否指向一个可加载的 PackedScene。
    /// </summary>
    /// <param name="scenePath">Godot 资源路径。</param>
    /// <returns>路径非空且资源存在时返回 true。</returns>
    public static bool SceneExists(string scenePath)
    {
        return !string.IsNullOrWhiteSpace(scenePath)
            && ResourceLoader.Exists(scenePath, "PackedScene");
    }

    /// <summary>
    /// 请求从当前场景进入正式玩法入口。
    /// </summary>
    /// <param name="requester">发起切换的 Godot 节点，用于取得所在 SceneTree。</param>
    /// <returns>返回 Godot 场景切换请求结果。</returns>
    public static Error RequestStartGame(Node requester)
    {
        return ChangeTo(requester, StartGameScenePath);
    }

    /// <summary>
    /// 请求从当前场景返回主菜单。
    /// </summary>
    /// <param name="requester">发起切换的 Godot 节点，用于取得所在 SceneTree。</param>
    /// <returns>返回 Godot 场景切换请求结果。</returns>
    public static Error RequestMainMenu(Node requester)
    {
        return ChangeTo(requester, MainMenuScenePath);
    }

    /// <summary>
    /// 发起一次受校验保护的场景切换。
    /// </summary>
    /// <param name="requester">发起切换的 Godot 节点。</param>
    /// <param name="scenePath">目标 PackedScene 资源路径。</param>
    /// <returns>返回 Godot 场景切换请求结果或本地校验错误。</returns>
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

        sceneTree.Root.GetNodeOrNull<RuntimeConsole>("RuntimeConsole")?.Close();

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
