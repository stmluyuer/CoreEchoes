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

    [Export]
    public NodePath SceneLabelPath { get; set; } = "SceneLabel";

    [Export]
    public NodePath StateLabelPath { get; set; } = "StateLabel";

    [Export]
    public NodePath CharacterSpritePath { get; set; } = "CharacterSprite";

    [Export]
    public float CharacterMoveSpeed { get; set; } = 420.0f;

    [Export]
    public Vector2 CharacterBoundsMin { get; set; } = new(120.0f, 180.0f);

    [Export]
    public Vector2 CharacterBoundsMax { get; set; } = new(1800.0f, 980.0f);

    private Button _returnButton;
    private HUD _hud;
    private PauseMenu _pauseMenu;
    private Label _sceneLabel;
    private Label _stateLabel;
    private Node2D _characterSprite;

    public bool IsPaused { get; private set; }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        LocalizationService.ApplySettings(UserSettingsStore.Load());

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

        _sceneLabel = GetNodeOrNull<Label>(SceneLabelPath);
        _stateLabel = GetNodeOrNull<Label>(StateLabelPath);
        _characterSprite = GetNodeOrNull<Node2D>(CharacterSpritePath);
        if (_characterSprite is null)
        {
            GD.PushWarning($"[GameSceneController] Missing movable character at path: {CharacterSpritePath}");
        }

        _hud.PauseRequested += RequestPause;
        _pauseMenu.ResumeRequested += RequestResume;
        _pauseMenu.MainMenuRequested += RequestMainMenu;

        RefreshTexts();
        GD.Print("[GameSceneController] Ready.");
    }

    public override void _Process(double delta)
    {
        if (IsPaused || _characterSprite is null)
        {
            return;
        }

        var direction = Input.GetVector(
            InputActions.MoveLeft,
            InputActions.MoveRight,
            InputActions.MoveUp,
            InputActions.MoveDown
        );
        if (direction == Vector2.Zero)
        {
            return;
        }

        var nextPosition = _characterSprite.Position + direction * CharacterMoveSpeed * (float)delta;
        nextPosition.X = Mathf.Clamp(nextPosition.X, CharacterBoundsMin.X, CharacterBoundsMax.X);
        nextPosition.Y = Mathf.Clamp(nextPosition.Y, CharacterBoundsMin.Y, CharacterBoundsMax.Y);
        _characterSprite.Position = nextPosition;
    }

    private void RefreshTexts()
    {
        if (_returnButton is not null)
        {
            _returnButton.Text = LocalizationService.Text(LocalizationKeys.GameReturnMainMenu);
        }

        if (_sceneLabel is not null)
        {
            _sceneLabel.Text = LocalizationService.Text(LocalizationKeys.GameSceneTitle);
        }

        if (_stateLabel is not null)
        {
            _stateLabel.Text = LocalizationService.Text(LocalizationKeys.GameSceneState);
        }

        // 当前项目尚未进入正式玩法阶段，这里只给 HUD 注入可验证的占位运行态文案。
        _hud.ApplyMockState(
            LocalizationService.Text(LocalizationKeys.GameArea),
            LocalizationService.Text(LocalizationKeys.GameObjective),
            LocalizationService.Text(LocalizationKeys.GameStatus)
        );
        _hud.ShowToast(LocalizationService.Text(LocalizationKeys.ToastReady));
        _pauseMenu?.RefreshTexts();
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
            _hud?.ShowToast(LocalizationService.Text(LocalizationKeys.ToastPaused));
            return;
        }

        _pauseMenu?.Close();
        _hud?.ShowToast(LocalizationService.Text(LocalizationKeys.ToastResumed));
    }
}
