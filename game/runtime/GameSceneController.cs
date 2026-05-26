using Godot;

public partial class GameSceneController : Node2D
{
    [Export]
    public NodePath ReturnButtonPath { get; set; } = "CanvasLayer/Overlay/ReturnToMenuButton";

    [Export]
    public NodePath HudPath { get; set; } = "CanvasLayer/Overlay/HUD";

    [Export]
    public NodePath PauseMenuPath { get; set; } = "CanvasLayer/Overlay/PauseMenu";

    private Button _returnButton;
    private HUD _hud;
    private PauseMenu _pauseMenu;

    public override void _Ready()
    {
        _returnButton = GetNodeOrNull<Button>(ReturnButtonPath);
        if (_returnButton is null)
        {
            GD.PushError($"[GameSceneController] Missing ReturnToMenuButton at path: {ReturnButtonPath}");
            return;
        }

        _returnButton.Pressed += RequestMainMenu;

        _hud = GetNodeOrNull<HUD>(HudPath);
        if (_hud is null)
        {
            GD.PushError($"[GameSceneController] Missing HUD at path: {HudPath}");
            return;
        }

        _pauseMenu = GetNodeOrNull<PauseMenu>(PauseMenuPath);
        if (_pauseMenu is null)
        {
            GD.PushError($"[GameSceneController] Missing PauseMenu at path: {PauseMenuPath}");
            return;
        }

        _hud.PauseRequested += RequestPauseMenu;
        _pauseMenu.ResumeRequested += RequestResume;
        _pauseMenu.MainMenuRequested += RequestMainMenu;
        _hud.ApplyMockState(
            "Game Scene",
            "Waiting for Game Jam rules",
            "HUD reads placeholder runtime state. UI does not decide gameplay results."
        );
        _hud.ShowToast("UI placeholder ready.");
        GD.Print("[GameSceneController] Ready.");
    }

    private void RequestPauseMenu()
    {
        _pauseMenu?.Open();
        _hud?.ShowToast("Pause requested by UI.");
    }

    private void RequestResume()
    {
        _hud?.ShowToast("Resume requested by UI.");
    }

    private void RequestMainMenu()
    {
        SceneRouter.RequestMainMenu(this);
    }
}
