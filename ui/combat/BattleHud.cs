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
	/// 运行时读取它作为唯一默认战斗 HUD 表现资源映射。
	/// </summary>
	public const string CombatArtManifestPath = "res://assets/data/presentation/combat_art_manifest.json";
	public const string DeckPreviewOverlayScenePath = "res://ui/combat/deck_preview_overlay.tscn";
	public const string EnemyPanelScenePath = "res://ui/combat/enemy_panel.tscn";
	public const string HandCardButtonScenePath = "res://ui/combat/hand_card_button.tscn";
	public const string EndTurnControlScenePath = "res://ui/combat/end_turn_control.tscn";
	private const string EndTurnFrameResourceId = "end_turn_frame";

	private static readonly Color StonePanel = new(0.09f, 0.095f, 0.105f, 0.88f);
	private static readonly Color StoneBorder = new(0.45f, 0.48f, 0.52f, 0.82f);
	private static readonly Color HeartRed = new(0.72f, 0.08f, 0.09f, 1f);
	private static readonly Color HeartRedDim = new(0.24f, 0.035f, 0.045f, 0.92f);
	private static readonly Color EchoBlue = new(0.25f, 0.66f, 0.92f, 1f);
	private static readonly Color FrostText = new(0.82f, 0.94f, 1f, 1f);
	private static readonly Color DamageFloatRed = new(0.95f, 0.18f, 0.18f, 1f);
	private static readonly Vector2 TopResourceBarIconSize = new(44, 14);
	private static readonly Vector2 HandCardSize = new(112, 168);
	private static readonly Vector2 HandFanMinimumSize = new(700, 192);
	private static readonly Vector2 DragPreviewScale = new(1.1f, 1.1f);
	private static readonly Color DragPreviewNeutralTint = new(1.0f, 1.0f, 1.0f, 0.86f);
	private static readonly Color DragPreviewPlayableTint = new(1.0f, 0.96f, 0.78f, 0.94f);
	private static readonly Color DragPreviewCancelTint = new(1.0f, 0.62f, 0.62f, 0.78f);
	private const float HandHoverLift = 34.0f;
	private const float HandHoverScale = 1.1f;
	private const float HandHoverTweenDuration = 0.12f;
	private const float HandReturnTweenDuration = 0.18f;
	private const float UnaffordableDragRadius = 42.0f;
	private const double PKeyTouchFlashDuration = 0.45;
	private const float PKeyTouchFlashStartAlpha = 0.52f;
	private const double PlayerDamageFlashDuration = 0.32;
	private const float PlayerDamageFlashStartAlpha = 0.42f;
	private static readonly Color PlayerDamageFlashTint = new(0.95f, 0.02f, 0.04f, 1f);
	private const string SiYuanFontPath = "res://assets/fonts/SourceHanSansSC-Regular.otf";
	private const string EditorPreviewNodePrefix = "EditorPreview";

	[Export] public NodePath BackgroundTexturePath { get; set; } = "CaveBackground";
	[Export] public NodePath LowHealthEdgePath { get; set; } = "LowHealthEdge";
	[Export] public NodePath HeatEdgePath { get; set; } = "HeatEdge";
	[Export] public NodePath MarkEdgePath { get; set; } = "MarkEdge";
	[Export] public NodePath EchoEdgePath { get; set; } = "EchoEdge";
	[Export] public NodePath PKeyTouchFlashOverlayPathNode { get; set; } = "PKeyTouchFlashOverlay";
	[Export] public NodePath BattleHudColumnsPath { get; set; } = "BattleHudRoot/BattleHudColumns";
	[Export] public NodePath PlayerDamageFlashOverlayPath { get; set; } = "PlayerDamageFlashOverlay";
	[Export] public NodePath RewardSelectionOverlayPath { get; set; } = "RewardSelectionOverlay";
	[Export] public NodePath RewardWindowPath { get; set; } = "RewardSelectionOverlay/RewardWindow";
	[Export] public NodePath RewardTitleLabelPath { get; set; } = "RewardSelectionOverlay/RewardWindow/RewardMargin/RewardColumn/RewardTitle";
	[Export] public NodePath RewardGoldLabelPath { get; set; } = "RewardSelectionOverlay/RewardWindow/RewardMargin/RewardColumn/RewardGold";
	[Export] public NodePath RewardCardRowPath { get; set; } = "RewardSelectionOverlay/RewardWindow/RewardMargin/RewardColumn/RewardCardRow";
	[Export] public NodePath RewardSkipButtonPath { get; set; } = "RewardSelectionOverlay/RewardWindow/RewardMargin/RewardColumn/RewardSkipButton";
	[Export] public NodePath DeckPreviewOverlayHostPath { get; set; } = "DeckPreviewOverlayHost";
	[Export] public NodePath TopResourceBarPath { get; set; } = "StatsPanel";
	[Export] public NodePath HealthBarIconPathNode { get; set; } = "StatsPanel/StatsMargin/StatsColumn/HpRow/HealthBarIcon";
	[Export] public NodePath PlayerStatusLabelPath { get; set; } = "StatsPanel/StatsMargin/StatsColumn/HpRow/PlayerStatus";
	[Export] public NodePath ShieldBarIconPathNode { get; set; } = "StatsPanel/StatsMargin/StatsColumn/ShieldRow/ShieldBarIcon";
	[Export] public NodePath ShieldStatusLabelPath { get; set; } = "StatsPanel/StatsMargin/StatsColumn/ShieldRow/ShieldStatus";
	[Export] public NodePath HeatBarIconPathNode { get; set; } = "StatsPanel/StatsMargin/StatsColumn/HeatRow/HeatBarIcon";
	[Export] public NodePath HeatStatusLabelPath { get; set; } = "StatsPanel/StatsMargin/StatsColumn/HeatRow/HeatStatus";
	[Export] public NodePath HeatBarPath { get; set; } = "StatsPanel/StatsMargin/StatsColumn/HeatRow/HeatBar";
	[Export] public NodePath RunStatusLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/EncounterLabel";
	[Export] public NodePath DeckPreviewButtonPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/PileColumn/DeckPreviewButton";
	[Export] public NodePath BattlefieldPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield";
	[Export] public NodePath WhisperLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/WhisperLabel";
	[Export] public NodePath EnemyRowPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/EnemyRow";
	[Export] public NodePath EnemyStatusLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/EnemySummary";
	[Export] public NodePath FeedbackLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/FeedbackLabel";
	[Export] public NodePath ProgressStatusPanelPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/ProgressStatusPanel";
	[Export] public NodePath ProgressStatusLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/ProgressStatusPanel/Margin/ProgressColumn/ProgressStatus";
	[Export] public NodePath FlowActionContainerPath { get; set; } = "BattleHudRoot/BattleHudColumns/FirstPersonBattlefield/ProgressStatusPanel/Margin/ProgressColumn/FlowActions";
	[Export] public NodePath BottomActionBarPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar";
	[Export] public NodePath ActionPointIconPathNode { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/PileColumn/ActionPointIcon";
	[Export] public NodePath ActionPointLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/PileColumn/ActionPointStatus";
	[Export] public NodePath DrawPileLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/PileColumn/DrawPileStatus";
	[Export] public NodePath DiscardPileLabelPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/PileColumn/DiscardPileStatus";
	[Export] public NodePath HandRowPath { get; set; } = "BattleHudRoot/BattleHudColumns/BottomActionBar/Margin/BottomActionRow/HandFan";
	[Export] public NodePath EndTurnControlPath { get; set; } = "EndTurnDock/EndTurnControl";
	[Export] public NodePath PKeyClusterPath { get; set; } = "PKeyDock/PKeyCluster";
	[Export] public NodePath PKeyButtonPath { get; set; } = "PKeyDock/PKeyCluster/PKeyButton";
	[Export] public NodePath PKeyHintLabelPath { get; set; } = "PKeyDock/PKeyCluster/PKeyHint";
	[Export] public NodePath HeartMarkLabelPath { get; set; } = "PKeyDock/PKeyCluster/HeartMarkStatus";
	[Export] public NodePath RestraintEchoLabelPath { get; set; } = "PKeyDock/PKeyCluster/RestraintEchoStatus";

	private static readonly IReadOnlyDictionary<string, string> CardDescriptionFallbacks = new Dictionary<string, string>
	{
		["card.ice_blade.desc"] = "造成 6 点伤害；冻结目标仍受到 6 点。热值 -2。",
		["card.ice_shield.desc"] = "获得 6 护盾，热值 -2。",
		["card.ice_breath.desc"] = "热值 -6，抽 1 张牌；若热值没有实际降低，获得 4 护盾。",
		["card.water_flow.desc"] = "造成 4 点伤害，施加 1 层冻结。热值 -2。",
		["card.frost_slash.desc"] = "造成 14 点伤害；冻结目标仍受到 14 点。热值 -4。",
		["card.shatter_ice.desc"] = "对所有敌人造成 8 点伤害；冻结敌人仍受到 8 点。热值 -4。",
		["card.frost_armor.desc"] = "获得 15 护盾，热值 -4。",
		["card.cold_entanglement.desc"] = "获得 8 护盾；所有敌人获得 1 层冻结。热值 -2。",
		["card.cold_surge.desc"] = "热值 -25；原热值 50+ 时抽 2 并获得 2 AP，30+ 时抽 1 并获得 1 AP。",
		["card.frozen_blood.desc"] = "热值 -18，失去 4 点生命，获得 2 AP。",
		["card.steady_descent.desc"] = "热值 -2；按原热值获得金币：>90 得 20，>80 得 10，>50 得 5，否则得 3。",
		["card.recenter_breath.desc"] = "抽 3 张牌，热值 -2。",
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
	private Dictionary<string, string> _backgroundResources = new();
	private Dictionary<string, string> _enemyResources = new();
	private Dictionary<string, string> _cardResources = new();
	private Dictionary<string, string> _pKeyIconResources = new();
	private Dictionary<string, string> _overlayResources = new();
	private Dictionary<string, string> _uiResources = new();

	private bool _isDraggingCard;
	private bool _suppressNextCardPress;
	private CardCombatSnapshot _draggedCard;
	private Button _draggedCardButton;
	private Control _dragPreview;
	private Vector2 _dragPreviewTargetPosition;
	private Vector2 _dragStartPointerPosition;
	private PanelContainer _dragHighlightedEnemyPanel;
	private Button _hoveredCardButton;
	private readonly Dictionary<Button, Tween> _handCardTweens = new();
	private bool _handFanLayoutQueued;
	private CombatRuntime _runtime;
	private RunFlowRuntime _runFlowRuntime;
	private IRuntimeDebugProvider _debugProvider;
	private CombatSnapshot _snapshot;
	private bool _shopGiftChoicesVisible;
	private bool _rewardSkipButtonConnected;
	private int _pKeyDangerLevel;
	private string _lastAudioRequestId = string.Empty;
	private string _lastBgmRequestId = string.Empty;
	private Label _playerStatusLabel;
	private Label _shieldLabel;
	private Label _heatStatusLabel;
	private ProgressBar _heatBar;
	private Label _runStatusLabel;
	private Button _deckPreviewButton;
	private Button _drawPilePreviewButton;
	private Button _discardPilePreviewButton;
	private Control _lastDeckPreviewEntry;
	private Label _enemyStatusLabel;
	private Control _battlefield;
	private HBoxContainer _enemyRow;
	private VBoxContainer _pileColumn;
	private Label _actionPointLabel;
	private Label _drawPileLabel;
	private Label _discardPileLabel;
	private Control _handRow;
	private EndTurnControl _endTurnControl;
	private VBoxContainer _pKeyCluster;
	private Button _pKeyButton;
	private Label _pKeyHintLabel;
	private Label _heartMarkLabel;
	private Label _restraintEchoLabel;
	private Label _whisperLabel;
	private Label _feedbackLabel;
	private PanelContainer _progressPanel;
	private Label _progressStatusLabel;
	private HFlowContainer _flowActionContainer;
	private Control _rewardSelectionOverlay;
	private PanelContainer _rewardWindow;
	private Label _rewardTitleLabel;
	private Label _rewardGoldLabel;
	private HBoxContainer _rewardCardRow;
	private Button _rewardSkipButton;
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
	private int _sceneAuthoredStaticTextureCount;
	private bool _usesGeneratedCardFrame;
	private bool _isHudPaused;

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
		if (_endTurnControl is not null)
		{
			_endTurnControl.EndTurnRequested -= RequestEndTurn;
		}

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
		if (_deckPreviewOverlay?.IsOpen == true || _isHudPaused)
		{
			return;
		}

		if (!_isDraggingCard)
		{
			return;
		}

		if (@event.IsActionPressed(InputActions.Cancel))
		{
			CancelCardDrag(LocalizationService.Text(LocalizationKeys.BattleDragCancelled));
			GetViewport().SetInputAsHandled();
			return;
		}

		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true })
		{
			CancelCardDrag(LocalizationService.Text(LocalizationKeys.BattleDragCancelled));
			GetViewport().SetInputAsHandled();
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

		if (@event.IsActionPressed(InputActions.Pause))
		{
			ToggleHudPause();
			GetViewport().SetInputAsHandled();
			return;
		}

		if (_isHudPaused)
		{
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

	public string ShieldStatusText => _shieldLabel?.Text ?? string.Empty;

	public string HeatStatusText => _heatStatusLabel?.Text ?? string.Empty;

	public string RunStatusText => _runStatusLabel?.Text ?? string.Empty;

	public string EnemyStatusText => _enemyStatusLabel?.Text ?? string.Empty;

	public string ActionStatusText => _actionPointLabel?.Text ?? string.Empty;

	public string PKeyHintText => _pKeyHintLabel?.Text ?? string.Empty;

	public string WhisperText => _whisperLabel?.Text ?? string.Empty;

	public string FeedbackText => _feedbackLabel?.Text ?? string.Empty;

	public int HandCardCount => _cardButtons.Count;

	public bool EnemyPanelUsesTemplateForSmokeTest =>
		_enemyPanels.Any(panel => panel is not null && panel.SceneFilePath == EnemyPanelScenePath);

	public bool EnemyPanelUsesPortraitLayoutForSmokeTest =>
		_enemyPanels.Count > 0
		&& _enemyPanels.All(panel =>
			panel is not null
			&& panel.GetNodeOrNull<TextureRect>("EnemyPresentation/EnemyArt") is { CustomMinimumSize.Y: >= 140f }
			&& panel.GetNodeOrNull<PanelContainer>("EnemyPresentation/InfoPlate") is not null
			&& panel.GetNodeOrNull<ProgressBar>("EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/HealthStack/EnemyHealthBar") is not null);

	public bool EnemyHealthBarMatchesSnapshotForSmokeTest =>
		_snapshot is not null
		&& _enemyPanels.Count == _snapshot.Enemies.Count
		&& _enemyPanels.Select((panel, index) => new
		{
			Bar = panel?.GetNodeOrNull<ProgressBar>("EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/HealthStack/EnemyHealthBar"),
			Enemy = _snapshot.Enemies[index],
		}).All(item => item.Bar is not null
			&& Mathf.IsEqualApprox((float)item.Bar.MaxValue, item.Enemy.MaxHealth)
			&& Mathf.IsEqualApprox((float)item.Bar.Value, item.Enemy.Health));

	public bool ThreeEnemyPortraitLayoutFitsNarrowViewportForSmokeTest
	{
		get
		{
			var panelSize = GetEnemyPanelSize(3);
			const float rowWidth = 640f - 24f;
			const float totalSeparation = 18f * 2f;
			return panelSize.X * 3f + totalSeparation <= rowWidth
				&& GetEnemyArtSize(3).Y >= 140f;
		}
	}

	public bool HandCardUsesTemplateForSmokeTest =>
		_cardButtons.Any(button => button is not null && button.SceneFilePath == HandCardButtonScenePath);

	public bool HeartMarkVisible => _heartMarkLabel?.Visible == true;

	public bool RestraintEchoVisible => _restraintEchoLabel?.Visible == true;

	public bool PKeyDangerVisible => _pKeyDangerLevel > 0;

	public bool PKeyControlsDetachedFromBottomActionRowForSmokeTest =>
		_pKeyButton is not null
		&& IsInstanceValid(_pKeyButton)
		&& !_pKeyButton.GetPath().ToString().Contains("BottomActionRow", StringComparison.Ordinal);

	public bool PKeyDockParentIsFreeControlForSmokeTest
	{
		get
		{
			if (_pKeyCluster is null || !IsInstanceValid(_pKeyCluster))
			{
				return false;
			}

			var dock = _pKeyCluster.GetParent();
			return dock is Control
				&& dock is not Container
				&& dock.GetParent() == this;
		}
	}

	public bool LowHealthEdgeVisible => _lowHealthEdge?.Visible == true;

	public bool HeatEdgeVisible => _heatEdge?.Visible == true;

	public bool MarkEdgeVisible => _markEdge?.Visible == true;

	public bool EchoEdgeVisible => _echoEdge?.Visible == true;

	public string ProgressStatusText => _progressStatusLabel?.Text ?? string.Empty;

	public string LastAudioRequestIdForSmokeTest => _lastAudioRequestId;

	public bool HandUsesFanLayoutForSmokeTest =>
		_handRow is not HBoxContainer && string.Equals(_handRow?.Name.ToString(), "HandFan", StringComparison.Ordinal);

	public bool EndTurnControlUsesIndependentSceneForSmokeTest =>
		_endTurnControl is not null
		&& IsInstanceValid(_endTurnControl)
		&& _endTurnControl.SceneFilePath == EndTurnControlScenePath;

	public bool EndTurnControlDetachedFromActionColumnForSmokeTest
	{
		get
		{
			if (_endTurnControl is null || !IsInstanceValid(_endTurnControl))
			{
				return false;
			}

			var parent = _endTurnControl.GetParent();
			return parent is not null
				&& parent is not Container
				&& string.Equals(parent.Name.ToString(), "EndTurnDock", StringComparison.Ordinal)
				&& !_endTurnControl.GetPath().ToString().Contains("BottomActionRow", StringComparison.Ordinal);
		}
	}

	public bool EndTurnDockParentIsFreeControlForSmokeTest
	{
		get
		{
			if (_endTurnControl is null || !IsInstanceValid(_endTurnControl))
			{
				return false;
			}

			var dock = _endTurnControl.GetParent();
			return dock is Control
				&& dock is not Container
				&& dock.GetParent() == this;
		}
	}

	public bool EndTurnControlInputButtonAvailableForSmokeTest =>
		_endTurnControl?.InputButtonAvailableForSmokeTest == true;

	public bool EndTurnControlReadyForSmokeTest =>
		_endTurnControl?.CurrentState == EndTurnControl.PresentationState.Ready
		&& _endTurnControl.InputEnabledForSmokeTest;

	public bool EndTurnControlDisabledForSmokeTest =>
		_endTurnControl?.CurrentState == EndTurnControl.PresentationState.Disabled
		&& _endTurnControl.InputDisabledForSmokeTest;

	public bool EndTurnControlFitsViewportForSmokeTest
	{
		get
		{
			if (_endTurnControl is null || !IsInstanceValid(_endTurnControl) || !_endTurnControl.Visible)
			{
				return false;
			}

			var rect = _endTurnControl.GetGlobalRect();
			var viewportSize = GetViewportRect().Size;
			return rect.Size.X > 0.0f
				&& rect.Size.Y > 0.0f
				&& rect.Position.X >= -1.0f
				&& rect.Position.Y >= -1.0f
				&& rect.Position.X + rect.Size.X <= viewportSize.X + 1.0f
				&& rect.Position.Y + rect.Size.Y <= viewportSize.Y + 1.0f;
		}
	}

	public bool EndTurnControlDoesNotOverlapPKeyForSmokeTest
	{
		get
		{
			if (_endTurnControl is null || !IsInstanceValid(_endTurnControl) || !_endTurnControl.Visible)
			{
				return false;
			}

			if (_pKeyButton is null || !IsInstanceValid(_pKeyButton) || !_pKeyButton.Visible)
			{
				return true;
			}

			return !_endTurnControl.GetGlobalRect().Intersects(_pKeyButton.GetGlobalRect());
		}
	}

	public bool EndTurnControlDoesNotOverlapHandForSmokeTest
	{
		get
		{
			if (_endTurnControl is null
				|| !IsInstanceValid(_endTurnControl)
				|| !_endTurnControl.Visible
				|| _cardButtons.Count == 0)
			{
				return false;
			}

			var controlRect = _endTurnControl.GetGlobalRect();
			return _cardButtons
				.Where(button => button is not null && IsInstanceValid(button) && button.Visible)
				.All(button => !controlRect.Intersects(button.GetGlobalRect()));
		}
	}

	public int HandFanRotatedCardCountForSmokeTest =>
		_cardButtons.Count(button => button is not null && IsInstanceValid(button) && Mathf.Abs(button.RotationDegrees) > 0.1f);

	public bool HandFanCardsCenteredForSmokeTest
	{
		get
		{
			if (_handRow is null || _cardButtons.Count == 0 || _handRow.Size.X <= 0.0f)
			{
				return false;
			}

			var validButtons = _cardButtons
				.Where(button => button is not null && IsInstanceValid(button))
				.ToList();
			if (validButtons.Count == 0)
			{
				return false;
			}

			var cardCenter = validButtons.Average(button => button.Position.X + HandCardSize.X * button.Scale.X / 2.0f);
			return Mathf.Abs(cardCenter - _handRow.Size.X / 2.0f) <= 4.0f;
		}
	}

	public bool HandHoverActiveForSmokeTest =>
		_hoveredCardButton is not null
		&& IsInstanceValid(_hoveredCardButton)
		&& _hoveredCardButton.ZIndex >= 100;

	public bool DragPreviewVisibleForSmokeTest => _dragPreview is not null && IsInstanceValid(_dragPreview);

	public bool DragPreviewUsesHandCardTemplateForSmokeTest =>
		_dragPreview is not null
		&& IsInstanceValid(_dragPreview)
		&& _dragPreview.SceneFilePath == HandCardButtonScenePath;

	public bool DragPreviewPlayableForSmokeTest =>
		_dragPreview is not null
		&& IsInstanceValid(_dragPreview)
		&& _dragPreview.Modulate == DragPreviewPlayableTint;

	public bool DragPreviewCannotPlayForSmokeTest =>
		_dragPreview is not null
		&& IsInstanceValid(_dragPreview)
		&& _dragPreview.Modulate == DragPreviewCancelTint;

	public bool DragPreviewLimitedForSmokeTest =>
		_dragPreview is not null
		&& IsInstanceValid(_dragPreview)
		&& _dragPreviewTargetPosition.DistanceTo(_dragStartPointerPosition - _dragPreview.Size * DragPreviewScale / 2.0f) <= UnaffordableDragRadius + 1.0f;

	public bool EnemyTargetHighlightedForSmokeTest =>
		_enemyPanels.Any(panel => panel is not null && IsInstanceValid(panel) && panel.Modulate != Colors.White);

	public int FlowActionCountForSmokeTest => _flowActionButtons.Count;

	public bool RewardSelectionVisibleForSmokeTest => _rewardSelectionOverlay?.Visible == true;

	public int RewardSelectionCardCountForSmokeTest => _rewardCardRow?.GetChildCount() ?? 0;

	public CombatSnapshot SnapshotForSmokeTest => _snapshot;

	public string ActiveBackgroundPathForSmokeTest => _activeBackgroundPath;

	public string ActivePKeyIconPathForSmokeTest => _activePKeyIconPath;

	public int SceneAuthoredStaticTextureCountForSmokeTest => _sceneAuthoredStaticTextureCount;

	public bool UsesGeneratedCardFrameForSmokeTest => _usesGeneratedCardFrame;

	public bool DeckPreviewOpenForSmokeTest => _deckPreviewOverlay?.IsOpen == true;

	public int DeckPreviewCardCountForSmokeTest => _deckPreviewOverlay?.VisibleCardCount ?? 0;

	public int DeckPreviewColumnCountForSmokeTest => _deckPreviewOverlay?.ColumnCount ?? 0;

	public string DeckPreviewPrimarySortForSmokeTest => _deckPreviewOverlay?.PrimarySortName ?? string.Empty;

	public string DeckPreviewFirstCardInstanceIdForSmokeTest => _deckPreviewOverlay?.FirstVisibleCardInstanceId ?? string.Empty;

	public bool DeckPreviewDetailOpenForSmokeTest => _deckPreviewOverlay?.DetailOpen == true;

	public string DeckPreviewDetailCardInstanceIdForSmokeTest => _deckPreviewOverlay?.DetailCardInstanceId ?? string.Empty;

	public string DeckPreviewDetailBodyForSmokeTest => _deckPreviewOverlay?.DetailBodyText ?? string.Empty;

	public bool DeckPreviewUpgradePreviewForSmokeTest => _deckPreviewOverlay?.ShowUpgradePreview == true;

	public bool DeckPreviewDetailPanelFitsViewportForSmokeTest =>
		_deckPreviewOverlay?.DetailPanelFitsViewportForSmokeTest == true;

	public string DeckPreviewContextForSmokeTest => _deckPreviewOverlay?.CurrentContextName ?? string.Empty;

	public bool DeckPreviewOverlayUsesSceneForSmokeTest =>
		_deckPreviewOverlay?.SceneFilePath == DeckPreviewOverlayScenePath;

	public bool DeckPreviewCardsUseHandCardTemplateForSmokeTest =>
		_deckPreviewOverlay?.VisibleCardsUseCardButtonTemplateForSmokeTest == true;

	public Vector2 DeckPreviewFirstCardSizeForSmokeTest =>
		_deckPreviewOverlay?.FirstVisibleCardSizeForSmokeTest ?? Vector2.Zero;

	public bool HudPausedForSmokeTest => _isHudPaused;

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
		if (!_flowActionButtons.TryGetValue(actionId, out var button))
		{
			return string.Empty;
		}

		return button.HasMeta("smoke_text")
			? button.GetMeta("smoke_text").AsString()
			: button.Text;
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

	public void OpenDrawPilePreviewForSmokeTest()
	{
		OpenDrawPilePreview();
	}

	public void OpenDiscardPilePreviewForSmokeTest()
	{
		OpenDiscardPilePreview();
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

	public void ToggleHudPauseForSmokeTest()
	{
		ToggleHudPause();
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

	public CombatSnapshot StartDefaultCombatWithNoActionPointsAndEnemyCardForSmokeTest()
	{
		for (var seed = 0; seed < 64; seed++)
		{
			StartDefaultCombatForSmokeTest(seed);
			var reservedEnemyCard = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy && item.Cost > 0);
			if (reservedEnemyCard is null)
			{
				continue;
			}

			while (_snapshot?.Player.ActionPoints > 0)
			{
				var spender = _snapshot.Hand.FirstOrDefault(item =>
					item.Cost > 0
					&& item.TargetType != CardTargetType.Enemy
					&& !string.Equals(item.InstanceId, reservedEnemyCard.InstanceId, StringComparison.Ordinal));
				if (spender is null)
				{
					break;
				}

				RequestPlayCard(spender, spender.TargetType == CardTargetType.Enemy ? GetFirstEnemyId() : string.Empty);
				if (_snapshot?.Outcome != CombatOutcome.InProgress || _snapshot.Phase != CombatPhase.PlayerTurn)
				{
					break;
				}
			}

			if (_snapshot?.Player.ActionPoints == 0
				&& _snapshot.Hand.Any(item => string.Equals(item.InstanceId, reservedEnemyCard.InstanceId, StringComparison.Ordinal)))
			{
				return _snapshot;
			}
		}

		throw new InvalidOperationException("Could not build a smoke state with 0 AP and an enemy-target card in hand.");
	}

	public void ApplySnapshot(CombatSnapshot snapshot)
	{
		_snapshot = snapshot;
		if (_playerStatusLabel is null)
		{
			return;
		}

		_playerStatusLabel.Text = LocalizationService.Format(
			LocalizationKeys.BattleHpStatus,
			snapshot.Player.Health,
			snapshot.Player.MaxHealth
		);
		_shieldLabel.Text = LocalizationService.Format(
			LocalizationKeys.BattleShieldStatus,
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
		_actionPointLabel.Text = LocalizationService.Format(
			LocalizationKeys.BattleActionPointStatus,
			snapshot.Player.ActionPoints,
			snapshot.Player.MaxActionPoints
		);
		_drawPilePreviewButton.Text = $"{LocalizationService.Text(LocalizationKeys.DeckPreviewContextDraw)} {snapshot.DrawPileCount}";
		_discardPilePreviewButton.Text = $"{LocalizationService.Text(LocalizationKeys.DeckPreviewContextDiscard)} {snapshot.DiscardPileCount}";
		RefreshEndTurnControlState(snapshot);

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

		if (result.Accepted)
		{
			SpawnCombatFloats(result.Events);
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

	public void PlayCardForSmokeTest(string cardId)
	{
		var card = _snapshot?.Hand.FirstOrDefault(item => string.Equals(item.CardId, cardId, StringComparison.Ordinal));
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

	public void HoverFirstCardForSmokeTest()
	{
		var card = _snapshot?.Hand.FirstOrDefault();
		if (card is null)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
			return;
		}

		var button = FindCardButton(card);
		ApplyHandCardHover(button, true);
	}

	public void DragFirstEnemyCardOverEnemyForSmokeTest()
	{
		var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy);
		if (card is null)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoEnemyCard));
			return;
		}

		var dropPosition = GetFirstEnemyDropPosition();
		BeginCardDrag(card, dropPosition);
		HandleCardPointerMove(dropPosition);
	}

	public void DragFirstEnemyCardTowardEnemyForSmokeTest()
	{
		var card = _snapshot?.Hand.FirstOrDefault(item => item.TargetType == CardTargetType.Enemy);
		if (card is null)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoEnemyCard));
			return;
		}

		var button = FindCardButton(card);
		var startPosition = button is not null && IsInstanceValid(button)
			? button.GetGlobalRect().Position + button.GetGlobalRect().Size / 2.0f
			: GetBattlefieldDropPosition();
		BeginCardDrag(card, startPosition);
		HandleCardPointerMove(GetFirstEnemyDropPosition());
	}

	public void ReleaseCurrentCardDragOnEnemyForSmokeTest()
	{
		HandleCardPointerRelease(GetFirstEnemyDropPosition());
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

	public void UpgradeFirstDeckCardForSmokeTest()
	{
		if (_runtime is null || _snapshot is null)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoRuntime));
			return;
		}

		var target = _snapshot.Progression.Deck.FirstOrDefault(card => !card.IsUpgraded);
		if (target is null)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackNoCard));
			return;
		}

		ApplyRuntimeResult(_runtime.DebugSetGold(100));
		if (!_snapshot.Progression.Shop.IsActive)
		{
			ApplyRuntimeResult(_runtime.BeginShopVisit());
		}

		ApplyRuntimeResult(_runtime.UpgradeDeckCardInShop(target.InstanceId));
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
		_sceneAuthoredStaticTextureCount = 0;

		_activeBackgroundPath = GetBackgroundResource("region.scorching_cavern");
		_backgroundTexture = GetRequiredNode<TextureRect>(BackgroundTexturePath);
		_lowHealthEdge = GetRequiredNode<ColorRect>(LowHealthEdgePath);
		_heatEdge = GetRequiredNode<ColorRect>(HeatEdgePath);
		_markEdge = GetRequiredNode<ColorRect>(MarkEdgePath);
		_echoEdge = GetRequiredNode<ColorRect>(EchoEdgePath);
		_pKeyTouchFlashOverlay = GetRequiredNode<TextureRect>(PKeyTouchFlashOverlayPathNode);
		_playerDamageFlashOverlay = GetRequiredNode<ColorRect>(PlayerDamageFlashOverlayPath);
		_rewardSelectionOverlay = GetRequiredNode<Control>(RewardSelectionOverlayPath);
		_rewardWindow = GetRequiredNode<PanelContainer>(RewardWindowPath);
		_rewardTitleLabel = GetRequiredNode<Label>(RewardTitleLabelPath);
		_rewardGoldLabel = GetRequiredNode<Label>(RewardGoldLabelPath);
		_rewardCardRow = GetRequiredNode<HBoxContainer>(RewardCardRowPath);
		_rewardSkipButton = GetRequiredNode<Button>(RewardSkipButtonPath);
		var vertical = GetRequiredNode<VBoxContainer>(BattleHudColumnsPath);
		var deckPreviewOverlayHost = GetRequiredNode<Control>(DeckPreviewOverlayHostPath);

		if (_backgroundTexture is null
			|| _lowHealthEdge is null
			|| _heatEdge is null
			|| _markEdge is null
			|| _echoEdge is null
			|| _pKeyTouchFlashOverlay is null
			|| _playerDamageFlashOverlay is null
			|| _rewardSelectionOverlay is null
			|| _rewardWindow is null
			|| _rewardTitleLabel is null
			|| _rewardGoldLabel is null
			|| _rewardCardRow is null
			|| _rewardSkipButton is null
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

		if (!ConfigureSceneAuthoredTexture(_pKeyTouchFlashOverlay, new Vector2(0, 0), TextureRect.StretchModeEnum.KeepAspectCovered))
		{
			return false;
		}

		_pKeyTouchFlashOverlay.Visible = false;
		_pKeyTouchFlashOverlay.Modulate = new Color(1f, 1f, 1f, 0f);

		_playerDamageFlashOverlay.Color = CreatePlayerDamageFlashColor(0f);
		_playerDamageFlashOverlay.MouseFilter = MouseFilterEnum.Ignore;
		_playerDamageFlashOverlay.Visible = false;

		BindRewardSelectionOverlay();

		vertical.AddThemeConstantOverride("separation", 10);

		if (!BindTopBar() || !BindBattlefield() || !BindBottomBar())
		{
			return false;
		}

		var deckPreviewScene = ResourceLoader.Load<PackedScene>(DeckPreviewOverlayScenePath);
		if (deckPreviewScene is null)
		{
			GD.PushError($"[BattleHud] Missing deck preview overlay scene: {DeckPreviewOverlayScenePath}");
			return false;
		}

		_deckPreviewOverlay = deckPreviewScene.Instantiate<DeckPreviewOverlay>();
		if (_deckPreviewOverlay is null)
		{
			GD.PushError($"[BattleHud] Deck preview overlay scene root must be {nameof(DeckPreviewOverlay)}.");
			return false;
		}

		_deckPreviewOverlay.CloseRequested += RestoreDeckPreviewEntryFocus;
		deckPreviewOverlayHost.AddChild(_deckPreviewOverlay);
		return true;
	}

	private void BindRewardSelectionOverlay()
	{
		_rewardSelectionOverlay.Visible = false;
		_rewardSelectionOverlay.MouseFilter = MouseFilterEnum.Stop;
		_rewardWindow.AddThemeStyleboxOverride("panel", CreateRewardWindowStyle());
		_rewardWindow.CustomMinimumSize = new Vector2(760, 430);
		_rewardTitleLabel.Text = LocalizationService.Text(LocalizationKeys.BattleRewardChooseCard);
		_rewardTitleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_rewardTitleLabel.VerticalAlignment = VerticalAlignment.Center;
		_rewardTitleLabel.AddThemeFontSizeOverride("font_size", 24);
		_rewardTitleLabel.AddThemeColorOverride("font_color", FrostText);
		_rewardGoldLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_rewardGoldLabel.VerticalAlignment = VerticalAlignment.Center;
		_rewardGoldLabel.AddThemeFontSizeOverride("font_size", 15);
		_rewardGoldLabel.AddThemeColorOverride("font_color", new Color(1f, 0.84f, 0.48f, 0.98f));
		_rewardCardRow.Alignment = BoxContainer.AlignmentMode.Center;
		_rewardCardRow.AddThemeConstantOverride("separation", 14);
		_rewardSkipButton.CustomMinimumSize = new Vector2(180, 36);
		_rewardSkipButton.FocusMode = FocusModeEnum.All;
		_rewardSkipButton.AddThemeFontSizeOverride("font_size", 14);
	}

	private bool BindTopBar()
	{
		var statsPanel = GetRequiredNode<PanelContainer>(TopResourceBarPath);
		var healthIcon = GetRequiredNode<TextureRect>(HealthBarIconPathNode);
		var shieldIcon = GetRequiredNode<TextureRect>(ShieldBarIconPathNode);
		var heatIcon = GetRequiredNode<TextureRect>(HeatBarIconPathNode);
		_playerStatusLabel = GetRequiredNode<Label>(PlayerStatusLabelPath);
		_shieldLabel = GetRequiredNode<Label>(ShieldStatusLabelPath);
		_heatStatusLabel = GetRequiredNode<Label>(HeatStatusLabelPath);
		_heatBar = GetRequiredNode<ProgressBar>(HeatBarPath);
		_runStatusLabel = GetRequiredNode<Label>(RunStatusLabelPath);
		_deckPreviewButton = GetRequiredNode<Button>(DeckPreviewButtonPath);

		if (statsPanel is null
			|| healthIcon is null
			|| shieldIcon is null
			|| heatIcon is null
			|| _playerStatusLabel is null
			|| _shieldLabel is null
			|| _heatStatusLabel is null
			|| _heatBar is null
			|| _runStatusLabel is null
			|| _deckPreviewButton is null)
		{
			return false;
		}

		statsPanel.AddThemeStyleboxOverride("panel", CreateModernPanelStyle());

		if (!ConfigureSceneAuthoredTexture(healthIcon, TopResourceBarIconSize, TextureRect.StretchModeEnum.Scale)
			|| !ConfigureSceneAuthoredTexture(shieldIcon, TopResourceBarIconSize, TextureRect.StretchModeEnum.Scale)
			|| !ConfigureSceneAuthoredTexture(heatIcon, TopResourceBarIconSize, TextureRect.StretchModeEnum.Scale))
		{
			return false;
		}

		var uiFont = GD.Load<Font>(SiYuanFontPath);
		ConfigureStatusLabel(_playerStatusLabel, LocalizationService.Format(LocalizationKeys.BattleHpStatus, "--", "--"), 120);
		ConfigureStatusLabel(_shieldLabel, LocalizationService.Format(LocalizationKeys.BattleShieldStatus, "--"), 120);
		ConfigureStatusLabel(_heatStatusLabel, LocalizationService.Format(LocalizationKeys.BattleHeatStatus, "--", "--"), 120);

		_heatBar.MinValue = 0;
		_heatBar.MaxValue = 100;
		_heatBar.Value = 0;
		_heatBar.CustomMinimumSize = new Vector2(80, 16);
		_heatBar.ShowPercentage = false;

		// 遭遇标题：居中纯文字，无边框
		_runStatusLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_runStatusLabel.VerticalAlignment = VerticalAlignment.Center;
		_runStatusLabel.AutowrapMode = TextServer.AutowrapMode.Off;
		_runStatusLabel.AddThemeFontSizeOverride("font_size", 17);
		_runStatusLabel.AddThemeColorOverride("font_color", new Color(0.92f, 0.88f, 0.8f, 0.9f));
		if (uiFont != null) _runStatusLabel.AddThemeFontOverride("font", uiFont);
		_runStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleRunStatus, "-", "--");

		_deckPreviewButton.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewOpen);
		_deckPreviewButton.CustomMinimumSize = new Vector2(104, 30);
		_deckPreviewButton.Pressed += OpenDeckPreview;
		return true;
	}

	private bool BindBattlefield()
	{
		var layer = GetRequiredNode<Control>(BattlefieldPath);
		_whisperLabel = GetRequiredNode<Label>(WhisperLabelPath);
		_enemyRow = GetRequiredNode<HBoxContainer>(EnemyRowPath);
		_enemyStatusLabel = GetRequiredNode<Label>(EnemyStatusLabelPath);
		_feedbackLabel = GetRequiredNode<Label>(FeedbackLabelPath);
		_progressPanel = GetRequiredNode<PanelContainer>(ProgressStatusPanelPath);
		_progressStatusLabel = GetRequiredNode<Label>(ProgressStatusLabelPath);
		_flowActionContainer = GetRequiredNode<HFlowContainer>(FlowActionContainerPath);

		if (layer is null
			|| _whisperLabel is null
			|| _enemyRow is null
			|| _enemyStatusLabel is null
			|| _feedbackLabel is null
			|| _progressPanel is null
			|| _progressStatusLabel is null
			|| _flowActionContainer is null)
		{
			return false;
		}

		layer.CustomMinimumSize = new Vector2(0, 132);
		layer.SizeFlagsVertical = SizeFlags.ExpandFill;
		_battlefield = layer;
		ClearEditorPreviewChildren(_enemyRow);

		_whisperLabel.Text = LocalizationService.Text(LocalizationKeys.BattleWhisperIdle);
		_whisperLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_whisperLabel.VerticalAlignment = VerticalAlignment.Center;
		_whisperLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_whisperLabel.AddThemeFontSizeOverride("font_size", 24);
		_whisperLabel.AddThemeConstantOverride("line_spacing", 6);
		var whisperBaseFont = GD.Load<Font>(SiYuanFontPath);
		if (whisperBaseFont != null)
		{
			var whisperFontVar = new FontVariation
			{
				BaseFont = whisperBaseFont,
				SpacingGlyph = 6,
			};
			_whisperLabel.AddThemeFontOverride("font", whisperFontVar);
		}
		_whisperLabel.AddThemeColorOverride("font_color", Colors.White);
		var shimmerShader = GD.Load<Shader>("res://ui/shaders/text_shimmer_wave.gdshader");
		if (shimmerShader != null)
		{
			_whisperLabel.Material = new ShaderMaterial { Shader = shimmerShader };
		}

		_enemyRow.Alignment = BoxContainer.AlignmentMode.Center;
		_enemyRow.AddThemeConstantOverride("separation", 18);

		_enemyStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleEnemyIntent, "--", "--");
		_enemyStatusLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_enemyStatusLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_enemyStatusLabel.AddThemeColorOverride("font_color", FrostText);

		_feedbackLabel.Text = LocalizationService.Text(LocalizationKeys.BattleFeedbackWaiting);
		_feedbackLabel.HorizontalAlignment = HorizontalAlignment.Left;
		_feedbackLabel.VerticalAlignment = VerticalAlignment.Bottom;
		_feedbackLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_feedbackLabel.AddThemeColorOverride("font_color", new Color(0.86f, 0.9f, 0.92f, 0.95f));

		_progressPanel.AddThemeStyleboxOverride("panel", CreateModernPanelStyle(6));
		_progressPanel.Visible = false;
		_progressStatusLabel.Text = LocalizationService.Text(LocalizationKeys.BattleProgressCombat);
		_progressStatusLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_progressStatusLabel.VerticalAlignment = VerticalAlignment.Center;
		_progressStatusLabel.AddThemeFontSizeOverride("font_size", 14);
		_progressStatusLabel.AddThemeColorOverride("font_color", FrostText);
		_flowActionContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_flowActionContainer.SizeFlagsVertical = SizeFlags.ExpandFill;
		_flowActionContainer.AddThemeConstantOverride("h_separation", 6);
		_flowActionContainer.AddThemeConstantOverride("v_separation", 5);
		return true;
	}

	private bool BindBottomBar()
	{
		var panel = GetRequiredNode<PanelContainer>(BottomActionBarPath);
		var actionPointIcon = GetRequiredNode<TextureRect>(ActionPointIconPathNode);
		_actionPointLabel = GetRequiredNode<Label>(ActionPointLabelPath);
		_drawPileLabel = GetRequiredNode<Label>(DrawPileLabelPath);
		_discardPileLabel = GetRequiredNode<Label>(DiscardPileLabelPath);
		_handRow = GetRequiredNode<Control>(HandRowPath);
		_endTurnControl = GetRequiredNode<EndTurnControl>(EndTurnControlPath);
		_pKeyCluster = GetRequiredNode<VBoxContainer>(PKeyClusterPath);
		_pKeyButton = GetRequiredNode<Button>(PKeyButtonPath);
		_pKeyHintLabel = GetRequiredNode<Label>(PKeyHintLabelPath);
		_heartMarkLabel = GetRequiredNode<Label>(HeartMarkLabelPath);
		_restraintEchoLabel = GetRequiredNode<Label>(RestraintEchoLabelPath);

		if (panel is null
			|| actionPointIcon is null
			|| _actionPointLabel is null
			|| _drawPileLabel is null
			|| _discardPileLabel is null
			|| _handRow is null
			|| _endTurnControl is null
			|| _pKeyCluster is null
			|| _pKeyButton is null
			|| _pKeyHintLabel is null
			|| _heartMarkLabel is null
			|| _restraintEchoLabel is null)
		{
			return false;
		}

		panel.AddThemeStyleboxOverride("panel", CreateTransparentPanelStyle());
		panel.CustomMinimumSize = new Vector2(0, 150);

		_pileColumn = _actionPointLabel.GetParent<VBoxContainer>();
		_pileColumn.CustomMinimumSize = new Vector2(112, 0);
		_pileColumn.AddThemeConstantOverride("separation", 8);

		if (!ConfigureSceneAuthoredTexture(actionPointIcon, new Vector2(34, 34), TextureRect.StretchModeEnum.KeepAspectCentered))
		{
			return false;
		}

		actionPointIcon.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;

		ConfigureStatusLabel(_actionPointLabel, LocalizationService.Format(LocalizationKeys.BattleActionPointStatus, "-", "-"), 104);
		_drawPileLabel.Visible = false;
		_discardPileLabel.Visible = false;
		_drawPilePreviewButton = CreatePilePreviewButton(
			"DrawPilePreviewButton",
			LocalizationService.Text(LocalizationKeys.DeckPreviewContextDraw),
			OpenDrawPilePreview
		);
		_discardPilePreviewButton = CreatePilePreviewButton(
			"DiscardPilePreviewButton",
			LocalizationService.Text(LocalizationKeys.DeckPreviewContextDiscard),
			OpenDiscardPilePreview
		);
		_pileColumn.AddChild(_drawPilePreviewButton);
		_pileColumn.AddChild(_discardPilePreviewButton);

		_handRow.CustomMinimumSize = HandFanMinimumSize;
		_handRow.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_handRow.SizeFlagsVertical = SizeFlags.ExpandFill;
		ClearEditorPreviewChildren(_handRow);
		_handRow.Resized += QueueHandFanLayout;

		_endTurnControl.SetLabel(LocalizationService.Text(LocalizationKeys.BattleEndTurn));
		_endTurnControl.SetVisualAssets(LoadTexture(GetUiResource(EndTurnFrameResourceId)));
		_endTurnControl.EndTurnRequested -= RequestEndTurn;
		_endTurnControl.EndTurnRequested += RequestEndTurn;

		_pKeyCluster.CustomMinimumSize = new Vector2(162, 116);
		_pKeyCluster.AddThemeConstantOverride("separation", 8);
		_pKeyButton.Text = "P";
		_pKeyButton.TooltipText = LocalizationService.Text(LocalizationKeys.BattlePKeyTooltip);
		_pKeyButton.CustomMinimumSize = new Vector2(76, 54);
		_pKeyButton.FocusMode = FocusModeEnum.None;
		_pKeyButton.MouseDefaultCursorShape = CursorShape.Help;
		_activePKeyIconPath = GetPKeyIconResource("safe");
		_pKeyButton.Icon = LoadTexture(_activePKeyIconPath);
		_pKeyButton.ExpandIcon = true;
		_pKeyButton.Pressed += HandlePKeyMousePressed;
		_pKeyButton.MouseEntered += () => SetFeedback(LocalizationService.Text(LocalizationKeys.BattleFeedbackPKeyMouse));

		_pKeyHintLabel.Text = LocalizationService.Text(LocalizationKeys.BattlePKeyHint);
		_pKeyHintLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_pKeyHintLabel.AddThemeFontSizeOverride("font_size", 14);
		ConfigureSmallStatusLabel(_heartMarkLabel, LocalizationService.Format(LocalizationKeys.BattleHeartMarkStatus, 0), HeartRed);
		ConfigureSmallStatusLabel(_restraintEchoLabel, LocalizationService.Format(LocalizationKeys.BattleRestraintEchoStatus, 0), EchoBlue);
		return true;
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
			var bossEnemy = snapshot.Enemies.FirstOrDefault(enemy => string.Equals(enemy.Id, EnemyIds.EarthcoreShadow, StringComparison.Ordinal));
			var bossStatusText = bossEnemy is null ? string.Empty : FormatEnemyStatusEffects(bossEnemy);
			var bossTexturePath = GetFinaleBossTexturePath(snapshot);
			AddEnemyPresentation(
				"FinaleBoss_EarthcoreShadow",
				bossTexturePath,
				"Earthcore Shadow",
				snapshot.Finale.BossHealth,
				snapshot.Finale.BossMaxHealth,
				$"Abilities {snapshot.Finale.BossAbilities.Count}",
				bossStatusText,
				1
			);
			_enemyStatusLabel.Text = LocalizationService.Format(
				LocalizationKeys.BattleFinaleBoss,
				snapshot.Finale.BossHealth,
				snapshot.Finale.BossMaxHealth,
				snapshot.Finale.BossAbilities.Count
			);
			return;
		}

		var visibleEnemies = snapshot.Enemies.Take(3).ToArray();
		foreach (var enemy in visibleEnemies)
		{
			var enemyName = LocalizeNameKey(enemy.NameKey);
			var statusText = FormatEnemyStatusEffects(enemy);
			AddEnemyPresentation(
				$"Enemy_{enemy.Id}",
				GetEnemyTexturePath(enemy, snapshot),
				enemyName,
				enemy.Health,
				enemy.MaxHealth,
				$"{FormatIntentId(enemy.IntentId)} {enemy.IntentDamage}",
				statusText,
				visibleEnemies.Length
			);
			var statusSummary = string.IsNullOrWhiteSpace(statusText) ? string.Empty : $" {statusText}";
			summaries.Add($"{enemyName} HP {enemy.Health}/{enemy.MaxHealth} Intent {FormatIntentId(enemy.IntentId)} {enemy.IntentDamage}{statusSummary}");
		}

		_enemyStatusLabel.Text = summaries.Count == 0 ? LocalizationService.Text(LocalizationKeys.BattleEnemyNone) : string.Join(" | ", summaries);
	}

	private void AddEnemyPresentation(
		string nodeName,
		string texturePath,
		string title,
		int health,
		int maxHealth,
		string intentText,
		string statusText = "",
		int visibleEnemyCount = 1)
	{
		var panel = InstantiateRequiredScene<PanelContainer>(EnemyPanelScenePath);
		panel.Name = nodeName;

		var sprite = GetRequiredChild<TextureRect>(panel, "EnemyPresentation/EnemyArt");
		var infoPlate = GetRequiredChild<PanelContainer>(panel, "EnemyPresentation/InfoPlate");
		var nameLabel = GetRequiredChild<Label>(panel, "EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/HeaderRow/EnemyName");
		var intentLabel = GetRequiredChild<Label>(panel, "EnemyPresentation/IntentPlate/EnemyIntent");
		var healthBar = GetRequiredChild<ProgressBar>(panel, "EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/HealthStack/EnemyHealthBar");
		var hpLabel = GetRequiredChild<Label>(panel, "EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/HealthStack/EnemyHp");
		var statusLabel = GetRequiredChild<Label>(panel, "EnemyPresentation/InfoPlate/InfoMargin/InfoColumn/EnemyStatus");
		ConfigureEnemyPanelLayout(panel, sprite, visibleEnemyCount);

		sprite.Texture = LoadTexture(texturePath);
		sprite.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		sprite.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;

		ConfigureCenteredLabel(nameLabel, title, visibleEnemyCount >= 3 ? 13 : 16);
		nameLabel.HorizontalAlignment = HorizontalAlignment.Left;
		nameLabel.AutowrapMode = TextServer.AutowrapMode.Off;
		nameLabel.ClipText = true;
		nameLabel.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		ConfigureCenteredLabel(intentLabel, intentText, visibleEnemyCount >= 3 ? 10 : 12);
		intentLabel.AutowrapMode = TextServer.AutowrapMode.Off;
		intentLabel.ClipText = true;
		healthBar.MinValue = 0;
		healthBar.MaxValue = Math.Max(1, maxHealth);
		healthBar.Value = Math.Clamp(health, 0, Math.Max(1, maxHealth));
		ConfigureCenteredLabel(hpLabel, $"HP {health}/{maxHealth}", visibleEnemyCount >= 3 ? 10 : 12);
		ConfigureCenteredLabel(statusLabel, statusText, visibleEnemyCount >= 3 ? 10 : 12);
		statusLabel.Visible = false;
		statusLabel.AddThemeColorOverride("font_color", EchoBlue);
		const float infoPlateHeight = 56f;
		infoPlate.CustomMinimumSize = new Vector2(0, infoPlateHeight);
		infoPlate.OffsetTop = -(infoPlateHeight + 4f);

		_enemyRow.AddChild(panel);
		_enemyPanels.Add(panel);
		_visibleEnemyTexturePaths.Add(texturePath);
	}

	private static void ConfigureEnemyPanelLayout(PanelContainer panel, TextureRect sprite, int visibleEnemyCount)
	{
		panel.CustomMinimumSize = GetEnemyPanelSize(visibleEnemyCount);
		sprite.CustomMinimumSize = GetEnemyArtSize(visibleEnemyCount);
	}

	private static Vector2 GetEnemyPanelSize(int visibleEnemyCount) => visibleEnemyCount switch
	{
		1 => new Vector2(360, 300),
		2 => new Vector2(255, 250),
		_ => new Vector2(190, 220),
	};

	private static Vector2 GetEnemyArtSize(int visibleEnemyCount) => visibleEnemyCount switch
	{
		1 => new Vector2(330, 210),
		2 => new Vector2(225, 160),
		_ => new Vector2(170, 140),
	};

	private void RefreshHand(CombatSnapshot snapshot)
	{
		ClearHandCardTweens();
		_hoveredCardButton = null;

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
			var button = InstantiateRequiredScene<Button>(HandCardButtonScenePath);
			button.Name = $"Card_{card.InstanceId}";
			button.CustomMinimumSize = HandCardSize;
			button.Size = HandCardSize;
			button.PivotOffset = HandCardSize / 2.0f;
			button.TooltipText = FormatCardTooltip(card);
			button.Disabled = _isHudPaused
				|| snapshot.Outcome != CombatOutcome.InProgress
				|| snapshot.Phase != CombatPhase.PlayerTurn;
			button.MouseDefaultCursorShape = CursorShape.PointingHand;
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

			ConfigureHandCardButton(button, card);

			_handRow.AddChild(button);
			_cardButtons.Add(button);
		}

		LayoutHandFan();
		QueueHandFanLayout();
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
			ApplyHandCardTransform(button, transform.Position, transform.Rotation, transform.Scale, transform.ZIndex, false);
		}
	}

	private void QueueHandFanLayout()
	{
		if (_handFanLayoutQueued)
		{
			return;
		}

		_handFanLayoutQueued = true;
		CallDeferred(nameof(ApplyQueuedHandFanLayout));
	}

	private void ApplyQueuedHandFanLayout()
	{
		_handFanLayoutQueued = false;
		if (!IsInsideTree())
		{
			return;
		}

		LayoutHandFan();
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
			if (_hoveredCardButton == button)
			{
				_hoveredCardButton = null;
			}

			var baseTransform = GetHandFanTransform(index, _cardButtons.Count);
			ApplyHandCardTransform(button, baseTransform.Position, baseTransform.Rotation, baseTransform.Scale, baseTransform.ZIndex, true);
			return;
		}

		if (_hoveredCardButton is not null && _hoveredCardButton != button && IsInstanceValid(_hoveredCardButton))
		{
			var previousIndex = _cardButtons.IndexOf(_hoveredCardButton);
			if (previousIndex >= 0)
			{
				var previousTransform = GetHandFanTransform(previousIndex, _cardButtons.Count);
				ApplyHandCardTransform(
					_hoveredCardButton,
					previousTransform.Position,
					previousTransform.Rotation,
					previousTransform.Scale,
					previousTransform.ZIndex,
					true
				);
			}
		}

		_hoveredCardButton = button;
		var transform = GetHandFanTransform(index, _cardButtons.Count);
		ApplyHandCardTransform(
			button,
			transform.Position + new Vector2(0.0f, -HandHoverLift * transform.Scale.Y),
			0.0f,
			transform.Scale * HandHoverScale,
			100 + index,
			true
		);
	}

	private void ClearHandCardHoverState(bool animate)
	{
		if (_hoveredCardButton is null || !IsInstanceValid(_hoveredCardButton))
		{
			_hoveredCardButton = null;
			return;
		}

		var index = _cardButtons.IndexOf(_hoveredCardButton);
		if (index >= 0)
		{
			var transform = GetHandFanTransform(index, _cardButtons.Count);
			ApplyHandCardTransform(
				_hoveredCardButton,
				transform.Position,
				transform.Rotation,
				transform.Scale,
				transform.ZIndex,
				animate
			);
		}

		_hoveredCardButton = null;
	}

	private void ApplyHandCardTransform(
		Button button,
		Vector2 position,
		float rotationDegrees,
		Vector2 scale,
		int zIndex,
		bool animate
	)
	{
		if (button is null || !IsInstanceValid(button))
		{
			return;
		}

		KillHandCardTween(button);
		button.PivotOffset = HandCardSize / 2.0f;
		button.Size = HandCardSize;
		button.ZIndex = zIndex;

		if (!animate)
		{
			button.Position = position;
			button.RotationDegrees = rotationDegrees;
			button.Scale = scale;
			return;
		}

		var duration = zIndex >= 100 ? HandHoverTweenDuration : HandReturnTweenDuration;
		var tween = button.CreateTween();
		tween.SetParallel();
		tween.TweenProperty(button, "position", position, duration).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
		tween.TweenProperty(button, "rotation_degrees", rotationDegrees, duration).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
		tween.TweenProperty(button, "scale", scale, duration).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
		tween.Finished += () => _handCardTweens.Remove(button);
		_handCardTweens[button] = tween;
	}

	private void KillHandCardTween(Button button)
	{
		if (button is null)
		{
			return;
		}

		if (_handCardTweens.TryGetValue(button, out var tween) && tween is not null && IsInstanceValid(tween))
		{
			tween.Kill();
		}

		_handCardTweens.Remove(button);
	}

	private void ClearHandCardTweens()
	{
		foreach (var tween in _handCardTweens.Values)
		{
			if (tween is not null && IsInstanceValid(tween))
			{
				tween.Kill();
			}
		}

		_handCardTweens.Clear();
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

		ClearHandCardHoverState(false);
		_draggedCardButton = FindCardButton(card);
		if (_draggedCardButton is not null && IsInstanceValid(_draggedCardButton))
		{
			KillHandCardTween(_draggedCardButton);
			_draggedCardButton.Visible = false;
		}

		_isDraggingCard = true;
		_suppressNextCardPress = true;
		_draggedCard = card;
		_dragStartPointerPosition = pointerPosition;
		_dragPreview = CreateCardDragPreview(card);
		AddChild(_dragPreview);
		_dragPreview.GlobalPosition = pointerPosition - _dragPreview.Size * DragPreviewScale / 2.0f;
		UpdateCardDragPreview(pointerPosition);
		if (IsDraggedCardAffordable())
		{
			SetFeedback(card.TargetType == CardTargetType.Enemy
				? LocalizationService.Text(LocalizationKeys.BattleDragEnemyRequired)
				: LocalizationService.Text(LocalizationKeys.BattleDragBattlefieldRequired));
		}
	}

	private Control CreateCardDragPreview(CardCombatSnapshot card)
	{
		var preview = InstantiateRequiredScene<Button>(HandCardButtonScenePath);
		preview.Name = "CardDragPreview";
		preview.CustomMinimumSize = HandCardSize;
		preview.Size = HandCardSize;
		preview.PivotOffset = HandCardSize / 2.0f;
		preview.Scale = DragPreviewScale;
		preview.MouseFilter = MouseFilterEnum.Ignore;
		preview.Modulate = DragPreviewNeutralTint;
		preview.ZIndex = 100;
		preview.FocusMode = FocusModeEnum.None;
		preview.Disabled = true;
		ConfigureHandCardButton(preview, card);
		return preview;
	}

	private void UpdateCardDragPreview(Vector2 pointerPosition)
	{
		if (_dragPreview is null)
		{
			return;
		}

		var effectivePointerPosition = GetEffectiveCardDragPointerPosition(pointerPosition);
		_dragPreviewTargetPosition = effectivePointerPosition - _dragPreview.Size * DragPreviewScale / 2.0f;
		var evaluation = EvaluateDraggedCardAt(effectivePointerPosition);
		_dragPreview.Modulate = evaluation.IsValidRelease && evaluation.IsAffordable
			? DragPreviewPlayableTint
			: DragPreviewCancelTint;
		UpdateEnemyTargetHighlight(evaluation.TargetId);
		SetFeedback(evaluation.Feedback);
	}

	private void FinishCardDrag(Vector2 pointerPosition)
	{
		var card = _draggedCard;
		var effectivePointerPosition = GetEffectiveCardDragPointerPosition(pointerPosition);
		var evaluation = EvaluateDraggedCardAt(effectivePointerPosition);
		ClearCardDragState();
		_suppressNextCardPress = true;

		if (card is null)
		{
			return;
		}

		if (!evaluation.IsValidRelease)
		{
			var cancelledText = LocalizationService.Text(LocalizationKeys.BattleDragCancelled);
			SetFeedback(string.Equals(evaluation.Feedback, cancelledText, StringComparison.Ordinal)
				? evaluation.Feedback
				: LocalizationService.Format(LocalizationKeys.BattleDragCancelledWithReason, evaluation.Feedback));
			PlayUiAudio(AudioManager.UiCancelId);
			return;
		}

		if (card.TargetType == CardTargetType.Enemy)
		{
			RequestPlayCard(card, evaluation.TargetId);
			return;
		}

		RequestPlayCard(card, string.Empty);
	}

	private DragDropEvaluation EvaluateDraggedCardAt(Vector2 pointerPosition)
	{
		if (_draggedCard is null)
		{
			return new DragDropEvaluation(false, false, string.Empty, LocalizationService.Text(LocalizationKeys.BattleDragCancelled));
		}

		var isAffordable = IsDraggedCardAffordable();
		if (!isAffordable)
		{
			return new DragDropEvaluation(false, false, string.Empty, LocalizationService.Text(LocalizationKeys.BattleDragNoActionPoints));
		}

		if (_draggedCard.TargetType == CardTargetType.Enemy)
		{
			if (TryGetEnemyTargetAt(pointerPosition, out var targetId))
			{
				var targetFeedback = isAffordable
					? LocalizationService.Text(LocalizationKeys.BattleDragReleaseEnemy)
					: LocalizationService.Text(LocalizationKeys.BattleDragNoActionPoints);
				return new DragDropEvaluation(true, isAffordable, targetId, targetFeedback);
			}

			var enemyFeedback = IsPointerOverHandCancelZone(pointerPosition)
				? LocalizationService.Text(LocalizationKeys.BattleDragReleaseCancel)
				: LocalizationService.Text(LocalizationKeys.BattleDragEnemyRequired);
			return new DragDropEvaluation(false, isAffordable, string.Empty, enemyFeedback);
		}

		if (IsPointerOverBattlefield(pointerPosition) && !IsPointerOverHandCancelZone(pointerPosition))
		{
			var battlefieldFeedback = isAffordable
				? LocalizationService.Text(LocalizationKeys.BattleDragReleaseBattlefield)
				: LocalizationService.Text(LocalizationKeys.BattleDragNoActionPoints);
			return new DragDropEvaluation(true, isAffordable, string.Empty, battlefieldFeedback);
		}

		var cancelFeedback = IsPointerOverHandCancelZone(pointerPosition)
			? LocalizationService.Text(LocalizationKeys.BattleDragReleaseCancel)
			: LocalizationService.Text(LocalizationKeys.BattleDragBattlefieldRequired);
		return new DragDropEvaluation(false, isAffordable, string.Empty, cancelFeedback);
	}

	private bool IsDraggedCardAffordable()
	{
		return _draggedCard is not null
			&& _snapshot is not null
			&& _snapshot.Player.ActionPoints >= _draggedCard.Cost;
	}

	private Vector2 GetEffectiveCardDragPointerPosition(Vector2 pointerPosition)
	{
		if (IsDraggedCardAffordable())
		{
			return pointerPosition;
		}

		var dragOffset = pointerPosition - _dragStartPointerPosition;
		if (dragOffset.Length() <= UnaffordableDragRadius)
		{
			return pointerPosition;
		}

		return _dragStartPointerPosition + dragOffset.Normalized() * UnaffordableDragRadius;
	}

	private bool TryGetEnemyTargetAt(Vector2 pointerPosition, out string targetId)
	{
		_dragHighlightedEnemyPanel = null;
		foreach (var panel in _enemyPanels)
		{
			if (panel is null || !IsInstanceValid(panel) || !panel.GetGlobalRect().HasPoint(pointerPosition))
			{
				continue;
			}

			_dragHighlightedEnemyPanel = panel;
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

	private bool IsPointerOverHandCancelZone(Vector2 pointerPosition)
	{
		if (_handRow is not null && IsInstanceValid(_handRow) && _handRow.GetGlobalRect().Grow(10.0f).HasPoint(pointerPosition))
		{
			return true;
		}

		var visibleRect = GetViewport().GetVisibleRect();
		return pointerPosition.Y > visibleRect.Size.Y * 0.92f;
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

	private void UpdateEnemyTargetHighlight(string highlightedTargetId)
	{
		foreach (var panel in _enemyPanels)
		{
			if (panel is null || !IsInstanceValid(panel))
			{
				continue;
			}

			var panelTargetId = GetEnemyTargetIdFromPanel(panel);
			var isHighlighted = !string.IsNullOrWhiteSpace(highlightedTargetId)
				&& (string.Equals(panelTargetId, highlightedTargetId, StringComparison.Ordinal)
					|| ReferenceEquals(panel, _dragHighlightedEnemyPanel));
			panel.Modulate = isHighlighted
				? new Color(1.0f, 0.88f, 0.72f, 1.0f)
				: Colors.White;
		}
	}

	private string GetEnemyTargetIdFromPanel(PanelContainer panel)
	{
		var name = panel.Name.ToString();
		return name.StartsWith("Enemy_", StringComparison.Ordinal)
			? name["Enemy_".Length..]
			: string.Empty;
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
		ClearHandCardHoverState(false);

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
		_dragHighlightedEnemyPanel = null;
		_isDraggingCard = false;
		UpdateEnemyTargetHighlight(string.Empty);
	}

	private void CancelCardDrag(string feedback)
	{
		if (!_isDraggingCard)
		{
			return;
		}

		ClearCardDragState();
		_suppressNextCardPress = true;
		SetFeedback(feedback);
		PlayUiAudio(AudioManager.UiCancelId);
	}

	private void ConfigureHandCardButton(Button button, CardCombatSnapshot card)
	{
		var frame = GetRequiredChild<TextureRect>(button, "CardFrame");
		frame.SetAnchorsPreset(LayoutPreset.FullRect);
		frame.SetOffsetsPreset(LayoutPreset.FullRect);
		frame.Texture = LoadTexture(GetCardFramePath(card.CardId));
		frame.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		frame.StretchMode = TextureRect.StretchModeEnum.Scale;
		frame.MouseFilter = MouseFilterEnum.Ignore;
		_usesGeneratedCardFrame = true;

		var contentMargin = GetRequiredChild<MarginContainer>(button, "CardContentMargin");
		contentMargin.MouseFilter = MouseFilterEnum.Ignore;
		contentMargin.SetAnchorsPreset(LayoutPreset.FullRect);
		contentMargin.SetOffsetsPreset(LayoutPreset.FullRect);
		contentMargin.AddThemeConstantOverride("margin_left", 7);
		contentMargin.AddThemeConstantOverride("margin_top", 8);
		contentMargin.AddThemeConstantOverride("margin_right", 7);
		contentMargin.AddThemeConstantOverride("margin_bottom", 8);

		var column = GetRequiredChild<Control>(button, "CardContentMargin/CardContent");
		column.MouseFilter = MouseFilterEnum.Ignore;
		var art = GetRequiredChild<TextureRect>(button, "CardContentMargin/CardContent/CardArt");
		var title = GetRequiredChild<Label>(button, "CardContentMargin/CardContent/CardTitle");
		var cost = GetRequiredChild<Label>(button, "CardContentMargin/CardContent/CardCost");
		var effectText = GetRequiredChild<Label>(button, "CardContentMargin/CardContent/CardEffectText");

		art.Texture = LoadCardTexture(card.CardId);
		art.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		art.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
		art.CustomMinimumSize = new Vector2(82, 74);
		art.MouseFilter = MouseFilterEnum.Ignore;
		ConfigureCenteredLabel(title, LocalizeNameKey(card.NameKey), 14);
		ConfigureCenteredLabel(cost, FormatHandCardCost(card.Cost), 17);
		ConfigureCardEffectLabel(effectText, FormatHandCardEffectText(card.DescriptionKey), 9);
	}

	private bool CanRequestCard()
	{
		return _snapshot is not null
			&& !_isHudPaused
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

		ClearFlowActionButtons();
		HideRewardSelection();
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
			ShowRewardSelection(snapshot);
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

	private void ToggleHudPause()
	{
		_isHudPaused = !_isHudPaused;
		ClearCardDragState();

		if (_snapshot is not null)
		{
			ApplySnapshot(_snapshot);
		}

		SetFeedback(LocalizationService.Text(_isHudPaused
			? LocalizationKeys.ToastPaused
			: LocalizationKeys.ToastResumed));
	}

	private void AddFlowAction(string actionId, string text, Action action, bool emphasized = false)
	{
		var button = new Button
		{
			Name = actionId,
			Text = text,
			CustomMinimumSize = emphasized ? new Vector2(186, 42) : new Vector2(112, 30),
			FocusMode = FocusModeEnum.All,
			Disabled = _isHudPaused,
		};
		button.AddThemeFontSizeOverride("font_size", emphasized ? 15 : 13);
		ApplyModernButton(button);
		button.PivotOffset = button.CustomMinimumSize / 2f;
		button.MouseEntered += () => StartInspectHover(button);
		button.MouseExited += () => StopInspectHover(button);
		button.Pressed += action;
		_flowActionContainer.AddChild(button);
		_flowActionButtons.Add(actionId, button);
		if (_progressPanel is not null) _progressPanel.Visible = true;
	}

	private void ClearFlowActionButtons()
	{
		foreach (var button in _flowActionButtons.Values)
		{
			if (button is null || !IsInstanceValid(button))
			{
				continue;
			}

			if (ReferenceEquals(button, _rewardSkipButton))
			{
				continue;
			}

			button.GetParent()?.RemoveChild(button);
			button.QueueFree();
		}

		_flowActionButtons.Clear();
		if (_progressPanel is not null) _progressPanel.Visible = false;
	}

	private void StartInspectHover(Button button)
	{
		var tween = CreateTween();
		tween.SetParallel();
		tween.TweenProperty(button, "scale", new Vector2(1.06f, 1.06f), 0.15f)
			.SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Back);
		tween.TweenProperty(button, "rotation", Mathf.DegToRad(-1.5f), 0.15f)
			.SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Sine);
		tween.TweenProperty(button, "modulate", new Color(1.15f, 1.15f, 1.2f, 1f), 0.15f)
			.SetEase(Tween.EaseType.Out);
	}

	private void StopInspectHover(Button button)
	{
		var tween = CreateTween();
		tween.SetParallel();
		tween.TweenProperty(button, "scale", Vector2.One, 0.2f)
			.SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Sine);
		tween.TweenProperty(button, "rotation", 0f, 0.2f)
			.SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Sine);
		tween.TweenProperty(button, "modulate", Colors.White, 0.2f)
			.SetEase(Tween.EaseType.Out);
	}

	private void ShowRewardSelection(CombatSnapshot snapshot)
	{
		_rewardSelectionOverlay.Visible = true;
		var rewardLayout = LayoutRewardSelectionWindow();
		_rewardTitleLabel.Text = LocalizationService.Text(LocalizationKeys.BattleRewardChooseCard);
		_rewardGoldLabel.Text = LocalizationService.Format(
			LocalizationKeys.BattleProgressReward,
			LocalizationService.Text(LocalizationKeys.BattleProgressRewardAvailable),
			snapshot.Progression.Reward.Candidates.Count,
			snapshot.Progression.Reward.GoldAmount
		);

		foreach (var candidate in snapshot.Progression.Reward.Candidates)
		{
			var capturedCandidate = candidate;
			var actionId = $"reward_{candidate.CandidateId}";
			var button = CreateRewardCardButton(
				actionId,
				candidate,
				() => ApplyRuntimeResult(_runFlowRuntime.ClaimCombatReward(capturedCandidate.CandidateId)),
				rewardLayout
			);
			_rewardCardRow.AddChild(button);
			_flowActionButtons.Add(actionId, button);
		}

		_rewardSkipButton.Text = LocalizationService.Text(LocalizationKeys.BattleFlowSkipReward);
		_rewardSkipButton.Disabled = _isHudPaused;
		if (!_rewardSkipButtonConnected)
		{
			_rewardSkipButton.Pressed += RequestSkipRewardFromOverlay;
			_rewardSkipButtonConnected = true;
		}

		_flowActionButtons.Add("skip_reward", _rewardSkipButton);
	}

	private RewardSelectionLayout LayoutRewardSelectionWindow()
	{
		var viewportSize = GetViewportRect().Size;
		var width = Mathf.Min(760f, Mathf.Max(560f, viewportSize.X - 24f));
		var height = Mathf.Min(430f, Mathf.Max(320f, viewportSize.Y - 24f));
		var compact = width < 700f || height < 390f;
		var separation = compact ? 8 : 14;
		var cardWidth = Mathf.Max(168f, (width - 76f - separation * 2f) / 3f);
		var cardHeight = compact ? Mathf.Max(190f, height - 142f) : Mathf.Max(256f, height - 164f);

		_rewardWindow.CustomMinimumSize = new Vector2(width, height);
		_rewardWindow.OffsetLeft = -width / 2f;
		_rewardWindow.OffsetTop = -height / 2f;
		_rewardWindow.OffsetRight = width / 2f;
		_rewardWindow.OffsetBottom = height / 2f;
		_rewardCardRow.AddThemeConstantOverride("separation", separation);
		_rewardTitleLabel.AddThemeFontSizeOverride("font_size", compact ? 20 : 24);
		_rewardGoldLabel.AddThemeFontSizeOverride("font_size", compact ? 13 : 15);

		return new RewardSelectionLayout(
			new Vector2(cardWidth, cardHeight),
			new Vector2(Mathf.Max(120f, cardWidth - 44f), compact ? 48f : 72f),
			compact ? 14 : 15,
			compact ? 11 : 12,
			compact ? 10 : 11,
			compact ? 10 : 12
		);
	}

	private void HideRewardSelection()
	{
		if (_rewardSelectionOverlay is not null)
		{
			_rewardSelectionOverlay.Visible = false;
		}

		if (_rewardSkipButton is not null && _rewardSkipButtonConnected)
		{
			_rewardSkipButton.Pressed -= RequestSkipRewardFromOverlay;
			_rewardSkipButtonConnected = false;
		}
	}

	private void RequestSkipRewardFromOverlay()
	{
		if (_runFlowRuntime is null)
		{
			return;
		}

		ApplyRuntimeResult(_runFlowRuntime.SkipCombatReward());
	}

	private Button CreateRewardCardButton(string actionId, RewardCandidateSnapshot candidate, Action action, RewardSelectionLayout layout)
	{
		var button = new Button
		{
			Name = actionId,
			TooltipText = string.Empty,
			CustomMinimumSize = layout.CardSize,
			FocusMode = FocusModeEnum.All,
			Disabled = _isHudPaused,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
		};
		button.SetMeta("smoke_text", FormatRewardCardText(candidate));
		button.AddThemeStyleboxOverride("normal", CreateRewardCardStyle(candidate.Kind, false));
		button.AddThemeStyleboxOverride("hover", CreateRewardCardStyle(candidate.Kind, true));
		button.AddThemeStyleboxOverride("pressed", CreateRewardCardStyle(candidate.Kind, true));
		button.Pressed += action;

		var margin = CreateMargin(10, 10, 10, 10);
		margin.MouseFilter = MouseFilterEnum.Ignore;
		margin.SetAnchorsPreset(LayoutPreset.FullRect);
		margin.SetOffsetsPreset(LayoutPreset.FullRect);

		var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
		column.AddThemeConstantOverride("separation", layout.DescriptionFontSize <= 10 ? 3 : 5);
		column.AddChild(CreateCenteredLabel(LocalizeNameKey(candidate.NameKey), layout.TitleFontSize));
		column.AddChild(CreateCenteredLabel(
			$"{LocalizationService.Format(LocalizationKeys.BattleCardCost, candidate.Cost)} · {FormatTarget(candidate.TargetType)}",
			layout.MetaFontSize
		));
		column.AddChild(new TextureRect
		{
			Texture = LoadCardTexture(candidate.CardId),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			CustomMinimumSize = layout.ArtSize,
			MouseFilter = MouseFilterEnum.Ignore,
		});
		column.AddChild(CreateCenteredLabel($"{FormatCardKind(candidate.Kind)} · {FormatArchetypes(candidate.Archetypes)}", layout.TagFontSize));

		var description = CreateCenteredLabel(LocalizeDescriptionKey(candidate.DescriptionKey), layout.DescriptionFontSize);
		description.SizeFlagsVertical = SizeFlags.ExpandFill;
		description.ClipText = true;
		description.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		column.AddChild(description);

		margin.AddChild(column);
		button.AddChild(margin);
		return button;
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

		if (_pKeyButton is not null)
		{
			_pKeyButton.Visible = showPKey;
		}

		if (_pKeyHintLabel is not null)
		{
			_pKeyHintLabel.Visible = showPKey;
		}

		if (_pKeyCluster is not null)
		{
			_pKeyCluster.Visible = showPKey
				|| _heartMarkLabel.Visible
				|| _restraintEchoLabel.Visible;
		}
	}

	private void RefreshEndTurnControlState(CombatSnapshot snapshot)
	{
		if (_endTurnControl is null)
		{
			return;
		}

		if (!ShouldShowCombatHand(snapshot))
		{
			_endTurnControl.SetPresentationState(EndTurnControl.PresentationState.Hidden);
			return;
		}

		var isReady = !_isHudPaused
			&& snapshot.Outcome == CombatOutcome.InProgress
			&& snapshot.Phase == CombatPhase.PlayerTurn;
		_endTurnControl.SetPresentationState(isReady
			? EndTurnControl.PresentationState.Ready
			: EndTurnControl.PresentationState.Disabled);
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
		if (_isHudPaused)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.ToastPaused));
			return;
		}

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
		if (_isHudPaused)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.ToastPaused));
			return;
		}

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
		if (_isHudPaused)
		{
			SetFeedback(LocalizationService.Text(LocalizationKeys.ToastPaused));
			return;
		}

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
		_playerStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleHpStatus, "--", "--");
		if (_shieldLabel is not null) _shieldLabel.Text = LocalizationService.Format(LocalizationKeys.BattleShieldStatus, "--");
		_heatStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleHeatStatus, "--", "--");
		_runStatusLabel.Text = LocalizationService.Format(LocalizationKeys.BattleRunStatus, "-", "--");
		_actionPointLabel.Text = LocalizationService.Format(LocalizationKeys.BattleActionPointStatus, "-", "-");
		_drawPilePreviewButton.Text = $"{LocalizationService.Text(LocalizationKeys.DeckPreviewContextDraw)} --";
		_discardPilePreviewButton.Text = $"{LocalizationService.Text(LocalizationKeys.DeckPreviewContextDiscard)} --";
		_endTurnControl?.SetPresentationState(EndTurnControl.PresentationState.Hidden, animate: false);
		if (_pKeyCluster is not null) _pKeyCluster.Visible = false;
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
		OpenDeckPreviewContext(
			DeckPreviewOverlay.DeckPreviewContext.Deck,
			_snapshot?.Progression.Deck ?? Array.Empty<DeckCardSnapshot>(),
			_deckPreviewButton
		);
	}

	private void OpenDrawPilePreview()
	{
		OpenDeckPreviewContext(
			DeckPreviewOverlay.DeckPreviewContext.DrawPile,
			_snapshot?.DrawPile ?? Array.Empty<DeckCardSnapshot>(),
			_drawPilePreviewButton
		);
	}

	private void OpenDiscardPilePreview()
	{
		OpenDeckPreviewContext(
			DeckPreviewOverlay.DeckPreviewContext.DiscardPile,
			_snapshot?.DiscardPile ?? Array.Empty<DeckCardSnapshot>(),
			_discardPilePreviewButton
		);
	}

	private void OpenDeckPreviewContext(
		DeckPreviewOverlay.DeckPreviewContext context,
		IReadOnlyList<DeckCardSnapshot> cards,
		Control entry
	)
	{
		ClearCardDragState();
		_lastDeckPreviewEntry = entry;
		_deckPreviewOverlay.Open(
			context,
			cards,
			_snapshot?.Progression.Gold ?? 0,
			_snapshot?.Heat ?? 0,
			_snapshot?.Run.CurrentLayer ?? 0
		);
	}

	private void RestoreDeckPreviewEntryFocus()
	{
		(_lastDeckPreviewEntry ?? _deckPreviewButton)?.CallDeferred(Control.MethodName.GrabFocus);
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

	private void SpawnCombatFloats(IReadOnlyList<CombatEvent> events)
	{
		// Enemy damage floats
		foreach (var evt in events)
		{
			if (evt.Type != CombatEventType.DamageDealt || evt.Amount <= 0)
				continue;
			var panel = FindEnemyPanel(evt.TargetId);
			if (panel is null)
				continue;
			var panelRect = panel.GetGlobalRect();
			SpawnFloatingLabel($"-{evt.Amount}", DamageFloatRed, panelRect.GetCenter() + new Vector2(60f, -120f));
		}

		// Player damage float
		var totalPlayerDamage = events
			.Where(e => e.Type == CombatEventType.PlayerDamaged && e.Amount > 0)
			.Sum(e => e.Amount);
		if (totalPlayerDamage > 0 && _playerStatusLabel is not null && IsInstanceValid(_playerStatusLabel))
		{
			SpawnFloatingLabel($"-{totalPlayerDamage}", DamageFloatRed, _playerStatusLabel.GetGlobalRect().GetCenter());
		}

		// Heat decrease float
		var totalHeatDrop = events
			.Where(e => e.Type == CombatEventType.HeatChanged && e.Amount < 0)
			.Sum(e => e.Amount);
		if (totalHeatDrop < 0 && _heatBar is not null && IsInstanceValid(_heatBar))
		{
			SpawnFloatingLabel(totalHeatDrop.ToString(), EchoBlue, _heatBar.GetGlobalRect().GetCenter(), fontSize: 18);
		}
	}

	private PanelContainer FindEnemyPanel(string enemyId)
	{
		// Search _enemyPanels (always fresh after RefreshEnemies) to avoid stale QueueFree'd nodes.
		var targetName = $"Enemy_{enemyId}";
		var panel = _enemyPanels.FirstOrDefault(p => p is not null && IsInstanceValid(p) && p.Name == targetName);
		if (panel is not null)
			return panel;
		// Finale boss fallback: boss panel is named differently but is the only entry.
		return _enemyPanels.Count > 0 && IsInstanceValid(_enemyPanels[0]) ? _enemyPanels[0] : null;
	}

	private void SpawnFloatingLabel(string text, Color color, Vector2 globalCenter, int fontSize = 22)
	{
		var floatingLabel = new FloatingLabel();
		AddChild(floatingLabel);
		floatingLabel.Init(text, color, fontSize);
		// Set GlobalPosition after AddChild so Godot resolves local coords correctly.
		// Offset by half the label size (80×36) to center the text on the target point.
		floatingLabel.GlobalPosition = globalCenter - new Vector2(40f, 18f);
		floatingLabel.StartAnimation();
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

	private static string FormatHandCardCost(int cost)
	{
		return cost.ToString(CultureInfo.InvariantCulture);
	}

	private static string FormatHandCardEffectText(string descriptionKey)
	{
		var description = LocalizeDescriptionKey(descriptionKey)
			.Replace("\r", " ", StringComparison.Ordinal)
			.Replace("\n", " ", StringComparison.Ordinal)
			.Trim();
		if (string.IsNullOrWhiteSpace(description) || string.Equals(description, "--", StringComparison.Ordinal))
		{
			return "--";
		}

		var lines = SplitEffectDescription(description);
		return lines.Count switch
		{
			0 => "--",
			1 => TrimCardEffectLine(lines[0]),
			_ => string.Join("\n", lines.Take(2).Select(TrimCardEffectLine)),
		};
	}

	private static string TrimCardEffectLine(string line)
	{
		const double maxDisplayUnits = 12.0;
		const string ellipsis = "…";

		var trimmed = line.Trim();
		var units = 0.0;
		var result = new List<char>();
		foreach (var character in trimmed)
		{
			var nextUnits = units + GetCardEffectDisplayUnits(character);
			if (nextUnits > maxDisplayUnits)
			{
				return string.Concat(result).TrimEnd('，', ',', '。', '.', ' ') + ellipsis;
			}

			result.Add(character);
			units = nextUnits;
		}

		return trimmed;
	}

	private static double GetCardEffectDisplayUnits(char character)
	{
		return character <= 0x007f ? 0.5 : 1.0;
	}

	private static List<string> SplitEffectDescription(string description)
	{
		var heatClauseIndex = description.IndexOf("，热值", StringComparison.Ordinal);
		if (heatClauseIndex > 0)
		{
			return new List<string>
			{
				EnsureChinesePeriod(description[..heatClauseIndex]),
				description[(heatClauseIndex + 1)..],
			};
		}

		var normalized = description
			.Replace("；", "。", StringComparison.Ordinal)
			.Replace("; ", "。", StringComparison.Ordinal)
			.Replace(";", "。", StringComparison.Ordinal);
		var lines = normalized
			.Split('。', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(EnsureChinesePeriod)
			.Where(line => !string.IsNullOrWhiteSpace(line))
			.ToList();
		if (lines.Count <= 1)
		{
			return lines;
		}

		return lines.Take(2).ToList();
	}

	private static string EnsureChinesePeriod(string text)
	{
		var trimmed = text.Trim();
		return trimmed.EndsWith("。", StringComparison.Ordinal)
			|| trimmed.EndsWith(".", StringComparison.Ordinal)
			|| trimmed.EndsWith("!", StringComparison.Ordinal)
			|| trimmed.EndsWith("?", StringComparison.Ordinal)
				? trimmed
				: $"{trimmed}。";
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
		var warning = isImplemented
			? string.Empty
			: $"\n{LocalizationService.Text(LocalizationKeys.BattleCardTooltipUnimplemented)}";

		if (compact)
		{
			return $"{name}\n{meta}\n{tags}\n{description}{warning}";
		}

		return $"{name}\n{meta}\n"
			+ $"{LocalizationService.Text(LocalizationKeys.BattleCardTooltipArchetypes)}: {tags}\n"
			+ $"{LocalizationService.Text(LocalizationKeys.BattleCardTooltipEffect)}: {description}{warning}";
	}

	private static string FormatCardKind(CardKind kind)
	{
		return kind switch
		{
			CardKind.Normal => LocalizationService.Text(LocalizationKeys.BattleCardKindNormal),
			CardKind.Dark => LocalizationService.Text(LocalizationKeys.BattleCardKindDark),
			CardKind.Echo => LocalizationService.Text(LocalizationKeys.BattleCardKindEcho),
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
			CardArchetype.Attack => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeAttack),
			CardArchetype.Block => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeBlock),
			CardArchetype.Cooling => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeCooling),
			CardArchetype.Freeze => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeFreeze),
			CardArchetype.Draw => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeDraw),
			CardArchetype.Economy => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeEconomy),
			CardArchetype.DarkDebt => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeDarkDebt),
			CardArchetype.RestraintEcho => LocalizationService.Text(LocalizationKeys.BattleCardArchetypeRestraintEcho),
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

	private static string FormatEnemyStatusEffects(EnemyCombatSnapshot enemy)
	{
		var statuses = new List<string>();
		if (enemy.FreezeStacks > 0)
		{
			statuses.Add(FormatEnemyStatusEffect(LocalizationKeys.BattleEnemyStatusFreeze, enemy.FreezeStacks));
		}

		if (enemy.FrozenTurnSkips > 0)
		{
			statuses.Add(FormatEnemyStatusEffect(LocalizationKeys.BattleEnemyStatusFrozen, enemy.FrozenTurnSkips));
		}

		return string.Join(" ", statuses);
	}

	private static string FormatEnemyStatusEffect(string labelKey, int count)
	{
		var label = LocalizationService.Text(labelKey);
		return $"{label} x{count}";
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
			throw new InvalidOperationException($"Combat art manifest not found: {CombatArtManifestPath}");
		}

		using var file = FileAccess.Open(CombatArtManifestPath, FileAccess.ModeFlags.Read);
		if (file is null)
		{
			throw new InvalidOperationException($"Could not open combat art manifest: {CombatArtManifestPath}");
		}

		if (!TryParseCombatArtManifest(file.GetAsText(), out var manifest))
		{
			throw new InvalidOperationException($"Invalid combat art manifest: {CombatArtManifestPath}");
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
		manifest = null;

		if (string.IsNullOrWhiteSpace(json))
		{
			return false;
		}

		try
		{
			using var document = JsonDocument.Parse(json);
			var root = document.RootElement;

			var backgrounds = ReadManifestCategory(root, "backgrounds");
			var enemies = ReadManifestCategory(root, "enemies");
			var cards = ReadManifestCategory(root, "cards");
			var pKeyIcons = ReadManifestCategory(root, "pKeyIcons");
			var overlays = ReadManifestCategory(root, "overlays");
			var ui = ReadManifestCategory(root, "ui");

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
		string propertyName
	)
	{
		if (!root.TryGetProperty(propertyName, out var category) || category.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidOperationException($"{propertyName} must be a resource map object.");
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

		if (resources.Count == 0)
		{
			throw new InvalidOperationException($"{propertyName} must contain at least one resource.");
		}

		return resources;
	}

	private string GetBackgroundResource(string id) => GetResource(_backgroundResources, id, "backgrounds");

	private string GetEnemyResource(string id) => GetResource(_enemyResources, id, "enemies");

	private string GetPKeyIconResource(string id) => GetResource(_pKeyIconResources, id, "pKeyIcons");

	private string GetOverlayResource(string id) => GetResource(_overlayResources, id, "overlays");

	private string GetUiResource(string id) => GetResource(_uiResources, id, "ui");

	private static string GetResource(IReadOnlyDictionary<string, string> resources, string id, string categoryName)
	{
		if (!string.IsNullOrWhiteSpace(id)
			&& resources.TryGetValue(id, out var path)
			&& !string.IsNullOrWhiteSpace(path))
		{
			return path;
		}

		throw new InvalidOperationException($"Missing combat art resource mapping: {categoryName}.{id}");
	}

	private Texture2D LoadCardTexture(string cardId)
	{
		return LoadTexture(GetResource(_cardResources, cardId, "cards"));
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
			return GetBackgroundResource(key);
		}

		if (snapshot.IsDeathPending)
		{
			return GetBackgroundResource("death_choice");
		}

		if (snapshot.Finale.Phase != FinalePhase.NotStarted || snapshot.Run.Region == RunRegion.HeartCore)
		{
			return GetBackgroundResource("region.heart_core");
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
				: GetBackgroundResource(key);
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
		return GetBackgroundResource(key);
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
			return GetEnemyResource(EnemyIds.HeatRockWorm);
		}

		if (string.Equals(enemy.Id, EnemyIds.CaveBat, StringComparison.Ordinal)
			|| ContainsIgnoreCase(enemy.Id, EnemyIds.CaveBat)
			|| ContainsIgnoreCase(enemy.NameKey, EnemyIds.CaveBat))
		{
			return GetEnemyResource(EnemyIds.CaveBat);
		}

		if (string.Equals(enemy.Id, EnemyIds.StoneGolem, StringComparison.Ordinal)
			|| ContainsIgnoreCase(enemy.Id, EnemyIds.StoneGolem)
			|| ContainsIgnoreCase(enemy.NameKey, EnemyIds.StoneGolem))
		{
			return GetEnemyResource(EnemyIds.StoneGolem);
		}

		if (string.Equals(enemy.Id, EnemyIds.AshPriest, StringComparison.Ordinal)
			|| ContainsIgnoreCase(enemy.Id, EnemyIds.AshPriest)
			|| ContainsIgnoreCase(enemy.NameKey, EnemyIds.AshPriest))
		{
			return GetEnemyResource(EnemyIds.AshPriest);
		}

		if (string.Equals(enemy.Id, EnemyIds.BlackIceGuard, StringComparison.Ordinal)
			|| ContainsIgnoreCase(enemy.Id, EnemyIds.BlackIceGuard)
			|| ContainsIgnoreCase(enemy.NameKey, EnemyIds.BlackIceGuard))
		{
			return GetEnemyResource(EnemyIds.BlackIceGuard);
		}

		return GetEnemyResource(enemy.Id);
	}

	private string GetFinaleBossTexturePath(CombatSnapshot snapshot)
	{
		var usePhase2 = snapshot.Finale.BossAbilities.Contains(FinaleBossAbility.SecondPhaseHeatRise)
			|| snapshot.Finale.BossHealth * 2 <= snapshot.Finale.BossMaxHealth;
		var key = usePhase2 ? "boss.earthcore_shadow_phase2" : "boss.earthcore_shadow";
		return GetEnemyResource(key);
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
		return GetPKeyIconResource(key);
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
			return GetUiResource("card_frame_dark");
		}

		return IsEchoCardId(cardId)
			? GetUiResource("card_frame_echo")
			: GetUiResource("card_frame_normal");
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

	private static void ClearEditorPreviewChildren(Node container)
	{
		foreach (var child in container.GetChildren())
		{
			if (child is not Node preview
				|| !preview.Name.ToString().StartsWith(EditorPreviewNodePrefix, StringComparison.Ordinal))
			{
				continue;
			}

			container.RemoveChild(preview);
			preview.QueueFree();
		}
	}

	private static PanelContainer CreatePanel(string name)
	{
		var panel = new PanelContainer { Name = name };
		panel.AddThemeStyleboxOverride("panel", CreatePanelStyle());
		return panel;
	}

	private static StyleBoxFlat CreateModernPanelStyle(int cornerRadius = 8)
	{
		var style = new StyleBoxFlat
		{
			BgColor = new Color(0.08f, 0.09f, 0.12f, 0.72f),
			BorderColor = new Color(1f, 1f, 1f, 0.12f),
		};
		style.SetBorderWidthAll(1);
		style.SetCornerRadiusAll(cornerRadius);
		return style;
	}

	private static void ApplyModernButton(Button button, int cornerRadius = 6)
	{
		button.AddThemeStyleboxOverride("normal", CreateModernButtonStyle(new Color(0.12f, 0.13f, 0.17f, 0.75f), cornerRadius));
		button.AddThemeStyleboxOverride("hover", CreateModernButtonStyle(new Color(0.18f, 0.20f, 0.26f, 0.82f), cornerRadius));
		button.AddThemeStyleboxOverride("pressed", CreateModernButtonStyle(new Color(0.06f, 0.07f, 0.10f, 0.85f), cornerRadius));
		button.AddThemeStyleboxOverride("disabled", CreateModernButtonStyle(new Color(0.10f, 0.10f, 0.13f, 0.5f), cornerRadius));
		button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
	}

	private static StyleBoxFlat CreateModernButtonStyle(Color bgColor, int cornerRadius)
	{
		var style = new StyleBoxFlat
		{
			BgColor = bgColor,
			BorderColor = new Color(1f, 1f, 1f, 0.1f),
		};
		style.SetBorderWidthAll(1);
		style.SetCornerRadiusAll(cornerRadius);
		return style;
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

	private static StyleBoxEmpty CreateTransparentPanelStyle()
	{
		return new StyleBoxEmpty();
	}

	private static StyleBoxFlat CreateRewardWindowStyle()
	{
		var style = new StyleBoxFlat
		{
			BgColor = new Color(0.055f, 0.06f, 0.067f, 0.96f),
			BorderColor = new Color(0.72f, 0.58f, 0.38f, 0.9f),
			ContentMarginLeft = 12,
			ContentMarginTop = 12,
			ContentMarginRight = 12,
			ContentMarginBottom = 12,
		};
		style.SetBorderWidthAll(2);
		style.SetCornerRadiusAll(6);
		return style;
	}

	private static StyleBoxFlat CreateRewardCardStyle(CardKind kind, bool highlighted)
	{
		var style = new StyleBoxFlat
		{
			BgColor = kind switch
			{
				CardKind.Dark => highlighted ? new Color(0.28f, 0.045f, 0.055f, 0.98f) : new Color(0.18f, 0.035f, 0.045f, 0.96f),
				CardKind.Echo => highlighted ? new Color(0.055f, 0.17f, 0.23f, 0.98f) : new Color(0.045f, 0.12f, 0.17f, 0.96f),
				_ => highlighted ? new Color(0.14f, 0.16f, 0.18f, 0.98f) : new Color(0.095f, 0.105f, 0.12f, 0.96f),
			},
			BorderColor = kind switch
			{
				CardKind.Dark => HeartRed,
				CardKind.Echo => EchoBlue,
				_ => highlighted ? new Color(0.88f, 0.76f, 0.52f, 1f) : StoneBorder,
			},
			ContentMarginLeft = 4,
			ContentMarginTop = 4,
			ContentMarginRight = 4,
			ContentMarginBottom = 4,
		};
		style.SetBorderWidthAll(highlighted ? 3 : 2);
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

	private bool ConfigureSceneAuthoredTexture(TextureRect icon, Vector2 size, TextureRect.StretchModeEnum stretchMode)
	{
		if (icon.Texture is null)
		{
			GD.PushError($"[BattleHud] Scene-authored TextureRect '{icon.GetPath()}' must have a texture assigned in battle_hud.tscn.");
			return false;
		}

		_sceneAuthoredStaticTextureCount++;
		icon.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		icon.StretchMode = stretchMode;
		if (size != Vector2.Zero)
		{
			icon.CustomMinimumSize = size;
		}

		icon.MouseFilter = MouseFilterEnum.Ignore;
		return true;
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

	private static void ConfigureStatusLabel(Label label, string text, float minimumWidth)
	{
		label.Text = text;
		label.CustomMinimumSize = new Vector2(minimumWidth, 0);
		label.VerticalAlignment = VerticalAlignment.Center;
		label.ClipText = true;
		label.AddThemeColorOverride("font_color", FrostText);
		label.AddThemeFontSizeOverride("font_size", 16);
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

	private static Button CreatePilePreviewButton(string name, string text, Action pressed)
	{
		var button = new Button
		{
			Name = name,
			Text = text,
			CustomMinimumSize = new Vector2(104, 28),
			FocusMode = FocusModeEnum.All,
		};
		button.Pressed += pressed;
		return button;
	}

	private static void ConfigureSmallStatusLabel(Label label, string text, Color color)
	{
		label.Text = text;
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.AddThemeFontSizeOverride("font_size", 14);
		label.AddThemeColorOverride("font_color", color);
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

	private static void ConfigureCenteredLabel(Label label, string text, int fontSize)
	{
		label.Text = text;
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.VerticalAlignment = VerticalAlignment.Center;
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.MouseFilter = MouseFilterEnum.Ignore;
		label.AddThemeFontSizeOverride("font_size", fontSize);
		label.AddThemeColorOverride("font_color", FrostText);
	}

	private static void ConfigureCardEffectLabel(Label label, string text, int fontSize)
	{
		ConfigureCenteredLabel(label, text, fontSize);
		label.AutowrapMode = TextServer.AutowrapMode.Off;
		label.ClipText = true;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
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

	private static T InstantiateRequiredScene<T>(string scenePath)
		where T : Node
	{
		var packedScene = ResourceLoader.Load<PackedScene>(scenePath);
		if (packedScene is null)
		{
			throw new InvalidOperationException($"Missing PackedScene: {scenePath}");
		}

		var node = packedScene.Instantiate<T>();
		if (node is null)
		{
			throw new InvalidOperationException($"PackedScene root has unexpected type. Path={scenePath}, Expected={typeof(T).Name}");
		}

		return node;
	}

	private static T GetRequiredChild<T>(Node parent, NodePath path)
		where T : class
	{
		var node = parent.GetNodeOrNull<T>(path);
		if (node is null)
		{
			throw new InvalidOperationException($"Missing required child {typeof(T).Name} at path '{path}' under '{parent.GetPath()}'.");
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
	);

	private sealed record RewardSelectionLayout(
		Vector2 CardSize,
		Vector2 ArtSize,
		int TitleFontSize,
		int MetaFontSize,
		int TagFontSize,
		int DescriptionFontSize
	);

	private sealed record DragDropEvaluation(
		bool IsValidRelease,
		bool IsAffordable,
		string TargetId,
		string Feedback
	);
}
