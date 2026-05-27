using Godot;

/**
 * UI 系统冒烟验证入口。
 * 挂在 ui_smoke_validation 场景根节点上，确认 HUD、暂停菜单、主题和 UI 图集可加载并能完成基础交互。
 */
public partial class UiSmokeValidation : Node
{
    private const string HudScenePath = "res://ui/hud/hud.tscn";
    private const string PauseMenuScenePath = "res://ui/menus/pause_menu.tscn";

    public override void _Ready()
    {
        Assert(ResourceLoader.Exists(HudScenePath, "PackedScene"), "HUD scene is missing.");
        Assert(ResourceLoader.Exists(PauseMenuScenePath, "PackedScene"), "Pause menu scene is missing.");
        Assert(ResourceLoader.Exists("res://ui/common/default_theme.tres", "Theme"), "Default UI theme is missing.");
        Assert(
            ResourceLoader.Exists("res://assets/ui/rpg_ui_pack/franuka_rpg_ui_2x.png", "Texture2D"),
            "RPG UI texture atlas is missing."
        );

        var hud = Instantiate<HUD>(HudScenePath);
        AddChild(hud);

        // 只验证 UI 展示与请求链路，不在冒烟场景中模拟正式玩法裁定。
        hud.ApplyMockState("Test Area", "Read-only state", "No rule changes.");
        hud.ShowToast("Toast ready.");
        hud.ShowModal("Confirm", "Cancel closes this modal only.");
        Assert(hud.IsModalOpen(), "HUD modal should open.");
        hud.CloseModal();
        Assert(!hud.IsModalOpen(), "HUD modal should close.");
        hud.QueueFree();

        var pauseMenu = Instantiate<PauseMenu>(PauseMenuScenePath);
        AddChild(pauseMenu);
        pauseMenu.Open();
        Assert(pauseMenu.Visible, "Pause menu should open.");
        pauseMenu.Close();
        Assert(!pauseMenu.Visible, "Pause menu should close.");
        pauseMenu.QueueFree();

        GD.Print("[UiSmokeValidation] Passed.");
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

        GD.PushError($"[UiSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
