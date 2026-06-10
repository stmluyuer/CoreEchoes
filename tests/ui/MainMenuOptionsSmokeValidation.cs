using Godot;

/**
 * F011 主菜单选项入口冒烟验证。
 * 覆盖主菜单选项面板、二级小面板、语言小面板和关闭行为；不验证玩法规则。
 */
public partial class MainMenuOptionsSmokeValidation : Node
{
    private const string MainMenuScenePath = "res://scenes/main_menu.tscn";

    public override async void _Ready()
    {
        var mainMenu = Instantiate<MainMenu>(MainMenuScenePath);
        AddChild(mainMenu);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var optionsButton = GetRequired<Button>(mainMenu, "CenterPanel/Margin/VBox/OptionsButton");
        var optionsPanel = GetRequired<Control>(mainMenu, "OptionsPanel");
        var closeButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Header/CloseButton");
        var settingsButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Body/CategoryList/SettingsButton");
        var controlsButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Body/CategoryList/ControlsButton");
        var displayButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Body/CategoryList/DisplayButton");
        var languageButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Body/CategoryList/LanguageButton");
        var creditsButton = GetRequired<Button>(mainMenu, "OptionsPanel/Margin/VBox/Body/CategoryList/CreditsButton");
        var dragHandle = GetRequired<Control>(mainMenu, "OptionsPanel/Margin/VBox/Header/DragHandle");
        var settingsPanel = GetRequired<Control>(mainMenu, "SettingsPanel");
        var settingsDragHandle = GetRequired<Control>(mainMenu, "SettingsPanel/Margin/VBox/Header/DragHandle");
        var languagePanel = GetRequired<Control>(mainMenu, "LanguagePanel");
        var languageDragHandle = GetRequired<Control>(mainMenu, "LanguagePanel/Margin/VBox/Header/DragHandle");
        var controlsPanel = GetRequired<Control>(mainMenu, "ControlsPanel");
        var displayPanel = GetRequired<Control>(mainMenu, "DisplayPanel");
        var creditsPanel = GetRequired<Control>(mainMenu, "CreditsPanel");
        var autoButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/AutoLanguageButton");
        var chineseButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/ChineseLanguageButton");
        var englishButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/EnglishLanguageButton");

        Assert(!optionsPanel.Visible, "Options panel should start hidden.");
        Assert(!settingsPanel.Visible, "Settings panel should start hidden.");
        Assert(!languagePanel.Visible, "Language panel should start hidden.");

        optionsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(optionsPanel.Visible, "Options panel should open from the main menu.");
        Assert(!settingsPanel.Visible, "Opening options should not show the settings panel immediately.");
        Assert(!languagePanel.Visible, "Opening options should not show the language panel immediately.");
        Assert(dragHandle.MouseFilter == Control.MouseFilterEnum.Stop, "Drag handle should receive pointer input.");
        Assert(settingsDragHandle.MouseFilter == Control.MouseFilterEnum.Stop, "Settings drag handle should receive pointer input.");
        Assert(languageDragHandle.MouseFilter == Control.MouseFilterEnum.Stop, "Language drag handle should receive pointer input.");
        Assert(
            displayButton.GetIndex() < languageButton.GetIndex() && languageButton.GetIndex() < creditsButton.GetIndex(),
            "Language should sit between display and credits in the options list."
        );

        settingsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(settingsPanel.Visible, "Settings button should open a separate settings panel.");
        Assert(!languagePanel.Visible, "Settings panel should not immediately open language choices.");

        languageButton.EmitSignal(Button.SignalName.Pressed);
        Assert(languagePanel.Visible, "Options language button should open a separate language panel.");

        controlsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(controlsPanel.Visible, "Controls button should open a separate controls placeholder panel.");

        displayButton.EmitSignal(Button.SignalName.Pressed);
        Assert(displayPanel.Visible, "Display button should open a separate display placeholder panel.");

        creditsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(creditsPanel.Visible, "Credits button should open a separate credits placeholder panel.");

        chineseButton.EmitSignal(Button.SignalName.Pressed);
        Assert(TranslationServer.GetLocale() == LocalizationService.ChineseLanguage, "Chinese button should apply zh_CN locale.");

        englishButton.EmitSignal(Button.SignalName.Pressed);
        Assert(TranslationServer.GetLocale() == LocalizationService.EnglishLanguage, "English button should apply en locale.");

        autoButton.EmitSignal(Button.SignalName.Pressed);
        Assert(!string.IsNullOrWhiteSpace(TranslationServer.GetLocale()), "Auto button should apply a resolved locale.");

        closeButton.EmitSignal(Button.SignalName.Pressed);
        Assert(!optionsPanel.Visible, "Close button should hide the options panel.");
        Assert(!settingsPanel.Visible, "Closing options should hide the settings panel.");
        Assert(!languagePanel.Visible, "Closing options should hide the language panel.");
        Assert(!controlsPanel.Visible, "Closing options should hide the controls panel.");

        mainMenu.QueueFree();
        GD.Print("[MainMenuOptionsSmokeValidation] Passed.");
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

    private static T GetRequired<T>(Node root, string path)
        where T : Node
    {
        var node = root.GetNodeOrNull<T>(path);
        Assert(node is not null, $"Missing {typeof(T).Name} at {path}.");
        return node;
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[MainMenuOptionsSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
