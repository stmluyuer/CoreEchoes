using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// 正式战斗 HUD 首版。
/// 只消费 CombatRuntime 快照和事件，负责展示第一人称战斗状态、低语和 P 键请求入口。
/// </summary>
public partial class BattleHud : Control
{
    /// <summary>
    /// 提交到仓库的战斗 HUD 表现资源映射。
    /// 运行时优先读取它；读取失败时回退到内置默认表，避免资源配置问题阻止 HUD 启动。
    /// </summary>
    public const string CombatArtManifestPath = "res://assets/data/presentation/combat_art_manifest.json";

    private const string ShallowMineBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_shallow_mine.png";
    private const string CombatBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_red_cavern.png";
    private const string EarthcoreBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_earthcore.png";
    private const string DeathChoiceBackgroundPath = "res://assets/ui/placeholders/generated/backgrounds/background_death_choice.png";
    private const string EventSupplyBoxBackgroundPath = "res://assets/ui/placeholders/generated/events/event_supply_box.png";
    private const string EventTrappedExplorerBackgroundPath = "res://assets/ui/placeholders/generated/events/event_trapped_explorer.png";
    private const string EventSilentAltarBackgroundPath = "res://assets/ui/placeholders/generated/events/event_silent_altar.png";
    private const string EndingDeathBackgroundPath = "res://assets/ui/placeholders/generated/endings/ending_death.png";
    private const string EndingIncompleteTruthBackgroundPath = "res://assets/ui/placeholders/generated/endings/ending_incomplete_truth.png";
    private const string EndingTrueBackgroundPath = "res://assets/ui/placeholders/generated/endings/ending_true_ending.png";
    private const string HeatRockWormEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_heat_rock_worm_v2_256.png";
    private const string CaveBatEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_cave_bat_256.png";
    private const string StoneGolemEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_stone_golem_320.png";
    private const string AshPriestEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_ash_priest_320.png";
    private const string BlackIceGuardEnemyPath = "res://assets/ui/placeholders/generated/enemies/enemy_black_ice_guard_384.png";
    private const string EarthcoreShadowEnemyPath = "res://assets/ui/placeholders/generated/enemies/boss_earthcore_shadow_512.png";
    private const string EarthcoreShadowPhase2EnemyPath = "res://assets/ui/placeholders/generated/enemies/boss_earthcore_shadow_phase2_512.png";
    private const string IceBladeCardPath = "res://assets/ui/placeholders/combat/card_ice_blade_placeholder.png";
    private const string IceBreathCardPath = "res://assets/ui/placeholders/combat/card_ice_breath_placeholder.png";
    private const string IceShieldCardPath = "res://assets/ui/placeholders/combat/card_ice_shield_placeholder.png";
    private const string WaterWaveCardPath = "res://assets/ui/placeholders/combat/card_water_wave_placeholder.png";
    private const string FrostSlashCardPath = "res://assets/ui/placeholders/generated/cards/card_frost_slash.png";
    private const string ShatterIceCardPath = "res://assets/ui/placeholders/generated/cards/card_shatter_ice.png";
    private const string FrostArmorCardPath = "res://assets/ui/placeholders/generated/cards/card_frost_armor.png";
    private const string ColdEntanglementCardPath = "res://assets/ui/placeholders/generated/cards/card_cold_entanglement.png";
    private const string ColdSurgeCardPath = "res://assets/ui/placeholders/generated/cards/card_cold_surge.png";
    private const string FrozenBloodCardPath = "res://assets/ui/placeholders/generated/cards/card_frozen_blood.png";
    private const string SteadyDescentCardPath = "res://assets/ui/placeholders/generated/cards/card_steady_descent.png";
    private const string RecenterBreathCardPath = "res://assets/ui/placeholders/generated/cards/card_recenter_breath.png";
    private const string HeartClawCardPath = "res://assets/ui/placeholders/generated/cards/card_heart_claw.png";
    private const string BlackBloodReturnCardPath = "res://assets/ui/placeholders/generated/cards/card_black_blood_return.png";
    private const string BorrowedColdCardPath = "res://assets/ui/placeholders/generated/cards/card_borrowed_cold.png";
    private const string EchoTradeCardPath = "res://assets/ui/placeholders/generated/cards/card_echo_trade.png";
    private const string CalmEchoCardPath = "res://assets/ui/placeholders/generated/cards/card_calm_echo.png";
    private const string GuardHeartCardPath = "res://assets/ui/placeholders/generated/cards/card_guard_heart.png";
    private const string SurfaceMemoryCardPath = "res://assets/ui/placeholders/generated/cards/card_surface_memory.png";
    private const string PKeySafeIconPath = "res://assets/ui/placeholders/generated/icons/p_key_safe.png";
    private const string PKeyDangerIconPath = "res://assets/ui/placeholders/generated/icons/p_key_danger.png";
    private const string PKeyHighRiskIconPath = "res://assets/ui/placeholders/generated/icons/p_key_high_risk.png";
    private const string PKeyNearDeathIconPath = "res://assets/ui/placeholders/generated/icons/p_key_near_death.png";
    private const string PKeyTouchFlashOverlayPath = "res://assets/ui/placeholders/generated/overlays/p_key_touch_flash_overlay.png";
    private const string HealthBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_health.png";
    private const string ShieldBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_shield.png";
    private const string HeatBarIconPath = "res://assets/ui/placeholders/generated/ui/bar_heat.png";
    private const string ActionPointIconPath = "res://assets/ui/placeholders/generated/ui/icon_action_point.png";
    private const string CardFrameNormalPath = "res://assets/ui/placeholders/generated/ui/card_frame_normal.png";
    private const string CardFrameDarkPath = "res://assets/ui/placeholders/generated/ui/card_frame_dark.png";
    private const string CardFrameEchoPath = "res://assets/ui/placeholders/generated/ui/card_frame_echo_300x420.png";

    private static readonly Color StonePanel = new(0.09f, 0.095f, 0.105f, 0.88f);
    private static readonly Color StoneBorder = new(0.45f, 0.48f, 0.52f, 0.82f);
    private static readonly Color HeartRed = new(0.72f, 0.08f, 0.09f, 1f);
    private static readonly Color HeartRedDim = new(0.24f, 0.035f, 0.045f, 0.92f);
    private static readonly Color EchoBlue = new(0.25f, 0.66f, 0.92f, 1f);
    private static readonly Color FrostText = new(0.82f, 0.94f, 1f, 1f);
    private static readonly Vector2 HandCardSize = new(112, 126);
    private static readonly Vector2 HandFanMinimumSize = new(700, 150);
    private static readonly Vector2 DragPreviewScale = new(1.1f, 1.1f);
    private const double PKeyTouchFlashDuration = 0.45;
    private const float PKeyTouchFlashStartAlpha = 0.52f;
    private const double PlayerDamageFlashDuration = 0.32;
    private const float PlayerDamageFlashStartAlpha = 0.42f;
    private static readonly Color PlayerDamageFlashTint = new(0.95f, 0.02f, 0.04f, 1f);

    [Export] public NodePath BackgroundTexturePath { get; set; } = "CaveBackground";
    [Export] public NodePath LowHealthEdgePath { get; set; } = "LowHealthEdge";
    [Export] public NodePath HeatEdgePath { get; set; } = "HeatEdge";
    [Export] public NodePath MarkEdgePath { get; set; } = "MarkEdge";
    [Export] public NodePath EchoEdgePath { get; set; } = "EchoEdge";
    [Export] public NodePath PKeyTouchFlashOverlayPathNode { get; set; } = "PKeyTouchFlashOverlay";
    [Export] public NodePath BattleHudColumnsPath { get; set; } = "BattleHudRoot/BattleHudColumns";
    [Export] public NodePath PlayerDamageFlashOverlayPath { get; set; } = "PlayerDamageFlashOverlay";
    [Export] public NodePath DeckPreviewOverlayHostPath { get; set; } = "DeckPreviewOverlayHost";

    // 内置表只作为 manifest 缺失或损坏时的兜底；正常运行使用 combat_art_manifest.json。
    private static readonly Dictionary<string, string> DefaultBackgroundResources = new()
    {
        ["region.shallow_mine"] = ShallowMineBackgroundPath,
        ["region.scorching_cavern"] = CombatBackgroundPath,
        ["region.heart_core"] = EarthcoreBackgroundPath,
        ["death_choice"] = DeathChoiceBackgroundPath,
        ["event.cracked_supply_chest"] = EventSupplyBoxBackgroundPath,
        ["event.trapped_explorer"] = EventTrappedExplorerBackgroundPath,
        ["event.silent_altar"] = EventSilentAltarBackgroundPath,
        ["ending.death"] = EndingDeathBackgroundPath,
        ["ending.incomplete_truth"] = EndingIncompleteTruthBackgroundPath,
        ["ending.true"] = EndingTrueBackgroundPath,
    };

    private static readonly Dictionary<string, string> DefaultEnemyResources = new()
    {
        [EnemyIds.HeatRockWorm] = HeatRockWormEnemyPath,
        [EnemyIds.CaveBat] = CaveBatEnemyPath,
        [EnemyIds.StoneGolem] = StoneGolemEnemyPath,
        [EnemyIds.AshPriest] = AshPriestEnemyPath,
        [EnemyIds.BlackIceGuard] = BlackIceGuardEnemyPath,
        ["boss.earthcore_shadow"] = EarthcoreShadowEnemyPath,
        ["boss.earthcore_shadow_phase2"] = EarthcoreShadowPhase2EnemyPath,
    };

    private static readonly Dictionary<string, string> DefaultCardResources = new()
    {
        [CardIds.IceBlade] = IceBladeCardPath,
        [CardIds.IceBreath] = IceBreathCardPath,
        [CardIds.IceShield] = IceShieldCardPath,
        [CardIds.WaterFlow] = WaterWaveCardPath,
        [CardIds.FrostSlash] = FrostSlashCardPath,
        [CardIds.ShatterIce] = ShatterIceCardPath,
        [CardIds.FrostArmor] = FrostArmorCardPath,
        [CardIds.ColdEntanglement] = ColdEntanglementCardPath,
        [CardIds.ColdSurge] = ColdSurgeCardPath,
        [CardIds.FrozenBlood] = FrozenBloodCardPath,
        [CardIds.SteadyDescent] = SteadyDescentCardPath,
        [CardIds.RecenterBreath] = RecenterBreathCardPath,
        [CardIds.HeartClaw] = HeartClawCardPath,
        [CardIds.BlackBloodReturn] = BlackBloodReturnCardPath,
        [CardIds.BorrowedCold] = BorrowedColdCardPath,
        [CardIds.EchoTrade] = EchoTradeCardPath,
        [CardIds.CalmEcho] = CalmEchoCardPath,
        [CardIds.GuardHeart] = GuardHeartCardPath,
        [CardIds.SurfaceMemory] = SurfaceMemoryCardPath,
    };

    private static readonly Dictionary<string, string> DefaultPKeyIconResources = new()
    {
        ["safe"] = PKeySafeIconPath,
        ["danger"] = PKeyDangerIconPath,
        ["high_risk"] = PKeyHighRiskIconPath,
        ["near_death"] = PKeyNearDeathIconPath,
    };

    private static readonly Dictionary<string, string> DefaultOverlayResources = new()
    {
        ["p_key_touch_flash"] = PKeyTouchFlashOverlayPath,
    };

    private static readonly Dictionary<string, string> DefaultUiResources = new()
    {
        ["bar_health"] = HealthBarIconPath,
        ["bar_shield"] = ShieldBarIconPath,
        ["bar_heat"] = HeatBarIconPath,
        ["icon_action_point"] = ActionPointIconPath,
        ["card_frame_normal"] = CardFrameNormalPath,
        ["card_frame_dark"] = CardFrameDarkPath,
        ["card_frame_echo"] = CardFrameEchoPath,
    };

    private static readonly IReadOnlyDictionary<string, string> CardDescriptionFallbacks = new Dictionary<string, string>
    {
        ["card.ice_blade.desc"] = "造成 6 点伤害，热值 -3。",
        ["card.ice_shield.desc"] = "获得 8 护盾，热值 -2。",
        ["card.ice_breath.desc"] = "热值 -5，抽 1 张牌。",
        ["card.water_flow.desc"] = "造成 4 点伤害，施加 1 层冻结。",
        ["card.frost_slash.desc"] = "造成 14 点伤害；若目标有冻结，改为 20 点。",
        ["card.shatter_ice.desc"] = "对所有敌人造成 8 点伤害；冻结敌人受到 14 点并移除冻结。",
        ["card.frost_armor.desc"] = "获得 16 护盾；热值高于 50 时热值 -5。",
        ["card.cold_entanglement.desc"] = "获得 5 护盾；所有敌人获得 1 层冻结。",
        ["card.cold_surge.desc"] = "热值 -20；若原热值高于 70，抽 1 张牌。",
        ["card.frozen_blood.desc"] = "热值 -12，失去 3 点生命。",
        ["card.steady_descent.desc"] = "获得 6 护盾；若热值低于 50，获得 1 金币。",
        ["card.recenter_breath.desc"] = "抽 2 张牌；本回合下一张降热牌额外热值 -3。",
        ["card.heart_claw.desc"] = "造成 18 点伤害，热值 +10。",
        ["card.black_blood_return.desc"] = "回复当前热值 40% 的生命；最大生命 -2。",
        ["card.borrowed_cold.desc"] = "热值 -40，抽 1 张牌，获得 1 层地心印记。",
        ["card.echo_trade.desc"] = "抽 4 张牌，本回合 AP +1。地心会记住这笔债。",
        ["card.calm_echo.desc"] = "热值 -4；若本局从未触碰它，抽 1 张牌。",
        ["card.guard_heart.desc"] = "获得 10 护盾；若地心印记为 0，改为 15。",
        ["card.surface_memory.desc"] = "热值 -12 并回复 5；若从未触碰它，二者翻倍。",
    };

    private readonly List<Button> _cardButtons = new();
    private readonly List<PanelContainer> _enemyPanels = new();
    private readonly Dictionary<string, Button> _flowActionButtons = new();
    private readonly List<string> _visibleEnemyTexturePaths = new();
    private Dictionary<string, string> _backgroundResources = new(DefaultBackgroundResources);
    private Dictionary<string, string> _enemyResources = new(DefaultEnemyResources);
    private Dictionary<string, string> _cardResources = new(DefaultCardResources);
    private Dictionary<string, string> _pKeyIconResources = new(DefaultPKeyIconResources);
    private Dictionary<string, string> _overlayResources = new(DefaultOverlayResources);
    private Dictionary<string, string> _uiResources = new(DefaultUiResources);

    private bool _isDraggingCard;
    private bool _suppressNextCardPress;
    private CardCombatSnapshot _draggedCard;
    private Button _draggedCardButton;
    private Control _dragPreview;
    private Vector2 _dragPreviewTargetPosition;
    private CombatRuntime _runtime;
    private RunFlowRuntime _runFlowRuntime;
    private IRuntimeDebugProvider _debugProvider;
    private CombatSnapshot _snapshot;
    private bool _shopGiftChoicesVisible;
    private int _pKeyDangerLevel;
    private string _lastAudioRequestId = string.Empty;
    private string _lastBgmRequestId = string.Empty;
    private Label _playerStatusLabel;
    private Label _heatStatusLabel;
    private ProgressBar _heatBar;
    private Label _runStatusLabel;
    private Label _goldLabel;
    private Button _deckPreviewButton;
    private Label _enemyStatusLabel;
    private Control _battlefield;
    private HBoxContainer _enemyRow;
    private VBoxContainer _pileColumn;
    private Label _actionPointLabel;
    private Label _drawPileLabel;
    private Label _discardPileLabel;
    private Control _handRow;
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
    private TextureRect _pKeyTouchFlashOverlay;
    private double _pKeyTouchFlashRemaining;
    private ColorRect _playerDamageFlashOverlay;
    private double _playerDamageFlashRemaining;
    private DeckPreviewOverlay _deckPreviewOverlay;
    private string _activeBackgroundPath = string.Empty;
    private string _activePKeyIconPath = string.Empty;
    private int _generatedStatusIconCount;
    private bool _usesGeneratedCardFrame;

    /// <summary>
    /// 最近一次初始化是否成功读取了战斗 HUD 美术 manifest。
    /// 用于 smoke 验证迁移后的数据入口确实生效。
    /// </summary>
    public bool IsCombatArtManifestLoaded { get; private set; }

    public override void _Ready()
    {
        LoadCombatArtManifest();
        if (!BuildLayout())
        {
            return;
        }

        ApplyEmptyState();
    }

    public override void _ExitTree()
    {
        ClearCardDragState();
        UnregisterDebugProvider();
    }

    public override void _Process(double delta)
    {
        UpdatePKeyTouchFlash(delta);
        UpdatePlayerDamageFlash(delta);

        if (_dragPreview is null || !IsInstanceValid(_dragPreview))
        {
            return;
        }

        var weight = Mathf.Clamp((float)delta * 18.0f, 0.0f, 1.0f);
        _dragPreview.GlobalPosition = _dragPreview.GlobalPosition.Lerp(_dragPreviewTargetPosition, weight);
    }

    public override void _Input(InputEvent @event)
    {
        if (_deckPreviewOverlay?.IsOpen == true)
        {
            return;
        }

        if (!_isDraggingCard)
        {
            return;
        }

        if (@event is InputEventMouseMotion mouseMotion)
        {
            HandleCardPointerMove(mouseMotion.Position);
            return;
        }

        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } mouseButton)
        {
            HandleCardPointerRelease(mouseButton.Position);
            return;
        }

        if (@event is InputEventScreenDrag screenDrag)
        {
            HandleCardPointerMove(screenDrag.Position);
            return;
        }

        if (@event is InputEventScreenTouch { Pressed: false } screenTouch)
        {
            HandleCardPointerRelease(screenTouch.Position);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_deckPreviewOverlay?.IsOpen == true)
        {
            if (@event.IsActionPressed(InputActions.Cancel))
            {
                _deckPreviewOverlay.Close();
            }
            else if (@event.IsActionPressed(InputActions.MoveLeft) && _deckPreviewOverlay.DetailOpen)
            {
                _deckPreviewOverlay.ShowPreviousDetail();
            }
            else if (@event.IsActionPressed(InputActions.MoveRight) && _deckPreviewOverlay.DetailOpen)
            {
                _deckPreviewOverlay.ShowNextDetail();
            }

            GetViewport().SetInputAsHandled();
            return;
        }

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

    public bool HandUsesFanLayoutForSmokeTest =>
        _handRow is not HBoxContainer && string.Equals(_handRow?.Name.ToString(), "HandFan", StringComparison.Ordinal);

    public int HandFanRotatedCardCountForSmokeTest =>
        _cardButtons.Count(button => button is not null && IsInstanceValid(button) && Mathf.Abs(button.RotationDegrees) > 0.1f);

    public bool DragPreviewVisibleForSmokeTest => _dragPreview is not null && IsInstanceValid(_dragPreview);

    public int FlowActionCountForSmokeTest => _flowActionButtons.Count;

    public CombatSnapshot SnapshotForSmokeTest => _snapshot;

    public string ActiveBackgroundPathForSmokeTest => _activeBackgroundPath;

    public string ActivePKeyIconPathForSmokeTest => _activePKeyIconPath;

    public int GeneratedStatusIconCountForSmokeTest => _generatedStatusIconCount;

    public bool UsesGeneratedCardFrameForSmokeTest => _usesGeneratedCardFrame;

    public bool DeckPreviewOpenForSmokeTest => _deckPreviewOverlay?.IsOpen == true;

    public int DeckPreviewCardCountForSmokeTest => _deckPreviewOverlay?.VisibleCardCount ?? 0;

    public int DeckPreviewColumnCountForSmokeTest => _deckPreviewOverlay?.ColumnCount ?? 0;

    public string DeckPreviewPrimarySortForSmokeTest => _deckPreviewOverlay?.PrimarySortName ?? string.Empty;

    public string DeckPreviewFirstCardInstanceIdForSmokeTest => _deckPreviewOverlay?.FirstVisibleCardInstanceId ?? string.Empty;

    public bool DeckPreviewDetailOpenForSmokeTest => _deckPreviewOverlay?.DetailOpen == true;

    public string DeckPreviewDetailCardInstanceIdForSmokeTest => _deckPreviewOverlay?.DetailCardInstanceId ?? string.Empty;

    public bool DeckPreviewUpgradePreviewForSmokeTest => _deckPreviewOverlay?.ShowUpgradePreview == true;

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

    public string GetFlowActionTextForSmokeTest(string actionId)
    {
        return _flowActionButtons.TryGetValue(actionId, out var button)
            ? button.Text
            : string.Empty;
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

    public void OpenDeckPreviewForSmokeTest()
    {
        OpenDeckPreview();
    }

    public void CloseDeckPreviewForSmokeTest()
    {
        _deckPreviewOverlay?.CloseAll();
    }

    public void SortDeckPreviewForSmokeTest(string sortName)
    {
        _deckPreviewOverlay?.TriggerSortForSmokeTest(sortName);
    }

    public void OpenFirstDeckPreviewDetailForSmokeTest()
    {
        _deckPreviewOverlay?.OpenFirstCardDetailForSmokeTest();
    }

    public void ShowNextDeckPreviewDetailForSmokeTest()
    {
        _deckPreviewOverlay?.ShowNextDetailForSmokeTest();
    }

    public void ShowPreviousDeckPreviewDetailForSmokeTest()
    {
        _deckPreviewOverlay?.ShowPreviousDetailForSmokeTest();
    }

    public void ToggleDeckPreviewUpgradePreviewForSmokeTest()
    {
        _deckPreviewOverlay?.ToggleUpgradePreviewForSmokeTest();
    }

    public void CloseDeckPreviewDetailForSmokeTest()
    {
        _deckPreviewOverlay?.CloseDetailForSmokeTest();
    }

    public CombatSnapshot StartDefaultCombatForSmokeTest(int seed = 0)
    {
        var runtime = new CombatRuntime();
        AttachRuntime(runtime);
        return runtime.StartDefaultCombat(seed);
    }

    public CombatSnapshot StartDefaultCombatWithCardForSmokeTest(string cardId)
    {
        for (var seed = 0; seed < 64; seed++)
        {
            var snapshot = StartDefaultCombatForSmokeTest(seed);
            if (snapshot.Hand.Any(item => string.Equals(item.CardId, cardId, StringComparison.Ordinal)))
            {
                return snapshot;
            }
        }

        throw new InvalidOperationException($"Could not find opening hand with card: {cardId}");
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
        RefreshBgm(snapshot);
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
        if (result.Accepted && result.Events.Any(item => item.Type == CombatEventType.PKeyTouched))
        {
            ShowPKeyTouchFlash();
        }

        if (result.Accepted && result.Events.Any(item => item.Type == CombatEventType.PlayerDamaged))
        {
            ShowPlayerDamageFlash();
        }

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

    public void DragFirstEnemyCardToEnemyForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy);
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoEnemyCard));
            return;
        }

        var dropPosition = GetFirstEnemyDropPosition();
        BeginCardDrag(card, dropPosition);
        HandleCardPointerRelease(dropPosition);
    }

    public void BeginFirstCardDragForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault();
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
            return;
        }

        var button = FindCardButton(card);
        var startPosition = button is not null && IsInstanceValid(button)
            ? button.GetGlobalRect().Position + button.GetGlobalRect().Size / 2.0f
            : GetBattlefieldDropPosition();
        BeginCardDrag(card, startPosition);
    }

    public void CancelCardDragForSmokeTest()
    {
        ClearCardDragState();
    }

    public void DragFirstEnemyCardToInvalidAreaForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy);
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoEnemyCard));
            return;
        }

        var dropPosition = new Vector2(4, 4);
        BeginCardDrag(card, dropPosition);
        HandleCardPointerRelease(dropPosition);
    }

    public void DragFirstNonEnemyCardToBattlefieldForSmokeTest()
    {
        var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType != CardTargetType.Enemy);
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
            return;
        }

        var dropPosition = GetBattlefieldDropPosition();
        BeginCardDrag(card, dropPosition);
        HandleCardPointerRelease(dropPosition);
    }

    public void DragCardToBattlefieldForSmokeTest(string cardId)
    {
        var card = _snapshot?.Hand.FirstOrDefault(item => string.Equals(item.CardId, cardId, StringComparison.Ordinal));
        if (card is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
            return;
        }

        var dropPosition = GetBattlefieldDropPosition();
        BeginCardDrag(card, dropPosition);
        HandleCardPointerRelease(dropPosition);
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
            ApplyRuntimeResult(_runtime.EndTurn());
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

    private bool BuildLayout()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        Theme = ResourceLoader.Load<Theme>("res://ui/common/default_theme.tres");
        _generatedStatusIconCount = 0;

        _activeBackgroundPath = GetBackgroundResource("region.scorching_cavern", CombatBackgroundPath);
        _backgroundTexture = GetRequiredNode<TextureRect>(BackgroundTexturePath);
        _lowHealthEdge = GetRequiredNode<ColorRect>(LowHealthEdgePath);
        _heatEdge = GetRequiredNode<ColorRect>(HeatEdgePath);
        _markEdge = GetRequiredNode<ColorRect>(MarkEdgePath);
        _echoEdge = GetRequiredNode<ColorRect>(EchoEdgePath);
        _pKeyTouchFlashOverlay = GetRequiredNode<TextureRect>(PKeyTouchFlashOverlayPathNode);
        _playerDamageFlashOverlay = GetRequiredNode<ColorRect>(PlayerDamageFlashOverlayPath);
        var vertical = GetRequiredNode<VBoxContainer>(BattleHudColumnsPath);
        var deckPreviewOverlayHost = GetRequiredNode<Control>(DeckPreviewOverlayHostPath);

        if (_backgroundTexture is null
            || _lowHealthEdge is null
            || _heatEdge is null
            || _markEdge is null
            || _echoEdge is null
            || _pKeyTouchFlashOverlay is null
            || _playerDamageFlashOverlay is null
            || vertical is null
            || deckPreviewOverlayHost is null)
        {
            return false;
        }

        _backgroundTexture.Texture = LoadTexture(_activeBackgroundPath);
        _backgroundTexture.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        _backgroundTexture.StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered;
        _backgroundTexture.MouseFilter = MouseFilterEnum.Ignore;

        _lowHealthEdge.Visible = false;
        _heatEdge.Visible = false;
        _markEdge.Visible = false;
        _echoEdge.Visible = false;

        _pKeyTouchFlashOverlay.Texture = LoadTexture(GetOverlayResource("p_key_touch_flash", PKeyTouchFlashOverlayPath));
        _pKeyTouchFlashOverlay.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        _pKeyTouchFlashOverlay.StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered;
        _pKeyTouchFlashOverlay.MouseFilter = MouseFilterEnum.Ignore;
        _pKeyTouchFlashOverlay.Visible = false;
        _pKeyTouchFlashOverlay.Modulate = new Color(1f, 1f, 1f, 0f);

        _playerDamageFlashOverlay.Color = CreatePlayerDamageFlashColor(0f);
        _playerDamageFlashOverlay.MouseFilter = MouseFilterEnum.Ignore;
        _playerDamageFlashOverlay.Visible = false;

        vertical.AddThemeConstantOverride("separation", 10);

        vertical.AddChild(BuildTopBar());

        var battlefield = BuildBattlefield();
        battlefield.SizeFlagsVertical = SizeFlags.ExpandFill;
        vertical.AddChild(battlefield);

        vertical.AddChild(BuildBottomBar());

        _deckPreviewOverlay = new DeckPreviewOverlay();
        _deckPreviewOverlay.CloseRequested += RestoreDeckPreviewEntryFocus;
        deckPreviewOverlayHost.AddChild(_deckPreviewOverlay);
        return true;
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
        _deckPreviewButton = new Button
        {
            Name = "DeckPreviewButton",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewOpen),
            CustomMinimumSize = new Vector2(112, 34),
        };
        _deckPreviewButton.Pressed += OpenDeckPreview;
        var pauseButton = new Button
        {
            Name = "PauseButton",
            Text = LocalizationService.Text(LocalizationKeys.BattlePause),
            CustomMinimumSize = new Vector2(76, 34),
            Disabled = true,
            FocusMode = FocusModeEnum.None,
        };

        row.AddChild(CreateGeneratedIcon("HealthBarIcon", GetUiResource("bar_health", HealthBarIconPath), new Vector2(32, 24)));
        row.AddChild(_playerStatusLabel);
        row.AddChild(CreateGeneratedIcon("ShieldBarIcon", GetUiResource("bar_shield", ShieldBarIconPath), new Vector2(32, 24)));
        row.AddChild(CreateGeneratedIcon("HeatBarIcon", GetUiResource("bar_heat", HeatBarIconPath), new Vector2(32, 24)));
        row.AddChild(_heatStatusLabel);
        row.AddChild(_heatBar);
        row.AddChild(_runStatusLabel);
        row.AddChild(_goldLabel);
        row.AddChild(CreateSpacer());
        row.AddChild(_deckPreviewButton);
        row.AddChild(pauseButton);
        return panel;
    }

    private Control BuildBattlefield()
    {
        var layer = new Control { Name = "FirstPersonBattlefield" };
        layer.CustomMinimumSize = new Vector2(0, 132);
        _battlefield = layer;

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
        var actionPointIcon = CreateGeneratedIcon("ActionPointIcon", GetUiResource("icon_action_point", ActionPointIconPath), new Vector2(34, 34));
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

        _handRow = new Control { Name = "HandFan" };
        _handRow.CustomMinimumSize = HandFanMinimumSize;
        _handRow.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _handRow.SizeFlagsVertical = SizeFlags.ExpandFill;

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
        _activePKeyIconPath = GetPKeyIconResource("safe", PKeySafeIconPath);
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
            var bossTexturePath = GetFinaleBossTexturePath(snapshot);
            AddEnemyPresentation(
                "FinaleBoss_EarthcoreShadow",
                bossTexturePath,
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
                CustomMinimumSize = HandCardSize,
                Size = HandCardSize,
                PivotOffset = HandCardSize / 2.0f,
                TooltipText = FormatCardTooltip(card),
                Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn,
                MouseDefaultCursorShape = CursorShape.PointingHand,
            };
            button.GuiInput += inputEvent => HandleCardPointerInput(inputEvent, card, button);
            button.MouseEntered += () => ApplyHandCardHover(button, true);
            button.MouseExited += () => ApplyHandCardHover(button, false);
            button.Pressed += () =>
            {
                if (_suppressNextCardPress)
                {
                    _suppressNextCardPress = false;
                    return;
                }

                RequestPlayCard(card);
            };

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
            var tags = CreateCenteredLabel(FormatArchetypes(card.Archetypes), 10);
            column.AddChild(art);
            column.AddChild(title);
            column.AddChild(cost);
            column.AddChild(target);
            column.AddChild(tags);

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

        LayoutHandFan();
    }

    private void LayoutHandFan()
    {
        var count = _cardButtons.Count;
        if (count <= 0 || _handRow is null)
        {
            return;
        }

        for (var index = 0; index < count; index++)
        {
            var button = _cardButtons[index];
            if (button is null || !IsInstanceValid(button))
            {
                continue;
            }

            var transform = GetHandFanTransform(index, count);
            button.Position = transform.Position;
            button.RotationDegrees = transform.Rotation;
            button.Scale = transform.Scale;
            button.ZIndex = transform.ZIndex;
            button.PivotOffset = HandCardSize / 2.0f;
            button.Size = HandCardSize;
        }
    }

    private (Vector2 Position, float Rotation, Vector2 Scale, int ZIndex) GetHandFanTransform(int index, int count)
    {
        var fanSize = _handRow?.Size ?? HandFanMinimumSize;
        if (fanSize.X < HandCardSize.X)
        {
            fanSize.X = HandFanMinimumSize.X;
        }

        if (fanSize.Y < 48.0f)
        {
            fanSize.Y = HandFanMinimumSize.Y;
        }

        var middle = (count - 1) / 2.0f;
        var divisor = Mathf.Max(1.0f, middle);
        var normalized = (index - middle) / divisor;
        var cardScale = fanSize.Y >= 145.0f
            ? 1.0f
            : Mathf.Clamp((fanSize.Y - 8.0f) / 145.0f, 0.56f, 1.0f);
        var scaledCardSize = HandCardSize * cardScale;
        var usableWidth = Mathf.Max(scaledCardSize.X, fanSize.X - scaledCardSize.X);
        var spacing = count <= 1 ? 0.0f : Mathf.Clamp(usableWidth / (count - 1), 66.0f, 98.0f);
        var centerX = fanSize.X / 2.0f;
        var startX = centerX - spacing * (count - 1) / 2.0f - scaledCardSize.X / 2.0f;
        var arcDepth = Mathf.Abs(normalized) * 12.0f * cardScale;
        var baseY = Mathf.Max(0.0f, fanSize.Y - scaledCardSize.Y - 8.0f - arcDepth);
        var position = new Vector2(startX + spacing * index, baseY + arcDepth);
        var rotation = normalized * 10.0f;
        return (position, rotation, new Vector2(cardScale, cardScale), index);
    }

    private void ApplyHandCardHover(Button button, bool isHovered)
    {
        if (_isDraggingCard || button is null || !IsInstanceValid(button))
        {
            return;
        }

        var index = _cardButtons.IndexOf(button);
        if (index < 0)
        {
            return;
        }

        if (!isHovered)
        {
            LayoutHandFan();
            return;
        }

        var transform = GetHandFanTransform(index, _cardButtons.Count);
        button.Position = transform.Position + new Vector2(0.0f, -34.0f * transform.Scale.Y);
        button.RotationDegrees = 0.0f;
        button.Scale = transform.Scale * 1.08f;
        button.ZIndex = 100 + index;
    }

    private void HandleCardPointerInput(InputEvent inputEvent, CardCombatSnapshot card, Control cardControl)
    {
        if (!CanRequestCard())
        {
            return;
        }

        if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left } mouseButton)
        {
            if (mouseButton.Pressed)
            {
                BeginCardDrag(card, GetGlobalMousePosition());
                cardControl.AcceptEvent();
                return;
            }

            if (_isDraggingCard)
            {
                HandleCardPointerRelease(GetGlobalMousePosition());
                cardControl.AcceptEvent();
            }

            return;
        }

        if (inputEvent is InputEventScreenTouch screenTouch)
        {
            if (screenTouch.Pressed)
            {
                BeginCardDrag(card, screenTouch.Position);
                return;
            }

            if (_isDraggingCard)
            {
                HandleCardPointerRelease(screenTouch.Position);
                cardControl.AcceptEvent();
            }
        }
    }

    private void HandleCardPointerMove(Vector2 pointerPosition)
    {
        if (_isDraggingCard)
        {
            UpdateCardDragPreview(pointerPosition);
        }
    }

    private void HandleCardPointerRelease(Vector2 pointerPosition)
    {
        if (_isDraggingCard)
        {
            FinishCardDrag(pointerPosition);
            return;
        }

        _suppressNextCardPress = false;
    }

    private void BeginCardDrag(CardCombatSnapshot card, Vector2 pointerPosition)
    {
        if (!CanRequestCard() || card is null || _isDraggingCard)
        {
            return;
        }

        _isDraggingCard = true;
        _suppressNextCardPress = true;
        _draggedCard = card;
        _draggedCardButton = FindCardButton(card);
        if (_draggedCardButton is not null && IsInstanceValid(_draggedCardButton))
        {
            _draggedCardButton.Visible = false;
        }

        _dragPreview = CreateCardDragPreview(card);
        AddChild(_dragPreview);
        _dragPreview.GlobalPosition = pointerPosition - _dragPreview.Size * DragPreviewScale / 2.0f;
        UpdateCardDragPreview(pointerPosition);
        SetFeedback(card.TargetType == CardTargetType.Enemy
            ? "Drag this card onto an enemy."
            : "Release this card over the battlefield.");
    }

    private Control CreateCardDragPreview(CardCombatSnapshot card)
    {
        var preview = CreatePanel("CardDragPreview");
        preview.CustomMinimumSize = HandCardSize;
        preview.Size = HandCardSize;
        preview.PivotOffset = HandCardSize / 2.0f;
        preview.Scale = DragPreviewScale;
        preview.MouseFilter = MouseFilterEnum.Ignore;
        preview.Modulate = new Color(1.0f, 1.0f, 1.0f, 0.86f);
        preview.ZIndex = 100;

        var margin = CreateMargin(7, 8, 7, 8);
        margin.MouseFilter = MouseFilterEnum.Ignore;
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 3);
        column.AddChild(new TextureRect
        {
            Texture = LoadCardTexture(card.CardId),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(94, 48),
            MouseFilter = MouseFilterEnum.Ignore,
        });
        column.AddChild(CreateCenteredLabel(LocalizeNameKey(card.NameKey), 13));
        column.AddChild(CreateCenteredLabel(LocalizationService.Format(LocalizationKeys.BattleCardCost, card.Cost), 12));
        column.AddChild(CreateCenteredLabel(FormatTarget(card.TargetType), 11));
        margin.AddChild(column);
        preview.AddChild(margin);
        return preview;
    }

    private void UpdateCardDragPreview(Vector2 pointerPosition)
    {
        if (_dragPreview is null)
        {
            return;
        }

        _dragPreviewTargetPosition = pointerPosition - _dragPreview.Size * DragPreviewScale / 2.0f;
        UpdateEnemyTargetHighlight(TryGetEnemyTargetAt(pointerPosition, out _));
    }

    private void FinishCardDrag(Vector2 pointerPosition)
    {
        var card = _draggedCard;
        var isOverEnemyTarget = TryGetEnemyTargetAt(pointerPosition, out var targetId);
        var isOverBattlefield = IsPointerOverBattlefield(pointerPosition);
        ClearCardDragState();
        _suppressNextCardPress = true;

        if (card is null)
        {
            return;
        }

        if (card.TargetType == CardTargetType.Enemy)
        {
            if (!isOverEnemyTarget)
            {
                SetFeedback("Drag cancelled: release enemy cards on an enemy.");
                PlayUiAudio(AudioManager.UiCancelId);
                return;
            }

            RequestPlayCard(card, targetId);
            return;
        }

        if (!isOverBattlefield)
        {
            SetFeedback("Drag cancelled: release this card over the battlefield.");
            PlayUiAudio(AudioManager.UiCancelId);
            return;
        }

        RequestPlayCard(card, string.Empty);
    }

    private bool TryGetEnemyTargetAt(Vector2 pointerPosition, out string targetId)
    {
        foreach (var panel in _enemyPanels)
        {
            if (panel is null || !IsInstanceValid(panel) || !panel.GetGlobalRect().HasPoint(pointerPosition))
            {
                continue;
            }

            var name = panel.Name.ToString();
            targetId = name.StartsWith("Enemy_", StringComparison.Ordinal)
                ? name["Enemy_".Length..]
                : GetFirstEnemyId();
            return !string.IsNullOrWhiteSpace(targetId);
        }

        targetId = string.Empty;
        return false;
    }

    private bool IsPointerOverBattlefield(Vector2 pointerPosition)
    {
        return _battlefield is not null
            && IsInstanceValid(_battlefield)
            && _battlefield.GetGlobalRect().HasPoint(pointerPosition);
    }

    private Vector2 GetFirstEnemyDropPosition()
    {
        var panel = _enemyPanels.FirstOrDefault(item => item is not null && IsInstanceValid(item));
        if (panel is null)
        {
            return Vector2.Zero;
        }

        var rect = panel.GetGlobalRect();
        return rect.Position + rect.Size / 2.0f;
    }

    private Vector2 GetBattlefieldDropPosition()
    {
        if (_battlefield is null || !IsInstanceValid(_battlefield))
        {
            return Vector2.Zero;
        }

        var rect = _battlefield.GetGlobalRect();
        return rect.Position + rect.Size / 2.0f;
    }

    private void UpdateEnemyTargetHighlight(bool isHighlighted)
    {
        foreach (var panel in _enemyPanels)
        {
            if (panel is null || !IsInstanceValid(panel))
            {
                continue;
            }

            panel.Modulate = isHighlighted
                ? new Color(1.0f, 0.88f, 0.72f, 1.0f)
                : Colors.White;
        }
    }

    private Button FindCardButton(CardCombatSnapshot card)
    {
        if (card is null)
        {
            return null;
        }

        var expectedName = $"Card_{card.InstanceId}";
        return _cardButtons.FirstOrDefault(button =>
            button is not null
            && IsInstanceValid(button)
            && string.Equals(button.Name.ToString(), expectedName, StringComparison.Ordinal));
    }

    private void ClearCardDragState()
    {
        if (_draggedCardButton is not null && IsInstanceValid(_draggedCardButton))
        {
            _draggedCardButton.Visible = true;
        }

        if (_dragPreview is not null && IsInstanceValid(_dragPreview))
        {
            _dragPreview.QueueFree();
        }

        _dragPreview = null;
        _draggedCardButton = null;
        _draggedCard = null;
        _isDraggingCard = false;
        UpdateEnemyTargetHighlight(false);
    }

    private bool CanRequestCard()
    {
        return _snapshot is not null
            && _snapshot.Outcome == CombatOutcome.InProgress
            && _snapshot.Phase == CombatPhase.PlayerTurn;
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

    private void RefreshBgm(CombatSnapshot snapshot)
    {
        var bgmId = GetBgmId(snapshot);
        if (string.IsNullOrWhiteSpace(bgmId) || string.Equals(_lastBgmRequestId, bgmId, StringComparison.Ordinal))
        {
            return;
        }

        PlayBgm(bgmId);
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
                AddRewardCardAction(
                    $"reward_{candidate.CandidateId}",
                    candidate,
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

    private void AddRewardCardAction(string actionId, RewardCandidateSnapshot candidate, Action action)
    {
        var button = new Button
        {
            Name = actionId,
            Text = FormatRewardCardText(candidate),
            TooltipText = FormatCardTooltip(candidate),
            CustomMinimumSize = new Vector2(164, 118),
            FocusMode = FocusModeEnum.All,
        };
        button.AddThemeFontSizeOverride("font_size", 12);
        button.AddThemeColorOverride("font_color", candidate.Kind == CardKind.Dark ? new Color(1f, 0.72f, 0.72f) : FrostText);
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

    private string GetFirstEnemyId()
    {
        return _snapshot?.Enemies.FirstOrDefault(enemy => enemy.Health > 0)?.Id ?? string.Empty;
    }

    private void RequestPlayCard(CardCombatSnapshot card, string targetId = null)
    {
        if (_runtime is null)
        {
            SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
            return;
        }

        targetId ??= card.TargetType == CardTargetType.Enemy
            ? GetFirstEnemyId()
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
        _pKeyTouchFlashOverlay.Visible = false;
        _pKeyTouchFlashRemaining = 0.0;
        _playerDamageFlashOverlay.Visible = false;
        _playerDamageFlashRemaining = 0.0;
        _progressStatusLabel.Text = LocalizationService.Text(LocalizationKeys.BattleProgressWaiting);
    }

    private void OpenDeckPreview()
    {
        ClearCardDragState();
        var deck = _snapshot?.Progression.Deck ?? Array.Empty<DeckCardSnapshot>();
        _deckPreviewOverlay.Open(
            deck,
            _snapshot?.Progression.Gold ?? 0,
            _snapshot?.Heat ?? 0,
            _snapshot?.Run.CurrentLayer ?? 0
        );
    }

    private void RestoreDeckPreviewEntryFocus()
    {
        _deckPreviewButton?.CallDeferred(Control.MethodName.GrabFocus);
    }

    private void ShowPKeyTouchFlash()
    {
        if (_pKeyTouchFlashOverlay is null)
        {
            return;
        }

        _pKeyTouchFlashRemaining = PKeyTouchFlashDuration;
        _pKeyTouchFlashOverlay.Visible = true;
        _pKeyTouchFlashOverlay.Modulate = new Color(1f, 1f, 1f, PKeyTouchFlashStartAlpha);
    }

    private void UpdatePKeyTouchFlash(double delta)
    {
        if (_pKeyTouchFlashOverlay is null || _pKeyTouchFlashRemaining <= 0.0)
        {
            return;
        }

        _pKeyTouchFlashRemaining = Math.Max(0.0, _pKeyTouchFlashRemaining - delta);
        var normalized = (float)(_pKeyTouchFlashRemaining / PKeyTouchFlashDuration);
        _pKeyTouchFlashOverlay.Modulate = new Color(1f, 1f, 1f, PKeyTouchFlashStartAlpha * normalized);
        if (_pKeyTouchFlashRemaining <= 0.0)
        {
            _pKeyTouchFlashOverlay.Visible = false;
        }
    }

    private void ShowPlayerDamageFlash()
    {
        if (_playerDamageFlashOverlay is null)
        {
            return;
        }

        _playerDamageFlashRemaining = PlayerDamageFlashDuration;
        _playerDamageFlashOverlay.Visible = true;
        _playerDamageFlashOverlay.Color = CreatePlayerDamageFlashColor(PlayerDamageFlashStartAlpha);
    }

    private void UpdatePlayerDamageFlash(double delta)
    {
        if (_playerDamageFlashOverlay is null || _playerDamageFlashRemaining <= 0.0)
        {
            return;
        }

        _playerDamageFlashRemaining = Math.Max(0.0, _playerDamageFlashRemaining - delta);
        var normalized = (float)(_playerDamageFlashRemaining / PlayerDamageFlashDuration);
        _playerDamageFlashOverlay.Color = CreatePlayerDamageFlashColor(PlayerDamageFlashStartAlpha * normalized);
        if (_playerDamageFlashRemaining <= 0.0)
        {
            _playerDamageFlashOverlay.Visible = false;
        }
    }

    private static Color CreatePlayerDamageFlashColor(float alpha)
    {
        return new Color(PlayerDamageFlashTint.R, PlayerDamageFlashTint.G, PlayerDamageFlashTint.B, alpha);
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

        if (result.Events.Any(item => item.Type == CombatEventType.FinaleStarted))
        {
            PlaySfx(result.Snapshot.Finale.Phase == FinalePhase.Boss
                ? AudioManager.BossEntranceId
                : AudioManager.TrueTrialTurnChimeId);
            var bgmId = GetBgmId(result.Snapshot);
            if (!string.IsNullOrWhiteSpace(bgmId))
            {
                PlayBgm(bgmId);
            }

            return;
        }

        var audioId = ChooseSfxId(result);
        if (!string.IsNullOrWhiteSpace(audioId))
        {
            PlaySfx(audioId);
            return;
        }

        if (result.Events.Any(item => item.Type == CombatEventType.PKeyConfirmationCanceled))
        {
            PlayUiAudio(AudioManager.UiCancelId);
            return;
        }

        if (result.Events.Any(item => item.Type == CombatEventType.CombatRewardSkipped))
        {
            PlayUiAudio(AudioManager.UiCancelId);
            return;
        }

        if (result.Events.Any(item => item.Type == CombatEventType.PKeyConfirmationRequested))
        {
            PlayUiAudio(AudioManager.UiConfirmId);
            return;
        }
    }

    private string ChooseSfxId(CombatRuntimeResult result)
    {
        var events = result.Events;
        if (events.Count == 0)
        {
            return string.Empty;
        }

        if (events.Any(item => item.Type == CombatEventType.FinaleEndingDecided))
        {
            return GetEndingStingerId(result.Snapshot.Finale.Ending);
        }

        if (events.Any(item => item.Type == CombatEventType.FinaleBossReborn))
        {
            return AudioManager.BossEarthcoreRebirthId;
        }

        if (events.Any(item => item.Type == CombatEventType.DeathRevived || item.Type == CombatEventType.PKeyTouched))
        {
            return events.Any(item => item.Type == CombatEventType.RunEventResolved && IsTouchItEvent(item))
                ? AudioManager.EventTouchItId
                : AudioManager.TouchItMomentId;
        }

        if (events.Any(item => item.Type is CombatEventType.FinaleBossAbilityResolved or CombatEventType.BossRecoveryRecorded or CombatEventType.CardCostIncreased))
        {
            return AudioManager.BossReclaimTriggerId;
        }

        if (events.Any(item => item.Type == CombatEventType.FinaleTrialRoundAdvanced))
        {
            return AudioManager.TrueTrialTurnChimeId;
        }

        if (events.Any(item => item.Type == CombatEventType.DeathRejected))
        {
            return AudioManager.EndingDeathStingerId;
        }

        if (events.Any(item => item.Type == CombatEventType.DarkCardGiftRecorded))
        {
            return AudioManager.DarkCardPlayId;
        }

        if (events.Any(item => item.Type == CombatEventType.HeartMarkChanged))
        {
            return AudioManager.HeartMarkGainId;
        }

        if (events.Any(item => item.Type == CombatEventType.RestraintEchoChanged))
        {
            return AudioManager.RestraintEchoGainId;
        }

        if (events.Any(item => item.Type == CombatEventType.ShopVisitStarted))
        {
            return AudioManager.ShopOpenId;
        }

        if (events.Any(item => item.Type is CombatEventType.ShopItemPurchased or CombatEventType.DeckCardUpgraded or CombatEventType.DeckCardRemoved))
        {
            return AudioManager.ShopPurchaseUpgradeId;
        }

        if (events.Any(item => item.Type == CombatEventType.RunEncounterStarted && result.Snapshot.Run.EncounterType == RunEncounterType.Event))
        {
            return AudioManager.EventOpenId;
        }

        if (events.Any(item => item.Type == CombatEventType.RunEventResolved))
        {
            return events.Any(IsTouchItEvent) ? AudioManager.EventTouchItId : AudioManager.EventOpenId;
        }

        if (events.Any(item => item.Type == CombatEventType.HeatDeathTriggered))
        {
            return AudioManager.HeatHighWarningId;
        }

        if (events.Any(item => item.Type == CombatEventType.FreezeApplied || item.Type == CombatEventType.EnemyActionDelayed))
        {
            return AudioManager.FreezeApplyId;
        }

        if (events.Any(item => item.Type == CombatEventType.DamageDealt))
        {
            return AudioManager.IceAttackId;
        }

        if (events.Any(item => item.Type is CombatEventType.BlockGained or CombatEventType.BlockUsed))
        {
            return AudioManager.IceShieldId;
        }

        var heatChanged = events.LastOrDefault(item => item.Type == CombatEventType.HeatChanged);
        if (heatChanged is not null)
        {
            if (heatChanged.Amount < 0)
            {
                return AudioManager.HeatDownId;
            }

            return result.Snapshot.Heat >= 75 ? AudioManager.HeatHighWarningId : AudioManager.HeatRiseId;
        }

        if (events.Any(item => item.Type == CombatEventType.PlayerDamaged))
        {
            return AudioManager.PlayerHurtId;
        }

        if (events.Any(item => item.Type == CombatEventType.CombatEnded && string.Equals(item.TargetId, "victory", StringComparison.Ordinal)))
        {
            return AudioManager.EnemyDeathId;
        }

        if (events.Any(item => item.Type is CombatEventType.CardDrawn or CombatEventType.GoldChanged or CombatEventType.CombatRewardClaimed or CombatEventType.CombatRewardGenerated))
        {
            return AudioManager.DrawActionGainId;
        }

        if (events.Any(item => item.Type == CombatEventType.CombatRewardSkipped))
        {
            return string.Empty;
        }

        if (events.Any(item => item.Type == CombatEventType.HandDiscarded))
        {
            return AudioManager.CardDrawId;
        }

        if (events.Any(item => item.Type == CombatEventType.CardDiscarded))
        {
            return AudioManager.CardPlayGenericId;
        }

        if (events.Any(item => item.Type == CombatEventType.WhisperHinted))
        {
            return AudioManager.PKeyLowHumId;
        }

        return string.Empty;
    }

    private void PlayBgm(string audioId)
    {
        _lastAudioRequestId = audioId;
        _lastBgmRequestId = audioId;
        GetNodeOrNull<AudioManager>("/root/AudioManager")?.RequestBgm(audioId);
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

    private static string FormatRewardCardText(RewardCandidateSnapshot candidate)
    {
        return FormatCardBody(
            candidate.NameKey,
            candidate.DescriptionKey,
            candidate.Cost,
            candidate.TargetType,
            candidate.Kind,
            candidate.Archetypes,
            candidate.IsCombatEffectImplemented,
            compact: true
        );
    }

    private static string FormatCardTooltip(CardCombatSnapshot card)
    {
        return FormatCardBody(
            card.NameKey,
            card.DescriptionKey,
            card.Cost,
            card.TargetType,
            card.Kind,
            card.Archetypes,
            card.IsCombatEffectImplemented,
            compact: false
        );
    }

    private static string FormatCardTooltip(RewardCandidateSnapshot candidate)
    {
        return FormatCardBody(
            candidate.NameKey,
            candidate.DescriptionKey,
            candidate.Cost,
            candidate.TargetType,
            candidate.Kind,
            candidate.Archetypes,
            candidate.IsCombatEffectImplemented,
            compact: false
        );
    }

    private static string FormatCardBody(
        string nameKey,
        string descriptionKey,
        int cost,
        CardTargetType targetType,
        CardKind kind,
        IReadOnlyList<CardArchetype> archetypes,
        bool isImplemented,
        bool compact
    )
    {
        var name = LocalizeNameKey(nameKey);
        var description = LocalizeDescriptionKey(descriptionKey);
        var costText = LocalizationService.Format(LocalizationKeys.BattleCardCost, cost);
        var meta = $"{costText} · {FormatTarget(targetType)} · {FormatCardKind(kind)}";
        var tags = FormatArchetypes(archetypes);
        var warning = isImplemented ? string.Empty : "\n未接入战斗效果";

        if (compact)
        {
            return $"{name}\n{meta}\n{tags}\n{description}{warning}";
        }

        return $"{name}\n{meta}\n流派：{tags}\n效果：{description}{warning}";
    }

    private static string FormatCardKind(CardKind kind)
    {
        return kind switch
        {
            CardKind.Normal => "普通",
            CardKind.Dark => "暗红",
            CardKind.Echo => "克制",
            _ => kind.ToString(),
        };
    }

    private static string FormatArchetypes(IReadOnlyList<CardArchetype> archetypes)
    {
        if (archetypes is null || archetypes.Count == 0)
        {
            return "--";
        }

        return string.Join(" / ", archetypes.Select(FormatArchetype));
    }

    private static string FormatArchetype(CardArchetype archetype)
    {
        return archetype switch
        {
            CardArchetype.Attack => "攻击",
            CardArchetype.Block => "格挡",
            CardArchetype.Cooling => "降热",
            CardArchetype.Freeze => "冻结",
            CardArchetype.Draw => "抽牌",
            CardArchetype.Economy => "金币",
            CardArchetype.DarkDebt => "暗债",
            CardArchetype.RestraintEcho => "克制",
            _ => archetype.ToString(),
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

    private static string LocalizeDescriptionKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return "--";
        }

        var translated = LocalizationService.Text(key);
        if (!string.Equals(translated, key, StringComparison.Ordinal))
        {
            return translated;
        }

        return CardDescriptionFallbacks.TryGetValue(key, out var fallback)
            ? fallback
            : FormatNameKey(key);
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

    private void LoadCombatArtManifest()
    {
        IsCombatArtManifestLoaded = false;

        if (!FileAccess.FileExists(CombatArtManifestPath))
        {
            GD.Print($"[BattleHud] Combat art manifest not found. Using built-in defaults: {CombatArtManifestPath}");
            return;
        }

        using var file = FileAccess.Open(CombatArtManifestPath, FileAccess.ModeFlags.Read);
        if (file is null)
        {
            GD.Print($"[BattleHud] Could not open combat art manifest. Using built-in defaults: {CombatArtManifestPath}");
            return;
        }

        if (!TryParseCombatArtManifest(file.GetAsText(), out var manifest))
        {
            GD.Print($"[BattleHud] Invalid combat art manifest. Using built-in defaults: {CombatArtManifestPath}");
            return;
        }

        _backgroundResources = new Dictionary<string, string>(manifest.Backgrounds);
        _enemyResources = new Dictionary<string, string>(manifest.Enemies);
        _cardResources = new Dictionary<string, string>(manifest.Cards);
        _pKeyIconResources = new Dictionary<string, string>(manifest.PKeyIcons);
        _overlayResources = new Dictionary<string, string>(manifest.Overlays);
        _uiResources = new Dictionary<string, string>(manifest.Ui);
        IsCombatArtManifestLoaded = true;
    }

    private static bool TryParseCombatArtManifest(string json, out CombatArtResourceManifest manifest)
    {
        manifest = CombatArtResourceManifest.Default;

        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            var backgrounds = ReadManifestCategory(root, "backgrounds", DefaultBackgroundResources);
            var enemies = ReadManifestCategory(root, "enemies", DefaultEnemyResources);
            var cards = ReadManifestCategory(root, "cards", DefaultCardResources);
            var pKeyIcons = ReadManifestCategory(root, "pKeyIcons", DefaultPKeyIconResources);
            var overlays = ReadManifestCategory(root, "overlays", DefaultOverlayResources);
            var ui = ReadManifestCategory(root, "ui", DefaultUiResources);

            if (backgrounds.Count == 0
                || enemies.Count == 0
                || cards.Count == 0
                || pKeyIcons.Count == 0
                || overlays.Count == 0
                || ui.Count == 0)
            {
                return false;
            }

            manifest = new CombatArtResourceManifest(backgrounds, enemies, cards, pKeyIcons, overlays, ui);
            return true;
        }
        catch (JsonException exception)
        {
            GD.Print($"[BattleHud] Combat art manifest parse error: {exception.Message}");
            return false;
        }
        catch (InvalidOperationException exception)
        {
            GD.Print($"[BattleHud] Combat art manifest invalid shape: {exception.Message}");
            return false;
        }
    }

    private static Dictionary<string, string> ReadManifestCategory(
        JsonElement root,
        string propertyName,
        IReadOnlyDictionary<string, string> fallback
    )
    {
        if (!root.TryGetProperty(propertyName, out var category) || category.ValueKind != JsonValueKind.Object)
        {
            return new Dictionary<string, string>(fallback);
        }

        var resources = new Dictionary<string, string>();
        foreach (var item in category.EnumerateObject())
        {
            if (item.Value.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var path = item.Value.GetString();
            if (!string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(path))
            {
                resources[item.Name] = path;
            }
        }

        return resources.Count == 0 ? new Dictionary<string, string>(fallback) : resources;
    }

    private string GetBackgroundResource(string id, string fallback)
    {
        return GetResource(_backgroundResources, id, fallback);
    }

    private string GetEnemyResource(string id, string fallback)
    {
        return GetResource(_enemyResources, id, fallback);
    }

    private string GetPKeyIconResource(string id, string fallback)
    {
        return GetResource(_pKeyIconResources, id, fallback);
    }

    private string GetOverlayResource(string id, string fallback)
    {
        return GetResource(_overlayResources, id, fallback);
    }

    private string GetUiResource(string id, string fallback)
    {
        return GetResource(_uiResources, id, fallback);
    }

    private static string GetResource(IReadOnlyDictionary<string, string> resources, string id, string fallback)
    {
        return !string.IsNullOrWhiteSpace(id) && resources.TryGetValue(id, out var path) && !string.IsNullOrWhiteSpace(path)
            ? path
            : fallback;
    }

    private Texture2D LoadCardTexture(string cardId)
    {
        return LoadTexture(GetResource(_cardResources, cardId, IceBladeCardPath));
    }

    private string GetBackgroundPath(CombatSnapshot snapshot)
    {
        if (snapshot.Finale.Phase == FinalePhase.Ending || snapshot.Finale.Ending != FinaleEndingType.None)
        {
            var key = snapshot.Finale.Ending switch
            {
                FinaleEndingType.TrueEnding => "ending.true",
                FinaleEndingType.IncompleteTruth => "ending.incomplete_truth",
                FinaleEndingType.Death => "ending.death",
                _ => "region.heart_core",
            };
            return GetBackgroundResource(key, EarthcoreBackgroundPath);
        }

        if (snapshot.IsDeathPending)
        {
            return GetBackgroundResource("death_choice", DeathChoiceBackgroundPath);
        }

        if (snapshot.Finale.Phase != FinalePhase.NotStarted || snapshot.Run.Region == RunRegion.HeartCore)
        {
            return GetBackgroundResource("region.heart_core", EarthcoreBackgroundPath);
        }

        if (snapshot.Run.EncounterType == RunEncounterType.Event)
        {
            var key = snapshot.Run.EventId switch
            {
                RunEventId.CrackedSupplyChest => "event.cracked_supply_chest",
                RunEventId.TrappedExplorer => "event.trapped_explorer",
                RunEventId.SilentAltar => "event.silent_altar",
                _ => string.Empty,
            };
            return string.IsNullOrWhiteSpace(key)
                ? GetRegionBackgroundPath(snapshot.Run.Region)
                : GetBackgroundResource(key, GetRegionBackgroundPath(snapshot.Run.Region));
        }

        return GetRegionBackgroundPath(snapshot.Run.Region);
    }

    private string GetRegionBackgroundPath(RunRegion region)
    {
        var key = region switch
        {
            RunRegion.ShallowMine => "region.shallow_mine",
            RunRegion.ScorchingCavern => "region.scorching_cavern",
            RunRegion.HeartCore => "region.heart_core",
            _ => "region.scorching_cavern",
        };
        return GetBackgroundResource(key, CombatBackgroundPath);
    }

    private string GetEnemyTexturePath(EnemyCombatSnapshot enemy, CombatSnapshot snapshot)
    {
        if (snapshot.Finale.Phase == FinalePhase.Boss
            || ContainsIgnoreCase(enemy.Id, "shadow")
            || ContainsIgnoreCase(enemy.NameKey, "shadow")
            || ContainsIgnoreCase(enemy.Id, "earthcore"))
        {
            return GetFinaleBossTexturePath(snapshot);
        }

        if (string.Equals(enemy.Id, EnemyIds.HeatRockWorm, StringComparison.Ordinal)
            || ContainsIgnoreCase(enemy.Id, EnemyIds.HeatRockWorm)
            || ContainsIgnoreCase(enemy.NameKey, EnemyIds.HeatRockWorm))
        {
            return GetEnemyResource(EnemyIds.HeatRockWorm, HeatRockWormEnemyPath);
        }

        if (string.Equals(enemy.Id, EnemyIds.CaveBat, StringComparison.Ordinal)
            || ContainsIgnoreCase(enemy.Id, EnemyIds.CaveBat)
            || ContainsIgnoreCase(enemy.NameKey, EnemyIds.CaveBat))
        {
            return GetEnemyResource(EnemyIds.CaveBat, CaveBatEnemyPath);
        }

        if (string.Equals(enemy.Id, EnemyIds.StoneGolem, StringComparison.Ordinal)
            || ContainsIgnoreCase(enemy.Id, EnemyIds.StoneGolem)
            || ContainsIgnoreCase(enemy.NameKey, EnemyIds.StoneGolem))
        {
            return GetEnemyResource(EnemyIds.StoneGolem, StoneGolemEnemyPath);
        }

        if (string.Equals(enemy.Id, EnemyIds.AshPriest, StringComparison.Ordinal)
            || ContainsIgnoreCase(enemy.Id, EnemyIds.AshPriest)
            || ContainsIgnoreCase(enemy.NameKey, EnemyIds.AshPriest))
        {
            return GetEnemyResource(EnemyIds.AshPriest, AshPriestEnemyPath);
        }

        if (string.Equals(enemy.Id, EnemyIds.BlackIceGuard, StringComparison.Ordinal)
            || ContainsIgnoreCase(enemy.Id, EnemyIds.BlackIceGuard)
            || ContainsIgnoreCase(enemy.NameKey, EnemyIds.BlackIceGuard))
        {
            return GetEnemyResource(EnemyIds.BlackIceGuard, BlackIceGuardEnemyPath);
        }

        return GetEnemyResource(EnemyIds.HeatRockWorm, HeatRockWormEnemyPath);
    }

    private string GetFinaleBossTexturePath(CombatSnapshot snapshot)
    {
        var usePhase2 = snapshot.Finale.BossAbilities.Contains(FinaleBossAbility.SecondPhaseHeatRise)
            || snapshot.Finale.BossHealth * 2 <= snapshot.Finale.BossMaxHealth;
        var key = usePhase2 ? "boss.earthcore_shadow_phase2" : "boss.earthcore_shadow";
        var fallback = usePhase2 ? EarthcoreShadowPhase2EnemyPath : EarthcoreShadowEnemyPath;
        return GetEnemyResource(key, fallback);
    }

    private string GetPKeyIconPath(int danger)
    {
        var key = danger switch
        {
            >= 3 => "near_death",
            2 => "high_risk",
            1 => "danger",
            _ => "safe",
        };
        return GetPKeyIconResource(key, PKeySafeIconPath);
    }

    private static string GetBgmId(CombatSnapshot snapshot)
    {
        if (snapshot.Finale.Phase == FinalePhase.Ending || snapshot.Finale.Ending != FinaleEndingType.None)
        {
            return AudioManager.EndingBgmId;
        }

        if (snapshot.Finale.Phase == FinalePhase.Boss)
        {
            return AudioManager.BossBgmId;
        }

        if (snapshot.Finale.Phase == FinalePhase.Trial)
        {
            return AudioManager.TrialBgmId;
        }

        return snapshot.Run.EncounterType is RunEncounterType.NormalCombat or RunEncounterType.EliteCombat
            ? AudioManager.CombatBgmId
            : string.Empty;
    }

    private static string GetEndingStingerId(FinaleEndingType ending)
    {
        return ending switch
        {
            FinaleEndingType.TrueEnding => AudioManager.EndingTrueStingerId,
            FinaleEndingType.IncompleteTruth => AudioManager.EndingIncompleteTruthStingerId,
            FinaleEndingType.Death => AudioManager.EndingDeathStingerId,
            _ => string.Empty,
        };
    }

    private static bool IsTouchItEvent(CombatEvent combatEvent)
    {
        return string.Equals(combatEvent.TargetId, RunEventOptionId.TouchIt.ToString(), StringComparison.Ordinal)
            || string.Equals(combatEvent.TargetId, "TouchIt", StringComparison.OrdinalIgnoreCase);
    }

    private string GetCardFramePath(string cardId)
    {
        if (IsDarkCardId(cardId))
        {
            return GetUiResource("card_frame_dark", CardFrameDarkPath);
        }

        return IsEchoCardId(cardId)
            ? GetUiResource("card_frame_echo", CardFrameEchoPath)
            : GetUiResource("card_frame_normal", CardFrameNormalPath);
    }

    private static bool IsDarkCardId(string cardId)
    {
        return cardId is CardIds.HeartClaw
            or CardIds.BlackBloodReturn
            or CardIds.BorrowedCold
            or CardIds.EchoTrade;
    }

    private static bool IsEchoCardId(string cardId)
    {
        return cardId is CardIds.CalmEcho
            or CardIds.GuardHeart
            or CardIds.SurfaceMemory;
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

    private T GetRequiredNode<T>(NodePath path)
        where T : class
    {
        var node = GetNodeOrNull<T>(path);
        if (node is null)
        {
            GD.PushError($"[BattleHud] Missing required {typeof(T).Name} at path: {path}");
        }

        return node;
    }

    private sealed record CombatArtResourceManifest(
        IReadOnlyDictionary<string, string> Backgrounds,
        IReadOnlyDictionary<string, string> Enemies,
        IReadOnlyDictionary<string, string> Cards,
        IReadOnlyDictionary<string, string> PKeyIcons,
        IReadOnlyDictionary<string, string> Overlays,
        IReadOnlyDictionary<string, string> Ui
    )
    {
        public static CombatArtResourceManifest Default => new(
            DefaultBackgroundResources,
            DefaultEnemyResources,
            DefaultCardResources,
            DefaultPKeyIconResources,
            DefaultOverlayResources,
            DefaultUiResources
        );
    }
}
