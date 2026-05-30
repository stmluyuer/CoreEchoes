using Godot;

/**
 * 暂停菜单控制器。
 * 挂在 pause_menu 根 Control 上，对外发出继续和返回主菜单请求，由上层场景控制器决定如何响应。
 */
public partial class PauseMenu : Control
{
    [Signal]
    public delegate void ResumeRequestedEventHandler();

    [Signal]
    public delegate void MainMenuRequestedEventHandler();

    [Export]
    public NodePath ResumeButtonPath { get; set; } = "Dimmer/Panel/Margin/VBox/ResumeButton";

    [Export]
    public NodePath MainMenuButtonPath { get; set; } = "Dimmer/Panel/Margin/VBox/MainMenuButton";

    [Export]
    public NodePath TitleLabelPath { get; set; } = "Dimmer/Panel/Margin/VBox/TitleLabel";

    private Label _titleLabel;
    private Button _resumeButton;
    private Button _mainMenuButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        LocalizationService.EnsureTranslationsRegistered();
        _titleLabel = GetRequiredNode<Label>(TitleLabelPath);
        _resumeButton = GetRequiredNode<Button>(ResumeButtonPath);
        _mainMenuButton = GetRequiredNode<Button>(MainMenuButtonPath);

        _resumeButton.Pressed += RequestResume;
        _mainMenuButton.Pressed += () => EmitSignal(SignalName.MainMenuRequested);
        RefreshTexts();
        Close();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        // 仅在菜单打开时消费取消输入，避免影响底层场景或其它 UI。
        if (@event.IsActionPressed(InputActions.Cancel))
        {
            RequestResume();
            GetViewport().SetInputAsHandled();
        }
    }

    public void Open()
    {
        Visible = true;
        _resumeButton?.GrabFocus();
    }

    public void Close()
    {
        Visible = false;
    }

    public void RefreshTexts()
    {
        if (_titleLabel is not null)
        {
            _titleLabel.Text = LocalizationService.Text(LocalizationKeys.PauseTitle);
        }

        if (_resumeButton is not null)
        {
            _resumeButton.Text = LocalizationService.Text(LocalizationKeys.PauseResume);
        }

        if (_mainMenuButton is not null)
        {
            _mainMenuButton.Text = LocalizationService.Text(LocalizationKeys.PauseMainMenu);
        }
    }

    private void RequestResume()
    {
        Close();
        EmitSignal(SignalName.ResumeRequested);
    }

    private T GetRequiredNode<T>(NodePath path)
        where T : Node
    {
        var node = GetNodeOrNull<T>(path);
        if (node is null)
        {
            GD.PushError($"[PauseMenu] Missing {typeof(T).Name} at path: {path}");
        }

        return node;
    }
}
