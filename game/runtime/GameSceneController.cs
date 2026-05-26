using Godot;

public partial class GameSceneController : Node2D
{
    [Export]
    public NodePath ReturnButtonPath { get; set; } = "CanvasLayer/Overlay/ReturnToMenuButton";

    private Button _returnButton;

    public override void _Ready()
    {
        _returnButton = GetNodeOrNull<Button>(ReturnButtonPath);
        if (_returnButton is null)
        {
            GD.PushError($"[GameSceneController] Missing ReturnToMenuButton at path: {ReturnButtonPath}");
            return;
        }

        _returnButton.Pressed += RequestMainMenu;
        GD.Print("[GameSceneController] Ready.");
    }

    private void RequestMainMenu()
    {
        SceneRouter.RequestMainMenu(this);
    }
}
