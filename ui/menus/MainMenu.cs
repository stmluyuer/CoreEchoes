using Godot;

/**
 * 主菜单控制器。
 * 挂在 main_menu 根 Control 上，连接主菜单、选项小面板和语言设置；不保存玩法状态。
 */
public partial class MainMenu : Control
{
    private const string WindowedMode = "windowed";
    private const string FullscreenMode = "fullscreen";
    private const string BorderlessFullscreenMode = "borderless_fullscreen";
    private const int FullHdWidth = 1920;
    private const int FullHdHeight = 1080;
    private const int HdWidth = 1280;
    private const int HdHeight = 720;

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

    [Export]
    public NodePath MasterVolumeSliderPath { get; set; } = "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/MasterVolumeRow/MasterVolumeSlider";

    [Export]
    public NodePath BgmVolumeSliderPath { get; set; } = "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/BgmVolumeRow/BgmVolumeSlider";

    [Export]
    public NodePath SfxVolumeSliderPath { get; set; } = "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/SfxVolumeRow/SfxVolumeSlider";

    [Export]
    public NodePath UiVolumeSliderPath { get; set; } = "SettingsPanel/Margin/VBox/Body/AudioVolumeRows/UiVolumeRow/UiVolumeSlider";

    [Export]
    public NodePath WindowedModeButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/WindowedModeButton";

    [Export]
    public NodePath FullscreenModeButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/FullscreenModeButton";

    [Export]
    public NodePath BorderlessFullscreenModeButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/WindowModeRows/BorderlessFullscreenModeButton";

    [Export]
    public NodePath Resolution1920x1080ButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/ResolutionRows/Resolution1920x1080Button";

    [Export]
    public NodePath Resolution1280x720ButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/ResolutionRows/Resolution1280x720Button";

    [Export]
    public NodePath CurrentResolutionButtonPath { get; set; } = "DisplayPanel/Margin/VBox/Body/DisplayRows/ResolutionRows/CurrentResolutionButton";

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
    private HSlider _masterVolumeSlider;
    private HSlider _bgmVolumeSlider;
    private HSlider _sfxVolumeSlider;
    private HSlider _uiVolumeSlider;
    private Label _masterVolumeLabel;
    private Label _bgmVolumeLabel;
    private Label _sfxVolumeLabel;
    private Label _uiVolumeLabel;
    private Label _masterVolumeValueLabel;
    private Label _bgmVolumeValueLabel;
    private Label _sfxVolumeValueLabel;
    private Label _uiVolumeValueLabel;
    private Label _displayModeLabel;
    private Label _displayResolutionLabel;
    private Label _displayStatusLabel;
    private Button _windowedModeButton;
    private Button _fullscreenModeButton;
    private Button _borderlessFullscreenModeButton;
    private Button _resolution1920x1080Button;
    private Button _resolution1280x720Button;
    private Button _currentResolutionButton;
    private UserSettings _settings;
    private AudioManager _audioManager;
    private Control _draggingPanel;
    private bool _refreshingAudioControls;

    public override void _Ready()
    {
        _settings = UserSettingsStore.Load();
        ApplyDisplaySettings(_settings);
        LocalizationService.ApplySettings(_settings);
        AudioManager.ApplySettingsToBuses(_settings);
        _audioManager = GetNodeOrNull<AudioManager>("/root/AudioManager");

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
        _masterVolumeSlider = GetRequiredNode<HSlider>(MasterVolumeSliderPath);
        _bgmVolumeSlider = GetRequiredNode<HSlider>(BgmVolumeSliderPath);
        _sfxVolumeSlider = GetRequiredNode<HSlider>(SfxVolumeSliderPath);
        _uiVolumeSlider = GetRequiredNode<HSlider>(UiVolumeSliderPath);
        _masterVolumeLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/MasterVolumeRow/MasterVolumeLabel");
        _bgmVolumeLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/BgmVolumeRow/BgmVolumeLabel");
        _sfxVolumeLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/SfxVolumeRow/SfxVolumeLabel");
        _uiVolumeLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/UiVolumeRow/UiVolumeLabel");
        _masterVolumeValueLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/MasterVolumeRow/MasterVolumeValueLabel");
        _bgmVolumeValueLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/BgmVolumeRow/BgmVolumeValueLabel");
        _sfxVolumeValueLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/SfxVolumeRow/SfxVolumeValueLabel");
        _uiVolumeValueLabel = GetRequiredNode<Label>("SettingsPanel/Margin/VBox/Body/AudioVolumeRows/UiVolumeRow/UiVolumeValueLabel");
        _displayModeLabel = GetRequiredNode<Label>("DisplayPanel/Margin/VBox/Body/DisplayRows/DisplayModeLabel");
        _displayResolutionLabel = GetRequiredNode<Label>("DisplayPanel/Margin/VBox/Body/DisplayRows/DisplayResolutionLabel");
        _displayStatusLabel = GetRequiredNode<Label>("DisplayPanel/Margin/VBox/Body/DisplayStatusLabel");
        _windowedModeButton = GetRequiredNode<Button>(WindowedModeButtonPath);
        _fullscreenModeButton = GetRequiredNode<Button>(FullscreenModeButtonPath);
        _borderlessFullscreenModeButton = GetRequiredNode<Button>(BorderlessFullscreenModeButtonPath);
        _resolution1920x1080Button = GetRequiredNode<Button>(Resolution1920x1080ButtonPath);
        _resolution1280x720Button = GetRequiredNode<Button>(Resolution1280x720ButtonPath);
        _currentResolutionButton = GetRequiredNode<Button>(CurrentResolutionButtonPath);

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
        _displayButton.Pressed += OpenDisplayPanel;
        _languageButton.Pressed += () => OpenPanel(_languagePanel, _autoLanguageButton);
        _creditsButton.Pressed += () => OpenPanel(_creditsPanel, _creditsCloseButton);
        _autoLanguageButton.Pressed += () => RequestLanguage(LocalizationService.AutoLanguage);
        _chineseLanguageButton.Pressed += () => RequestLanguage(LocalizationService.ChineseLanguage);
        _englishLanguageButton.Pressed += () => RequestLanguage(LocalizationService.EnglishLanguage);
        _masterVolumeSlider.ValueChanged += value => RequestVolumeChange(AudioManager.MasterBusName, (float)value);
        _bgmVolumeSlider.ValueChanged += value => RequestVolumeChange(AudioManager.BgmBusName, (float)value);
        _sfxVolumeSlider.ValueChanged += value => RequestVolumeChange(AudioManager.SfxBusName, (float)value);
        _uiVolumeSlider.ValueChanged += value => RequestVolumeChange(AudioManager.UiBusName, (float)value);
        _windowedModeButton.Pressed += () => RequestWindowMode(WindowedMode);
        _fullscreenModeButton.Pressed += () => RequestWindowMode(FullscreenMode);
        _borderlessFullscreenModeButton.Pressed += () => RequestWindowMode(BorderlessFullscreenMode);
        _resolution1920x1080Button.Pressed += () => RequestResolution(FullHdWidth, FullHdHeight);
        _resolution1280x720Button.Pressed += () => RequestResolution(HdWidth, HdHeight);
        _currentResolutionButton.Pressed += RequestCurrentResolution;

        WireDragHandle(_optionsTitle, _optionsPanel);
        WireDragHandle(_settingsTitle, _settingsPanel);
        WireDragHandle(_languageTitle, _languagePanel);
        WireDragHandle(_controlsTitle, _controlsPanel);
        WireDragHandle(_displayTitle, _displayPanel);
        WireDragHandle(_creditsTitle, _creditsPanel);

        CloseAllPanels();
        RefreshAudioControls();
        RefreshDisplayControls();
        RefreshTexts();
        _startButton.GrabFocus();
        _audioManager?.RequestBgm(AudioManager.MainMenuBgmId);
        GD.Print("[MainMenu] Ready.");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed(InputActions.Cancel))
        {
            return;
        }

        if (CloseTopmostOpenPanel())
        {
            GetViewport().SetInputAsHandled();
        }
    }

    private void RequestStartGame()
    {
        PlayUiConfirm();
        SceneRouter.RequestStartGame(this);
    }

    private void OpenOptions()
    {
        PlayUiConfirm();
        _optionsPanel.Show();
        _settingsButton.GrabFocus();
    }

    private void CloseOptions()
    {
        PlayUiCancel();
        CloseAllPanels();
        _optionsButton.GrabFocus();
    }

    private void RequestQuit()
    {
        PlayUiCancel();
        GetTree().Quit();
    }

    private void RequestLanguage(string language)
    {
        PlayUiConfirm();
        _settings = _settings with { Language = language };

        SaveSettings("language");

        LocalizationService.ApplySettings(_settings);
        RefreshTexts();
    }

    private void RequestVolumeChange(string busName, float volume)
    {
        if (_refreshingAudioControls)
        {
            return;
        }

        _settings = busName switch
        {
            AudioManager.MasterBusName => _settings with { MasterVolume = volume },
            AudioManager.BgmBusName => _settings with { BgmVolume = volume },
            AudioManager.SfxBusName => _settings with { SfxVolume = volume },
            AudioManager.UiBusName => _settings with { UiVolume = volume },
            _ => _settings,
        };

        SaveSettings("audio");

        AudioManager.ApplySettingsToBuses(_settings);
        RefreshAudioValueLabels();

        if (busName == AudioManager.SfxBusName)
        {
            _audioManager?.RequestSfx(AudioManager.PlaceholderHitId);
            return;
        }

        if (busName == AudioManager.UiBusName || busName == AudioManager.MasterBusName)
        {
            PlayUiConfirm();
        }
    }

    private void OpenDisplayPanel()
    {
        RefreshDisplayControls();
        OpenPanel(_displayPanel, _windowedModeButton);
    }

    private void RequestWindowMode(string windowMode)
    {
        PlayUiConfirm();
        _settings = _settings with { WindowMode = windowMode };
        ApplyDisplaySettings(_settings);
        SetDisplayStatus(SaveSettings("display"));
        RefreshDisplayControls();
    }

    private void RequestResolution(int width, int height)
    {
        PlayUiConfirm();
        _settings = _settings with { ResolutionWidth = width, ResolutionHeight = height };
        ApplyDisplaySettings(_settings);
        SetDisplayStatus(SaveSettings("display"));
        RefreshDisplayControls();
    }

    private void RequestCurrentResolution()
    {
        var currentSize = DisplayServer.WindowGetSize();
        RequestResolution(currentSize.X, currentSize.Y);
    }

    private Error SaveSettings(string settingKind)
    {
        var saveResult = UserSettingsStore.Save(_settings);
        if (saveResult != Error.Ok)
        {
            GD.PushError($"[MainMenu] Could not save {settingKind} setting. Error={saveResult}");
        }

        return saveResult;
    }

    private static void ApplyDisplaySettings(UserSettings settings)
    {
        var windowSize = new Vector2I(settings.ResolutionWidth, settings.ResolutionHeight);

        switch (settings.WindowMode)
        {
            case FullscreenMode:
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
                break;
            case BorderlessFullscreenMode:
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                break;
            case WindowedMode:
            default:
                DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                DisplayServer.WindowSetSize(windowSize);
                break;
        }
    }

    private void OpenPanel(Control panel, Control focusTarget)
    {
        PlayUiConfirm();
        panel.Show();
        panel.MoveToFront();
        focusTarget?.GrabFocus();
    }

    private void ClosePanel(Control panel, Control focusTarget)
    {
        PlayUiCancel();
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

    private bool CloseTopmostOpenPanel()
    {
        var childPanel = GetTopmostVisiblePanel(
            _settingsPanel,
            _languagePanel,
            _controlsPanel,
            _displayPanel,
            _creditsPanel
        );

        if (childPanel is not null)
        {
            _draggingPanel = null;
        }

        if (childPanel == _settingsPanel)
        {
            ClosePanel(_settingsPanel, _settingsButton);
            return true;
        }

        if (childPanel == _languagePanel)
        {
            ClosePanel(_languagePanel, _languageButton);
            return true;
        }

        if (childPanel == _controlsPanel)
        {
            ClosePanel(_controlsPanel, _controlsButton);
            return true;
        }

        if (childPanel == _displayPanel)
        {
            ClosePanel(_displayPanel, _displayButton);
            return true;
        }

        if (childPanel == _creditsPanel)
        {
            ClosePanel(_creditsPanel, _creditsButton);
            return true;
        }

        if (_optionsPanel?.Visible == true)
        {
            CloseOptions();
            return true;
        }

        return false;
    }

    private static Control GetTopmostVisiblePanel(params Control[] panels)
    {
        Control topmostPanel = null;

        foreach (var panel in panels)
        {
            if (panel is null || !panel.Visible)
            {
                continue;
            }

            if (topmostPanel is null || panel.GetIndex() > topmostPanel.GetIndex())
            {
                topmostPanel = panel;
            }
        }

        return topmostPanel;
    }

    private void WireDragHandle(Control dragHandle, Control panel)
    {
        dragHandle.GuiInput += inputEvent => OnDragHandleGuiInput(inputEvent, panel);
    }

    private void PlayUiConfirm()
    {
        _audioManager?.RequestUiSound(AudioManager.UiConfirmId);
    }

    private void PlayUiCancel()
    {
        _audioManager?.RequestUiSound(AudioManager.UiCancelId);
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
        RefreshAudioLabels();
        RefreshDisplayLabels();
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

    private void RefreshAudioControls()
    {
        _refreshingAudioControls = true;
        _masterVolumeSlider.Value = _settings.MasterVolume;
        _bgmVolumeSlider.Value = _settings.BgmVolume;
        _sfxVolumeSlider.Value = _settings.SfxVolume;
        _uiVolumeSlider.Value = _settings.UiVolume;
        _refreshingAudioControls = false;
        RefreshAudioValueLabels();
    }

    private void RefreshAudioLabels()
    {
        SetLabelText(_masterVolumeLabel, LocalizationKeys.SettingsAudioMaster);
        SetLabelText(_bgmVolumeLabel, LocalizationKeys.SettingsAudioBgm);
        SetLabelText(_sfxVolumeLabel, LocalizationKeys.SettingsAudioSfx);
        SetLabelText(_uiVolumeLabel, LocalizationKeys.SettingsAudioUi);
        RefreshAudioValueLabels();
    }

    private void RefreshAudioValueLabels()
    {
        SetVolumeValueText(_masterVolumeValueLabel, _settings.MasterVolume);
        SetVolumeValueText(_bgmVolumeValueLabel, _settings.BgmVolume);
        SetVolumeValueText(_sfxVolumeValueLabel, _settings.SfxVolume);
        SetVolumeValueText(_uiVolumeValueLabel, _settings.UiVolume);
    }

    private static void SetVolumeValueText(Label label, float volume)
    {
        if (label is not null)
        {
            label.Text = $"{Mathf.RoundToInt(volume * 100.0f)}%";
        }
    }

    private void RefreshDisplayControls()
    {
        RefreshDisplayLabels();
    }

    private void RefreshDisplayLabels()
    {
        SetLabelText(_displayModeLabel, LocalizationKeys.SettingsDisplayMode);
        SetLabelText(_displayResolutionLabel, LocalizationKeys.SettingsDisplayResolution);
        SetModeButtonText(_windowedModeButton, LocalizationKeys.SettingsDisplayWindowed, WindowedMode);
        SetModeButtonText(_fullscreenModeButton, LocalizationKeys.SettingsDisplayFullscreen, FullscreenMode);
        SetModeButtonText(
            _borderlessFullscreenModeButton,
            LocalizationKeys.SettingsDisplayBorderlessFullscreen,
            BorderlessFullscreenMode
        );
        SetResolutionButtonText(
            _resolution1920x1080Button,
            LocalizationKeys.SettingsDisplayResolution1920,
            FullHdWidth,
            FullHdHeight
        );
        SetResolutionButtonText(
            _resolution1280x720Button,
            LocalizationKeys.SettingsDisplayResolution1280,
            HdWidth,
            HdHeight
        );
        SetCurrentResolutionButtonText();
    }

    private void SetModeButtonText(Button button, string labelKey, string windowMode)
    {
        if (button is null)
        {
            return;
        }

        var label = LocalizationService.Text(labelKey);
        button.Text = _settings.WindowMode == windowMode ? $"> {label} <" : label;
    }

    private void SetResolutionButtonText(Button button, string labelKey, int width, int height)
    {
        if (button is null)
        {
            return;
        }

        var label = LocalizationService.Text(labelKey);
        button.Text = _settings.ResolutionWidth == width && _settings.ResolutionHeight == height ? $"> {label} <" : label;
    }

    private void SetCurrentResolutionButtonText()
    {
        if (_currentResolutionButton is null)
        {
            return;
        }

        var currentSize = DisplayServer.WindowGetSize();
        _currentResolutionButton.Text = $"{LocalizationService.Text(LocalizationKeys.SettingsDisplayCurrentResolution)} ({currentSize.X}x{currentSize.Y})";
    }

    private void SetDisplayStatus(Error saveResult)
    {
        if (_displayStatusLabel is null)
        {
            return;
        }

        _displayStatusLabel.Text = LocalizationService.Text(
            saveResult == Error.Ok ? LocalizationKeys.SettingsSaved : LocalizationKeys.SettingsSaveFailed
        );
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
