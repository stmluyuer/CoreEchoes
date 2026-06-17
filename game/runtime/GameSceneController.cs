using Godot;

/// <summary>
/// 游戏占位场景控制器。
/// 挂在 game_scene 根节点上，连接 HUD、暂停菜单和返回主菜单按钮；只调度 UI 请求，不裁定正式玩法规则。
/// </summary>
public partial class GameSceneController : Node2D
{
    /// <summary>
    /// 返回主菜单按钮的节点路径，由占位场景在 Inspector 中配置。
    /// </summary>
    [Export]
    public NodePath ReturnButtonPath { get; set; } = "CanvasLayer/Overlay/ReturnToMenuButton";

    /// <summary>
    /// HUD 根节点路径，用于显示占位运行态和暂停入口。
    /// </summary>
    [Export]
    public NodePath HudPath { get; set; } = "CanvasLayer/Overlay/HUD";

    /// <summary>
    /// 暂停菜单节点路径，负责展示继续和返回主菜单动作。
    /// </summary>
    [Export]
    public NodePath PauseMenuPath { get; set; } = "CanvasLayer/Overlay/PauseMenu";

    /// <summary>
    /// 场景标题文本节点路径，用于验证本地化刷新链路。
    /// </summary>
    [Export]
    public NodePath SceneLabelPath { get; set; } = "SceneLabel";

    /// <summary>
    /// 场景状态文本节点路径，用于显示当前占位场景说明。
    /// </summary>
    [Export]
    public NodePath StateLabelPath { get; set; } = "StateLabel";

    /// <summary>
    /// 可移动占位角色节点路径，仅用于验证输入和暂停对处理流程的影响。
    /// </summary>
    [Export]
    public NodePath CharacterSpritePath { get; set; } = "CharacterSprite";

    /// <summary>
    /// 占位角色移动速度，单位为像素每秒。
    /// </summary>
    [Export]
    public float CharacterMoveSpeed { get; set; } = 420.0f;

    /// <summary>
    /// 占位角色可移动区域的左上边界，避免验证节点移出可见区域。
    /// </summary>
    [Export]
    public Vector2 CharacterBoundsMin { get; set; } = new(120.0f, 180.0f);

    /// <summary>
    /// 占位角色可移动区域的右下边界，避免验证节点移出可见区域。
    /// </summary>
    [Export]
    public Vector2 CharacterBoundsMax { get; set; } = new(1800.0f, 980.0f);

    // Godot 节点引用在 _Ready 后才可靠，缓存后供输入、暂停和文本刷新复用。
    private Button _returnButton;
    private HUD _hud;
    private PauseMenu _pauseMenu;
    private Label _sceneLabel;
    private Label _stateLabel;
    private Node2D _characterSprite;

    /// <summary>
    /// 当前占位场景是否处于暂停状态；暂停只影响运行态调度，不代表正式战斗规则状态。
    /// </summary>
    public bool IsPaused { get; private set; }

    /// <summary>
    /// Godot 节点就绪入口。
    /// 缓存占位场景依赖节点，并连接 HUD、暂停菜单和场景切换请求。
    /// </summary>
    public override void _Ready()
    {
        // 控制器需要在 SceneTree.Paused 时继续接收暂停菜单输入和按钮回调。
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

    /// <summary>
    /// 驱动占位角色移动。
    /// 该移动只用于基础输入和暂停链路验证，不参与正式玩法规则。
    /// </summary>
    /// <param name="delta">上一帧到当前帧的时间间隔。</param>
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

    // 统一刷新占位场景和 HUD 文案，保持语言切换后的可见文本来源一致。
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

    /// <summary>
    /// 处理未被 UI 消费的暂停输入。
    /// HUD 弹层打开时不抢占输入，避免 Esc 同时关闭弹层和切换暂停状态。
    /// </summary>
    /// <param name="event">Godot 输入事件。</param>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed(InputActions.Pause))
        {
            return;
        }

        if (_hud?.IsModalOpen() == true)
        {
            // HUD 弹层打开时优先让弹层处理输入，避免暂停菜单抢占关闭流程。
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

    /// <summary>
    /// 请求进入暂停状态。
    /// 由 HUD 按钮或输入流程调用，真实状态切换集中到 SetPaused。
    /// </summary>
    public void RequestPause()
    {
        SetPaused(true);
    }

    /// <summary>
    /// 请求退出暂停状态。
    /// 由暂停菜单或输入流程调用，真实状态切换集中到 SetPaused。
    /// </summary>
    public void RequestResume()
    {
        SetPaused(false);
    }

    // 返回主菜单前先清理暂停状态，避免新场景继承 SceneTree.Paused。
    private void RequestMainMenu()
    {
        SetPaused(false);
        SceneRouter.RequestMainMenu(this);
    }

    // 暂停切换集中在这里，保证 HUD、菜单和 SceneTree 状态保持同步。
    private void SetPaused(bool paused)
    {
        if (IsPaused == paused)
        {
            return;
        }

        IsPaused = paused;

        // 使用 SceneTree.Paused 验证暂停链路；正式战斗的回合/结算暂停仍应由 Runtime/Core 裁定。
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
