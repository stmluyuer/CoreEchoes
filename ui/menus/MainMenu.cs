using Godot;

/**
 * 主菜单控制器。
 * 挂在 main_menu 根 Control 上，连接主菜单、选项小面板和语言设置；不保存玩法状态。
 */
public partial class MainMenu : Control
{
    [Export]
    public NodePath StartButtonPath { get; set; } = "CenterPanel/Margin/VBox/StartButton";

    [Export]
    public NodePath OptionsButtonPath { get; set; } = "CenterPanel/Margin/VBox/OptionsButton";

    [Export]
    public NodePath QuitButtonPath { get; set; } = "CenterPanel/Margin/VBox/QuitButton";

    [Export]
    public NodePath TitleLabelPath { get; set; } = "CenterPanel/Margin/VBox/TitleLabel";

    [Export]
    public NodePath SubtitleLabelPath { get; set; } = "CenterPanel/Margin/VBox/SubtitleLabel";

    [Export]
    public NodePath HintLabelPath { get; set; } = "CenterPanel/Margin/VBox/HintLabel";

    [Export]
    public NodePath OptionsPanelPath { get; set; } = "OptionsPanel";

    [Export]
    public NodePath SettingsPanelPath { get; set; } = "SettingsPanel";

    [Export]
    public NodePath LanguagePanelPath { get; set; } = "LanguagePanel";

    [Export]
    public NodePath ControlsPanelPath { get; set; } = "ControlsPanel";

    [Export]
    public NodePath DisplayPanelPath { get; set; } = "DisplayPanel";

    [Export]
    public NodePath CreditsPanelPath { get; set; } = "CreditsPanel";

    [Export]
    public NodePath OptionsTitlePath { get; set; } = "OptionsPanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath SettingsTitlePath { get; set; } = "SettingsPanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath LanguageTitlePath { get; set; } = "LanguagePanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath ControlsTitlePath { get; set; } = "ControlsPanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath DisplayTitlePath { get; set; } = "DisplayPanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath CreditsTitlePath { get; set; } = "CreditsPanel/Margin/VBox/Header/DragHandle";

    [Export]
    public NodePath OptionsCloseButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath SettingsCloseButtonPath { get; set; } = "SettingsPanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath LanguageCloseButtonPath { get; set; } = "LanguagePanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath ControlsCloseButtonPath { get; set; } = "ControlsPanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath DisplayCloseButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath CreditsCloseButtonPath { get; set; } = "CreditsPanel/Margin/VBox/Header/CloseButton";

    [Export]
    public NodePath SettingsButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Body/CategoryList/SettingsButton";

    [Export]
    public NodePath ControlsButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Body/CategoryList/ControlsButton";

    [Export]
    public NodePath DisplayButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Body/CategoryList/DisplayButton";

    [Export]
    public NodePath CreditsButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Body/CategoryList/CreditsButton";

    [Export]
    public NodePath LanguageButtonPath { get; set; } = "OptionsPanel/Margin/VBox/Body/CategoryList/LanguageButton";

    [Export]
    public NodePath AutoLanguageButtonPath { get; set; } = "LanguagePanel/Margin/VBox/Body/LanguageChoices/AutoLanguageButton";

    [Export]
    public NodePath ChineseLanguageButtonPath { get; set; } = "LanguagePanel/Margin/VBox/Body/LanguageChoices/ChineseLanguageButton";

    [Export]
    public NodePath EnglishLanguageButtonPath { get; set; } = "LanguagePanel/Margin/VBox/Body/LanguageChoices/EnglishLanguageButton";

    private Label _titleLabel;
    private Label _subtitleLabel;
    private Button _startButton;
    private Button _optionsButton;
    private Button _quitButton;
    private Label _hintLabel;
    private Control _optionsPanel;
    private Control _settingsPanel;
    private Control _languagePanel;
    private Control _controlsPanel;
    private Control _displayPanel;
    private Control _creditsPanel;
    private Label _optionsTitle;
    private Label _settingsTitle;
    private Label _languageTitle;
    private Label _controlsTitle;
    private Label _displayTitle;
    private Label _creditsTitle;
    private Button _optionsCloseButton;
    private Button _settingsCloseButton;
    private Button _languageCloseButton;
    private Button _controlsCloseButton;
    private Button _displayCloseButton;
    private Button _creditsCloseButton;
    private Button _settingsButton;
    private Button _controlsButton;
    private Button _displayButton;
    private Button _creditsButton;
    private Button _languageButton;
    private Button _autoLanguageButton;
    private Button _chineseLanguageButton;
    private Button _englishLanguageButton;
    private UserSettings _settings;
    private Control _draggingPanel;

    public override void _Ready()
    {
        _settings = UserSettingsStore.Load();
        LocalizationService.ApplySettings(_settings);

        _titleLabel = GetRequiredNode<Label>(TitleLabelPath);
        _subtitleLabel = GetRequiredNode<Label>(SubtitleLabelPath);
        _startButton = GetRequiredNode<Button>(StartButtonPath);
        _optionsButton = GetRequiredNode<Button>(OptionsButtonPath);
        _quitButton = GetRequiredNode<Button>(QuitButtonPath);
        _hintLabel = GetRequiredNode<Label>(HintLabelPath);

        _optionsPanel = GetRequiredNode<Control>(OptionsPanelPath);
        _settingsPanel = GetRequiredNode<Control>(SettingsPanelPath);
        _languagePanel = GetRequiredNode<Control>(LanguagePanelPath);
        _controlsPanel = GetRequiredNode<Control>(ControlsPanelPath);
        _displayPanel = GetRequiredNode<Control>(DisplayPanelPath);
        _creditsPanel = GetRequiredNode<Control>(CreditsPanelPath);

        _optionsTitle = GetRequiredNode<Label>(OptionsTitlePath);
        _settingsTitle = GetRequiredNode<Label>(SettingsTitlePath);
        _languageTitle = GetRequiredNode<Label>(LanguageTitlePath);
        _controlsTitle = GetRequiredNode<Label>(ControlsTitlePath);
        _displayTitle = GetRequiredNode<Label>(DisplayTitlePath);
        _creditsTitle = GetRequiredNode<Label>(CreditsTitlePath);

        _optionsCloseButton = GetRequiredNode<Button>(OptionsCloseButtonPath);
        _settingsCloseButton = GetRequiredNode<Button>(SettingsCloseButtonPath);
        _languageCloseButton = GetRequiredNode<Button>(LanguageCloseButtonPath);
        _controlsCloseButton = GetRequiredNode<Button>(ControlsCloseButtonPath);
        _displayCloseButton = GetRequiredNode<Button>(DisplayCloseButtonPath);
        _creditsCloseButton = GetRequiredNode<Button>(CreditsCloseButtonPath);

        _settingsButton = GetRequiredNode<Button>(SettingsButtonPath);
        _controlsButton = GetRequiredNode<Button>(ControlsButtonPath);
        _displayButton = GetRequiredNode<Button>(DisplayButtonPath);
        _creditsButton = GetRequiredNode<Button>(CreditsButtonPath);
        _languageButton = GetRequiredNode<Button>(LanguageButtonPath);
        _autoLanguageButton = GetRequiredNode<Button>(AutoLanguageButtonPath);
        _chineseLanguageButton = GetRequiredNode<Button>(ChineseLanguageButtonPath);
        _englishLanguageButton = GetRequiredNode<Button>(EnglishLanguageButtonPath);

        _startButton.Pressed += RequestStartGame;
        _optionsButton.Pressed += OpenOptions;
        _quitButton.Pressed += RequestQuit;
        _optionsCloseButton.Pressed += CloseOptions;
        _settingsCloseButton.Pressed += () => ClosePanel(_settingsPanel, _settingsButton);
        _languageCloseButton.Pressed += () => ClosePanel(_languagePanel, _languageButton);
        _controlsCloseButton.Pressed += () => ClosePanel(_controlsPanel, _controlsButton);
        _displayCloseButton.Pressed += () => ClosePanel(_displayPanel, _displayButton);
        _creditsCloseButton.Pressed += () => ClosePanel(_creditsPanel, _creditsButton);

        _settingsButton.Pressed += () => OpenPanel(_settingsPanel, _settingsCloseButton);
        _controlsButton.Pressed += () => OpenPanel(_controlsPanel, _controlsCloseButton);
        _displayButton.Pressed += () => OpenPanel(_displayPanel, _displayCloseButton);
        _languageButton.Pressed += () => OpenPanel(_languagePanel, _autoLanguageButton);
        _creditsButton.Pressed += () => OpenPanel(_creditsPanel, _creditsCloseButton);
        _autoLanguageButton.Pressed += () => RequestLanguage(LocalizationService.AutoLanguage);
        _chineseLanguageButton.Pressed += () => RequestLanguage(LocalizationService.ChineseLanguage);
        _englishLanguageButton.Pressed += () => RequestLanguage(LocalizationService.EnglishLanguage);

        WireDragHandle(_optionsTitle, _optionsPanel);
        WireDragHandle(_settingsTitle, _settingsPanel);
        WireDragHandle(_languageTitle, _languagePanel);
        WireDragHandle(_controlsTitle, _controlsPanel);
        WireDragHandle(_displayTitle, _displayPanel);
        WireDragHandle(_creditsTitle, _creditsPanel);

        CloseAllPanels();
        RefreshTexts();
        _startButton.GrabFocus();
        GD.Print("[MainMenu] Ready.");
    }

    private void RequestStartGame()
    {
        SceneRouter.RequestStartGame(this);
    }

    private void OpenOptions()
    {
        _optionsPanel.Show();
        _settingsButton.GrabFocus();
    }

    private void CloseOptions()
    {
        CloseAllPanels();
        _optionsButton.GrabFocus();
    }

    private void RequestQuit()
    {
        GetTree().Quit();
    }

    private void RequestLanguage(string language)
    {
        _settings = _settings with { Language = language };

        var saveResult = UserSettingsStore.Save(_settings);
        if (saveResult != Error.Ok)
        {
            GD.PushError($"[MainMenu] Could not save language setting. Error={saveResult}");
        }

        LocalizationService.ApplySettings(_settings);
        RefreshTexts();
    }

    private void OpenPanel(Control panel, Control focusTarget)
    {
        panel.Show();
        panel.MoveToFront();
        focusTarget?.GrabFocus();
    }

    private static void ClosePanel(Control panel, Control focusTarget)
    {
        panel.Hide();
        focusTarget?.GrabFocus();
    }

    private void CloseAllPanels()
    {
        _draggingPanel = null;
        _optionsPanel.Hide();
        _settingsPanel.Hide();
        _languagePanel.Hide();
        _controlsPanel.Hide();
        _displayPanel.Hide();
        _creditsPanel.Hide();
    }

    private void WireDragHandle(Control dragHandle, Control panel)
    {
        dragHandle.GuiInput += inputEvent => OnDragHandleGuiInput(inputEvent, panel);
    }

    private void OnDragHandleGuiInput(InputEvent inputEvent, Control panel)
    {
        if (inputEvent is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
        {
            _draggingPanel = mouseButton.Pressed ? panel : null;
            AcceptEvent();
            return;
        }

        if (_draggingPanel == panel && inputEvent is InputEventMouseMotion mouseMotion)
        {
            panel.Position += mouseMotion.Relative;
            KeepPanelInViewport(panel);
            AcceptEvent();
        }
    }

    private void KeepPanelInViewport(Control panel)
    {
        var viewportSize = GetViewportRect().Size;
        var panelSize = panel.Size;
        var position = panel.Position;
        position.X = Mathf.Clamp(position.X, 0, Mathf.Max(0, viewportSize.X - panelSize.X));
        position.Y = Mathf.Clamp(position.Y, 0, Mathf.Max(0, viewportSize.Y - panelSize.Y));
        panel.Position = position;
    }

    private void RefreshTexts()
    {
        SetLabelText(_titleLabel, LocalizationKeys.MainMenuTitle);
        SetLabelText(_subtitleLabel, LocalizationKeys.MainMenuSubtitle);
        SetButtonText(_startButton, LocalizationKeys.MainMenuStart);
        SetButtonText(_optionsButton, LocalizationKeys.MainMenuOptions);
        SetButtonText(_quitButton, LocalizationKeys.MainMenuQuit);
        SetLabelText(_hintLabel, LocalizationKeys.MainMenuHint);

        SetLabelText(_optionsTitle, LocalizationKeys.OptionsTitle);
        SetLabelText(_settingsTitle, LocalizationKeys.OptionsSettings);
        SetLabelText(_languageTitle, LocalizationKeys.SettingsLanguageTitle);
        SetLabelText(_controlsTitle, LocalizationKeys.OptionsControls);
        SetLabelText(_displayTitle, LocalizationKeys.OptionsDisplay);
        SetLabelText(_creditsTitle, LocalizationKeys.OptionsCredits);

        SetCloseButton(_optionsCloseButton);
        SetCloseButton(_settingsCloseButton);
        SetCloseButton(_languageCloseButton);
        SetCloseButton(_controlsCloseButton);
        SetCloseButton(_displayCloseButton);
        SetCloseButton(_creditsCloseButton);

        SetButtonText(_settingsButton, LocalizationKeys.OptionsSettings);
        SetButtonText(_controlsButton, LocalizationKeys.OptionsControls);
        SetButtonText(_displayButton, LocalizationKeys.OptionsDisplay);
        SetButtonText(_languageButton, LocalizationKeys.SettingsLanguageTitle);
        SetButtonText(_creditsButton, LocalizationKeys.OptionsCredits);

        RefreshLanguageButtons();
        RefreshPlaceholderPanel(_settingsPanel, LocalizationKeys.OptionsSettings);
        RefreshPlaceholderPanel(_controlsPanel, LocalizationKeys.OptionsControls);
        RefreshPlaceholderPanel(_displayPanel, LocalizationKeys.OptionsDisplay);
        RefreshPlaceholderPanel(_creditsPanel, LocalizationKeys.OptionsCredits);
    }

    private void RefreshLanguageButtons()
    {
        SetLanguageButtonText(_autoLanguageButton, LocalizationKeys.LanguageAuto, LocalizationService.AutoLanguage);
        SetLanguageButtonText(_chineseLanguageButton, LocalizationKeys.LanguageChinese, LocalizationService.ChineseLanguage);
        SetLanguageButtonText(_englishLanguageButton, LocalizationKeys.LanguageEnglish, LocalizationService.EnglishLanguage);
    }

    private void SetLanguageButtonText(Button button, string labelKey, string language)
    {
        if (button is null)
        {
            return;
        }

        var label = LocalizationService.Text(labelKey);
        button.Text = _settings.Language == language ? $"> {label} <" : label;
    }

    private void RefreshPlaceholderPanel(Control panel, string titleKey)
    {
        var titleLabel = panel.GetNodeOrNull<Label>("Margin/VBox/Header/DragHandle");
        if (titleLabel is not null)
        {
            titleLabel.Text = LocalizationService.Text(titleKey);
        }

        var bodyLabel = panel.GetNodeOrNull<Label>("Margin/VBox/Body/PlaceholderLabel");
        if (bodyLabel is not null)
        {
            bodyLabel.Text = LocalizationService.Text(LocalizationKeys.OptionsPlaceholder);
        }
    }

    private static void SetCloseButton(Button button)
    {
        if (button is null)
        {
            return;
        }

        button.Text = "X";
        button.TooltipText = LocalizationService.Text(LocalizationKeys.OptionsClose);
    }

    private static void SetLabelText(Label label, string key)
    {
        if (label is not null)
        {
            label.Text = LocalizationService.Text(key);
        }
    }

    private static void SetButtonText(Button button, string key)
    {
        if (button is not null)
        {
            button.Text = LocalizationService.Text(key);
        }
    }

    private T GetRequiredNode<T>(NodePath path)
        where T : Node
    {
        var node = GetNodeOrNull<T>(path);
        if (node is null)
        {
            GD.PushError($"[MainMenu] Missing {typeof(T).Name} at path: {path}");
        }

        return node;
    }
}
