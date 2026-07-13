using Godot;

/**
 * F011 主菜单选项入口冒烟验证。
 * 覆盖主菜单选项面板、设置小面板、语言小面板、显示设置和关闭行为；不验证玩法规则。
 */
public partial class MainMenuOptionsSmokeValidation : Node
{
    private const string MainMenuScenePath = "res://scenes/main_menu.tscn";
    private const string ResultFileName = "main_menu_options_smoke_result.txt";

    public override async void _Ready()
    {
        try
        {
            await RunSmoke();
            WriteResult("PASSED");
            GD.Print("[MainMenuOptionsSmokeValidation] Passed.");
            GetTree().Quit();
        }
        catch (System.Exception exception)
        {
            WriteResult($"FAILED\n{exception}");
            GD.PushError($"[MainMenuOptionsSmokeValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private async System.Threading.Tasks.Task RunSmoke()
    {
        var originalSettings = UserSettingsStore.Load();
        var originalWindowMode = DisplayServer.WindowGetMode();
        var originalBorderless = DisplayServer.WindowGetFlag(DisplayServer.WindowFlags.Borderless);
        var originalWindowSize = DisplayServer.WindowGetSize();
        UserSettingsStore.Save(UserSettings.Default with { Language = LocalizationService.EnglishLanguage });
        var mainMenu = Instantiate<MainMenu>(MainMenuScenePath);
        AddChild(mainMenu);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var backgroundArt = GetRequired<CodeDrawnPresentationPlaceholder>(mainMenu, "BackgroundArt");
        var titleArt = GetRequired<Label>(mainMenu, "CenterPanel/Margin/VBox/TitleArt");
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
        var creditsMembersLabel = GetRequired<Label>(mainMenu, "CreditsPanel/Margin/VBox/Body/PlaceholderLabel");
        var windowedModeButton = GetRequired<Button>(
            mainMenu,
            "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/WindowedModeButton"
        );
        var fullscreenModeButton = GetRequired<Button>(
            mainMenu,
            "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/FullscreenModeButton"
        );
        var borderlessModeButton = GetRequired<Button>(
            mainMenu,
            "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/BorderlessFullscreenModeButton"
        );
        var resolution1280Button = GetRequired<Button>(
            mainMenu,
            "DisplayPanel/Margin/VBox/Body/DisplayRows/ResolutionRows/Resolution1280x720Button"
        );
        var currentResolutionButton = GetRequired<Button>(
            mainMenu,
            "DisplayPanel/Margin/VBox/Body/DisplayRows/ResolutionRows/CurrentResolutionButton"
        );
        var displayStatusLabel = GetRequired<Label>(mainMenu, "DisplayPanel/Margin/VBox/Body/DisplayStatusLabel");
        var bgmVolumeSlider = GetRequired<HSlider>(
            mainMenu,
            "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/BgmVolumeRow/BgmVolumeSlider"
        );
        var bgmVolumeValueLabel = GetRequired<Label>(
            mainMenu,
            "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/BgmVolumeRow/BgmVolumeValueLabel"
        );
        var autoButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/AutoLanguageButton");
        var chineseButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/ChineseLanguageButton");
        var englishButton = GetRequired<Button>(mainMenu, "LanguagePanel/Margin/VBox/Body/LanguageChoices/EnglishLanguageButton");

        Assert(backgroundArt.VisualId == "main_menu", "Main menu should use a code-drawn background placeholder.");
        Assert(!string.IsNullOrWhiteSpace(titleArt.Text), "Main menu should render its title as text instead of title artwork.");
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
        bgmVolumeSlider.Value = 0.35f;
        Assert(bgmVolumeValueLabel.Text == "35%", "Changing BGM volume should refresh the visible percent label.");
        AssertBusVolume(AudioManager.BgmBusName, 0.35f);

        PressCancel(mainMenu);
        Assert(optionsPanel.Visible, "Cancel should keep the options panel open when closing a child panel.");
        Assert(!settingsPanel.Visible, "Cancel should close the active settings panel first.");

        languageButton.EmitSignal(Button.SignalName.Pressed);
        Assert(languagePanel.Visible, "Options language button should open a separate language panel.");

        PressCancel(mainMenu);
        Assert(optionsPanel.Visible, "Cancel should keep options open after closing language choices.");
        Assert(!languagePanel.Visible, "Cancel should close the active language panel.");

        languageButton.EmitSignal(Button.SignalName.Pressed);
        Assert(languagePanel.Visible, "Language panel should reopen after cancel closes it.");

        controlsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(controlsPanel.Visible, "Controls button should open a separate controls placeholder panel.");

        displayButton.EmitSignal(Button.SignalName.Pressed);
        Assert(displayPanel.Visible, "Display button should open a separate display placeholder panel.");
        Assert(!string.IsNullOrWhiteSpace(windowedModeButton.Text), "Display panel should expose a windowed mode choice.");
        Assert(!string.IsNullOrWhiteSpace(fullscreenModeButton.Text), "Display panel should expose a fullscreen mode choice.");
        Assert(
            !string.IsNullOrWhiteSpace(borderlessModeButton.Text),
            "Display panel should expose a borderless fullscreen mode choice."
        );
        windowedModeButton.EmitSignal(Button.SignalName.Pressed);
        Assert(DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Windowed, "Windowed button should apply windowed mode.");
        resolution1280Button.EmitSignal(Button.SignalName.Pressed);
        Assert(
            DisplayServer.WindowGetSize() == new Vector2I(1280, 720),
            "1280x720 button should apply the saved window resolution."
        );
        Assert(displayStatusLabel.Text.Length > 0, "Display changes should refresh the visible status label.");
        var savedDisplaySettings = UserSettingsStore.Load();
        Assert(savedDisplaySettings.WindowMode == "windowed", "Display mode should save to user settings.");
        Assert(savedDisplaySettings.ResolutionWidth == 1280, "Resolution width should save to user settings.");
        Assert(savedDisplaySettings.ResolutionHeight == 720, "Resolution height should save to user settings.");
        currentResolutionButton.EmitSignal(Button.SignalName.Pressed);
        var savedCurrentResolutionSettings = UserSettingsStore.Load();
        Assert(
            savedCurrentResolutionSettings.ResolutionWidth == 1280
                && savedCurrentResolutionSettings.ResolutionHeight == 720,
            "Current resolution button should preserve the current applied window size."
        );

        creditsButton.EmitSignal(Button.SignalName.Pressed);
        Assert(creditsPanel.Visible, "Credits button should open a separate credits panel.");
        Assert(
            creditsMembersLabel.Text == "戮煜\nJerry\n毛毛\n鼠鼠\n盾返\n鱼鱼",
            "Credits panel should list developers in the confirmed order."
        );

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

        optionsButton.EmitSignal(Button.SignalName.Pressed);
        PressCancel(mainMenu);
        Assert(!optionsPanel.Visible, "Cancel should close the options panel when no child panel is open.");

        UserSettingsStore.Save(originalSettings);
        AudioManager.ApplySettingsToBuses(originalSettings);
        DisplayServer.WindowSetMode(originalWindowMode);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, originalBorderless);
        DisplayServer.WindowSetSize(originalWindowSize);
        mainMenu.QueueFree();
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

    private static void PressCancel(MainMenu mainMenu)
    {
        mainMenu._UnhandledInput(new InputEventAction { Action = InputActions.Cancel, Pressed = true });
    }

    private static void AssertBusVolume(string busName, float expectedLinearVolume)
    {
        var busIndex = AudioServer.GetBusIndex(busName);
        Assert(busIndex >= 0, $"{busName} bus should exist.");

        var actualLinearVolume = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(busIndex));
        Assert(
            Mathf.IsEqualApprox(actualLinearVolume, expectedLinearVolume),
            $"{busName} bus volume should match the settings slider."
        );
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new System.InvalidOperationException(message);
        }
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }
}
