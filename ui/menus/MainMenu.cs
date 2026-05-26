using Godot;

public partial class MainMenu : Control
{
    [Export]
    public NodePath StartButtonPath { get; set; } = "StartButton";

    private Button _startButton;

    public override void _Ready()
    {
        _startButton = GetNodeOrNull<Button>(StartButtonPath);
        if (_startButton is null)
        {
            GD.PushError($"[MainMenu] Missing StartButton at path: {StartButtonPath}");
            return;
        }

        _startButton.Pressed += RequestStartGame;
        _startButton.GrabFocus();
        GD.Print("[MainMenu] Ready.");
    }

    private void RequestStartGame()
    {
        SceneRouter.RequestStartGame(this);
    }
}
