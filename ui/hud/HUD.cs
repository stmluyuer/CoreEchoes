using Godot;

/**
 * 游戏 HUD 占位控制器。
 * 挂在 hud.tscn 根 Control 上，展示运行态文本、Toast、Modal，并把暂停按钮转换为请求信号。
 */
public partial class HUD : Control
{
    [Signal]
    public delegate void PauseRequestedEventHandler();

    [Export]
    public NodePath AreaLabelPath { get; set; } = "TopBar/Margin/HBox/AreaLabel";

    [Export]
    public NodePath ObjectiveLabelPath { get; set; } = "TopBar/Margin/HBox/ObjectiveLabel";

    [Export]
    public NodePath StatusLabelPath { get; set; } = "StatusPanel/Margin/StatusLabel";

    [Export]
    public NodePath ToastLabelPath { get; set; } = "ToastPanel/Margin/ToastLabel";

    [Export]
    public NodePath PauseButtonPath { get; set; } = "TopBar/Margin/HBox/PauseButton";

    [Export]
    public NodePath ModalOverlayPath { get; set; } = "ModalOverlay";

    [Export]
    public NodePath ModalTitlePath { get; set; } = "ModalOverlay/ModalPanel/Margin/VBox/ModalTitle";

    [Export]
    public NodePath ModalBodyPath { get; set; } = "ModalOverlay/ModalPanel/Margin/VBox/ModalBody";

    [Export]
    public NodePath ModalCloseButtonPath { get; set; } = "ModalOverlay/ModalPanel/Margin/VBox/CloseButton";

    private Label _areaLabel;
    private Label _objectiveLabel;
    private Label _statusLabel;
    private Label _toastLabel;
    private Button _pauseButton;
    private Control _modalOverlay;
    private Label _modalTitle;
    private Label _modalBody;
    private Button _modalCloseButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _areaLabel = GetRequiredNode<Label>(AreaLabelPath);
        _objectiveLabel = GetRequiredNode<Label>(ObjectiveLabelPath);
        _statusLabel = GetRequiredNode<Label>(StatusLabelPath);
        _toastLabel = GetRequiredNode<Label>(ToastLabelPath);
        _pauseButton = GetRequiredNode<Button>(PauseButtonPath);
        _modalOverlay = GetRequiredNode<Control>(ModalOverlayPath);
        _modalTitle = GetRequiredNode<Label>(ModalTitlePath);
        _modalBody = GetRequiredNode<Label>(ModalBodyPath);
        _modalCloseButton = GetRequiredNode<Button>(ModalCloseButtonPath);

        LocalizationService.EnsureTranslationsRegistered();
        _pauseButton.Pressed += () => EmitSignal(SignalName.PauseRequested);
        _modalCloseButton.Pressed += CloseModal;
        RefreshStaticTexts();
        CloseModal();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_modalOverlay is null || !_modalOverlay.Visible)
        {
            return;
        }

        // Modal 打开时优先关闭自身并消费取消输入，不把取消键继续传给暂停菜单。
        if (@event.IsActionPressed(InputActions.Cancel))
        {
            CloseModal();
            GetViewport().SetInputAsHandled();
        }
    }

    public void ApplyMockState(string area, string objective, string status)
    {
        if (_areaLabel is null || _objectiveLabel is null || _statusLabel is null)
        {
            return;
        }

        _areaLabel.Text = area;
        _objectiveLabel.Text = objective;
        _statusLabel.Text = status;
    }

    public void ShowToast(string message)
    {
        if (_toastLabel is null)
        {
            return;
        }

        _toastLabel.Text = message;
    }

    public void ShowModal(string title, string body)
    {
        if (_modalOverlay is null || _modalTitle is null || _modalBody is null)
        {
            return;
        }

        _modalTitle.Text = title;
        _modalBody.Text = body;
        _modalOverlay.Visible = true;
        _modalCloseButton?.GrabFocus();
    }

    public void CloseModal()
    {
        if (_modalOverlay is not null)
        {
            _modalOverlay.Visible = false;
        }
    }

    public void RefreshStaticTexts()
    {
        if (_areaLabel is not null)
        {
            _areaLabel.Text = LocalizationService.Text(LocalizationKeys.HudArea);
        }

        if (_objectiveLabel is not null)
        {
            _objectiveLabel.Text = LocalizationService.Text(LocalizationKeys.HudObjective);
        }

        if (_statusLabel is not null)
        {
            _statusLabel.Text = LocalizationService.Text(LocalizationKeys.HudStatus);
        }

        if (_toastLabel is not null)
        {
            _toastLabel.Text = LocalizationService.Text(LocalizationKeys.HudToast);
        }

        if (_pauseButton is not null)
        {
            _pauseButton.Text = LocalizationService.Text(LocalizationKeys.HudPause);
        }

        if (_modalTitle is not null)
        {
            _modalTitle.Text = LocalizationService.Text(LocalizationKeys.HudModalTitle);
        }

        if (_modalBody is not null)
        {
            _modalBody.Text = LocalizationService.Text(LocalizationKeys.HudModalBody);
        }

        if (_modalCloseButton is not null)
        {
            _modalCloseButton.Text = LocalizationService.Text(LocalizationKeys.HudClose);
        }
    }

    public bool IsModalOpen()
    {
        return _modalOverlay?.Visible == true;
    }

    private T GetRequiredNode<T>(NodePath path)
        where T : Node
    {
        var node = GetNodeOrNull<T>(path);
        if (node is null)
        {
            GD.PushError($"[HUD] Missing {typeof(T).Name} at path: {path}");
        }

        return node;
    }
}
