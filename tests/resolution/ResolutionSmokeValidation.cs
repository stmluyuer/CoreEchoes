using Godot;

/**
 * 分辨率自适应冒烟验证入口。
 * 挂在 resolution_smoke_validation 场景根节点上，确认全局拉伸配置和关键 UI 锚点适合多分辨率窗口。
 */
public partial class ResolutionSmokeValidation : Node
{
    private const string MainMenuScenePath = "res://scenes/main_menu.tscn";
    private const string HudScenePath = "res://ui/hud/hud.tscn";
    private const string PauseMenuScenePath = "res://ui/menus/pause_menu.tscn";

    public override void _Ready()
    {
        AssertProjectSetting("display/window/size/viewport_width", 1920);
        AssertProjectSetting("display/window/size/viewport_height", 1080);
        AssertProjectSetting("display/window/size/min_width", 640);
        AssertProjectSetting("display/window/size/min_height", 360);
        AssertProjectSetting("display/window/stretch/mode", "canvas_items");
        AssertProjectSetting("display/window/stretch/aspect", "expand");

        var mainMenu = Instantiate<Control>(MainMenuScenePath);
        AddChild(mainMenu);
        AssertFullRect(mainMenu, "Main menu root");
        AssertFullRect(mainMenu.GetNode<Control>("Background"), "Main menu background");
        AssertCentered(mainMenu.GetNode<Control>("CenterPanel"), "Main menu center panel");
        mainMenu.QueueFree();

        var hud = Instantiate<Control>(HudScenePath);
        AddChild(hud);
        AssertFullRect(hud, "HUD root");
        AssertFullWidthTop(hud.GetNode<Control>("TopBar"), "HUD top bar");
        AssertBottomRight(hud.GetNode<Control>("StatusPanel"), "HUD status panel");
        AssertBottomCenter(hud.GetNode<Control>("ToastPanel"), "HUD toast panel");
        AssertFullRect(hud.GetNode<Control>("ModalOverlay"), "HUD modal overlay");
        hud.QueueFree();

        var pauseMenu = Instantiate<Control>(PauseMenuScenePath);
        AddChild(pauseMenu);
        AssertFullRect(pauseMenu, "Pause menu root");
        AssertFullRect(pauseMenu.GetNode<Control>("Dimmer"), "Pause menu dimmer");
        AssertCentered(pauseMenu.GetNode<Control>("Dimmer/Panel"), "Pause menu panel");
        pauseMenu.QueueFree();

        GD.Print("[ResolutionSmokeValidation] Passed.");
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

    private static void AssertProjectSetting(string settingPath, int expected)
    {
        var actual = ProjectSettings.GetSetting(settingPath).AsInt32();
        Assert(actual == expected, $"Expected {settingPath}={expected}, got {actual}.");
    }

    private static void AssertProjectSetting(string settingPath, string expected)
    {
        var actual = ProjectSettings.GetSetting(settingPath).AsString();
        Assert(actual == expected, $"Expected {settingPath}={expected}, got {actual}.");
    }

    private static void AssertFullRect(Control control, string label)
    {
        AssertAnchors(control, label, 0.0f, 0.0f, 1.0f, 1.0f);
    }

    private static void AssertCentered(Control control, string label)
    {
        AssertAnchors(control, label, 0.5f, 0.5f, 0.5f, 0.5f);
    }

    private static void AssertFullWidthTop(Control control, string label)
    {
        AssertAnchors(control, label, 0.0f, 0.0f, 1.0f, 0.0f);
    }

    private static void AssertBottomRight(Control control, string label)
    {
        AssertAnchors(control, label, 1.0f, 1.0f, 1.0f, 1.0f);
    }

    private static void AssertBottomCenter(Control control, string label)
    {
        AssertAnchors(control, label, 0.5f, 1.0f, 0.5f, 1.0f);
    }

    private static void AssertAnchors(
        Control control,
        string label,
        float left,
        float top,
        float right,
        float bottom
    )
    {
        Assert(Mathf.IsEqualApprox(control.AnchorLeft, left), $"{label} AnchorLeft should be {left}, got {control.AnchorLeft}.");
        Assert(Mathf.IsEqualApprox(control.AnchorTop, top), $"{label} AnchorTop should be {top}, got {control.AnchorTop}.");
        Assert(Mathf.IsEqualApprox(control.AnchorRight, right), $"{label} AnchorRight should be {right}, got {control.AnchorRight}.");
        Assert(Mathf.IsEqualApprox(control.AnchorBottom, bottom), $"{label} AnchorBottom should be {bottom}, got {control.AnchorBottom}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[ResolutionSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
