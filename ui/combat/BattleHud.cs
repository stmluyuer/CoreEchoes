using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// 正式战斗 HUD 首版。
/// 只消费 CombatRuntime 快照和事件，负责展示第一人称战斗状态、低语和 P 键请求入口。
/// </summary>
public partial class BattleHud : Control
{
    private const string CombatBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_red_cavern.png";
    private const string EarthcoreBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_earthcore.png";
    private const string DeathChoiceBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_death_choice.png";
    private const string EnemyPlaceholderPath = "res://assets/ui/placeholders/combat/enemy_heat_rock_worm_placeholder.png";
    private const string CaveBatEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_cave_bat_256.png";
    private const string EarthcoreShadowEnemyPath = "res://assets/ui/placeholders/generated/enemies/boss_earthcore_shadow_512.png";
    private const string IceBladeCardPath = "res://assets/ui/placeholders/combat/card_ice_blade_placeholder.png";
    private const string IceBreathCardPath = "res://assets/ui/placeholders/combat/card_ice_breath_placeholder.png";
    private const string IceShieldCardPath = "res://assets/ui/placeholders/combat/card_ice_shield_placeholder.png";
    private const string WaterWaveCardPath = "res://assets/ui/placeholders/combat/card_water_wave_placeholder.png";
    private const string PKeySafeIconPath = "res://assets/ui/placeholders/generated/icons/p_key_safe.png";
    private const string PKeyDangerIconPath = "res://assets/ui/placeholders/generated/icons/p_key_danger.png";
    private const string PKeyHighRiskIconPath = "res://assets/ui/placeholders/generated/icons/p_key_high_risk.png";
    private const string PKeyNearDeathIconPath = "res://assets/ui/placeholders/generated/icons/p_key_near_death.png";
    private const string HealthBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_health.png";
    private const string ShieldBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_shield.png";
    private const string HeatBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_heat.png";
    private const string ActionPointIconPath = "res://assets/ui/placeholders/generated/ui/icon_action_point.png";
    private const string CardFrameNormalPath = "res://assets/ui/placeholders/generated/ui/card_frame_normal.png";
    private const string CardFrameDarkPath = "res://assets/ui/placeholders/generated/ui/card_frame_dark.png";

    private static readonly Color StonePanel = new(0.09f, 0.095f, 0.105f, 0.88f);
    private static readonly Color StoneBorder = new(0.45f, 0.48f, 0.52f, 0.82f);
    private static readonly Color HeartRed = new(0.72f, 0.08f, 0.09f, 1f);
    private static readonly Color HeartRedDim = new(0.24f, 0.035f, 0.045f, 0.92f);
    private static readonly Color EchoBlue = new(0.25f, 0.66f, 0.92f, 1f);
    private static readonly Color FrostText = new(0.82f, 0.94f, 1f, 1f);

    private readonly List<Button> _cardButtons = new();
    private readonly List<PanelContainer> _enemyPanels = new();
    private readonly Dictionary<string, Button> _flowActionButtons = new();
    private readonly List<string> _visibleEnemyTexturePaths = new();

    private CombatRuntime _runtime;
    private RunFlowRuntime _runFlowRuntime;
    private IRuntimeDebugProvider _debugProvider;
    private CombatSnapshot _snapshot;
    private bool _shopGiftChoicesVisible;
    private int _pKeyDangerLevel;
    private string _lastAudioRequestId = string.Empty;
    private Label _playerStatusLabel;
    private Label _heatStatusLabel;
    private ProgressBar _heatBar;
    private Label _runStatusLabel;
    private Label _goldLabel;
    private Label _enemyStatusLabel;
    private HBoxContainer _enemyRow;
    private VBoxContainer _pileColumn;
    private Label _actionPointLabel;
    private Label _drawPileLabel;
    private Label _discardPileLabel;
    private HBoxContainer _handRow;
    private VBoxContainer _actionColumn;
    private Button _endTurnButton;
    private Button _pKeyButton;
    private Label _pKeyHintLabel;
    private Label _heartMarkLabel;
    private Label _restraintEchoLabel;
    private Label _whisperLabel;
    private Label _feedbackLabel;
    private Label _progressStatusLabel;
    private HFlowContainer _flowActionContainer;
    private TextureRect _backgroundTexture;
    private ColorRect _lowHealthEdge;
    private ColorRect _heatEdge;
    private ColorRect _markEdge;
    private ColorRect _echoEdge;
    private string _activeBackgroundPath = string.Empty;
    private string _activePKeyIconPath = string.Empty;
    private int _generatedStatusIconCount;
    private bool _usesGeneratedCardFrame;

    public override void _Ready()
    {
        BuildLayout();
        ApplyEmptyState();
    }

    public override void _ExitTree()
    {
        UnregisterDebugProvider();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(InputActions.Temptation) || @event.IsActionPressed(InputActions.PPressed))
        {
            RequestPKeyFromKeyboard();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (_snapshot?.Temptation.PendingPKeyConfirmation != PKeyConfirmationContext.None)
        {
            if (@event.IsActionPressed(InputActions.Confirm))
            {
                ConfirmPKeyForSmokeTest();
                GetViewport().SetInputAsHandled();
            }
            else if (@event.IsActionPressed(InputActions.Cancel))
            {
                CancelPKeyForSmokeTest();
                GetViewport().SetInputAsHandled();
            }
        }
    }

    public string PlayerStatusText => _playerStatusLabel?.Text ?? string.Empty;

    public string HeatStatusText => _heatStatusLabel?.Text ?? string.Empty;

    public string RunStatusText => _runStatusLabel?.Text ?? string.Empty;

    public string EnemyStatusText => _enemyStatusLabel?.Text ?? string.Empty;

    public string ActionStatusText => _actionPointLabel?.Text ?? string.Empty;

    public string PKeyHintText => _pKeyHintLabel?.Text ?? string.Empty;

    public string WhisperText => _whisperLabel?.Text ?? string.Empty;

    public string FeedbackText => _feedbackLabel?.Text ?? string.Empty;

    public int HandCardCount => _cardButtons.Count;

    public bool HeartMarkVisible => _heartMarkLabel?.Visible == true;

    public bool RestraintEchoVisible => _restraintEchoLabel?.Visible == true;

    public bool PKeyDangerVisible => _pKeyDangerLevel > 0;

    public bool LowHealthEdgeVisible => _lowHealthEdge?.Visible == true;

    public bool HeatEdgeVisible => _heatEdge?.Visible == true;

    public bool MarkEdgeVisible => _markEdge?.Visible == true;

    public bool EchoEdgeVisible => _echoEdge?.Visible == true;

    public string ProgressStatusText => _progressStatusLabel?.Text ?? string.Empty;

    public string LastAudioRequestIdForSmokeTest => _lastAudioRequestId;

    public int FlowActionCountForSmokeTest => _flowActionButtons.Count;

    public CombatSnapshot SnapshotForSmokeTest => _snapshot;

    public string ActiveBackgroundPathForSmokeTest => _activeBackgroundPath;

    public string ActivePKeyIconPathForSmokeTest => _activePKeyIconPath;

    public int GeneratedStatusIconCountForSmokeTest => _generatedStatusIconCount;

    public bool UsesGeneratedCardFrameForSmokeTest => _usesGeneratedCardFrame;

    public string VisibleEnemyTexturePathsForSmokeTest => string.Join("|", _visibleEnemyTexturePaths);

    public event Action ReturnToMenuRequested = delegate { };

    public void AttachRuntime(CombatRuntime runtime)
    {
        _runFlowRuntime = null;
        AttachCombatRuntime(runtime);
    }

    private void AttachCombatRuntime(CombatRuntime runtime)
    {
        if (_runtime is not null)
        {
            _runtime.SnapshotChanged -= ApplySnapshot;
        }

        _runtime = runtime;
        if (_runtime is not null)
        {
            _runtime.SnapshotChanged += ApplySnapshot;
        }

        RegisterDebugProviderForCurrentRuntime();
    }

    /// <summary>
    /// 接入完整 Run 编排层；HUD 仍只订阅底层只读快照。
    /// </summary>
    public void AttachRunFlowRuntime(RunFlowRuntime runtime)
    {
        _runFlowRuntime = runtime;
        AttachCombatRuntime(runtime?.CombatRuntime);
    }

    public CombatSnapshot StartNewRunForSmokeTest(int seed = 0)
    {
        var runtime = new RunFlowRuntime();
        AttachRunFlowRuntime(runtime);
        return runtime.StartNewRun(seed);
    }

    public bool HasFlowActionForSmokeTest(string actionId)
    {
        return _flowActionButtons.ContainsKey(actionId);
    }

    public void PressFlowActionForSmokeTest(string actionId)
    {
        if (!_flowActionButtons.TryGetValue(actionId, out var button))
        {
            throw new InvalidOperationException($"Flow action is not available: {actionId}");
        }

        button.EmitSignal(BaseButton.SignalName.Pressed);
    }

    public void CompleteCurrentCombatForRunSmokeTest()
    {
        if (_runFlowRuntime is null)
        {
            throw new InvalidOperationException("Run flow runtime is not attached.");
        }

        ApplyRuntimeResult(_runFlowRuntime.CompleteCombatForValidation());
    }

    public CombatSnapshot StartDefaultCombatForSmokeTest(int seed = 0)
    {
        var runtime = new CombatRuntime();
        AttachRuntime(runtime);
        return runtime.StartDefaultCombat(seed);
    }

    public void ApplySnapshot(CombatSnapshot snapshot)
    {
        _snapshot = snapshot;
        if (_playerStatusLabel is null)
        {
            return;
        }

        _playerStatusLabel.Text = LocalizationService.Format(
            LocalizationKeys.BattlePlayerStatus,
            snapshot.Player.Health,
            snapshot.Player.MaxHealth,
            snapshot.Player.Block
        );
        _heatStatusLabel.Text = LocalizationService.Format(
            LocalizationKeys.BattleHeatStatus,
            snapshot.Heat,
            FormatHeatStage(snapshot.HeatStage)
        );
        _heatBar.Value = snapshot.Heat;
        _runStatusLabel.Text = LocalizationService.Format(
            LocalizationKeys.BattleRunStatus,
            snapshot.Run.CurrentLayer,
            FormatEncounter(snapshot.Run)
        );
        _goldLabel.Text = LocalizationService.Format(LocalizationKeys.BattleGoldStatus, snapshot.Progression.Gold);
        _actionPointLabel.Text = LocalizationService.Format(
            LocalizationKeys.BattleActionPointStatus,
            snapshot.Player.ActionPoints,
            snapshot.Player.MaxActionPoints
        );
        _drawPileLabel.Text = LocalizationService.Format(LocalizationKeys.BattleDrawPileStatus, snapshot.DrawPileCount);
        _discardPileLabel.Text = LocalizationService.Format(LocalizationKeys.BattleDiscardPileStatus, snapshot.DiscardPileCount);
        _endTurnButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn;

        RefreshEnemies(snapshot);
        RefreshHand(snapshot);
        RefreshTemptation(snapshot);
        RefreshEdges(snapshot);
        RefreshBackground(snapshot);
        RefreshProgression(snapshot);
        RefreshFlowActions(snapshot);
        RefreshCombatControlVisibility(snapshot);
    }

    public void ApplyRuntimeResult(CombatRuntimeResult result)
    {
        ApplySnapshot(result.Snapshot);
        GetRuntimeConsole()?.RecordRuntimeEvents(result.Events, "battle_hud");
        _feedbackLabel.Text = result.Accepted
            ? FormatEvents(result.Events)
            : LocalizationService.Format(LocalizationKeys.BattleFeedbackRejected, result.RejectionReason);
        PlayFeedbackAudio(result);
    }

    public void ClickPKeyForSmokeTest()
    {
        HandlePKeyMousePressed();
    }

    public void RequestPKeyForSmokeTest()
    {
        RequestPKeyFromKeyboard();
    }

    public void ConfirmPKeyForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runFlowRuntime is not null
            ? _runFlowRuntime.ConfirmCombatPKeyTouch()
            : _runtime.ConfirmPKeyTouch());
    }

    public void CancelPKeyForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runFlowRuntime is not null
            ? _runFlowRuntime.CancelCombatPKeyTouch()
            : _runtime.CancelPKeyTouch());
    }

    public void EndTurnForSmokeTest()
    {
        RequestEndTurn();
    }

    public void PlayFirstCardForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault();
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
            return;
        }

        RequestPlayCard(card);
    }

    public void PlayFirstCardWithInvalidTargetForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy);
        if (card is null || _runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoEnemyCard));
            return;
        }

        ApplyRuntimeResult(_runtime.PlayCard(card.InstanceId, "missing_enemy"));
    }

    public void ApplyRuntimeResultForSmokeTestApplyDepthHeat()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runtime.ApplyDepthHeat());
    }

    public void BeginAndLeaveShopForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runtime.BeginShopVisit());
        ApplyRuntimeResult(_runtime.LeaveShop());
    }

    public void BeginShopForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runtime.BeginShopVisit());
    }

    public void CompleteCombatAndGenerateRewardForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runtime.CompleteCombatForValidation());
        ApplyRuntimeResult(_runtime.GenerateCombatReward(12));
    }

    public void AdvanceToTrialFinaleForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        AdvanceRunToFinaleEntrance();
        ApplyRuntimeResult(_runtime.EnterFinale());
    }

    public void AdvanceTrialToTrueEndingForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        for (var index = 0; index < 5; index++)
        {
            ApplyRuntimeResult(_runtime.AdvanceTrialRound());
        }
    }

    public void AdvanceToBossFinaleForSmokeTest()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runtime.RequestCombatPKeyTouch());
        ApplyRuntimeResult(_runtime.ConfirmPKeyTouch());
        AdvanceRunToFinaleEntrance();
        ApplyRuntimeResult(_runtime.EnterFinale());
    }

    public void ApplyLowHealthSnapshotForSmokeTest()
    {
        if (_snapshot is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoSnapshot));
            return;
        }

        ApplySnapshot(_snapshot with
        {
            Player = _snapshot.Player with { Health = Math.Max(1, _snapshot.Player.MaxHealth / 5) },
        });
    }

    private void BuildLayout()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        Theme = ResourceLoader.Load<Theme>("res://ui/common/default_theme.tres");
        _generatedStatusIconCount = 0;

        _activeBackgroundPath = CombatBackgroundPath;
        var background = new TextureRect
        {
            Name = "CaveBackground",
            Texture = LoadTexture(_activeBackgroundPath),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        background.SetOffsetsPreset(LayoutPreset.FullRect);
        _backgroundTexture = background;
        AddChild(background);

        var dimmer = new ColorRect
        {
            Name = "Dimmer",
            Color = new Color(0.02f, 0.025f, 0.03f, 0.45f),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        dimmer.SetAnchorsPreset(LayoutPreset.FullRect);
        dimmer.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(dimmer);

        _lowHealthEdge = CreateEdgeOverlay("LowHealthEdge", new Color(0.64f, 0.02f, 0.035f, 0.22f));
        _heatEdge = CreateEdgeOverlay("HeatEdge", new Color(0.8f, 0.19f, 0.04f, 0.18f));
        _markEdge = CreateEdgeOverlay("MarkEdge", new Color(0.78f, 0.02f, 0.05f, 0.12f));
        _echoEdge = CreateEdgeOverlay("EchoEdge", new Color(0.12f, 0.55f, 0.86f, 0.13f));

        var root = new MarginContainer { Name = "BattleHudRoot" };
        root.SetAnchorsPreset(LayoutPreset.FullRect);
        root.SetOffsetsPreset(LayoutPreset.FullRect);
        root.AddThemeConstantOverride("margin_left", 18);
        root.AddThemeConstantOverride("margin_top", 14);
        root.AddThemeConstantOverride("margin_right", 18);
        root.AddThemeConstantOverride("margin_bottom", 14);
        AddChild(root);

        var vertical = new VBoxContainer { Name = "BattleHudColumns" };
        vertical.AddThemeConstantOverride("separation", 10);
        root.AddChild(vertical);

        vertical.AddChild(BuildTopBar());

        var battlefield = BuildBattlefield();
        battlefield.SizeFlagsVertical = SizeFlags.ExpandFill;
        vertical.AddChild(battlefield);

        vertical.AddChild(BuildBottomBar());
    }

    private Control BuildTopBar()
    {
        var panel = CreatePanel("TopResourceBar");
        panel.CustomMinimumSize = new Vector2(0, 58);

        var margin = CreateMargin(14, 8, 14, 8);
        panel.AddChild(margin);

        var row = new HBoxContainer { Name = "TopResourceRow" };
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);

        _playerStatusLabel = CreateStatusLabel(
            "PlayerStatus",
            LocalizationService.Format(LocalizationKeys.BattlePlayerStatus, "--", "--", "--"),
            176
        );
        _heatStatusLabel = CreateStatusLabel(
            "HeatStatus",
            LocalizationService.Format(LocalizationKeys.BattleHeatStatus, "--", "--"),
            126
        );
        _heatBar = new ProgressBar
        {
            Name = "HeatBar",
            MinValue = 0,
            MaxValue = 100,
            Value = 0,
            CustomMinimumSize = new Vector2(110, 20),
            ShowPercentage = false,
        };
        _runStatusLabel = CreateStatusLabel(
            "RunStatus",
            LocalizationService.Format(LocalizationKeys.BattleRunStatus, "-", "--"),
            190
        );
        _goldLabel = CreateStatusLabel("GoldStatus", LocalizationService.Format(LocalizationKeys.BattleGoldStatus, 0), 84);
        var pauseButton = new Button
        {
            Name = "PauseButton",
            Text = LocalizationService.Text(LocalizationKeys.BattlePause),
            CustomMinimumSize = new Vector2(76, 34),
            Disabled = true,
            FocusMode = FocusModeEnum.None,
        };

        row.AddChild(CreateGeneratedIcon("HealthBarIcon", HealthBarIconPath, new Vector2(32, 24)));
        row.AddChild(_playerStatusLabel);
        row.AddChild(CreateGeneratedIcon("ShieldBarIcon", ShieldBarIconPath, new Vector2(32, 24)));
        row.AddChild(CreateGeneratedIcon("HeatBarIcon", HeatBarIconPath, new Vector2(32, 24)));
        row.AddChild(_heatStatusLabel);
        row.AddChild(_heatBar);
        row.AddChild(_runStatusLabel);
        row.AddChild(_goldLabel);
        row.AddChild(CreateSpacer());
        row.AddChild(pauseButton);
        return panel;
    }

    private Control BuildBattlefield()
    {
        var layer = new Control { Name = "FirstPersonBattlefield" };
        layer.CustomMinimumSize = new Vector2(0, 132);

        _whisperLabel = new Label
        {
            Name = "WhisperLabel",
            Text = LocalizationService.Text(LocalizationKeys.BattleWhisperIdle),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        _whisperLabel.AddThemeFontSizeOverride("font_size", 24);
        _whisperLabel.AddThemeColorOverride("font_color", new Color(1f, 0.78f, 0.78f, 0.95f));
        _whisperLabel.SetAnchorsPreset(LayoutPreset.CenterTop);
        _whisperLabel.OffsetLeft = -260;
        _whisperLabel.OffsetRight = 260;
        _whisperLabel.OffsetTop = 8;
        _whisperLabel.OffsetBottom = 58;
        layer.AddChild(_whisperLabel);

        _enemyRow = new HBoxContainer { Name = "EnemyRow" };
        _enemyRow.Alignment = BoxContainer.AlignmentMode.Center;
        _enemyRow.AddThemeConstantOverride("separation", 18);
        _enemyRow.SetAnchorsPreset(LayoutPreset.Center);
        _enemyRow.OffsetLeft = -330;
        _enemyRow.OffsetTop = -86;
        _enemyRow.OffsetRight = 330;
        _enemyRow.OffsetBottom = 110;
        layer.AddChild(_enemyRow);

        _enemyStatusLabel = new Label
        {
            Name = "EnemySummary",
            Text = LocalizationService.Format(LocalizationKeys.BattleEnemyIntent, "--", "--"),
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        _enemyStatusLabel.AddThemeColorOverride("font_color", FrostText);
        _enemyStatusLabel.SetAnchorsPreset(LayoutPreset.CenterBottom);
        _enemyStatusLabel.OffsetLeft = -280;
        _enemyStatusLabel.OffsetTop = -52;
        _enemyStatusLabel.OffsetRight = 280;
        _enemyStatusLabel.OffsetBottom = -4;
        layer.AddChild(_enemyStatusLabel);

        _feedbackLabel = new Label
        {
            Name = "FeedbackLabel",
            Text = LocalizationService.Text(LocalizationKeys.BattleFeedbackWaiting),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        _feedbackLabel.AddThemeColorOverride("font_color", new Color(0.86f, 0.9f, 0.92f, 0.95f));
        _feedbackLabel.SetAnchorsPreset(LayoutPreset.BottomLeft);
        _feedbackLabel.OffsetLeft = 4;
        _feedbackLabel.OffsetTop = -64;
        _feedbackLabel.OffsetRight = 340;
        _feedbackLabel.OffsetBottom = -4;
        layer.AddChild(_feedbackLabel);

        var progressPanel = CreatePanel("ProgressStatusPanel");
        progressPanel.AnchorLeft = 1.0f;
        progressPanel.AnchorRight = 1.0f;
        progressPanel.AnchorTop = 0.0f;
        progressPanel.AnchorBottom = 0.0f;
        progressPanel.OffsetLeft = -520;
        progressPanel.OffsetTop = 72;
        progressPanel.OffsetRight = -4;
        progressPanel.OffsetBottom = 236;
        var progressMargin = CreateMargin(10, 8, 10, 8);
        var progressColumn = new VBoxContainer { Name = "ProgressColumn" };
        progressColumn.AddThemeConstantOverride("separation", 6);
        _progressStatusLabel = new Label
        {
            Name = "ProgressStatus",
            Text = LocalizationService.Text(LocalizationKeys.BattleProgressCombat),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            VerticalAlignment = VerticalAlignment.Center,
        };
        _progressStatusLabel.AddThemeFontSizeOverride("font_size", 14);
        _progressStatusLabel.AddThemeColorOverride("font_color", FrostText);
        _flowActionContainer = new HFlowContainer
        {
            Name = "FlowActions",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
        };
        _flowActionContainer.AddThemeConstantOverride("h_separation", 6);
        _flowActionContainer.AddThemeConstantOverride("v_separation", 5);
        progressColumn.AddChild(_progressStatusLabel);
        progressColumn.AddChild(_flowActionContainer);
        progressMargin.AddChild(progressColumn);
        progressPanel.AddChild(progressMargin);
        layer.AddChild(progressPanel);

        return layer;
    }

    private Control BuildBottomBar()
    {
        var panel = CreatePanel("BottomActionBar");
        panel.CustomMinimumSize = new Vector2(0, 150);
        var margin = CreateMargin(12, 10, 12, 10);
        panel.AddChild(margin);

        var row = new HBoxContainer { Name = "BottomActionRow" };
        row.AddThemeConstantOverride("separation", 10);
        margin.AddChild(row);

        _pileColumn = new VBoxContainer { Name = "PileColumn", CustomMinimumSize = new Vector2(112, 0) };
        _pileColumn.AddThemeConstantOverride("separation", 8);
        var actionPointIcon = CreateGeneratedIcon("ActionPointIcon", ActionPointIconPath, new Vector2(34, 34));
        actionPointIcon.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _actionPointLabel = CreateStatusLabel(
            "ActionPointStatus",
            LocalizationService.Format(LocalizationKeys.BattleActionPointStatus, "-", "-"),
            104
        );
        _pileColumn.AddChild(actionPointIcon);
        _drawPileLabel = CreateStatusLabel(
            "DrawPileStatus",
            LocalizationService.Format(LocalizationKeys.BattleDrawPileStatus, "--"),
            104
        );
        _discardPileLabel = CreateStatusLabel(
            "DiscardPileStatus",
            LocalizationService.Format(LocalizationKeys.BattleDiscardPileStatus, "--"),
            104
        );
        _pileColumn.AddChild(_actionPointLabel);
        _pileColumn.AddChild(_drawPileLabel);
        _pileColumn.AddChild(_discardPileLabel);

        _handRow = new HBoxContainer { Name = "HandRow" };
        _handRow.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _handRow.Alignment = BoxContainer.AlignmentMode.Center;
        _handRow.AddThemeConstantOverride("separation", 8);

        _actionColumn = new VBoxContainer { Name = "ActionColumn", CustomMinimumSize = new Vector2(154, 0) };
        _actionColumn.AddThemeConstantOverride("separation", 8);
        _endTurnButton = new Button
        {
            Name = "EndTurnButton",
            Text = LocalizationService.Text(LocalizationKeys.BattleEndTurn),
            CustomMinimumSize = new Vector2(132, 42),
        };
        _endTurnButton.Pressed += RequestEndTurn;

        _pKeyButton = new Button
        {
            Name = "PKeyButton",
            Text = "P",
            TooltipText = LocalizationService.Text(LocalizationKeys.BattlePKeyTooltip),
            CustomMinimumSize = new Vector2(76, 54),
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.Help,
        };
        _activePKeyIconPath = PKeySafeIconPath;
        _pKeyButton.Icon = LoadTexture(_activePKeyIconPath);
        _pKeyButton.ExpandIcon = true;
        _pKeyButton.Pressed += HandlePKeyMousePressed;
        _pKeyButton.MouseEntered += () => SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackPKeyMouse));

        _pKeyHintLabel = new Label
        {
            Name = "PKeyHint",
            Text = LocalizationService.Text(LocalizationKeys.BattlePKeyHint),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        _pKeyHintLabel.AddThemeFontSizeOverride("font_size", 14);
        _heartMarkLabel = CreateSmallStatus(
            "HeartMarkStatus",
            LocalizationService.Format(LocalizationKeys.BattleHeartMarkStatus, 0),
            HeartRed
        );
        _restraintEchoLabel = CreateSmallStatus(
            "RestraintEchoStatus",
            LocalizationService.Format(LocalizationKeys.BattleRestraintEchoStatus, 0),
            EchoBlue
        );

        _actionColumn.AddChild(_endTurnButton);
        _actionColumn.AddChild(_pKeyButton);
        _actionColumn.AddChild(_pKeyHintLabel);
        _actionColumn.AddChild(_heartMarkLabel);
        _actionColumn.AddChild(_restraintEchoLabel);

        row.AddChild(_pileColumn);
        row.AddChild(_handRow);
        row.AddChild(_actionColumn);
        return panel;
    }

    private void RefreshEnemies(CombatSnapshot snapshot)
    {
        foreach (var panel in _enemyPanels)
        {
            panel.QueueFree();
        }

        _enemyPanels.Clear();
        _visibleEnemyTexturePaths.Clear();

        var summaries = new List<string>();
        if (snapshot.Finale.Phase == FinalePhase.Boss)
        {
            AddEnemyPresentation(
                "FinaleBoss_EarthcoreShadow",
                EarthcoreShadowEnemyPath,
                "Earthcore Shadow",
                $"HP {snapshot.Finale.BossHealth}/{snapshot.Finale.BossMaxHealth}",
                $"Abilities {snapshot.Finale.BossAbilities.Count}"
            );
            _enemyStatusLabel.Text = LocalizationService.Format(
                LocalizationKeys.BattleFinaleBoss,
                snapshot.Finale.BossHealth,
                snapshot.Finale.BossMaxHealth,
                snapshot.Finale.BossAbilities.Count
            );
            return;
        }

        foreach (var enemy in snapshot.Enemies.Take(3))
        {
            var enemyName = LocalizeNameKey(enemy.NameKey);
            AddEnemyPresentation(
                $"Enemy_{enemy.Id}",
                GetEnemyTexturePath(enemy, snapshot),
                enemyName,
                $"HP {enemy.Health}/{enemy.MaxHealth}",
                LocalizationService.Format(LocalizationKeys.BattleEnemyIntent, FormatIntentId(enemy.IntentId), enemy.IntentDamage)
            );
            summaries.Add($"{enemyName} HP {enemy.Health}/{enemy.MaxHealth} Intent {FormatIntentId(enemy.IntentId)} {enemy.IntentDamage}");
        }

        _enemyStatusLabel.Text = summaries.Count == 0 ? LocalizationService.Text(LocalizationKeys.BattleEnemyNone) : string.Join(" | ", summaries);
    }

    private void AddEnemyPresentation(string nodeName, string texturePath, string title, string hpText, string intentText)
    {
        var panel = CreatePanel(nodeName);
        panel.CustomMinimumSize = new Vector2(148, 166);
        var margin = CreateMargin(8, 8, 8, 8);
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 4);
        var sprite = new TextureRect
        {
            Texture = LoadTexture(texturePath),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(96, 72),
        };
        var nameLabel = CreateCenteredLabel(title, 15);
        var hpLabel = CreateCenteredLabel(hpText, 14);
        var intentLabel = CreateCenteredLabel(intentText, 14);
        column.AddChild(sprite);
        column.AddChild(nameLabel);
        column.AddChild(hpLabel);
        column.AddChild(intentLabel);
        margin.AddChild(column);
        panel.AddChild(margin);
        _enemyRow.AddChild(panel);
        _enemyPanels.Add(panel);
        _visibleEnemyTexturePaths.Add(texturePath);
    }

    private void RefreshHand(CombatSnapshot snapshot)
    {
        foreach (var button in _cardButtons)
        {
            button.QueueFree();
        }

        _cardButtons.Clear();

        if (!ShouldShowCombatHand(snapshot))
        {
            return;
        }

        foreach (var card in snapshot.Hand.Take(6))
        {
            var button = new Button
            {
                Name = $"Card_{card.InstanceId}",
                CustomMinimumSize = new Vector2(112, 126),
                TooltipText = LocalizationService.Text(LocalizationKeys.BattleCardTooltip),
                Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn,
            };
            button.Pressed += () => RequestPlayCard(card);

            var column = new VBoxContainer();
            column.AddThemeConstantOverride("separation", 3);
            var frame = new TextureRect
            {
                Name = "CardFrame",
                Texture = LoadTexture(GetCardFramePath(card.CardId)),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            frame.SetAnchorsPreset(LayoutPreset.FullRect);
            frame.SetOffsetsPreset(LayoutPreset.FullRect);
            _usesGeneratedCardFrame = true;
            var art = new TextureRect
            {
                Texture = LoadCardTexture(card.CardId),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(94, 54),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            var title = CreateCenteredLabel(LocalizeNameKey(card.NameKey), 13);
            var cost = CreateCenteredLabel(LocalizationService.Format(LocalizationKeys.BattleCardCost, card.Cost), 13);
            var target = CreateCenteredLabel(FormatTarget(card.TargetType), 12);
            column.AddChild(art);
            column.AddChild(title);
            column.AddChild(cost);
            column.AddChild(target);

            var contentMargin = CreateMargin(7, 10, 7, 8);
            contentMargin.MouseFilter = MouseFilterEnum.Ignore;
            contentMargin.SetAnchorsPreset(LayoutPreset.FullRect);
            contentMargin.SetOffsetsPreset(LayoutPreset.FullRect);
            contentMargin.AddChild(column);
            button.AddChild(frame);
            button.AddChild(contentMargin);
            _handRow.AddChild(button);
            _cardButtons.Add(button);
        }
    }

    private void RefreshTemptation(CombatSnapshot snapshot)
    {
        var temptation = snapshot.Temptation;
        var pKeyAvailable = IsPKeyAvailable(snapshot);
        _heartMarkLabel.Visible = pKeyAvailable && temptation.HasTouchedPKeyThisRun;
        _heartMarkLabel.Text = LocalizationService.Format(LocalizationKeys.BattleHeartMarkStatus, temptation.HeartMarks);
        _restraintEchoLabel.Visible = pKeyAvailable && temptation.RestraintEcho > 0;
        _restraintEchoLabel.Text = LocalizationService.Format(LocalizationKeys.BattleRestraintEchoStatus, temptation.RestraintEcho);

        var danger = GetDangerLevel(snapshot);
        _pKeyDangerLevel = danger;
        _activePKeyIconPath = GetPKeyIconPath(danger);
        _pKeyButton.Text = danger >= 2 ? "P!" : "P";
        _pKeyButton.Icon = LoadTexture(_activePKeyIconPath);
        _pKeyButton.AddThemeColorOverride("font_color", danger > 0 ? new Color(1f, 0.72f, 0.72f) : new Color(0.72f, 0.58f, 0.58f));
        _pKeyButton.AddThemeStyleboxOverride("normal", CreatePKeyStyle(danger));
        _pKeyButton.AddThemeStyleboxOverride("hover", CreatePKeyStyle(Math.Max(danger, 1)));
        _pKeyButton.AddThemeStyleboxOverride("pressed", CreatePKeyStyle(Math.Max(danger, 1)));

        _pKeyHintLabel.Text = temptation.PendingPKeyConfirmation != PKeyConfirmationContext.None
            ? LocalizationService.Format(LocalizationKeys.BattlePKeyConfirmHint, temptation.PendingPKeyConfirmation)
            : LocalizationService.Text(LocalizationKeys.BattlePKeyHint);

        _whisperLabel.Text = LocalizationService.Text(ChooseWhisperKey(snapshot));
    }

    private void RefreshEdges(CombatSnapshot snapshot)
    {
        var lowHealth = snapshot.Player.Health * 100 <= snapshot.Player.MaxHealth * 30;
        var highHeat = snapshot.Heat >= 70;
        _lowHealthEdge.Visible = lowHealth || snapshot.IsDeathPending;
        _heatEdge.Visible = highHeat;
        _markEdge.Visible = snapshot.Temptation.HeartMarks > 0;
        _echoEdge.Visible = snapshot.Temptation.RestraintEcho > 0;
    }

    private void RefreshBackground(CombatSnapshot snapshot)
    {
        var path = GetBackgroundPath(snapshot);
        if (string.Equals(_activeBackgroundPath, path, StringComparison.Ordinal))
        {
            return;
        }

        _activeBackgroundPath = path;
        if (_backgroundTexture is not null)
        {
            _backgroundTexture.Texture = LoadTexture(path);
        }
    }

    private void RefreshProgression(CombatSnapshot snapshot)
    {
        var lines = new List<string>();
        if (snapshot.Progression.Reward.IsAvailable)
        {
            var rewardState = snapshot.Progression.Reward.IsClaimed
                ? LocalizationService.Text(LocalizationKeys.BattleProgressRewardClaimed)
                : LocalizationService.Text(LocalizationKeys.BattleProgressRewardAvailable);
            lines.Add(LocalizationService.Format(
                LocalizationKeys.BattleProgressReward,
                rewardState,
                snapshot.Progression.Reward.Candidates.Count,
                snapshot.Progression.Reward.GoldAmount
            ));
        }

        if (snapshot.Progression.Shop.IsActive || snapshot.Temptation.IsShopVisitActive)
        {
            var availableItems = snapshot.Progression.Shop.Items.Count(item => !item.IsPurchased);
            var upgrade = LocalizationService.Text(snapshot.Progression.Shop.UpgradeUsed
                ? LocalizationKeys.BattleProgressShopUpgradeUsed
                : LocalizationKeys.BattleProgressShopUpgradeAvailable);
            var remove = LocalizationService.Text(snapshot.Progression.Shop.RemoveUsed
                ? LocalizationKeys.BattleProgressShopRemoveUsed
                : LocalizationKeys.BattleProgressShopRemoveAvailable);
            lines.Add(LocalizationService.Format(
                LocalizationKeys.BattleProgressShop,
                availableItems,
                snapshot.Progression.Shop.Items.Count,
                upgrade,
                remove
            ));
        }

        if (snapshot.Finale.Phase != FinalePhase.NotStarted || snapshot.Finale.Ending != FinaleEndingType.None)
        {
            lines.Add(FormatFinaleStatus(snapshot.Finale));
        }

        if (lines.Count == 0)
        {
            lines.Add(LocalizationService.Format(LocalizationKeys.BattleProgressFlow, FormatEncounter(snapshot.Run)));
        }

        _progressStatusLabel.Text = string.Join("\n", lines);
    }

    private void RefreshFlowActions(CombatSnapshot snapshot)
    {
        if (_flowActionContainer is null)
        {
            return;
        }

        foreach (var button in _flowActionButtons.Values)
        {
            button.QueueFree();
        }

        _flowActionButtons.Clear();
        if (_runFlowRuntime is null)
        {
            return;
        }

        if (snapshot.Finale.Phase == FinalePhase.Ending)
        {
            AddFlowAction("return_menu", LocalizationService.Text(LocalizationKeys.BattleFlowReturnMenu), () => ReturnToMenuRequested(), emphasized: true);
            return;
        }

        if (snapshot.IsDeathPending)
        {
            AddFlowAction("reject_death", LocalizationService.Text(LocalizationKeys.BattleFlowRejectDeath), () => ApplyRuntimeResult(_runFlowRuntime.RejectDeathPKey()));
            return;
        }

        if (snapshot.Finale.Phase == FinalePhase.Trial)
        {
            AddFlowAction("advance_trial", LocalizationService.Text(LocalizationKeys.BattleFlowAdvanceTrial), () => ApplyRuntimeResult(_runFlowRuntime.AdvanceTrialRound()));
            return;
        }

        if (snapshot.Run.EncounterType == RunEncounterType.FinaleEntrance
            && snapshot.Finale.Phase == FinalePhase.NotStarted)
        {
            AddFlowAction("enter_finale", LocalizationService.Text(LocalizationKeys.BattleFlowEnterFinale), () => ApplyRuntimeResult(_runFlowRuntime.EnterFinale()));
            return;
        }

        if (snapshot.Progression.Reward.IsAvailable && !snapshot.Progression.Reward.IsClaimed)
        {
            foreach (var candidate in snapshot.Progression.Reward.Candidates)
            {
                var capturedCandidate = candidate;
                AddFlowAction(
                    $"reward_{candidate.CandidateId}",
                    LocalizationService.Format(LocalizationKeys.BattleFlowChooseReward, LocalizeNameKey(candidate.NameKey)),
                    () => ApplyRuntimeResult(_runFlowRuntime.ClaimCombatReward(capturedCandidate.CandidateId))
                );
            }

            AddFlowAction("skip_reward", LocalizationService.Text(LocalizationKeys.BattleFlowSkipReward), () => ApplyRuntimeResult(_runFlowRuntime.SkipCombatReward()));
            return;
        }

        if (snapshot.Run.IsCurrentEncounterCompleted)
        {
            AddFlowAction("continue_run", LocalizationService.Text(LocalizationKeys.BattleFlowContinueRun), ContinueRunFromHud);
            return;
        }

        if (snapshot.Run.EncounterType == RunEncounterType.Event)
        {
            AddEventActions(snapshot);
            return;
        }

        if (snapshot.Run.EncounterType == RunEncounterType.Shop && snapshot.Progression.Shop.IsActive)
        {
            AddShopActions(snapshot);
        }
    }

    private void AddEventActions(CombatSnapshot snapshot)
    {
        switch (snapshot.Run.EventId)
        {
            case RunEventId.CrackedSupplyChest:
                AddEventAction("event_careful", LocalizationKeys.BattleEventCarefulOpen, RunEventOptionId.CarefulOpen);
                AddEventAction("event_cool", LocalizationKeys.BattleEventCoolWithIce, RunEventOptionId.CoolWithIce);
                AddEventAction("event_touch", LocalizationKeys.BattleEventTouchIt, RunEventOptionId.TouchIt);
                break;
            case RunEventId.TrappedExplorer:
                AddEventAction("event_dig", LocalizationKeys.BattleEventDig, RunEventOptionId.Dig);
                AddEventAction("event_leave", LocalizationKeys.BattleEventLeave, RunEventOptionId.Leave);
                AddEventAction("event_touch", LocalizationKeys.BattleEventTouchIt, RunEventOptionId.TouchIt);
                break;
            case RunEventId.SilentAltar:
                AddEventAction("event_ignore", LocalizationKeys.BattleEventIgnoreAltar, RunEventOptionId.IgnoreAltar);
                var card = snapshot.Progression.Deck.FirstOrDefault();
                if (card is not null)
                {
                    AddFlowAction("event_offer", LocalizationService.Text(LocalizationKeys.BattleEventOfferCard), () => ApplyRuntimeResult(
                        _runFlowRuntime.SelectRunEventOption(RunEventOptionId.OfferCard, card.InstanceId)
                    ));
                }
                AddEventAction("event_touch", LocalizationKeys.BattleEventTouchIt, RunEventOptionId.TouchIt);
                break;
        }
    }

    private void AddEventAction(string actionId, string textKey, RunEventOptionId optionId)
    {
        AddFlowAction(actionId, LocalizationService.Text(textKey), () => ApplyRuntimeResult(_runFlowRuntime.SelectRunEventOption(optionId)));
    }

    private void AddShopActions(CombatSnapshot snapshot)
    {
        foreach (var item in snapshot.Progression.Shop.Items.Where(item => !item.IsPurchased))
        {
            var capturedItem = item;
            AddFlowAction(
                $"shop_buy_{item.ItemId}",
                LocalizationService.Format(LocalizationKeys.BattleShopBuyCard, LocalizeNameKey(item.NameKey), item.Price),
                () => ApplyRuntimeResult(_runFlowRuntime.PurchaseShopCard(capturedItem.ItemId))
            );
        }

        var upgradeTarget = snapshot.Progression.Deck.FirstOrDefault(card => !card.IsUpgraded);
        if (!snapshot.Progression.Shop.UpgradeUsed && upgradeTarget is not null)
        {
            AddFlowAction("shop_upgrade", LocalizationService.Text(LocalizationKeys.BattleShopUpgradeFirst), () => ApplyRuntimeResult(
                _runFlowRuntime.UpgradeDeckCardInShop(upgradeTarget.InstanceId)
            ));
        }

        var removeTarget = snapshot.Progression.Deck.FirstOrDefault();
        if (!snapshot.Progression.Shop.RemoveUsed && removeTarget is not null)
        {
            AddFlowAction("shop_remove", LocalizationService.Text(LocalizationKeys.BattleShopRemoveFirst), () => ApplyRuntimeResult(
                _runFlowRuntime.RemoveDeckCardInShop(removeTarget.InstanceId)
            ));
        }

        if (_shopGiftChoicesVisible)
        {
            AddFlowAction("shop_gift_card", LocalizationService.Text(LocalizationKeys.BattleShopGiftDarkCard), () => ResolveShopGift(ShopPKeyGift.DarkCard));
            AddFlowAction("shop_gift_heal", LocalizationService.Text(LocalizationKeys.BattleShopGiftHeal), () => ResolveShopGift(ShopPKeyGift.Heal));
            AddFlowAction("shop_gift_heat", LocalizationService.Text(LocalizationKeys.BattleShopGiftClearHeat), () => ResolveShopGift(ShopPKeyGift.ClearHeat));
        }

        AddFlowAction("leave_shop", LocalizationService.Text(LocalizationKeys.BattleShopLeave), () => ApplyRuntimeResult(_runFlowRuntime.LeaveShop()));
    }

    private void ResolveShopGift(ShopPKeyGift gift)
    {
        _shopGiftChoicesVisible = false;
        ApplyRuntimeResult(_runFlowRuntime.TouchPKeyInShop(gift));
    }

    private void ContinueRunFromHud()
    {
        _shopGiftChoicesVisible = false;
        var seed = 16 + (_snapshot?.Run.CurrentLayer ?? 0);
        ApplyRuntimeResult(_runFlowRuntime.ContinueToNextEncounter(seed));
    }

    private void AddFlowAction(string actionId, string text, Action action, bool emphasized = false)
    {
        var button = new Button
        {
            Name = actionId,
            Text = text,
            CustomMinimumSize = emphasized ? new Vector2(186, 42) : new Vector2(112, 30),
            FocusMode = FocusModeEnum.All,
        };
        button.AddThemeFontSizeOverride("font_size", emphasized ? 15 : 13);
        button.Pressed += action;
        _flowActionContainer.AddChild(button);
        _flowActionButtons.Add(actionId, button);
    }

    private void RefreshCombatControlVisibility(CombatSnapshot snapshot)
    {
        var showCombatHand = ShouldShowCombatHand(snapshot);
        var showPKey = IsPKeyAvailable(snapshot);

        if (_pileColumn is not null)
        {
            _pileColumn.Visible = showCombatHand;
        }

        if (_handRow is not null)
        {
            _handRow.Visible = showCombatHand || showPKey;
        }

        if (_endTurnButton is not null)
        {
            _endTurnButton.Visible = showCombatHand;
        }

        if (_pKeyButton is not null)
        {
            _pKeyButton.Visible = showPKey;
        }

        if (_pKeyHintLabel is not null)
        {
            _pKeyHintLabel.Visible = showPKey;
        }

        if (_actionColumn is not null)
        {
            _actionColumn.Visible = showCombatHand
                || showPKey
                || _heartMarkLabel.Visible
                || _restraintEchoLabel.Visible;
        }
    }

    private static bool ShouldShowCombatHand(CombatSnapshot snapshot)
    {
        return snapshot.Outcome == CombatOutcome.InProgress
            && snapshot.Phase == CombatPhase.PlayerTurn
            && snapshot.Enemies.Any(enemy => enemy.Health > 0);
    }

    private static bool IsPKeyAvailable(CombatSnapshot snapshot)
    {
        if (snapshot.Finale.Phase == FinalePhase.Ending)
        {
            return false;
        }

        return ShouldShowCombatHand(snapshot)
            || snapshot.IsDeathPending
            || snapshot.Finale.Phase == FinalePhase.Trial
            || snapshot.Progression.Shop.IsActive;
    }

    private void RequestPKeyFromKeyboard()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        if (_runFlowRuntime is not null)
        {
            if (_snapshot is null || !IsPKeyAvailable(_snapshot))
            {
                SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackPKeyUnavailable));
                return;
            }

            if (_snapshot.IsDeathPending)
            {
                ApplyRuntimeResult(_runFlowRuntime.ReviveFromDeathWithPKey());
                return;
            }

            if (_snapshot.Finale.Phase == FinalePhase.Trial)
            {
                ApplyRuntimeResult(_runFlowRuntime.TouchPKeyInTrial());
                return;
            }

            if (_snapshot.Progression.Shop.IsActive)
            {
                _shopGiftChoicesVisible = true;
                SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackShopGiftChoices));
                RefreshFlowActions(_snapshot);
                return;
            }

            ApplyRuntimeResult(_runFlowRuntime.RequestCombatPKeyTouch());
            return;
        }

        ApplyRuntimeResult(_runtime.RequestCombatPKeyTouch());
    }

    private void RequestEndTurn()
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        ApplyRuntimeResult(_runFlowRuntime is not null
            ? _runFlowRuntime.EndTurn()
            : _runtime.EndTurn());
    }

    private void RequestPlayCard(CardCombatSnapshot card)
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        var targetId = card.TargetType == CardTargetType.Enemy
            ? _snapshot?.Enemies.FirstOrDefault(enemy => enemy.Health > 0)?.Id ?? string.Empty
            : string.Empty;
        ApplyRuntimeResult(_runFlowRuntime is not null
            ? _runFlowRuntime.PlayCard(card.InstanceId, targetId)
            : _runtime.PlayCard(card.InstanceId, targetId));
    }

    private void HandlePKeyMousePressed()
    {
        SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackPKeyMouse));
        PlayUiAudio(AudioManager.UiCancelId);
    }

    private void SetFeedback(string text)
    {
        if (_feedbackLabel is not null)
        {
            _feedbackLabel.Text = text;
        }
    }

    private void ApplyEmptyState()
    {
        _playerStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattlePlayerStatus, "--", "--", "--");
        _heatStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleHeatStatus, "--", "--");
        _runStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleRunStatus, "-", "--");
        _goldLabel.Text = LocalizationService.Format(LocalizationKeys.BattleGoldStatus, "--");
        _actionPointLabel.Text = LocalizationService.Format(LocalizationKeys.BattleActionPointStatus, "-", "-");
        _drawPileLabel.Text = LocalizationService.Format(LocalizationKeys.BattleDrawPileStatus, "--");
        _discardPileLabel.Text = LocalizationService.Format(LocalizationKeys.BattleDiscardPileStatus, "--");
        _heartMarkLabel.Visible = false;
        _restraintEchoLabel.Visible = false;
        _lowHealthEdge.Visible = false;
        _heatEdge.Visible = false;
        _markEdge.Visible = false;
        _echoEdge.Visible = false;
        _progressStatusLabel.Text = LocalizationService.Text(LocalizationKeys.BattleProgressWaiting);
    }

    private void AdvanceRunToFinaleEntrance()
    {
        for (var layer = 1; layer < 9; layer++)
        {
            ApplyRuntimeResult(_runtime.CompleteCurrentRunEncounterForValidation());
            ApplyRuntimeResult(_runtime.ContinueRun());
        }
    }

    private void PlayFeedbackAudio(CombatRuntimeResult result)
    {
        if (!result.Accepted)
        {
            PlayUiAudio(AudioManager.UiCancelId);
            return;
        }

        if (result.Events.Any(item =>
            item.Type == CombatEventType.PKeyTouched
            || item.Type == CombatEventType.HeartMarkChanged
            || item.Type == CombatEventType.WhisperHinted))
        {
            PlaySfx(AudioManager.PlaceholderHitId);
            return;
        }

        if (result.Events.Any(item =>
            item.Type == CombatEventType.CardDiscarded
            || item.Type == CombatEventType.DamageDealt
            || item.Type == CombatEventType.BlockGained
            || item.Type == CombatEventType.HeatChanged
            || item.Type == CombatEventType.CombatRewardGenerated
            || item.Type == CombatEventType.ShopVisitStarted
            || item.Type == CombatEventType.FinaleStarted
            || item.Type == CombatEventType.FinaleEndingDecided))
        {
            PlayUiAudio(AudioManager.UiConfirmId);
        }
    }

    private void PlayUiAudio(string audioId)
    {
        _lastAudioRequestId = audioId;
        GetNodeOrNull<AudioManager>("/root/AudioManager")?.RequestUiSound(audioId);
    }

    private void PlaySfx(string audioId)
    {
        _lastAudioRequestId = audioId;
        GetNodeOrNull<AudioManager>("/root/AudioManager")?.RequestSfx(audioId);
    }

    private void RegisterDebugProviderForCurrentRuntime()
    {
        UnregisterDebugProvider();
        if (_runtime is null)
        {
            return;
        }

        _debugProvider = _runFlowRuntime is not null
            ? new CombatRuntimeDebugProvider("BattleHud.RunFlowRuntime", _runFlowRuntime)
            : new CombatRuntimeDebugProvider("BattleHud.CombatRuntime", _runtime);
        GetRuntimeConsole()?.RegisterDebugProvider(_debugProvider);
    }

    private void UnregisterDebugProvider()
    {
        if (_debugProvider is null)
        {
            return;
        }

        GetRuntimeConsole()?.UnregisterDebugProvider(_debugProvider);
        _debugProvider = null;
    }

    private RuntimeConsole GetRuntimeConsole()
    {
        return GetNodeOrNull<RuntimeConsole>("/root/RuntimeConsole");
    }

    private static string ChooseWhisperKey(CombatSnapshot snapshot)
    {
        if (snapshot.Temptation.PendingPKeyConfirmation != PKeyConfirmationContext.None)
        {
            return LocalizationKeys.BattleWhisperConfirm;
        }

        if (snapshot.IsDeathPending)
        {
            return LocalizationKeys.BattleWhisperDeath;
        }

        if (snapshot.Heat >= 70)
        {
            return LocalizationKeys.BattleWhisperHeatHigh;
        }

        if (snapshot.Player.Health * 100 <= snapshot.Player.MaxHealth * 30)
        {
            return LocalizationKeys.BattleWhisperLowHealth;
        }

        if (snapshot.Temptation.HeartMarks >= 5)
        {
            return LocalizationKeys.BattleWhisperMarked;
        }

        if (snapshot.Temptation.RestraintEcho > 0)
        {
            return LocalizationKeys.BattleWhisperEcho;
        }

        return LocalizationKeys.BattleWhisperIdle;
    }

    private static int GetDangerLevel(CombatSnapshot snapshot)
    {
        if (snapshot.IsDeathPending || snapshot.Player.Health <= 0)
        {
            return 3;
        }

        if (snapshot.Heat >= 70 || snapshot.Player.Health * 100 <= snapshot.Player.MaxHealth * 30)
        {
            return 2;
        }

        if (snapshot.Temptation.HeartMarks > 0 || snapshot.Temptation.RestraintEcho > 0)
        {
            return 1;
        }

        return 0;
    }

    private static string FormatEvents(IReadOnlyList<CombatEvent> events)
    {
        if (events.Count == 0)
        {
            return LocalizationService.Text(LocalizationKeys.BattleFeedbackAccepted);
        }

        return string.Join(" / ", events.Select(item =>
            item.Amount == 0
                ? item.Type.ToString()
                : $"{item.Type}:{item.Amount.ToString(CultureInfo.InvariantCulture)}"));
    }

    private static string FormatHeatStage(HeatStage stage)
    {
        return stage switch
        {
            HeatStage.Low => LocalizationService.Text(LocalizationKeys.BattleHeatStageLow),
            HeatStage.Medium => LocalizationService.Text(LocalizationKeys.BattleHeatStageMedium),
            HeatStage.High => LocalizationService.Text(LocalizationKeys.BattleHeatStageHigh),
            HeatStage.DeathThreshold => LocalizationService.Text(LocalizationKeys.BattleHeatStageDeath),
            _ => stage.ToString(),
        };
    }

    private static string FormatEncounter(RunSnapshot run)
    {
        return run.EncounterType switch
        {
            RunEncounterType.NormalCombat => LocalizationService.Format(LocalizationKeys.BattleEncounterNormal, LocalizeNameKey(run.NameKey)),
            RunEncounterType.EliteCombat => LocalizationService.Format(LocalizationKeys.BattleEncounterElite, LocalizeNameKey(run.NameKey)),
            RunEncounterType.Event => LocalizationService.Format(LocalizationKeys.BattleEncounterEvent, LocalizeNameKey(run.NameKey)),
            RunEncounterType.FinaleEntrance => LocalizationService.Text(LocalizationKeys.BattleEncounterFinaleEntrance),
            _ => run.EncounterType.ToString(),
        };
    }

    private static string FormatFinaleStatus(FinaleSnapshot finale)
    {
        return finale.Phase switch
        {
            FinalePhase.NotStarted => LocalizationService.Text(LocalizationKeys.BattleFinaleNotStarted),
            FinalePhase.Boss => LocalizationService.Format(
                LocalizationKeys.BattleFinaleBoss,
                finale.BossHealth,
                finale.BossMaxHealth,
                finale.BossAbilities.Count
            ),
            FinalePhase.Trial => LocalizationService.Format(
                LocalizationKeys.BattleFinaleTrial,
                finale.TrialCompletedRounds,
                finale.TrialRequiredRounds
            ),
            FinalePhase.Ending => LocalizationService.Format(LocalizationKeys.BattleFinaleEnding, finale.Ending),
            _ => LocalizationService.Format(LocalizationKeys.BattleFinaleFallback, finale.Phase),
        };
    }

    private static string FormatTarget(CardTargetType targetType)
    {
        return targetType switch
        {
            CardTargetType.Enemy => LocalizationService.Text(LocalizationKeys.BattleTargetEnemy),
            CardTargetType.Self => LocalizationService.Text(LocalizationKeys.BattleTargetSelf),
            CardTargetType.None => LocalizationService.Text(LocalizationKeys.BattleTargetNone),
            _ => targetType.ToString(),
        };
    }

    private static string LocalizeNameKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return "--";
        }

        var translated = LocalizationService.Text(key);
        return string.Equals(translated, key, StringComparison.Ordinal) ? FormatNameKey(key) : translated;
    }

    private static string FormatIntentId(string intentId)
    {
        return intentId;
    }

    private static string FormatNameKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return "--";
        }

        var parts = key.Split('.', StringSplitOptions.RemoveEmptyEntries);
        var tail = parts.LastOrDefault() ?? key;
        if (tail.Equals("name", StringComparison.OrdinalIgnoreCase) && parts.Length >= 2)
        {
            tail = parts[^2];
        }

        return tail.Replace('_', ' ');
    }

    private static Texture2D LoadCardTexture(string cardId)
    {
        var path = cardId switch
        {
            "ice_blade" => IceBladeCardPath,
            "ice_breath" => IceBreathCardPath,
            "ice_shield" => IceShieldCardPath,
            "water_wave" => WaterWaveCardPath,
            _ => IceBladeCardPath,
        };

        return LoadTexture(path);
    }

    private static string GetBackgroundPath(CombatSnapshot snapshot)
    {
        if (snapshot.IsDeathPending)
        {
            return DeathChoiceBackgroundPath;
        }

        if (snapshot.Finale.Phase != FinalePhase.NotStarted || snapshot.Run.Region == RunRegion.HeartCore)
        {
            return EarthcoreBackgroundPath;
        }

        return CombatBackgroundPath;
    }

    private static string GetEnemyTexturePath(EnemyCombatSnapshot enemy, CombatSnapshot snapshot)
    {
        if (snapshot.Finale.Phase == FinalePhase.Boss
            || ContainsIgnoreCase(enemy.Id, "shadow")
            || ContainsIgnoreCase(enemy.NameKey, "shadow")
            || ContainsIgnoreCase(enemy.Id, "earthcore"))
        {
            return EarthcoreShadowEnemyPath;
        }

        if (ContainsIgnoreCase(enemy.Id, "cave_bat") || ContainsIgnoreCase(enemy.NameKey, "cave_bat"))
        {
            return CaveBatEnemyPath;
        }

        return EnemyPlaceholderPath;
    }

    private static string GetPKeyIconPath(int danger)
    {
        return danger switch
        {
            >= 3 => PKeyNearDeathIconPath,
            2 => PKeyHighRiskIconPath,
            1 => PKeyDangerIconPath,
            _ => PKeySafeIconPath,
        };
    }

    private static string GetCardFramePath(string cardId)
    {
        return IsDarkCardId(cardId) ? CardFrameDarkPath : CardFrameNormalPath;
    }

    private static bool IsDarkCardId(string cardId)
    {
        return cardId is CardIds.HeartClaw
            or CardIds.BlackBloodReturn
            or CardIds.BorrowedCold
            or CardIds.EchoTrade;
    }

    private static bool ContainsIgnoreCase(string text, string value)
    {
        return text?.Contains(value, StringComparison.OrdinalIgnoreCase) == true;
    }

    private static Texture2D LoadTexture(string path)
    {
        return ResourceLoader.Load<Texture2D>(path);
    }

    private static PanelContainer CreatePanel(string name)
    {
        var panel = new PanelContainer { Name = name };
        panel.AddThemeStyleboxOverride("panel", CreatePanelStyle());
        return panel;
    }

    private static StyleBoxFlat CreatePanelStyle()
    {
        var style = new StyleBoxFlat
        {
            BgColor = StonePanel,
            BorderColor = StoneBorder,
            ContentMarginLeft = 8,
            ContentMarginTop = 8,
            ContentMarginRight = 8,
            ContentMarginBottom = 8,
        };
        style.SetBorderWidthAll(1);
        style.SetCornerRadiusAll(6);
        return style;
    }

    private static StyleBoxFlat CreatePKeyStyle(int danger)
    {
        var style = new StyleBoxFlat
        {
            BgColor = danger == 0 ? HeartRedDim : new Color(0.48f + danger * 0.08f, 0.02f, 0.04f, 0.96f),
            BorderColor = danger == 0 ? new Color(0.46f, 0.12f, 0.12f, 0.9f) : HeartRed,
        };
        style.SetBorderWidthAll(danger > 0 ? 3 : 1);
        style.SetCornerRadiusAll(6);
        return style;
    }

    private TextureRect CreateGeneratedIcon(string name, string path, Vector2 size)
    {
        _generatedStatusIconCount++;
        return new TextureRect
        {
            Name = name,
            Texture = LoadTexture(path),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
    }

    private static MarginContainer CreateMargin(int left, int top, int right, int bottom)
    {
        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", left);
        margin.AddThemeConstantOverride("margin_top", top);
        margin.AddThemeConstantOverride("margin_right", right);
        margin.AddThemeConstantOverride("margin_bottom", bottom);
        return margin;
    }

    private static Label CreateStatusLabel(string name, string text, float minimumWidth)
    {
        var label = new Label
        {
            Name = name,
            Text = text,
            CustomMinimumSize = new Vector2(minimumWidth, 0),
            VerticalAlignment = VerticalAlignment.Center,
            ClipText = true,
        };
        label.AddThemeColorOverride("font_color", FrostText);
        label.AddThemeFontSizeOverride("font_size", 16);
        return label;
    }

    private static Label CreateSmallStatus(string name, string text, Color color)
    {
        var label = new Label
        {
            Name = name,
            Text = text,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        label.AddThemeFontSizeOverride("font_size", 14);
        label.AddThemeColorOverride("font_color", color);
        return label;
    }

    private static Label CreateCenteredLabel(string text, int fontSize)
    {
        var label = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", FrostText);
        return label;
    }

    private static Control CreateSpacer()
    {
        return new Control
        {
            Name = "Spacer",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };
    }

    private ColorRect CreateEdgeOverlay(string name, Color color)
    {
        var overlay = new ColorRect
        {
            Name = name,
            Color = color,
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        overlay.SetAnchorsPreset(LayoutPreset.FullRect);
        overlay.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(overlay);
        return overlay;
    }
}
