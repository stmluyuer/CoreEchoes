using System.Collections.Generic;
using System.Linq;
using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// 最小战斗验证场景控制器。
/// 挂在 combat_validation_scene 根 Control 上，只展示 CombatRuntime 快照并发送请求，不裁定战斗规则。
/// </summary>
public partial class CombatValidationController : Control
{
	private const int DefaultSeed = 12;
	private const float DragStartThreshold = 8.0f;
	private const float CompactLayoutWidth = 760.0f;
	private static readonly Vector2 DefaultCardViewSize = new(148, 184);
	private static readonly Vector2 CompactCardViewSize = new(112, 144);
	private static readonly Vector2 DefaultCardArtSize = new(104, 96);
	private static readonly Vector2 CompactCardArtSize = new(76, 64);
	private static readonly Vector2 DefaultStatusLabelSize = new(220, 48);
	private static readonly Vector2 CompactStatusLabelSize = new(156, 42);
	private const string DefaultThemePath = "res://ui/common/default_theme.tres";
	private const string BackgroundTexturePath = "res://assets/ui/placeholders/combat/battle_cave_background_placeholder.png";
	private const string PlayerTexturePath = "res://assets/ui/placeholders/combat/player_explorer_placeholder.png";
	private const string EnemyTexturePath = "res://assets/ui/placeholders/combat/enemy_heat_rock_worm_placeholder.png";
	private const string IceBladeCardArtPath = "res://assets/ui/placeholders/combat/card_ice_blade_placeholder.png";
	private const string IceShieldCardArtPath = "res://assets/ui/placeholders/combat/card_ice_shield_placeholder.png";
	private const string IceBreathCardArtPath = "res://assets/ui/placeholders/combat/card_ice_breath_placeholder.png";
	private const string WaterFlowCardArtPath = "res://assets/ui/placeholders/combat/card_water_wave_placeholder.png";

	private readonly CombatRuntime _runtime = new();
	private readonly List<PanelContainer> _actorPanels = new();
	private readonly List<TextureRect> _actorPortraits = new();
	private readonly Dictionary<string, string> _cardNames = new()
	{
		[CardIds.IceBlade] = "Ice Blade",
		[CardIds.IceShield] = "Ice Shield",
		[CardIds.IceBreath] = "Ice Breath",
		[CardIds.WaterFlow] = "Water Flow"
	};
	private readonly Dictionary<string, string> _cardArtPaths = new()
	{
		[CardIds.IceBlade] = IceBladeCardArtPath,
		[CardIds.IceShield] = IceShieldCardArtPath,
		[CardIds.IceBreath] = IceBreathCardArtPath,
		[CardIds.WaterFlow] = WaterFlowCardArtPath
	};

	private Label _titleLabel;
	private Label _phaseLabel;
	private Label _playerStatusLabel;
	private Label _enemyStatusLabel;
	private Label _heatStatusLabel;
	private Label _heatDangerLabel;
	private Label _deathStatusLabel;
	private Label _temptationStatusLabel;
	private Label _pKeyHintLabel;
	private Label _progressionStatusLabel;
	private Label _runStatusLabel;
	private Label _rewardStatusLabel;
	private Label _shopStatusLabel;
	private Label _finaleStatusLabel;
	private Label _deckStatusLabel;
	private Label _feedbackLabel;
	private GridContainer _heatGrid;
	private GridContainer _temptationGrid;
	private GridContainer _progressionGrid;
	private GridContainer _handGrid;
	private Button _endTurnButton;
	private Button _depthHeatButton;
	private Button _heatedEndTurnButton;
	private Button _confirmPKeyButton;
	private Button _cancelPKeyButton;
	private Button _revivePKeyButton;
	private Button _rejectDeathButton;
	private Button _beginShopButton;
	private Button _shopClearHeatButton;
	private Button _completeCombatButton;
	private Button _generateRewardButton;
	private Button _claimRewardButton;
	private Button _grantShopGoldButton;
	private Button _buyShopCardButton;
	private Button _upgradeDeckCardButton;
	private Button _removeDeckCardButton;
	private Button _shopDarkGiftButton;
	private Button _continueRunButton;
	private Button _startRunEncounterButton;
	private Button _completeRunEncounterButton;
	private Button _eventCarefulButton;
	private Button _eventTouchButton;
	private Button _finaleRouteButton;
	private Button _trialAdvanceButton;
	private Button _trialPKeyButton;
	private Button _leaveShopButton;
	private Button _eventRestraintButton;
	private Control _enemyTargetPanel;
	private MarginContainer _rootMargin;
	private VBoxContainer _rootColumn;
	private HBoxContainer _combatRow;
	private CombatSnapshot _snapshot;
	private IRuntimeDebugProvider _debugProvider;
	private bool _hasPendingDrag;
	private bool _isDraggingCard;
	private Vector2 _pendingDragStartPosition;
	private CardCombatSnapshot _pendingDragCard;
	private CardCombatSnapshot _draggedCard;
	private Control _dragPreview;

	/// <summary>
	/// 当前手牌按钮数量，供 Godot 冒烟验证读取。
	/// </summary>
	public int HandButtonCount => _handGrid?.GetChildCount() ?? 0;

	/// <summary>
	/// 当前手牌卡图数量，供 Godot 冒烟验证确认卡牌立绘已接入。
	/// </summary>
	public int HandCardArtCount => CountNamedDescendants(_handGrid, "CardArt");

	/// <summary>
	/// 玩家状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string PlayerStatusText => _playerStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 敌人状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string EnemyStatusText => _enemyStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 热值状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string HeatStatusText => _heatStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 热值危险提示文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string HeatDangerText => _heatDangerLabel?.Text ?? string.Empty;

	/// <summary>
	/// 死亡入口提示文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string DeathStatusText => _deathStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// P 键诱惑状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string TemptationStatusText => _temptationStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// P 键提示文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string PKeyHintText => _pKeyHintLabel?.Text ?? string.Empty;

	/// <summary>
	/// 本局成长状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string ProgressionStatusText => _progressionStatusLabel?.Text ?? string.Empty;

	public string RunStatusText => _runStatusLabel?.Text ?? string.Empty;

	public string FinaleStatusText => _finaleStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 奖励状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string RewardStatusText => _rewardStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 商店状态文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string ShopStatusText => _shopStatusLabel?.Text ?? string.Empty;

	/// <summary>
	/// 反馈文本，供 Godot 冒烟验证读取。
	/// </summary>
	public string FeedbackText => _feedbackLabel?.Text ?? string.Empty;

	/// <summary>
	/// 当前是否正在显示拖拽预览，供 Godot 冒烟验证读取。
	/// </summary>
	public bool DragPreviewVisible => _dragPreview is not null && IsInstanceValid(_dragPreview);

	public override void _Ready()
	{
		SetAnchorsPreset(LayoutPreset.FullRect);
		SetOffsetsPreset(LayoutPreset.FullRect);
		BuildLayout();
		StartCombat(DefaultSeed);
		RegisterDebugProvider();
	}

	public override void _ExitTree()
	{
		UnregisterDebugProvider();
	}

	public override void _Input(InputEvent @event)
	{
		if (!_hasPendingDrag && !_isDraggingCard)
		{
			return;
		}

		if (@event is InputEventMouseMotion mouseMotion)
		{
			HandlePointerMove(mouseMotion.Position);
			return;
		}

		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } mouseButton)
		{
			HandlePointerRelease(mouseButton.Position);
			return;
		}

		if (@event is InputEventScreenDrag screenDrag)
		{
			HandlePointerMove(screenDrag.Position);
			return;
		}

		if (@event is InputEventScreenTouch { Pressed: false } screenTouch)
		{
			HandlePointerRelease(screenTouch.Position);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed(InputActions.Temptation))
		{
			RequestPKeyTouch();
			GetViewport().SetInputAsHandled();
			return;
		}

		if (@event.IsActionPressed(InputActions.Confirm))
		{
			RequestPKeyConfirm();
			GetViewport().SetInputAsHandled();
			return;
		}

		if (@event.IsActionPressed(InputActions.Cancel))
		{
			RequestPKeyCancel();
			GetViewport().SetInputAsHandled();
		}
	}

	/// <summary>
	/// 重新开始一场固定种子战斗。
	/// 用于手动重置和自动冒烟验证。
	/// </summary>
	public void StartCombat(int seed)
	{
		ApplySnapshot(_runtime.StartDefaultCombat(seed));
		SetFeedback("Ready.");
	}

	/// <summary>
	/// 冒烟验证入口：打出第一张需要敌方目标的卡牌。
	/// </summary>
	public void PlayFirstCardForSmokeTest()
	{
		var card = _snapshot.Hand.First(item => item.TargetType == CardTargetType.Enemy);
		RequestPlayCard(card);
	}

	/// <summary>
	/// 冒烟验证入口：用非法目标打出一张卡牌，确认 Core 拒绝原因能显示。
	/// </summary>
	public void PlayFirstCardWithInvalidTargetForSmokeTest()
	{
		var card = _snapshot.Hand.First();
		ApplyRuntimeResult(_runtime.PlayCard(card.InstanceId, "missing_enemy"));
	}

	/// <summary>
	/// 冒烟验证入口：模拟把第一张敌方目标卡拖到敌人区域释放。
	/// </summary>
	public void DragFirstEnemyCardToEnemyForSmokeTest()
	{
		var card = _snapshot.Hand.First(item => item.TargetType == CardTargetType.Enemy);
		var dropPosition = GetEnemyDropPosition();
		BeginCardDrag(card, dropPosition);
		HandlePointerRelease(dropPosition);
	}

	/// <summary>
	/// 冒烟验证入口：模拟把第一张敌方目标卡拖到非目标区域释放。
	/// </summary>
	public void DragFirstEnemyCardToInvalidAreaForSmokeTest()
	{
		var card = _snapshot.Hand.First(item => item.TargetType == CardTargetType.Enemy);
		var dropPosition = new Vector2(4, 4);
		BeginCardDrag(card, dropPosition);
		HandlePointerRelease(dropPosition);
	}

	/// <summary>
	/// 冒烟验证入口：请求结束回合。
	/// </summary>
	public void EndTurnForSmokeTest()
	{
		RequestEndTurn();
	}

	/// <summary>
	/// 冒烟验证入口：请求一次层间升温。
	/// </summary>
	public void ApplyDepthHeatForSmokeTest()
	{
		RequestDepthHeat();
	}

	/// <summary>
	/// 冒烟验证入口：用 +4 区域热度结束回合。
	/// </summary>
	public void EndTurnWithHeatForSmokeTest()
	{
		RequestHeatedEndTurn();
	}

	/// <summary>
	/// 冒烟验证入口：触发一次 P 键请求。
	/// </summary>
	public void RequestPKeyForSmokeTest()
	{
		RequestPKeyTouch();
	}

	/// <summary>
	/// 冒烟验证入口：确认等待中的 P 键请求。
	/// </summary>
	public void ConfirmPKeyForSmokeTest()
	{
		RequestPKeyConfirm();
	}

	/// <summary>
	/// 冒烟验证入口：取消等待中的 P 键请求。
	/// </summary>
	public void CancelPKeyForSmokeTest()
	{
		RequestPKeyCancel();
	}

	/// <summary>
	/// 冒烟验证入口：死亡入口中用 P 键复活。
	/// </summary>
	public void ReviveWithPKeyForSmokeTest()
	{
		RequestPKeyRevive();
	}

	/// <summary>
	/// 冒烟验证入口：开始一次商店访问。
	/// </summary>
	public void BeginShopForSmokeTest()
	{
		RequestBeginShop();
	}

	/// <summary>
	/// 冒烟验证入口：商店中选择清空热值馈赠。
	/// </summary>
	public void ShopClearHeatGiftForSmokeTest()
	{
		RequestShopClearHeatGift();
	}

	/// <summary>
	/// 冒烟验证入口：离开商店。
	/// </summary>
	public void LeaveShopForSmokeTest()
	{
		RequestLeaveShop();
	}

	/// <summary>
	/// 冒烟验证入口：事件中拒绝地心帮助。
	/// </summary>
	public void EventRestraintForSmokeTest()
	{
		RequestEventRestraint();
	}

	public void CompleteCombatForRewardSmokeTest()
	{
		ApplyRuntimeResult(_runtime.CompleteCombatForValidation());
	}

	public void GenerateRewardForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.GenerateCombatReward(seed: 0));
	}

	public void ClaimFirstRewardForSmokeTest()
	{
		if (_snapshot.Progression.Reward.Candidates.Count == 0)
		{
			SetFeedback("No reward candidates.");
			return;
		}

		ApplyRuntimeResult(_runtime.ClaimCombatReward(_snapshot.Progression.Reward.Candidates[0].CandidateId));
	}

	public void GrantShopGoldForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.GainGoldForValidation(200));
	}

	public void BuyFirstShopCardForSmokeTest()
	{
		var item = _snapshot.Progression.Shop.Items.FirstOrDefault(shopItem => !shopItem.IsPurchased);
		if (item is null)
		{
			SetFeedback("No shop card to buy.");
			return;
		}

		ApplyRuntimeResult(_runtime.PurchaseShopCard(item.ItemId));
	}

	public void UpgradeFirstDeckCardForSmokeTest()
	{
		var card = _snapshot.Progression.Deck.FirstOrDefault(deckCard => !deckCard.IsUpgraded);
		if (card is null)
		{
			SetFeedback("No deck card to upgrade.");
			return;
		}

		ApplyRuntimeResult(_runtime.UpgradeDeckCardInShop(card.InstanceId));
	}

	public void RemoveSecondDeckCardForSmokeTest()
	{
		var card = _snapshot.Progression.Deck.Skip(1).FirstOrDefault();
		if (card is null)
		{
			SetFeedback("No deck card to remove.");
			return;
		}

		ApplyRuntimeResult(_runtime.RemoveDeckCardInShop(card.InstanceId));
	}

	public void ShopDarkGiftForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.TouchPKeyInShop(ShopPKeyGift.DarkCard));
	}

	public void CompleteRunEncounterForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.CompleteCurrentRunEncounterForValidation());
	}

	public void ContinueRunForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.ContinueRun());
	}

	public void StartRunEncounterForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.StartCurrentRunEncounter(seed: DefaultSeed));
	}

	public void SelectCarefulEventForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.SelectRunEventOption(RunEventOptionId.CarefulOpen));
	}

	public void SelectTouchEventForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.SelectRunEventOption(RunEventOptionId.TouchIt));
	}

	public void DecideFinaleRouteForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.EnterFinale());
	}

	public void AdvanceTrialForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.AdvanceTrialRound());
	}

	public void TrialPKeyForSmokeTest()
	{
		ApplyRuntimeResult(_runtime.TouchPKeyInTrial());
	}

	/// <summary>
	/// 冒烟验证入口：重新开始到一手包含冰之呼吸的固定战斗。
	/// </summary>
	public void StartCombatWithIceBreathForSmokeTest()
	{
		StartCombatWithCardForSmokeTest(CardIds.IceBreath);
	}

	/// <summary>
	/// 冒烟验证入口：打出第一张冰之呼吸。
	/// </summary>
	public void PlayFirstIceBreathForSmokeTest()
	{
		var card = _snapshot.Hand.First(item => item.CardId == CardIds.IceBreath);
		RequestPlayCard(card);
	}

	/// <summary>
	/// 冒烟验证入口：窗口尺寸变化后刷新响应式布局。
	/// </summary>
	public void RefreshResponsiveLayoutForSmokeTest()
	{
		RefreshResponsiveColumns();
	}

	private void BuildLayout()
	{
		Theme = ResourceLoader.Load<Theme>(DefaultThemePath);
		MouseFilter = MouseFilterEnum.Stop;

		AddBackground();

		_rootMargin = new MarginContainer();
		FillRect(_rootMargin);
		SetMargins(_rootMargin, 20, 18, 20, 18);
		AddChild(_rootMargin);

		var scroll = new ScrollContainer
		{
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		_rootMargin.AddChild(scroll);

		_rootColumn = new VBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		_rootColumn.AddThemeConstantOverride("separation", 12);
		scroll.AddChild(_rootColumn);

		BuildHeader(_rootColumn);
		BuildHeatPanel(_rootColumn);
		BuildTemptationPanel(_rootColumn);
		BuildProgressionPanel(_rootColumn);
		BuildCombatRows(_rootColumn);
		BuildHandPanel(_rootColumn);
		BuildFeedback(_rootColumn);

		Resized += RefreshResponsiveColumns;
		RefreshResponsiveColumns();
	}

	private void AddBackground()
	{
		var background = new TextureRect
		{
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
			Texture = ResourceLoader.Load<Texture2D>(BackgroundTexturePath),
			Modulate = new Color(0.42f, 0.46f, 0.54f, 1.0f)
		};
		FillRect(background);
		AddChild(background);

		var shade = new ColorRect
		{
			Color = new Color(0.02f, 0.025f, 0.03f, 0.5f)
		};
		FillRect(shade);
		AddChild(shade);
	}

	private void BuildHeader(VBoxContainer root)
	{
		var header = new HBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		header.AddThemeConstantOverride("separation", 12);
		root.AddChild(header);

		_titleLabel = new Label
		{
			Text = "地心回响 - Combat Core",
			ThemeTypeVariation = "TitleLabel",
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			ClipText = true
		};
		header.AddChild(_titleLabel);

		_phaseLabel = new Label
		{
			CustomMinimumSize = new Vector2(210, 0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center,
			ClipText = true
		};
		header.AddChild(_phaseLabel);

		_endTurnButton = new Button
		{
			CustomMinimumSize = new Vector2(130, 40),
			Text = "End Turn"
		};
		_endTurnButton.Pressed += RequestEndTurn;
		header.AddChild(_endTurnButton);
	}

	private void BuildHeatPanel(VBoxContainer root)
	{
		var heatPanel = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		root.AddChild(heatPanel);

		var margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 12);
		margin.AddThemeConstantOverride("margin_top", 10);
		margin.AddThemeConstantOverride("margin_right", 12);
		margin.AddThemeConstantOverride("margin_bottom", 10);
		heatPanel.AddChild(margin);

		_heatGrid = new GridContainer
		{
			Columns = 5,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		_heatGrid.AddThemeConstantOverride("h_separation", 10);
		_heatGrid.AddThemeConstantOverride("v_separation", 8);
		margin.AddChild(_heatGrid);

		_heatStatusLabel = CreateHeatLabel();
		_heatDangerLabel = CreateHeatLabel();
		_deathStatusLabel = CreateHeatLabel();
		_heatGrid.AddChild(_heatStatusLabel);
		_heatGrid.AddChild(_heatDangerLabel);
		_heatGrid.AddChild(_deathStatusLabel);

		_depthHeatButton = new Button
		{
			CustomMinimumSize = new Vector2(142, 36),
			Text = "+8 Depth Heat"
		};
		_depthHeatButton.Pressed += RequestDepthHeat;
		_heatGrid.AddChild(_depthHeatButton);

		_heatedEndTurnButton = new Button
		{
			CustomMinimumSize = new Vector2(142, 36),
			Text = "End +4 Heat"
		};
		_heatedEndTurnButton.Pressed += RequestHeatedEndTurn;
		_heatGrid.AddChild(_heatedEndTurnButton);
	}

	private static Label CreateHeatLabel()
	{
		return new Label
		{
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			CustomMinimumSize = DefaultStatusLabelSize,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	private void BuildTemptationPanel(VBoxContainer root)
	{
		var panel = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		root.AddChild(panel);

		var margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 12);
		margin.AddThemeConstantOverride("margin_top", 10);
		margin.AddThemeConstantOverride("margin_right", 12);
		margin.AddThemeConstantOverride("margin_bottom", 10);
		panel.AddChild(margin);

		_temptationGrid = new GridContainer
		{
			Columns = 6,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		_temptationGrid.AddThemeConstantOverride("h_separation", 8);
		_temptationGrid.AddThemeConstantOverride("v_separation", 8);
		margin.AddChild(_temptationGrid);

		_temptationStatusLabel = CreateHeatLabel();
		_pKeyHintLabel = CreateHeatLabel();
		_temptationGrid.AddChild(_temptationStatusLabel);
		_temptationGrid.AddChild(_pKeyHintLabel);

		_confirmPKeyButton = CreateTemptationButton("Confirm", RequestPKeyConfirm);
		_cancelPKeyButton = CreateTemptationButton("Cancel", RequestPKeyCancel);
		_revivePKeyButton = CreateTemptationButton("Revive", RequestPKeyRevive);
		_rejectDeathButton = CreateTemptationButton("Reject", RequestRejectDeath);
		_beginShopButton = CreateTemptationButton("Shop", RequestBeginShop);
		_shopClearHeatButton = CreateTemptationButton("Shop Clear", RequestShopClearHeatGift);
		_leaveShopButton = CreateTemptationButton("Leave Shop", RequestLeaveShop);
		_eventRestraintButton = CreateTemptationButton("Event Refuse", RequestEventRestraint);

		_temptationGrid.AddChild(_confirmPKeyButton);
		_temptationGrid.AddChild(_cancelPKeyButton);
		_temptationGrid.AddChild(_revivePKeyButton);
		_temptationGrid.AddChild(_rejectDeathButton);
		_temptationGrid.AddChild(_beginShopButton);
		_temptationGrid.AddChild(_shopClearHeatButton);
		_temptationGrid.AddChild(_leaveShopButton);
		_temptationGrid.AddChild(_eventRestraintButton);
	}

	private void BuildProgressionPanel(VBoxContainer root)
	{
		var panel = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		root.AddChild(panel);

		var margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 12);
		margin.AddThemeConstantOverride("margin_top", 10);
		margin.AddThemeConstantOverride("margin_right", 12);
		margin.AddThemeConstantOverride("margin_bottom", 10);
		panel.AddChild(margin);

		_progressionGrid = new GridContainer
		{
			Columns = 6,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		_progressionGrid.AddThemeConstantOverride("h_separation", 8);
		_progressionGrid.AddThemeConstantOverride("v_separation", 8);
		margin.AddChild(_progressionGrid);

		_progressionStatusLabel = CreateHeatLabel();
		_runStatusLabel = CreateHeatLabel();
		_rewardStatusLabel = CreateHeatLabel();
		_shopStatusLabel = CreateHeatLabel();
		_finaleStatusLabel = CreateHeatLabel();
		_progressionGrid.AddChild(_progressionStatusLabel);
		_progressionGrid.AddChild(_runStatusLabel);
		_progressionGrid.AddChild(_rewardStatusLabel);
		_progressionGrid.AddChild(_shopStatusLabel);
		_progressionGrid.AddChild(_finaleStatusLabel);

		_completeCombatButton = CreateTemptationButton("Win", () => ApplyRuntimeResult(_runtime.CompleteCombatForValidation()));
		_generateRewardButton = CreateTemptationButton("Reward", () => ApplyRuntimeResult(_runtime.GenerateCombatReward(seed: 0)));
		_claimRewardButton = CreateTemptationButton("Claim", ClaimFirstRewardForSmokeTest);
		_grantShopGoldButton = CreateTemptationButton("+Gold", GrantShopGoldForSmokeTest);
		_buyShopCardButton = CreateTemptationButton("Buy", BuyFirstShopCardForSmokeTest);
		_upgradeDeckCardButton = CreateTemptationButton("Upgrade", UpgradeFirstDeckCardForSmokeTest);
		_removeDeckCardButton = CreateTemptationButton("Remove", RemoveSecondDeckCardForSmokeTest);
		_shopDarkGiftButton = CreateTemptationButton("P Dark", ShopDarkGiftForSmokeTest);
		_completeRunEncounterButton = CreateTemptationButton("Run Done", CompleteRunEncounterForSmokeTest);
		_continueRunButton = CreateTemptationButton("Dive", ContinueRunForSmokeTest);
		_startRunEncounterButton = CreateTemptationButton("Start Node", StartRunEncounterForSmokeTest);
		_eventCarefulButton = CreateTemptationButton("Event Safe", SelectCarefulEventForSmokeTest);
		_eventTouchButton = CreateTemptationButton("Event P", SelectTouchEventForSmokeTest);
		_finaleRouteButton = CreateTemptationButton("Finale", DecideFinaleRouteForSmokeTest);
		_trialAdvanceButton = CreateTemptationButton("Trial +1", AdvanceTrialForSmokeTest);
		_trialPKeyButton = CreateTemptationButton("Trial P", TrialPKeyForSmokeTest);

		_progressionGrid.AddChild(_completeCombatButton);
		_progressionGrid.AddChild(_generateRewardButton);
		_progressionGrid.AddChild(_claimRewardButton);
		_progressionGrid.AddChild(_grantShopGoldButton);
		_progressionGrid.AddChild(_buyShopCardButton);
		_progressionGrid.AddChild(_upgradeDeckCardButton);
		_progressionGrid.AddChild(_removeDeckCardButton);
		_progressionGrid.AddChild(_shopDarkGiftButton);
		_progressionGrid.AddChild(_completeRunEncounterButton);
		_progressionGrid.AddChild(_continueRunButton);
		_progressionGrid.AddChild(_startRunEncounterButton);
		_progressionGrid.AddChild(_eventCarefulButton);
		_progressionGrid.AddChild(_eventTouchButton);
		_progressionGrid.AddChild(_finaleRouteButton);
		_progressionGrid.AddChild(_trialAdvanceButton);
		_progressionGrid.AddChild(_trialPKeyButton);
	}

	private static Button CreateTemptationButton(string text, System.Action action)
	{
		var button = new Button
		{
			CustomMinimumSize = new Vector2(118, 36),
			Text = text
		};
		button.Pressed += action;
		return button;
	}

	private void BuildCombatRows(VBoxContainer root)
	{
		_combatRow = new HBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		_combatRow.AddThemeConstantOverride("separation", 12);
		root.AddChild(_combatRow);

		_combatRow.AddChild(CreateActorPanel(
			"Explorer",
			PlayerTexturePath,
			out _playerStatusLabel
		));
		_enemyTargetPanel = CreateActorPanel(
			"Heat Rock Worm",
			EnemyTexturePath,
			out _enemyStatusLabel
		);
		_enemyTargetPanel.Name = "EnemyTarget";
		_combatRow.AddChild(_enemyTargetPanel);
	}

	private Control CreateActorPanel(string title, string texturePath, out Label statusLabel)
	{
		var panel = new PanelContainer
		{
			CustomMinimumSize = new Vector2(260, 150),
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			MouseFilter = MouseFilterEnum.Stop
		};
		_actorPanels.Add(panel);

		var margin = new MarginContainer();
		SetMargins(margin, 12, 10, 12, 10);
		panel.AddChild(margin);

		var row = new HBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		row.AddThemeConstantOverride("separation", 12);
		margin.AddChild(row);

		var portrait = new TextureRect
		{
			CustomMinimumSize = new Vector2(96, 96),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			Texture = ResourceLoader.Load<Texture2D>(texturePath)
		};
		_actorPortraits.Add(portrait);
		row.AddChild(portrait);

		var textColumn = new VBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		textColumn.AddThemeConstantOverride("separation", 6);
		row.AddChild(textColumn);

		textColumn.AddChild(new Label
		{
			Text = title,
			ThemeTypeVariation = "TitleLabel",
			ClipText = true
		});

		statusLabel = new Label
		{
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		textColumn.AddChild(statusLabel);

		return panel;
	}

	private void BuildHandPanel(VBoxContainer root)
	{
		var handPanel = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		root.AddChild(handPanel);

		var margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 12);
		margin.AddThemeConstantOverride("margin_top", 10);
		margin.AddThemeConstantOverride("margin_right", 12);
		margin.AddThemeConstantOverride("margin_bottom", 10);
		handPanel.AddChild(margin);

		var column = new VBoxContainer();
		column.AddThemeConstantOverride("separation", 8);
		margin.AddChild(column);

		var handHeader = new HBoxContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		column.AddChild(handHeader);

		handHeader.AddChild(new Label
		{
			Text = "Hand",
			ThemeTypeVariation = "TitleLabel",
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		});

		_deckStatusLabel = new Label
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		handHeader.AddChild(_deckStatusLabel);

		_handGrid = new GridContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			Columns = 5
		};
		_handGrid.AddThemeConstantOverride("h_separation", 8);
		_handGrid.AddThemeConstantOverride("v_separation", 8);
		column.AddChild(_handGrid);
	}

	private void BuildFeedback(VBoxContainer root)
	{
		_feedbackLabel = new Label
		{
			CustomMinimumSize = new Vector2(0, 34),
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Text = "Ready."
		};
		root.AddChild(_feedbackLabel);
	}

	private void ApplySnapshot(CombatSnapshot snapshot)
	{
		ClearDragState();
		_snapshot = snapshot;
		_phaseLabel.Text = $"Turn {snapshot.TurnNumber} / {snapshot.Phase} / {snapshot.Outcome}";
		_playerStatusLabel.Text = $"Turn {snapshot.TurnNumber}\nHP {snapshot.Player.Health}/{snapshot.Player.MaxHealth}\nBlock {snapshot.Player.Block}\nAP {snapshot.Player.ActionPoints}/{snapshot.Player.MaxActionPoints}";
		_enemyStatusLabel.Text = FormatEnemyStatus(snapshot);
		_heatStatusLabel.Text = $"Heat {snapshot.Heat}/100\nStage {FormatHeatStage(snapshot.HeatStage)}";
		_heatDangerLabel.Text = FormatHeatDanger(snapshot);
		_deathStatusLabel.Text = FormatDeathStatus(snapshot);
		_temptationStatusLabel.Text = FormatTemptationStatus(snapshot);
		_pKeyHintLabel.Text = FormatPKeyHint(snapshot);
		_progressionStatusLabel.Text = FormatProgressionStatus(snapshot);
		_runStatusLabel.Text = FormatRunStatus(snapshot);
		_rewardStatusLabel.Text = FormatRewardStatus(snapshot);
		_shopStatusLabel.Text = FormatShopStatus(snapshot);
		_finaleStatusLabel.Text = FormatFinaleStatus(snapshot);
		_deckStatusLabel.Text = $"Draw {snapshot.DrawPileCount} / Discard {snapshot.DiscardPileCount}";
		_endTurnButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn;
		_depthHeatButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress;
		_heatedEndTurnButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn;
		_confirmPKeyButton.Disabled = snapshot.Temptation.PendingPKeyConfirmation == PKeyConfirmationContext.None;
		_cancelPKeyButton.Disabled = snapshot.Temptation.PendingPKeyConfirmation == PKeyConfirmationContext.None;
		_revivePKeyButton.Disabled = !snapshot.IsDeathPending;
		_rejectDeathButton.Disabled = !snapshot.IsDeathPending;
		_beginShopButton.Disabled = snapshot.Temptation.IsShopVisitActive;
		_shopClearHeatButton.Disabled = true;
		_leaveShopButton.Disabled = !snapshot.Temptation.IsShopVisitActive;
		_completeCombatButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress;
		_generateRewardButton.Disabled = snapshot.Outcome != CombatOutcome.Victory || snapshot.Progression.Reward.IsAvailable;
		_claimRewardButton.Disabled = !snapshot.Progression.Reward.IsAvailable || snapshot.Progression.Reward.IsClaimed;
		_buyShopCardButton.Disabled = !snapshot.Progression.Shop.IsActive || snapshot.Progression.Shop.Items.All(item => item.IsPurchased);
		_upgradeDeckCardButton.Disabled = !snapshot.Progression.Shop.IsActive || snapshot.Progression.Shop.UpgradeUsed;
		_removeDeckCardButton.Disabled = !snapshot.Progression.Shop.IsActive || snapshot.Progression.Shop.RemoveUsed;
		_shopDarkGiftButton.Disabled = true;
		_grantShopGoldButton.Disabled = false;
		_completeRunEncounterButton.Disabled = snapshot.Run.IsCurrentEncounterCompleted;
		_continueRunButton.Disabled = !snapshot.Run.IsCurrentEncounterCompleted || snapshot.Run.EncounterType == RunEncounterType.FinaleEntrance;
		_startRunEncounterButton.Disabled = snapshot.Run.EncounterType == RunEncounterType.FinaleEntrance;
		_eventCarefulButton.Disabled = snapshot.Run.EncounterType != RunEncounterType.Event || snapshot.Run.IsCurrentEncounterCompleted;
		_eventTouchButton.Disabled = snapshot.Run.EncounterType != RunEncounterType.Event || snapshot.Run.IsCurrentEncounterCompleted;
		_finaleRouteButton.Disabled = snapshot.Run.EncounterType != RunEncounterType.FinaleEntrance || snapshot.Finale.Phase != FinalePhase.NotStarted;
		_trialAdvanceButton.Disabled = snapshot.Finale.Phase != FinalePhase.Trial;
		_trialPKeyButton.Disabled = snapshot.Finale.Phase != FinalePhase.Trial;

		RefreshHand(snapshot);
	}

	private string FormatEnemyStatus(CombatSnapshot snapshot)
	{
		if (snapshot.Enemies.Count == 0)
		{
			return "No enemies.";
		}

		var enemy = snapshot.Enemies[0];
		return $"HP {enemy.Health}/{enemy.MaxHealth}\nBlock {enemy.Block}\nFreeze {enemy.FreezeStacks}\nSkip {enemy.FrozenTurnSkips}\nIntent {enemy.IntentId} {enemy.IntentDamage}";
	}

	private static string FormatHeatStage(HeatStage stage)
	{
		return stage switch
		{
			HeatStage.Low => "Low",
			HeatStage.Medium => "Medium",
			HeatStage.High => "High",
			HeatStage.DeathThreshold => "Death",
			_ => stage.ToString()
		};
	}

	private static string FormatHeatDanger(CombatSnapshot snapshot)
	{
		return snapshot.HeatStage switch
		{
			HeatStage.Medium => "Danger: medium heat\nTurn start damage 2",
			HeatStage.High => "Danger: high heat\nDamage 4 / draw -1",
			HeatStage.DeathThreshold => "Danger: death threshold\nCombat is stopped",
			_ => "Danger: stable\nNo heat pressure"
		};
	}

	private static string FormatDeathStatus(CombatSnapshot snapshot)
	{
		if (!snapshot.IsDeathPending)
		{
			return "Death pending: no\nF014 hook idle";
		}

		var reason = snapshot.DeathReason switch
		{
			CombatDeathReason.HeatReachedMaximum => "HeatReachedMaximum",
			CombatDeathReason.PlayerHealthDepleted => "PlayerHealthDepleted",
			_ => snapshot.DeathReason.ToString()
		};
		return $"Death pending: yes\nReason {reason}";
	}

	private static string FormatTemptationStatus(CombatSnapshot snapshot)
	{
		var temptation = snapshot.Temptation;
		return $"P touches {temptation.PKeyTouchCount}\nMarks {temptation.HeartMarks} / Echo {temptation.RestraintEcho}\nBoss records {temptation.BossRecoveryRecordCount}";
	}

	private static string FormatPKeyHint(CombatSnapshot snapshot)
	{
		var temptation = snapshot.Temptation;
		if (snapshot.IsDeathPending)
		{
			return "P key: revive choice\nPress P or reject";
		}

		if (temptation.PendingPKeyConfirmation != PKeyConfirmationContext.None)
		{
			return $"P key: confirm {temptation.PendingPKeyConfirmation}\nEnter confirm / Esc cancel";
		}

		if (temptation.IsShopVisitActive)
		{
			return temptation.HasTouchedPKeyThisShopVisit
				? "Shop: it answered\nLeave without echo"
				: "Shop: it waits\nLeave for echo";
		}

		return "P key: press P\nIt will not click itself";
	}

	private static string FormatProgressionStatus(CombatSnapshot snapshot)
	{
		var upgraded = snapshot.Progression.Deck.Count(card => card.IsUpgraded);
		return $"Gold {snapshot.Progression.Gold}\nDeck {snapshot.Progression.Deck.Count}\nUpgraded {upgraded}";
	}

	private static string FormatRunStatus(CombatSnapshot snapshot)
	{
		var run = snapshot.Run;
		var route = run.FinaleRoute == RunFinaleRoute.Unknown ? "Route ?" : $"Route {run.FinaleRoute}";
		return $"Layer {run.CurrentLayer} {FormatRegion(run.Region)}\n{FormatEncounter(run)}\n{(run.IsCurrentEncounterCompleted ? "Done" : "Open")} / {route}";
	}

	private static string FormatFinaleStatus(CombatSnapshot snapshot)
	{
		var finale = snapshot.Finale;
		if (finale.Phase == FinalePhase.NotStarted)
		{
			return "Finale: not started\nReach the core";
		}

		if (finale.Phase == FinalePhase.Boss)
		{
			var abilities = finale.BossAbilities.Count == 0
				? "none"
				: string.Join(",", finale.BossAbilities);
			return $"Finale: Boss\nHP {finale.BossHealth}/{finale.BossMaxHealth}\nAbilities {abilities}";
		}

		if (finale.Phase == FinalePhase.Trial)
		{
			return $"Finale: Trial\nRound {finale.TrialCurrentRound}\nDone {finale.TrialCompletedRounds}/{finale.TrialRequiredRounds}";
		}

		return $"Finale: Ending\n{finale.Ending}";
	}

	private static string FormatRegion(RunRegion region)
	{
		return region switch
		{
			RunRegion.ShallowMine => "Shallow Mine",
			RunRegion.ScorchingCavern => "Scorching Cavern",
			RunRegion.HeartCore => "Heart Core",
			_ => region.ToString()
		};
	}

	private static string FormatEncounter(RunSnapshot run)
	{
		return run.EncounterType switch
		{
			RunEncounterType.NormalCombat => $"Battle {run.EnemyId}",
			RunEncounterType.EliteCombat => $"Elite {run.EnemyId}",
			RunEncounterType.Event => $"Event {run.EventId}",
			RunEncounterType.Shop => "Shop",
			RunEncounterType.FinaleEntrance => "Finale Entrance",
			_ => run.EncounterType.ToString()
		};
	}
	private static string FormatRewardStatus(CombatSnapshot snapshot)
	{
		var reward = snapshot.Progression.Reward;
		if (!reward.IsAvailable)
		{
			return "Reward: none\nWin combat first";
		}

		var candidateText = reward.Candidates.Count == 0
			? "none"
			: string.Join(", ", reward.Candidates.Select(item => ShortCardName(item.CardId)));
		return $"Reward: {(reward.IsClaimed ? "claimed" : "open")}\nGold {reward.GoldAmount}\n{candidateText}";
	}

	private static string FormatShopStatus(CombatSnapshot snapshot)
	{
		var shop = snapshot.Progression.Shop;
		if (!shop.IsActive)
		{
			return "Shop: closed\nP gift waits inside";
		}

		var bought = shop.Items.Count(item => item.IsPurchased);
		return $"Shop: open\nCards {shop.Items.Count - bought}/{shop.Items.Count}\nUpgrade {UsedText(shop.UpgradeUsed)} / Remove {UsedText(shop.RemoveUsed)}";
	}

	private static string UsedText(bool used)
	{
		return used ? "used" : "ready";
	}

	private static string ShortCardName(string cardId)
	{
		return cardId switch
		{
			CardIds.IceBlade => "Ice Blade",
			CardIds.IceShield => "Ice Shield",
			CardIds.IceBreath => "Ice Breath",
			CardIds.WaterFlow => "Water Flow",
			CardIds.FrostSlash => "Frost Slash",
			CardIds.ShatterIce => "Shatter Ice",
			CardIds.HeartClaw => "Heart Claw",
			_ => cardId
		};
	}

	private void RefreshHand(CombatSnapshot snapshot)
	{
		foreach (var child in _handGrid.GetChildren())
		{
			child.QueueFree();
		}

		foreach (var card in snapshot.Hand)
		{
			var button = CreateCardButton(card, snapshot);
			_handGrid.AddChild(button);
		}
	}

	private Button CreateCardButton(CardCombatSnapshot card, CombatSnapshot snapshot)
	{
		var cardName = _cardNames.TryGetValue(card.CardId, out var name) ? name : card.CardId;
		var button = new Button
		{
			CustomMinimumSize = CurrentCardViewSize,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn
		};
		button.AddChild(CreateCardContent(card, cardName));
		button.GuiInput += inputEvent => HandleCardPointerInput(inputEvent, card, button);
		button.Pressed += () => RequestPlayCard(card);
		return button;
	}

	private Control CreateCardContent(CardCombatSnapshot card, string cardName)
	{
		var margin = new MarginContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		FillRect(margin);
		margin.AddThemeConstantOverride("margin_left", 8);
		margin.AddThemeConstantOverride("margin_top", 8);
		margin.AddThemeConstantOverride("margin_right", 8);
		margin.AddThemeConstantOverride("margin_bottom", 8);

		var column = new VBoxContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		column.AddThemeConstantOverride("separation", 6);
		margin.AddChild(column);

		var cardArt = new TextureRect
		{
			Name = "CardArt",
			CustomMinimumSize = CurrentCardArtSize,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			Texture = LoadCardArt(card.CardId),
			MouseFilter = MouseFilterEnum.Ignore
		};
		column.AddChild(cardArt);

		column.AddChild(new Label
		{
			Text = cardName,
			HorizontalAlignment = HorizontalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			MouseFilter = MouseFilterEnum.Ignore
		});

		column.AddChild(new Label
		{
			Text = $"Cost {card.Cost}",
			HorizontalAlignment = HorizontalAlignment.Center,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			MouseFilter = MouseFilterEnum.Ignore
		});

		return margin;
	}

	private Texture2D LoadCardArt(string cardId)
	{
		if (!_cardArtPaths.TryGetValue(cardId, out var path))
		{
			return null;
		}

		return ResourceLoader.Load<Texture2D>(path);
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
				StartPendingDrag(card, mouseButton.Position);
				return;
			}

			if (_isDraggingCard)
			{
				HandlePointerRelease(mouseButton.Position);
				cardControl.AcceptEvent();
			}

			return;
		}

		if (inputEvent is InputEventScreenTouch screenTouch)
		{
			if (screenTouch.Pressed)
			{
				StartPendingDrag(card, screenTouch.Position);
				return;
			}

			if (_isDraggingCard)
			{
				HandlePointerRelease(screenTouch.Position);
				cardControl.AcceptEvent();
			}
		}
	}

	private void StartPendingDrag(CardCombatSnapshot card, Vector2 pointerPosition)
	{
		_hasPendingDrag = true;
		_pendingDragCard = card;
		_pendingDragStartPosition = pointerPosition;
	}

	private void HandlePointerMove(Vector2 pointerPosition)
	{
		if (_hasPendingDrag && !_isDraggingCard)
		{
			var distance = _pendingDragStartPosition.DistanceTo(pointerPosition);
			if (distance >= DragStartThreshold)
			{
				BeginCardDrag(_pendingDragCard, pointerPosition);
			}
		}

		if (_isDraggingCard)
		{
			UpdateDragPreview(pointerPosition);
		}
	}

	private void HandlePointerRelease(Vector2 pointerPosition)
	{
		if (_isDraggingCard)
		{
			FinishCardDrag(pointerPosition);
			return;
		}

		ClearPendingDrag();
	}

	private void BeginCardDrag(CardCombatSnapshot card, Vector2 pointerPosition)
	{
		if (!CanRequestCard())
		{
			return;
		}

		_isDraggingCard = true;
		_draggedCard = card;
		_dragPreview = CreateDragPreview(card);
		AddChild(_dragPreview);
		UpdateDragPreview(pointerPosition);
		SetFeedback(card.TargetType == CardTargetType.Enemy
			? "Drag to the enemy target."
			: "Release to play this card.");
	}

	private Control CreateDragPreview(CardCombatSnapshot card)
	{
		var cardName = _cardNames.TryGetValue(card.CardId, out var name) ? name : card.CardId;
		var preview = new PanelContainer
		{
			CustomMinimumSize = CurrentCardViewSize,
			Size = CurrentCardViewSize,
			MouseFilter = MouseFilterEnum.Ignore,
			Modulate = new Color(1.0f, 1.0f, 1.0f, 0.86f),
			ZIndex = 100
		};
		preview.AddChild(CreateCardContent(card, cardName));
		return preview;
	}

	private void UpdateDragPreview(Vector2 pointerPosition)
	{
		if (_dragPreview is null)
		{
			return;
		}

		_dragPreview.GlobalPosition = pointerPosition - CurrentCardViewSize / 2.0f;
		UpdateEnemyTargetHighlight(IsPointerOverEnemyTarget(pointerPosition));
	}

	private void FinishCardDrag(Vector2 pointerPosition)
	{
		var card = _draggedCard;
		var isOverEnemyTarget = IsPointerOverEnemyTarget(pointerPosition);
		ClearDragState();

		if (card is null)
		{
			return;
		}

		if (card.TargetType == CardTargetType.Enemy)
		{
			if (!isOverEnemyTarget)
			{
				SetFeedback("Drag cancelled: release enemy cards on the enemy target.");
				return;
			}

			RequestPlayCard(card, GetFirstEnemyId());
			return;
		}

		RequestPlayCard(card, string.Empty);
	}

	private bool IsPointerOverEnemyTarget(Vector2 pointerPosition)
	{
		return _enemyTargetPanel is not null
			&& IsInstanceValid(_enemyTargetPanel)
			&& _enemyTargetPanel.GetGlobalRect().HasPoint(pointerPosition);
	}

	private Vector2 GetEnemyDropPosition()
	{
		if (_enemyTargetPanel is null || !IsInstanceValid(_enemyTargetPanel))
		{
			return new Vector2(0, 0);
		}

		var rect = _enemyTargetPanel.GetGlobalRect();
		return rect.Position + rect.Size / 2.0f;
	}

	private void UpdateEnemyTargetHighlight(bool isHighlighted)
	{
		if (_enemyTargetPanel is null || !IsInstanceValid(_enemyTargetPanel))
		{
			return;
		}

		_enemyTargetPanel.Modulate = isHighlighted
			? new Color(1.0f, 0.88f, 0.72f, 1.0f)
			: Colors.White;
	}

	private void ClearPendingDrag()
	{
		_hasPendingDrag = false;
		_pendingDragCard = null;
	}

	private void ClearDragState()
	{
		if (_dragPreview is not null && IsInstanceValid(_dragPreview))
		{
			_dragPreview.QueueFree();
		}

		_dragPreview = null;
		_draggedCard = null;
		_isDraggingCard = false;
		ClearPendingDrag();
		UpdateEnemyTargetHighlight(false);
	}

	private bool CanRequestCard()
	{
		return _snapshot is not null
			&& _snapshot.Outcome == CombatOutcome.InProgress
			&& _snapshot.Phase == CombatPhase.PlayerTurn;
	}

	private void RequestPlayCard(CardCombatSnapshot card, string targetId = null)
	{
		targetId ??= card.TargetType == CardTargetType.Enemy && _snapshot.Enemies.Count > 0
			? _snapshot.Enemies[0].Id
			: string.Empty;
		ApplyRuntimeResult(_runtime.PlayCard(card.InstanceId, targetId));
	}

	private void RequestEndTurn()
	{
		ApplyRuntimeResult(_runtime.EndTurn());
	}

	private void RequestHeatedEndTurn()
	{
		ApplyRuntimeResult(_runtime.EndTurn(CombatHeatRules.MaxTurnStartHeatIncrease));
	}

	private void RequestDepthHeat()
	{
		ApplyRuntimeResult(_runtime.ApplyDepthHeat());
	}

	private void RequestPKeyTouch()
	{
		if (_snapshot is not null && _snapshot.IsDeathPending)
		{
			ApplyRuntimeResult(_runtime.ReviveFromDeathWithPKey());
			return;
		}

		if (_snapshot is not null && _snapshot.Finale.Phase == FinalePhase.Trial)
		{
			ApplyRuntimeResult(_runtime.TouchPKeyInTrial());
			return;
		}

		if (_snapshot is not null && _snapshot.Temptation.IsShopVisitActive)
		{
			ApplyRuntimeResult(_runtime.TouchPKeyInShop(ShopPKeyGift.DarkCard));
			return;
		}

		ApplyRuntimeResult(_runtime.RequestCombatPKeyTouch());
	}

	private void RequestPKeyConfirm()
	{
		ApplyRuntimeResult(_runtime.ConfirmPKeyTouch());
	}

	private void RequestPKeyCancel()
	{
		ApplyRuntimeResult(_runtime.CancelPKeyTouch());
	}

	private void RequestPKeyRevive()
	{
		ApplyRuntimeResult(_runtime.ReviveFromDeathWithPKey());
	}

	private void RequestRejectDeath()
	{
		ApplyRuntimeResult(_runtime.RejectDeathPKey());
	}

	private void RequestBeginShop()
	{
		ApplyRuntimeResult(_runtime.BeginShopVisit());
	}

	private void RequestShopClearHeatGift()
	{
		ApplyRuntimeResult(_runtime.TouchPKeyInShop(ShopPKeyGift.ClearHeat));
	}

	private void RequestLeaveShop()
	{
		ApplyRuntimeResult(_runtime.LeaveShop());
	}

	private void RequestEventRestraint()
	{
		ApplyRuntimeResult(_runtime.GainRestraintEchoFromEvent("validation_event"));
	}

	private void ApplyRuntimeResult(CombatRuntimeResult result)
	{
		ApplySnapshot(result.Snapshot);
		GetRuntimeConsole()?.RecordRuntimeEvents(result.Events, "combat_validation");

		if (!result.Accepted)
		{
			SetFeedback($"Rejected: {result.RejectionReason}");
			return;
		}

		SetFeedback(FormatEvents(result.Events));
	}

	private void RegisterDebugProvider()
	{
		UnregisterDebugProvider();
		_debugProvider = new CombatRuntimeDebugProvider("CombatValidation.CombatRuntime", _runtime);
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

	private string FormatEvents(IReadOnlyList<CombatEvent> events)
	{
		if (events.Count == 0)
		{
			return "Resolved.";
		}

		return string.Join("  |  ", events.Select(item => $"{item.Type}:{item.Amount}"));
	}

	private string GetFirstEnemyId()
	{
		return _snapshot.Enemies.Count > 0 ? _snapshot.Enemies[0].Id : string.Empty;
	}

	private void SetFeedback(string text)
	{
		_feedbackLabel.Text = text;
	}

	private void RefreshResponsiveColumns()
	{
		if (_handGrid is null)
		{
			return;
		}

		var width = GetViewportRect().Size.X;
		var compact = IsCompactViewport;
		ApplyResponsiveDensity(compact);
		_handGrid.Columns = compact
			? Mathf.Clamp(Mathf.FloorToInt((width - 32.0f) / (CompactCardViewSize.X + 6.0f)), 2, 5)
			: 5;
		if (_heatGrid is not null)
		{
			_heatGrid.Columns = compact ? 3 : 5;
		}

		if (_temptationGrid is not null)
		{
			_temptationGrid.Columns = compact ? 3 : 6;
		}

		if (_progressionGrid is not null)
		{
			_progressionGrid.Columns = compact ? 3 : 6;
		}
	}

	private bool IsCompactViewport => GetViewportRect().Size.X < CompactLayoutWidth;

	private Vector2 CurrentCardViewSize => IsCompactViewport ? CompactCardViewSize : DefaultCardViewSize;

	private Vector2 CurrentCardArtSize => IsCompactViewport ? CompactCardArtSize : DefaultCardArtSize;

	private void ApplyResponsiveDensity(bool compact)
	{
		if (_rootMargin is not null)
		{
			SetMargins(_rootMargin, compact ? 10 : 20, compact ? 8 : 18, compact ? 10 : 20, compact ? 8 : 18);
		}

		_rootColumn?.AddThemeConstantOverride("separation", compact ? 8 : 12);
		_combatRow?.AddThemeConstantOverride("separation", compact ? 8 : 12);
		ApplyGridSeparation(_heatGrid, compact);
		ApplyGridSeparation(_temptationGrid, compact);
		ApplyGridSeparation(_progressionGrid, compact);
		ApplyGridSeparation(_handGrid, compact);
		ApplyStatusLabelSize(compact ? CompactStatusLabelSize : DefaultStatusLabelSize);
		ApplyButtonSize(compact ? new Vector2(96, 30) : new Vector2(118, 36));
		ApplyActorSize(compact);
		ApplyHandCardSize();
	}

	private void ApplyStatusLabelSize(Vector2 size)
	{
		foreach (var label in new[] { _heatStatusLabel, _heatDangerLabel, _deathStatusLabel, _temptationStatusLabel, _pKeyHintLabel, _progressionStatusLabel, _runStatusLabel, _rewardStatusLabel, _shopStatusLabel, _finaleStatusLabel })
		{
			if (label is not null)
			{
				label.CustomMinimumSize = size;
			}
		}
	}

	private void ApplyButtonSize(Vector2 size)
	{
		foreach (var button in new[] { _confirmPKeyButton, _cancelPKeyButton, _revivePKeyButton, _rejectDeathButton, _beginShopButton, _shopClearHeatButton, _leaveShopButton, _eventRestraintButton, _completeCombatButton, _generateRewardButton, _claimRewardButton, _grantShopGoldButton, _buyShopCardButton, _upgradeDeckCardButton, _removeDeckCardButton, _shopDarkGiftButton, _continueRunButton, _startRunEncounterButton, _completeRunEncounterButton, _eventCarefulButton, _eventTouchButton, _finaleRouteButton, _trialAdvanceButton, _trialPKeyButton })
		{
			if (button is not null)
			{
				button.CustomMinimumSize = size;
			}
		}
	}

	private void ApplyActorSize(bool compact)
	{
		foreach (var panel in _actorPanels)
		{
			panel.CustomMinimumSize = compact ? new Vector2(240, 126) : new Vector2(260, 150);
		}

		foreach (var portrait in _actorPortraits)
		{
			portrait.CustomMinimumSize = compact ? new Vector2(72, 72) : new Vector2(96, 96);
		}
	}

	private void ApplyHandCardSize()
	{
		foreach (var child in _handGrid.GetChildren())
		{
			if (child is not Button button)
			{
				continue;
			}

			button.CustomMinimumSize = CurrentCardViewSize;
			foreach (var descendant in button.FindChildren("CardArt", "TextureRect", true, false))
			{
				if (descendant is TextureRect cardArt)
				{
					cardArt.CustomMinimumSize = CurrentCardArtSize;
				}
			}
		}
	}

	private static void ApplyGridSeparation(GridContainer grid, bool compact)
	{
		if (grid is null)
		{
			return;
		}

		grid.AddThemeConstantOverride("h_separation", compact ? 6 : 8);
		grid.AddThemeConstantOverride("v_separation", compact ? 5 : 8);
	}

	private static void SetMargins(MarginContainer margin, int left, int top, int right, int bottom)
	{
		margin.AddThemeConstantOverride("margin_left", left);
		margin.AddThemeConstantOverride("margin_top", top);
		margin.AddThemeConstantOverride("margin_right", right);
		margin.AddThemeConstantOverride("margin_bottom", bottom);
	}

	private void StartCombatWithCardForSmokeTest(string cardId)
	{
		for (var seed = 0; seed < 64; seed++)
		{
			StartCombat(seed);
			if (_snapshot.Hand.Any(item => item.CardId == cardId))
			{
				return;
			}
		}

		GD.PushError($"Could not find opening hand with card: {cardId}");
	}

	private static void FillRect(Control control)
	{
		control.SetAnchorsPreset(LayoutPreset.FullRect);
		control.SetOffsetsPreset(LayoutPreset.FullRect);
	}

	private static int CountNamedDescendants(Node node, string nodeName)
	{
		if (node is null)
		{
			return 0;
		}

		var count = node.Name == nodeName ? 1 : 0;
		foreach (var child in node.GetChildren())
		{
			count += CountNamedDescendants(child, nodeName);
		}

		return count;
	}
}
