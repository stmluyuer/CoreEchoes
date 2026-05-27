using Godot;

/**
 * 游戏占位场景控制器。
 * 挂在 game_scene 根节点上，连接 HUD、暂停菜单和返回主菜单按钮；只调度 UI 请求，不裁定正式玩法规则。
 */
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

    public bool IsPaused { get; private set; }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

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

        _hud.PauseRequested += RequestPause;
        _pauseMenu.ResumeRequested += RequestResume;
        _pauseMenu.MainMenuRequested += RequestMainMenu;

        // 当前项目尚未进入正式玩法阶段，这里只给 HUD 注入可验证的占位运行态文案。
        _hud.ApplyMockState(
            "Game Scene",
            "Waiting for Game Jam rules",
            "HUD reads placeholder runtime state. UI does not decide gameplay results."
        );
        _hud.ShowToast("UI placeholder ready.");
        GD.Print("[GameSceneController] Ready.");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed(InputActions.Pause))
        {
            return;
        }

        if (_hud?.IsModalOpen() == true)
        {
            return;
        }

        if (IsPaused)
        {
            RequestResume();
        }
        else
        {
            RequestPause();
        }

        GetViewport().SetInputAsHandled();
    }

    public void RequestPause()
    {
        SetPaused(true);
    }

    public void RequestResume()
    {
        SetPaused(false);
    }

    private void RequestMainMenu()
    {
        SetPaused(false);
        SceneRouter.RequestMainMenu(this);
    }

    private void SetPaused(bool paused)
    {
        if (IsPaused == paused)
        {
            return;
        }

        IsPaused = paused;

        var sceneTree = GetTree();
        if (sceneTree is not null)
        {
            sceneTree.Paused = paused;
        }

        if (paused)
        {
            _pauseMenu?.Open();
            _hud?.ShowToast("Game paused.");
            return;
        }

        _pauseMenu?.Close();
        _hud?.ShowToast("Game resumed.");
    }
}
