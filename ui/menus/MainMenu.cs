using Godot;

/**
 * 主菜单控制器。
 * 挂在 main_menu 根 Control 上，连接开始按钮并请求进入游戏占位场景；不保存玩法状态。
 */
public partial class MainMenu : Control
{
    [Export]
    public NodePath StartButtonPath { get; set; } = "StartButton";

    [Export]
    public NodePath TitleLabelPath { get; set; } = "CenterPanel/Margin/VBox/TitleLabel";

    [Export]
    public NodePath SubtitleLabelPath { get; set; } = "CenterPanel/Margin/VBox/SubtitleLabel";

    [Export]
    public NodePath LanguageButtonPath { get; set; } = "CenterPanel/Margin/VBox/LanguageButton";

    [Export]
    public NodePath HintLabelPath { get; set; } = "CenterPanel/Margin/VBox/HintLabel";

    private Label _titleLabel;
    private Label _subtitleLabel;
    private Button _startButton;
    private Button _languageButton;
    private Label _hintLabel;
    private UserSettings _settings;

    public override void _Ready()
    {
        _settings = UserSettingsStore.Load();
        LocalizationService.ApplySettings(_settings);

        _titleLabel = GetRequiredNode<Label>(TitleLabelPath);
        _subtitleLabel = GetRequiredNode<Label>(SubtitleLabelPath);
        _startButton = GetNodeOrNull<Button>(StartButtonPath);
        if (_startButton is null)
        {
            GD.PushError($"[MainMenu] Missing StartButton at path: {StartButtonPath}");
            return;
        }

        _languageButton = GetRequiredNode<Button>(LanguageButtonPath);
        _hintLabel = GetRequiredNode<Label>(HintLabelPath);

        _startButton.Pressed += RequestStartGame;
        _languageButton.Pressed += RequestLanguageToggle;
        RefreshTexts();
        _startButton.GrabFocus();
        GD.Print("[MainMenu] Ready.");
    }

    private void RequestStartGame()
    {
        SceneRouter.RequestStartGame(this);
    }

    private void RequestLanguageToggle()
    {
        var nextLanguage = LocalizationService.GetNextExplicitLanguage(_settings);
        _settings = _settings with { Language = nextLanguage };

        var saveResult = UserSettingsStore.Save(_settings);
        if (saveResult != Error.Ok)
        {
            GD.PushError($"[MainMenu] Could not save language setting. Error={saveResult}");
        }

        LocalizationService.ApplySettings(_settings);
        RefreshTexts();
    }

    private void RefreshTexts()
    {
        if (_titleLabel is not null)
        {
            _titleLabel.Text = LocalizationService.Text(LocalizationKeys.MainMenuTitle);
        }

        if (_subtitleLabel is not null)
        {
            _subtitleLabel.Text = LocalizationService.Text(LocalizationKeys.MainMenuSubtitle);
        }

        if (_startButton is not null)
        {
            _startButton.Text = LocalizationService.Text(LocalizationKeys.MainMenuStart);
        }

        if (_languageButton is not null)
        {
            _languageButton.Text = LocalizationService.Text(LocalizationKeys.MainMenuLanguage);
        }

        if (_hintLabel is not null)
        {
            _hintLabel.Text = LocalizationService.Text(LocalizationKeys.MainMenuHint);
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
