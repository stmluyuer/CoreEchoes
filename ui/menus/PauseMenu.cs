using Godot;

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

    private Button _resumeButton;
    private Button _mainMenuButton;

    public override void _Ready()
    {
        _resumeButton = GetRequiredNode<Button>(ResumeButtonPath);
        _mainMenuButton = GetRequiredNode<Button>(MainMenuButtonPath);

        _resumeButton.Pressed += RequestResume;
        _mainMenuButton.Pressed += () => EmitSignal(SignalName.MainMenuRequested);
        Close();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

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
