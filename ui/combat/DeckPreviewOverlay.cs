using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// F022 长期牌组只读预览。
/// 只消费 Runtime 快照；排序、详情和升级提示仅改变本地展示，不修改牌组或战斗状态。
/// </summary>
public partial class DeckPreviewOverlay : Control
{
	private const float MinimumCardWidth = 128f;
	private const int MaximumColumns = 6;
	private const int OverlayZIndex = 1000;
	private const int DetailLayerZIndex = 10;
	private static readonly Vector2 DetailPanelBaseSize = new(520f, 420f);
	private const float DetailPanelMargin = 32f;
	private static readonly Vector2 PreviewCardSize = new(112f, 168f);
	private static readonly Vector2 PreviewCardArtSize = new(82f, 74f);

	private static readonly Color OverlayColor = new(0.015f, 0.02f, 0.028f, 0.94f);
	private static readonly Color PanelColor = new(0.07f, 0.08f, 0.095f, 0.98f);
	private static readonly Color BorderColor = new(0.42f, 0.5f, 0.58f, 0.9f);
	private static readonly Color DetailColor = new(0.025f, 0.028f, 0.036f, 0.97f);
	private static readonly Color FrostText = new(0.84f, 0.94f, 1f, 1f);

	[Export] public NodePath BackgroundPath { get; set; } = "DeckPreviewBackground";
	[Export] public NodePath MarginPath { get; set; } = "DeckPreviewMargin";
	[Export] public NodePath PanelPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel";
	[Export] public NodePath ContentMarginPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin";
	[Export] public NodePath ContentPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent";
	[Export] public NodePath TopRowPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewTopRow";
	[Export] public NodePath CloseButtonPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewTopRow/DeckPreviewCloseButton";
	[Export] public NodePath TitleLabelPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewTopRow/DeckPreviewTitle";
	[Export] public NodePath SummaryLabelPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewTopRow/DeckPreviewSummary";
	[Export] public NodePath SortRowPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewSortRow";
	[Export] public NodePath SortObtainedButtonPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewSortRow/DeckPreviewSortObtained";
	[Export] public NodePath SortTypeButtonPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewSortRow/DeckPreviewSortType";
	[Export] public NodePath SortCostButtonPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewSortRow/DeckPreviewSortCost";
	[Export] public NodePath SortNameButtonPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewSortRow/DeckPreviewSortName";
	[Export] public NodePath ContextHintLabelPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewContextHint";
	[Export] public NodePath UpgradeTogglePath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewUpgradeToggle";
	[Export] public NodePath ScrollPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewScroll";
	[Export] public NodePath GridPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewScroll/DeckPreviewGrid";
	[Export] public NodePath EmptyLabelPath { get; set; } = "DeckPreviewMargin/DeckPreviewPanel/DeckPreviewContentMargin/DeckPreviewContent/DeckPreviewEmpty";
	[Export] public NodePath DetailLayerPath { get; set; } = "DeckPreviewDetailLayer";
	[Export] public NodePath DetailDimmerPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailDimmer";
	[Export] public NodePath DetailPanelPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel";
	[Export] public NodePath DetailMarginPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin";
	[Export] public NodePath DetailContentPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent";
	[Export] public NodePath DetailTopRowPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent/DeckPreviewDetailTopRow";
	[Export] public NodePath DetailTitleLabelPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent/DeckPreviewDetailTopRow/DeckPreviewDetailTitle";
	[Export] public NodePath DetailCloseButtonPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent/DeckPreviewDetailTopRow/DeckPreviewDetailCloseButton";
	[Export] public NodePath DetailBodyLabelPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent/DeckPreviewDetailBodyScroll/DeckPreviewDetailBody";
	[Export] public NodePath DetailPositionLabelPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPanel/DeckPreviewDetailMargin/DeckPreviewDetailContent/DeckPreviewDetailPosition";
	[Export] public NodePath DetailPreviousButtonPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailPreviousButton";
	[Export] public NodePath DetailNextButtonPath { get; set; } = "DeckPreviewDetailLayer/DeckPreviewDetailNextButton";

	public enum DeckPreviewContext
	{
		Deck,
		DrawPile,
		DiscardPile,
	}

	private readonly Dictionary<DeckPreviewSort, bool> _ascending = new()
	{
		[DeckPreviewSort.Obtained] = true,
		[DeckPreviewSort.Type] = true,
		[DeckPreviewSort.Cost] = true,
		[DeckPreviewSort.Name] = true,
	};

	private readonly List<DeckPreviewSort> _sortPriority =
	[
		DeckPreviewSort.Obtained,
		DeckPreviewSort.Type,
		DeckPreviewSort.Cost,
		DeckPreviewSort.Name,
	];

	private readonly Dictionary<DeckPreviewSort, Button> _sortButtons = new();
	private IReadOnlyList<DeckCardSnapshot> _deck = Array.Empty<DeckCardSnapshot>();
	private List<DeckPreviewCard> _visibleCards = [];
	private Dictionary<string, string> _cardResources = new();
	private Dictionary<string, string> _uiResources = new();
	private DeckPreviewContext _context = DeckPreviewContext.Deck;
	private bool _showUpgradePreview;
	private bool _isBound;
	private bool _isCombatArtManifestLoaded;
	private int _detailIndex = -1;
	private PackedScene _cardButtonScene;
	private Button _closeButton;
	private Label _titleLabel;
	private Label _summaryLabel;
	private Label _contextHintLabel;
	private Label _emptyLabel;
	private ScrollContainer _scroll;
	private GridContainer _grid;
	private CheckButton _upgradePreviewToggle;
	private Control _detailLayer;
	private PanelContainer _detailPanel;
	private Label _detailTitleLabel;
	private Label _detailBodyLabel;
	private Label _detailPositionLabel;
	private Button _detailPreviousButton;
	private Button _detailNextButton;
	private Button _detailCloseButton;

	public event Action CloseRequested = delegate { };

	public bool IsOpen => Visible;

	public int VisibleCardCount => _grid?.GetChildCount() ?? 0;

	public int ColumnCount => _grid?.Columns ?? 0;

	public string PrimarySortName => _sortPriority[0].ToString();

	public string CurrentContextName => _context.ToString();

	public bool DetailOpen => _detailLayer?.Visible == true;

	public string DetailCardInstanceId =>
		DetailOpen && _detailIndex >= 0 && _detailIndex < _visibleCards.Count
			? _visibleCards[_detailIndex].Card.InstanceId
			: string.Empty;

	public string DetailBodyText => _detailBodyLabel?.Text ?? string.Empty;

	public bool ShowUpgradePreview => _showUpgradePreview;

	public bool DetailPanelFitsViewportForSmokeTest
	{
		get
		{
			if (_detailPanel is null || !DetailOpen)
			{
				return false;
			}

			var rect = _detailPanel.GetGlobalRect();
			var viewport = GetViewportRect();
			return rect.Position.X >= viewport.Position.X
				&& rect.Position.Y >= viewport.Position.Y
				&& rect.End.X <= viewport.End.X
				&& rect.End.Y <= viewport.End.Y;
		}
	}

	public string FirstVisibleCardInstanceId =>
		_grid?.GetChildCount() > 0
		&& _grid.GetChild(0).GetMeta("card_instance_id").AsString() is { Length: > 0 } instanceId
			? instanceId
			: string.Empty;

	public Vector2 FirstVisibleCardSizeForSmokeTest =>
		_grid?.GetChildCount() > 0 && _grid.GetChild(0) is Control card
			? card.Size
			: Vector2.Zero;

	public bool VisibleCardsUseCardButtonTemplateForSmokeTest =>
		_grid?.GetChildCount() > 0
		&& _grid.GetChildren().OfType<Button>().All(button => button.SceneFilePath == BattleHud.HandCardButtonScenePath);

	public override void _Ready()
	{
		_isBound = BindLayout();
		LoadCardButtonScene();
		LoadCombatArtManifest();
		Visible = false;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized && _grid is not null)
		{
			RefreshColumns();
			ApplyResponsiveDetailPanel();
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible)
		{
			return;
		}

		if (@event.IsActionPressed(InputActions.Cancel))
		{
			Close();
			GetViewport().SetInputAsHandled();
			return;
		}

		if (DetailOpen && @event.IsActionPressed(InputActions.MoveLeft))
		{
			ShowRelativeDetail(-1);
			GetViewport().SetInputAsHandled();
			return;
		}

		if (DetailOpen && @event.IsActionPressed(InputActions.MoveRight))
		{
			ShowRelativeDetail(1);
			GetViewport().SetInputAsHandled();
		}
	}

	public void Open(IReadOnlyList<DeckCardSnapshot> deck, int gold, int heat, int layer)
	{
		Open(DeckPreviewContext.Deck, deck, gold, heat, layer);
	}

	public void Open(DeckPreviewContext context, IReadOnlyList<DeckCardSnapshot> deck, int gold, int heat, int layer)
	{
		if (!_isBound)
		{
			GD.PushError("[DeckPreviewOverlay] Cannot open before required scene nodes are bound.");
			return;
		}

		_context = context;
		_deck = deck ?? Array.Empty<DeckCardSnapshot>();
		_titleLabel.Text = GetContextTitle(context);
		_contextHintLabel.Text = GetContextHint(context);
		_summaryLabel.Text = LocalizationService.Format(
			LocalizationKeys.DeckPreviewSummary,
			_deck.Count,
			layer,
			gold,
			heat
		);
		ResetSortPriorityForContext(context);
		ApplyContextSortAvailability();
		Visible = true;
		MoveToFront();
		CloseDetail();
		RefreshSortButtons();
		RefreshCards();
		RefreshColumns();

		var focusTarget = _grid?.GetChildCount() > 0
			? _grid.GetChild<Button>(0)
			: _closeButton;
		focusTarget?.CallDeferred(Control.MethodName.GrabFocus);
	}

	public void Close()
	{
		if (!Visible)
		{
			return;
		}

		if (DetailOpen)
		{
			CloseDetail();
			return;
		}

		Visible = false;
		CloseRequested();
	}

	public void CloseAll()
	{
		if (!Visible)
		{
			return;
		}

		CloseDetail();
		Visible = false;
		CloseRequested();
	}

	public void TriggerSortForSmokeTest(string sortName)
	{
		if (!Enum.TryParse<DeckPreviewSort>(sortName, ignoreCase: true, out var sort))
		{
			throw new ArgumentOutOfRangeException(nameof(sortName), sortName, "Unknown deck preview sort.");
		}

		ApplySort(sort);
	}

	public void OpenFirstCardDetailForSmokeTest()
	{
		OpenDetail(0);
	}

	public void ShowNextDetailForSmokeTest()
	{
		ShowNextDetail();
	}

	public void ShowPreviousDetailForSmokeTest()
	{
		ShowPreviousDetail();
	}

	public void ShowNextDetail()
	{
		ShowRelativeDetail(1);
	}

	public void ShowPreviousDetail()
	{
		ShowRelativeDetail(-1);
	}

	public void ToggleUpgradePreviewForSmokeTest()
	{
		_upgradePreviewToggle.ButtonPressed = !_upgradePreviewToggle.ButtonPressed;
		SetUpgradePreview(_upgradePreviewToggle.ButtonPressed);
	}

	public void CloseDetailForSmokeTest()
	{
		CloseDetail();
	}

	private bool BindLayout()
	{
		Name = "DeckPreviewOverlay";
		SetAnchorsPreset(LayoutPreset.FullRect);
		SetOffsetsPreset(LayoutPreset.FullRect);
		ZIndex = OverlayZIndex;
		MouseFilter = MouseFilterEnum.Stop;
		ProcessMode = ProcessModeEnum.Always;

		var background = GetRequiredNode<ColorRect>(BackgroundPath);
		var margin = GetRequiredNode<MarginContainer>(MarginPath);
		var panel = GetRequiredNode<PanelContainer>(PanelPath);
		var contentMargin = GetRequiredNode<MarginContainer>(ContentMarginPath);
		var content = GetRequiredNode<VBoxContainer>(ContentPath);
		var topRow = GetRequiredNode<HBoxContainer>(TopRowPath);
		var sortRow = GetRequiredNode<HFlowContainer>(SortRowPath);
		var detailDimmer = GetRequiredNode<ColorRect>(DetailDimmerPath);
		_detailPanel = GetRequiredNode<PanelContainer>(DetailPanelPath);
		var detailMargin = GetRequiredNode<MarginContainer>(DetailMarginPath);
		var detailContent = GetRequiredNode<VBoxContainer>(DetailContentPath);
		var detailTopRow = GetRequiredNode<HBoxContainer>(DetailTopRowPath);

		_closeButton = GetRequiredNode<Button>(CloseButtonPath);
		_titleLabel = GetRequiredNode<Label>(TitleLabelPath);
		_summaryLabel = GetRequiredNode<Label>(SummaryLabelPath);
		_contextHintLabel = GetRequiredNode<Label>(ContextHintLabelPath);
		_upgradePreviewToggle = GetRequiredNode<CheckButton>(UpgradeTogglePath);
		_scroll = GetRequiredNode<ScrollContainer>(ScrollPath);
		_grid = GetRequiredNode<GridContainer>(GridPath);
		_emptyLabel = GetRequiredNode<Label>(EmptyLabelPath);
		_detailLayer = GetRequiredNode<Control>(DetailLayerPath);
		_detailTitleLabel = GetRequiredNode<Label>(DetailTitleLabelPath);
		_detailBodyLabel = GetRequiredNode<Label>(DetailBodyLabelPath);
		_detailPositionLabel = GetRequiredNode<Label>(DetailPositionLabelPath);
		_detailPreviousButton = GetRequiredNode<Button>(DetailPreviousButtonPath);
		_detailNextButton = GetRequiredNode<Button>(DetailNextButtonPath);
		_detailCloseButton = GetRequiredNode<Button>(DetailCloseButtonPath);

		var obtainedButton = GetRequiredNode<Button>(SortObtainedButtonPath);
		var typeButton = GetRequiredNode<Button>(SortTypeButtonPath);
		var costButton = GetRequiredNode<Button>(SortCostButtonPath);
		var nameButton = GetRequiredNode<Button>(SortNameButtonPath);

		if (background is null
			|| margin is null
			|| panel is null
			|| contentMargin is null
			|| content is null
			|| topRow is null
			|| sortRow is null
			|| detailDimmer is null
			|| _detailPanel is null
			|| detailMargin is null
			|| detailContent is null
			|| detailTopRow is null
			|| _closeButton is null
			|| _titleLabel is null
			|| _summaryLabel is null
			|| _contextHintLabel is null
			|| _upgradePreviewToggle is null
			|| _scroll is null
			|| _grid is null
			|| _emptyLabel is null
			|| _detailLayer is null
			|| _detailTitleLabel is null
			|| _detailBodyLabel is null
			|| _detailPositionLabel is null
			|| _detailPreviousButton is null
			|| _detailNextButton is null
			|| _detailCloseButton is null
			|| obtainedButton is null
			|| typeButton is null
			|| costButton is null
			|| nameButton is null)
		{
			return false;
		}

		_sortButtons.Clear();
		_sortButtons[DeckPreviewSort.Obtained] = obtainedButton;
		_sortButtons[DeckPreviewSort.Type] = typeButton;
		_sortButtons[DeckPreviewSort.Cost] = costButton;
		_sortButtons[DeckPreviewSort.Name] = nameButton;

		ConfigureLayout(
			background,
			margin,
			panel,
			contentMargin,
			content,
			topRow,
			sortRow,
			detailDimmer,
			_detailPanel,
			detailMargin,
			detailContent,
			detailTopRow
		);
		return true;
	}

	private void ConfigureLayout(
		ColorRect background,
		MarginContainer margin,
		PanelContainer panel,
		MarginContainer contentMargin,
		VBoxContainer content,
		HBoxContainer topRow,
		HFlowContainer sortRow,
		ColorRect detailDimmer,
		PanelContainer detailPanel,
		MarginContainer detailMargin,
		VBoxContainer detailContent,
		HBoxContainer detailTopRow
	)
	{
		background.Color = OverlayColor;
		background.MouseFilter = MouseFilterEnum.Stop;
		background.SetAnchorsPreset(LayoutPreset.FullRect);
		background.SetOffsetsPreset(LayoutPreset.FullRect);

		margin.SetAnchorsPreset(LayoutPreset.FullRect);
		margin.SetOffsetsPreset(LayoutPreset.FullRect);
		margin.AddThemeConstantOverride("margin_left", 24);
		margin.AddThemeConstantOverride("margin_top", 18);
		margin.AddThemeConstantOverride("margin_right", 24);
		margin.AddThemeConstantOverride("margin_bottom", 18);

		panel.AddThemeStyleboxOverride("panel", CreatePanelStyle());

		contentMargin.AddThemeConstantOverride("margin_left", 18);
		contentMargin.AddThemeConstantOverride("margin_top", 14);
		contentMargin.AddThemeConstantOverride("margin_right", 18);
		contentMargin.AddThemeConstantOverride("margin_bottom", 14);

		content.AddThemeConstantOverride("separation", 10);
		topRow.AddThemeConstantOverride("separation", 12);
		topRow.CustomMinimumSize = new Vector2(0, 38);

		_closeButton.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewClose);
		_closeButton.CustomMinimumSize = new Vector2(92, 38);
		_closeButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		_closeButton.Pressed += Close;

		ConfigureLabel(_titleLabel, LocalizationService.Text(LocalizationKeys.DeckPreviewTitle), 26);
		_titleLabel.AutowrapMode = TextServer.AutowrapMode.Off;
		_titleLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_titleLabel.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		_titleLabel.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		ConfigureLabel(_summaryLabel, string.Empty, 15);
		_summaryLabel.AutowrapMode = TextServer.AutowrapMode.Off;
		_summaryLabel.CustomMinimumSize = new Vector2(300, 0);
		_summaryLabel.HorizontalAlignment = HorizontalAlignment.Right;
		_summaryLabel.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		_summaryLabel.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		ConfigureLabel(_contextHintLabel, string.Empty, 14);

		sortRow.AddThemeConstantOverride("h_separation", 8);
		sortRow.AddThemeConstantOverride("v_separation", 6);
		ConfigureSortButton(DeckPreviewSort.Obtained);
		ConfigureSortButton(DeckPreviewSort.Type);
		ConfigureSortButton(DeckPreviewSort.Cost);
		ConfigureSortButton(DeckPreviewSort.Name);

		_upgradePreviewToggle.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewShowUpgrades);
		_upgradePreviewToggle.Toggled += SetUpgradePreview;

		_scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
		_scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;

		_grid.Columns = 5;
		_grid.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_grid.AddThemeConstantOverride("h_separation", 12);
		_grid.AddThemeConstantOverride("v_separation", 12);

		ConfigureLabel(_emptyLabel, LocalizationService.Text(LocalizationKeys.DeckPreviewEmpty), 20);
		_emptyLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_emptyLabel.VerticalAlignment = VerticalAlignment.Center;
		_emptyLabel.SizeFlagsVertical = SizeFlags.ExpandFill;

		_detailLayer.Visible = false;
		_detailLayer.MouseFilter = MouseFilterEnum.Stop;
		_detailLayer.ZIndex = DetailLayerZIndex;
		_detailLayer.SetAnchorsPreset(LayoutPreset.FullRect);
		_detailLayer.SetOffsetsPreset(LayoutPreset.FullRect);

		detailDimmer.Color = new Color(0f, 0f, 0f, 0.55f);
		detailDimmer.MouseFilter = MouseFilterEnum.Stop;
		detailDimmer.SetAnchorsPreset(LayoutPreset.FullRect);
		detailDimmer.SetOffsetsPreset(LayoutPreset.FullRect);
		detailDimmer.GuiInput += HandleDetailDimmerGuiInput;

		detailPanel.CustomMinimumSize = DetailPanelBaseSize;
		detailPanel.MouseFilter = MouseFilterEnum.Stop;
		detailPanel.AddThemeStyleboxOverride("panel", CreateDetailStyle());
		detailPanel.AnchorLeft = 0.5f;
		detailPanel.AnchorTop = 0.5f;
		detailPanel.AnchorRight = 0.5f;
		detailPanel.AnchorBottom = 0.5f;
		ApplyResponsiveDetailPanel();

		detailMargin.AddThemeConstantOverride("margin_left", 18);
		detailMargin.AddThemeConstantOverride("margin_top", 16);
		detailMargin.AddThemeConstantOverride("margin_right", 18);
		detailMargin.AddThemeConstantOverride("margin_bottom", 16);

		detailContent.AddThemeConstantOverride("separation", 12);
		detailTopRow.AddThemeConstantOverride("separation", 10);

		ConfigureLabel(_detailTitleLabel, string.Empty, 24);
		_detailTitleLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ConfigureLabel(_detailBodyLabel, string.Empty, 16);
		_detailBodyLabel.SizeFlagsVertical = SizeFlags.ExpandFill;
		ConfigureLabel(_detailPositionLabel, string.Empty, 15);
		_detailPositionLabel.HorizontalAlignment = HorizontalAlignment.Center;

		_detailCloseButton.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewClose);
		_detailCloseButton.CustomMinimumSize = new Vector2(92, 34);
		_detailCloseButton.Pressed += CloseDetail;

		_detailPreviousButton.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewDetailsPrevious);
		_detailPreviousButton.CustomMinimumSize = new Vector2(116, 44);
		_detailPreviousButton.Pressed += () => ShowRelativeDetail(-1);
		_detailPreviousButton.AnchorLeft = 0f;
		_detailPreviousButton.AnchorTop = 0.5f;
		_detailPreviousButton.AnchorRight = 0f;
		_detailPreviousButton.AnchorBottom = 0.5f;
		_detailPreviousButton.Position = new Vector2(32, -22);

		_detailNextButton.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewDetailsNext);
		_detailNextButton.CustomMinimumSize = new Vector2(116, 44);
		_detailNextButton.Pressed += () => ShowRelativeDetail(1);
		_detailNextButton.AnchorLeft = 1f;
		_detailNextButton.AnchorTop = 0.5f;
		_detailNextButton.AnchorRight = 1f;
		_detailNextButton.AnchorBottom = 0.5f;
		_detailNextButton.Position = new Vector2(-148, -22);
	}

	private void ConfigureSortButton(DeckPreviewSort sort)
	{
		var button = _sortButtons[sort];
		button.Name = $"DeckPreviewSort{sort}";
		button.CustomMinimumSize = new Vector2(132, 36);
		button.Pressed += () => ApplySort(sort);
	}

	private void HandleDetailDimmerGuiInput(InputEvent input)
	{
		if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
		{
			CloseDetail();
		}
	}

	private void ApplySort(DeckPreviewSort sort)
	{
		if (_context != DeckPreviewContext.Deck && sort == DeckPreviewSort.Obtained)
		{
			return;
		}

		if (_sortPriority[0] == sort)
		{
			_ascending[sort] = !_ascending[sort];
		}
		else
		{
			_sortPriority.Remove(sort);
			_sortPriority.Insert(0, sort);
		}

		RefreshSortButtons();
		RefreshCards();
	}

	private void RefreshSortButtons()
	{
		foreach (var (sort, button) in _sortButtons)
		{
			var directionKey = _ascending[sort]
				? LocalizationKeys.DeckPreviewSortAscending
				: LocalizationKeys.DeckPreviewSortDescending;
			var marker = _ascending[sort] ? "↑" : "↓";
			var primary = _sortPriority[0] == sort ? "● " : string.Empty;
			button.Text = $"{primary}{GetSortLabel(sort)} {marker}";
			button.TooltipText = LocalizationService.Text(directionKey);
		}
	}

	private void ApplyContextSortAvailability()
	{
		if (!_sortButtons.TryGetValue(DeckPreviewSort.Obtained, out var obtainedButton))
		{
			return;
		}

		var showObtainedSort = _context == DeckPreviewContext.Deck;
		obtainedButton.Visible = showObtainedSort;
		if (showObtainedSort)
		{
			if (!_sortPriority.Contains(DeckPreviewSort.Obtained))
			{
				_sortPriority.Add(DeckPreviewSort.Obtained);
			}

			return;
		}

		_sortPriority.Remove(DeckPreviewSort.Obtained);
		if (_sortPriority.Count == 0)
		{
			_sortPriority.Add(DeckPreviewSort.Type);
		}
	}

	private void ResetSortPriorityForContext(DeckPreviewContext context)
	{
		_sortPriority.Clear();
		if (context == DeckPreviewContext.Deck)
		{
			_sortPriority.Add(DeckPreviewSort.Obtained);
			_sortPriority.Add(DeckPreviewSort.Type);
			_sortPriority.Add(DeckPreviewSort.Cost);
			_sortPriority.Add(DeckPreviewSort.Name);
			return;
		}

		_sortPriority.Add(DeckPreviewSort.Type);
		_sortPriority.Add(DeckPreviewSort.Cost);
		_sortPriority.Add(DeckPreviewSort.Name);
		_sortPriority.Add(DeckPreviewSort.Obtained);
	}

	private void RefreshCards()
	{
		foreach (var child in _grid.GetChildren())
		{
			child.Free();
		}

		_visibleCards = _deck.Select((card, index) => new DeckPreviewCard(card, index)).ToList();
		_visibleCards.Sort(CompareCards);

		for (var index = 0; index < _visibleCards.Count; index++)
		{
			_grid.AddChild(CreateCardButton(_visibleCards[index].Card, index));
		}

		_emptyLabel.Visible = _visibleCards.Count == 0;
		_scroll.Visible = _visibleCards.Count > 0;

		if (DetailOpen)
		{
			_detailIndex = Mathf.Clamp(_detailIndex, 0, _visibleCards.Count - 1);
			RefreshDetail();
		}
	}

	private int CompareCards(DeckPreviewCard left, DeckPreviewCard right)
	{
		foreach (var sort in _sortPriority)
		{
			var comparison = CompareBy(sort, left, right);
			if (comparison != 0)
			{
				return _ascending[sort] ? comparison : -comparison;
			}
		}

		return left.ObtainedOrder.CompareTo(right.ObtainedOrder);
	}

	private static int CompareBy(DeckPreviewSort sort, DeckPreviewCard left, DeckPreviewCard right)
	{
		return sort switch
		{
			DeckPreviewSort.Obtained => left.ObtainedOrder.CompareTo(right.ObtainedOrder),
			DeckPreviewSort.Type => left.Card.Kind.CompareTo(right.Card.Kind),
			DeckPreviewSort.Cost => left.Card.Cost.CompareTo(right.Card.Cost),
			DeckPreviewSort.Name => string.Compare(
				Localize(left.Card.NameKey),
				Localize(right.Card.NameKey),
				StringComparison.CurrentCulture
			),
			_ => 0,
		};
	}

	private Button CreateCardButton(DeckCardSnapshot card, int visibleIndex)
	{
		var state = card.IsUpgraded
			? LocalizationService.Text(LocalizationKeys.DeckPreviewStateUpgraded)
			: LocalizationService.Text(LocalizationKeys.DeckPreviewStateBase);
		var type = FormatKind(card.Kind);
		var target = FormatTarget(card.TargetType);
		var tags = FormatArchetypes(card.Archetypes);

		var button = CreatePreviewCardButton();
		button.Name = $"DeckCard_{card.InstanceId}";
		button.Text = string.Empty;
		button.TooltipText =
			$"{Localize(card.NameKey)}\n"
			+ $"{LocalizationService.Format(LocalizationKeys.BattleCardCost, card.Cost)} · {target}\n"
			+ $"{type} · {state}\n"
			+ $"{tags}\n\n"
			+ Localize(card.DescriptionKey);
		button.CustomMinimumSize = PreviewCardSize;
		button.Size = PreviewCardSize;
		button.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		button.MouseDefaultCursorShape = CursorShape.PointingHand;
		button.SetMeta("card_instance_id", card.InstanceId);
		button.Pressed += () => OpenDetail(visibleIndex);

		var frame = GetRequiredChild<TextureRect>(button, "CardFrame");
		frame.Texture = LoadTexture(GetCardFramePath(card.CardId));
		frame.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
		frame.StretchMode = TextureRect.StretchModeEnum.Scale;
		frame.MouseFilter = MouseFilterEnum.Ignore;

		var contentMargin = GetRequiredChild<MarginContainer>(button, "CardContentMargin");
		contentMargin.SetAnchorsPreset(LayoutPreset.FullRect);
		contentMargin.SetOffsetsPreset(LayoutPreset.FullRect);
		contentMargin.MouseFilter = MouseFilterEnum.Ignore;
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
		art.CustomMinimumSize = PreviewCardArtSize;
		art.MouseFilter = MouseFilterEnum.Ignore;

		ConfigureCenteredLabel(title, Localize(card.NameKey), 18);
		ConfigureCenteredLabel(cost, FormatPreviewCardCost(card.Cost), 17);
		ConfigureCardEffectLabel(effectText, FormatPreviewCardEffectText(card.DescriptionKey), 9);
		return button;
	}

	private Button CreatePreviewCardButton()
	{
		if (_cardButtonScene is null)
		{
			LoadCardButtonScene();
		}

		if (_cardButtonScene?.Instantiate() is Button button)
		{
			return button;
		}

		GD.PushError($"[DeckPreviewOverlay] Missing card button scene: {BattleHud.HandCardButtonScenePath}");
		return new Button();
	}

	private void SetUpgradePreview(bool pressed)
	{
		_showUpgradePreview = pressed;
		if (DetailOpen)
		{
			RefreshDetail();
		}
	}

	private void OpenDetail(int visibleIndex)
	{
		if (!Visible || visibleIndex < 0 || visibleIndex >= _visibleCards.Count)
		{
			return;
		}

		_detailIndex = visibleIndex;
		_detailLayer.Visible = true;
		_detailLayer.MoveToFront();
		ApplyResponsiveDetailPanel();
		RefreshDetail();
		_detailCloseButton.CallDeferred(Control.MethodName.GrabFocus);
	}

	private void CloseDetail()
	{
		if (_detailLayer is null || !_detailLayer.Visible)
		{
			return;
		}

		_detailLayer.Visible = false;
		RestoreCardFocus();
	}

	private void ShowRelativeDetail(int offset)
	{
		if (!DetailOpen || _visibleCards.Count == 0)
		{
			return;
		}

		_detailIndex = (_detailIndex + offset + _visibleCards.Count) % _visibleCards.Count;
		RefreshDetail();
	}

	private void RefreshDetail()
	{
		if (!DetailOpen || _visibleCards.Count == 0 || _detailIndex < 0)
		{
			return;
		}

		var card = _visibleCards[_detailIndex].Card;
		var state = card.IsUpgraded
			? LocalizationService.Text(LocalizationKeys.DeckPreviewStateUpgraded)
			: LocalizationService.Text(LocalizationKeys.DeckPreviewStateBase);
		var upgradeNote = _showUpgradePreview && !card.IsUpgraded
			? LocalizationService.Text(LocalizationKeys.DeckPreviewUpgradePreviewNotice)
			: LocalizationService.Text(LocalizationKeys.DeckPreviewUpgradePreviewOff);

		_detailTitleLabel.Text = Localize(card.NameKey);
		_detailBodyLabel.Text =
			$"{LocalizationService.Format(LocalizationKeys.BattleCardCost, card.Cost)} · {FormatKind(card.Kind)} · {state}\n"
			+ $"{FormatTarget(card.TargetType)}\n"
			+ $"{LocalizationService.Text(LocalizationKeys.DeckPreviewArchetypes)}: {FormatArchetypes(card.Archetypes)}\n"
			+ $"{LocalizationService.Text(LocalizationKeys.DeckPreviewEffect)}: {Localize(card.DescriptionKey)}\n"
			+ $"{LocalizationService.Text(LocalizationKeys.DeckPreviewCardInstance)}: {card.InstanceId}\n\n"
			+ upgradeNote;
		_detailPositionLabel.Text = LocalizationService.Format(
			LocalizationKeys.DeckPreviewDetailsPosition,
			_detailIndex + 1,
			_visibleCards.Count
		);
	}

	private void RestoreCardFocus()
	{
		if (_grid is null || _detailIndex < 0 || _detailIndex >= _grid.GetChildCount())
		{
			_closeButton?.CallDeferred(Control.MethodName.GrabFocus);
			return;
		}

		_grid.GetChild<Button>(_detailIndex)?.CallDeferred(Control.MethodName.GrabFocus);
	}

	private void RefreshColumns()
	{
		var availableWidth = Mathf.Max(320f, Size.X - 84f);
		_grid.Columns = Mathf.Clamp(Mathf.FloorToInt(availableWidth / MinimumCardWidth), 2, MaximumColumns);
	}

	private void ApplyResponsiveDetailPanel()
	{
		if (_detailPanel is null)
		{
			return;
		}

		var viewportSize = GetViewportRect().Size;
		var panelSize = new Vector2(
			Mathf.Min(DetailPanelBaseSize.X, Mathf.Max(320f, viewportSize.X - DetailPanelMargin * 2f)),
			Mathf.Min(DetailPanelBaseSize.Y, Mathf.Max(240f, viewportSize.Y - DetailPanelMargin * 2f))
		);
		_detailPanel.CustomMinimumSize = panelSize;
		_detailPanel.OffsetLeft = -panelSize.X / 2f;
		_detailPanel.OffsetTop = -panelSize.Y / 2f;
		_detailPanel.OffsetRight = panelSize.X / 2f;
		_detailPanel.OffsetBottom = panelSize.Y / 2f;
	}

	private static string GetSortLabel(DeckPreviewSort sort)
	{
		var key = sort switch
		{
			DeckPreviewSort.Obtained => LocalizationKeys.DeckPreviewSortObtained,
			DeckPreviewSort.Type => LocalizationKeys.DeckPreviewSortType,
			DeckPreviewSort.Cost => LocalizationKeys.DeckPreviewSortCost,
			DeckPreviewSort.Name => LocalizationKeys.DeckPreviewSortName,
			_ => LocalizationKeys.DeckPreviewSortObtained,
		};
		return LocalizationService.Text(key);
	}

	private static string GetContextTitle(DeckPreviewContext context)
	{
		var contextKey = context switch
		{
			DeckPreviewContext.DrawPile => LocalizationKeys.DeckPreviewContextDraw,
			DeckPreviewContext.DiscardPile => LocalizationKeys.DeckPreviewContextDiscard,
			_ => LocalizationKeys.DeckPreviewContextDeck,
		};
		return $"{LocalizationService.Text(LocalizationKeys.DeckPreviewTitle)} · {LocalizationService.Text(contextKey)}";
	}

	private static string GetContextHint(DeckPreviewContext context)
	{
		return context switch
		{
			DeckPreviewContext.DrawPile => LocalizationService.Text(LocalizationKeys.DeckPreviewDrawOrderHidden),
			DeckPreviewContext.DiscardPile => LocalizationService.Text(LocalizationKeys.DeckPreviewContextDiscard),
			_ => LocalizationService.Text(LocalizationKeys.DeckPreviewContextDeck),
		};
	}

	private static string FormatArchetypes(IReadOnlyList<CardArchetype> archetypes)
	{
		return archetypes.Count == 0
			? "--"
			: string.Join(" / ", archetypes.Select(FormatArchetype));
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

	private static string FormatTarget(CardTargetType targetType)
	{
		return targetType switch
		{
			CardTargetType.Enemy => LocalizationService.Text(LocalizationKeys.BattleTargetEnemy),
			CardTargetType.Self => LocalizationService.Text(LocalizationKeys.BattleTargetSelf),
			_ => LocalizationService.Text(LocalizationKeys.BattleTargetNone),
		};
	}

	private static string FormatPreviewCardCost(int cost)
	{
		return cost.ToString();
	}

	private static string FormatPreviewCardEffectText(string descriptionKey)
	{
		var description = Localize(descriptionKey)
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

	private static string FormatKind(CardKind kind)
	{
		return kind switch
		{
			CardKind.Dark => LocalizationService.Text(LocalizationKeys.DeckPreviewStateDark),
			CardKind.Echo => LocalizationService.Text(LocalizationKeys.DeckPreviewStateEcho),
			_ => LocalizationService.Text(LocalizationKeys.DeckPreviewStateNormal),
		};
	}

	private static string Localize(string key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return "--";
		}

		var translated = LocalizationService.Text(key);
		return string.Equals(translated, key, StringComparison.Ordinal)
			? key.Split('.', StringSplitOptions.RemoveEmptyEntries).Reverse().FirstOrDefault() ?? key
			: translated;
	}

	private static void ConfigureLabel(Label label, string text, int fontSize)
	{
		label.Text = text;
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.AddThemeFontSizeOverride("font_size", fontSize);
		label.AddThemeColorOverride("font_color", FrostText);
	}

	private static void ConfigureCenteredLabel(Label label, string text, int fontSize)
	{
		ConfigureLabel(label, text, fontSize);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.VerticalAlignment = VerticalAlignment.Center;
	}

	private static void ConfigureCardEffectLabel(Label label, string text, int fontSize)
	{
		ConfigureCenteredLabel(label, text, fontSize);
		label.AutowrapMode = TextServer.AutowrapMode.Off;
		label.ClipText = true;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
	}

	private static StyleBoxFlat CreatePanelStyle()
	{
		var style = new StyleBoxFlat
		{
			BgColor = PanelColor,
			BorderColor = BorderColor,
		};
		style.SetBorderWidthAll(2);
		style.SetCornerRadiusAll(8);
		return style;
	}

	private static StyleBoxFlat CreateDetailStyle()
	{
		var style = CreatePanelStyle();
		style.BgColor = DetailColor;
		return style;
	}

	private void LoadCardButtonScene()
	{
		_cardButtonScene = ResourceLoader.Load<PackedScene>(BattleHud.HandCardButtonScenePath);
		if (_cardButtonScene is null)
		{
			GD.PushError($"[DeckPreviewOverlay] Could not load card button scene: {BattleHud.HandCardButtonScenePath}");
		}
	}

	private void LoadCombatArtManifest()
	{
		_isCombatArtManifestLoaded = false;

		if (!FileAccess.FileExists(BattleHud.CombatArtManifestPath))
		{
			GD.PushError($"[DeckPreviewOverlay] Combat art manifest not found: {BattleHud.CombatArtManifestPath}");
			return;
		}

		using var file = FileAccess.Open(BattleHud.CombatArtManifestPath, FileAccess.ModeFlags.Read);
		if (file is null)
		{
			GD.PushError($"[DeckPreviewOverlay] Could not open combat art manifest: {BattleHud.CombatArtManifestPath}");
			return;
		}

		if (!TryParseCombatArtManifest(file.GetAsText(), out var manifest))
		{
			GD.PushError($"[DeckPreviewOverlay] Invalid combat art manifest: {BattleHud.CombatArtManifestPath}");
			return;
		}

		_cardResources = new Dictionary<string, string>(manifest.Cards);
		_uiResources = new Dictionary<string, string>(manifest.Ui);
		_isCombatArtManifestLoaded = true;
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
			var cards = ReadManifestCategory(root, "cards");
			var ui = ReadManifestCategory(root, "ui");

			if (cards.Count == 0 || ui.Count == 0)
			{
				return false;
			}

			manifest = new CombatArtResourceManifest(cards, ui);
			return true;
		}
		catch (JsonException exception)
		{
			GD.Print($"[DeckPreviewOverlay] Combat art manifest parse error: {exception.Message}");
			return false;
		}
		catch (InvalidOperationException exception)
		{
			GD.Print($"[DeckPreviewOverlay] Combat art manifest invalid shape: {exception.Message}");
			return false;
		}
	}

	private static Dictionary<string, string> ReadManifestCategory(JsonElement root, string propertyName)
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

	private Texture2D LoadCardTexture(string cardId)
	{
		return LoadTexture(GetResource(_cardResources, cardId, "cards"));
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

	private string GetUiResource(string id)
	{
		return GetResource(_uiResources, id, "ui");
	}

	private string GetResource(IReadOnlyDictionary<string, string> resources, string id, string categoryName)
	{
		if (_isCombatArtManifestLoaded
			&& !string.IsNullOrWhiteSpace(id)
			&& resources.TryGetValue(id, out var path)
			&& !string.IsNullOrWhiteSpace(path))
		{
			return path;
		}

		GD.PushError($"[DeckPreviewOverlay] Missing combat art resource mapping: {categoryName}.{id}");
		return string.Empty;
	}

	private static Texture2D LoadTexture(string path)
	{
		return string.IsNullOrWhiteSpace(path)
			? null
			: ResourceLoader.Load<Texture2D>(path);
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

	private T GetRequiredNode<T>(NodePath path)
		where T : class
	{
		var node = GetNodeOrNull<T>(path);
		if (node is null)
		{
			GD.PushError($"[DeckPreviewOverlay] Missing required {typeof(T).Name} at path: {path}");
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
		IReadOnlyDictionary<string, string> Cards,
		IReadOnlyDictionary<string, string> Ui
	);

	private enum DeckPreviewSort
	{
		Obtained,
		Type,
		Cost,
		Name,
	}

	private sealed record DeckPreviewCard(DeckCardSnapshot Card, int ObtainedOrder);
}
