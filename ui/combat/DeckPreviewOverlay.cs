using System;
using System.Collections.Generic;
using System.Linq;
using EarthcoreEchoes.Core.Combat;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// F022 长期牌组只读预览。
/// 只消费 Runtime 快照；排序、详情和升级提示仅改变本地展示，不修改牌组或战斗状态。
/// </summary>
public partial class DeckPreviewOverlay : Control
{
    private const float MinimumCardWidth = 176f;
    private const int MaximumColumns = 6;

    private static readonly Color OverlayColor = new(0.015f, 0.02f, 0.028f, 0.94f);
    private static readonly Color PanelColor = new(0.07f, 0.08f, 0.095f, 0.98f);
    private static readonly Color BorderColor = new(0.42f, 0.5f, 0.58f, 0.9f);
    private static readonly Color DetailColor = new(0.025f, 0.028f, 0.036f, 0.97f);
    private static readonly Color FrostText = new(0.84f, 0.94f, 1f, 1f);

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
    private bool _showUpgradePreview;
    private int _detailIndex = -1;
    private Button _closeButton;
    private Label _titleLabel;
    private Label _summaryLabel;
    private Label _emptyLabel;
    private ScrollContainer _scroll;
    private GridContainer _grid;
    private CheckButton _upgradePreviewToggle;
    private Control _detailLayer;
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

    public bool DetailOpen => _detailLayer?.Visible == true;

    public string DetailCardInstanceId =>
        DetailOpen && _detailIndex >= 0 && _detailIndex < _visibleCards.Count
            ? _visibleCards[_detailIndex].Card.InstanceId
            : string.Empty;

    public bool ShowUpgradePreview => _showUpgradePreview;

    public string FirstVisibleCardInstanceId =>
        _grid?.GetChildCount() > 0
        && _grid.GetChild(0).GetMeta("card_instance_id").AsString() is { Length: > 0 } instanceId
            ? instanceId
            : string.Empty;

    public override void _Ready()
    {
        BuildLayout();
        Visible = false;
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized && _grid is not null)
        {
            RefreshColumns();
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
        _deck = deck ?? Array.Empty<DeckCardSnapshot>();
        _titleLabel.Text = LocalizationService.Text(LocalizationKeys.DeckPreviewTitle);
        _summaryLabel.Text = LocalizationService.Format(
            LocalizationKeys.DeckPreviewSummary,
            _deck.Count,
            layer,
            gold,
            heat
        );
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

    private void BuildLayout()
    {
        Name = "DeckPreviewOverlay";
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        ProcessMode = ProcessModeEnum.Always;

        var background = new ColorRect
        {
            Name = "DeckPreviewBackground",
            Color = OverlayColor,
            MouseFilter = MouseFilterEnum.Stop,
        };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        background.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(background);

        var margin = new MarginContainer { Name = "DeckPreviewMargin" };
        margin.SetAnchorsPreset(LayoutPreset.FullRect);
        margin.SetOffsetsPreset(LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 24);
        margin.AddThemeConstantOverride("margin_top", 18);
        margin.AddThemeConstantOverride("margin_right", 24);
        margin.AddThemeConstantOverride("margin_bottom", 18);
        AddChild(margin);

        var panel = new PanelContainer { Name = "DeckPreviewPanel" };
        panel.AddThemeStyleboxOverride("panel", CreatePanelStyle());
        margin.AddChild(panel);

        var contentMargin = new MarginContainer();
        contentMargin.AddThemeConstantOverride("margin_left", 18);
        contentMargin.AddThemeConstantOverride("margin_top", 14);
        contentMargin.AddThemeConstantOverride("margin_right", 18);
        contentMargin.AddThemeConstantOverride("margin_bottom", 14);
        panel.AddChild(contentMargin);

        var column = new VBoxContainer { Name = "DeckPreviewContent" };
        column.AddThemeConstantOverride("separation", 10);
        contentMargin.AddChild(column);

        var topRow = new HBoxContainer { Name = "DeckPreviewTopRow" };
        topRow.AddThemeConstantOverride("separation", 12);
        _closeButton = new Button
        {
            Name = "DeckPreviewCloseButton",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewClose),
            CustomMinimumSize = new Vector2(92, 38),
        };
        _closeButton.Pressed += Close;
        _titleLabel = CreateLabel("DeckPreviewTitle", LocalizationService.Text(LocalizationKeys.DeckPreviewTitle), 26);
        _titleLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _summaryLabel = CreateLabel("DeckPreviewSummary", string.Empty, 15);
        _summaryLabel.HorizontalAlignment = HorizontalAlignment.Right;
        topRow.AddChild(_closeButton);
        topRow.AddChild(_titleLabel);
        topRow.AddChild(_summaryLabel);
        column.AddChild(topRow);

        var sortRow = new HFlowContainer { Name = "DeckPreviewSortRow" };
        sortRow.AddThemeConstantOverride("h_separation", 8);
        sortRow.AddThemeConstantOverride("v_separation", 6);
        AddSortButton(sortRow, DeckPreviewSort.Obtained);
        AddSortButton(sortRow, DeckPreviewSort.Type);
        AddSortButton(sortRow, DeckPreviewSort.Cost);
        AddSortButton(sortRow, DeckPreviewSort.Name);
        column.AddChild(sortRow);

        _upgradePreviewToggle = new CheckButton
        {
            Name = "DeckPreviewUpgradeToggle",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewShowUpgrades),
        };
        _upgradePreviewToggle.Toggled += SetUpgradePreview;
        column.AddChild(_upgradePreviewToggle);

        _scroll = new ScrollContainer
        {
            Name = "DeckPreviewScroll",
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        _grid = new GridContainer
        {
            Name = "DeckPreviewGrid",
            Columns = 5,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };
        _grid.AddThemeConstantOverride("h_separation", 12);
        _grid.AddThemeConstantOverride("v_separation", 12);
        _scroll.AddChild(_grid);
        column.AddChild(_scroll);

        _emptyLabel = CreateLabel(
            "DeckPreviewEmpty",
            LocalizationService.Text(LocalizationKeys.DeckPreviewEmpty),
            20
        );
        _emptyLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _emptyLabel.VerticalAlignment = VerticalAlignment.Center;
        _emptyLabel.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(_emptyLabel);

        BuildDetailLayer();
    }

    private void BuildDetailLayer()
    {
        _detailLayer = new Control
        {
            Name = "DeckPreviewDetailLayer",
            Visible = false,
            MouseFilter = MouseFilterEnum.Stop,
        };
        _detailLayer.SetAnchorsPreset(LayoutPreset.FullRect);
        _detailLayer.SetOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_detailLayer);

        var dimmer = new ColorRect
        {
            Name = "DeckPreviewDetailDimmer",
            Color = new Color(0f, 0f, 0f, 0.55f),
            MouseFilter = MouseFilterEnum.Stop,
        };
        dimmer.SetAnchorsPreset(LayoutPreset.FullRect);
        dimmer.SetOffsetsPreset(LayoutPreset.FullRect);
        dimmer.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                CloseDetail();
            }
        };
        _detailLayer.AddChild(dimmer);

        var panel = new PanelContainer
        {
            Name = "DeckPreviewDetailPanel",
            CustomMinimumSize = new Vector2(520, 420),
            MouseFilter = MouseFilterEnum.Stop,
        };
        panel.AddThemeStyleboxOverride("panel", CreateDetailStyle());
        panel.SetAnchorsPreset(LayoutPreset.Center);
        panel.SetOffsetsPreset(LayoutPreset.Center);
        panel.Position = new Vector2(-260, -210);
        _detailLayer.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_top", 16);
        margin.AddThemeConstantOverride("margin_right", 18);
        margin.AddThemeConstantOverride("margin_bottom", 16);
        panel.AddChild(margin);

        var column = new VBoxContainer { Name = "DeckPreviewDetailContent" };
        column.AddThemeConstantOverride("separation", 12);
        margin.AddChild(column);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 10);
        _detailTitleLabel = CreateLabel("DeckPreviewDetailTitle", string.Empty, 24);
        _detailTitleLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _detailCloseButton = new Button
        {
            Name = "DeckPreviewDetailCloseButton",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewClose),
            CustomMinimumSize = new Vector2(92, 34),
        };
        _detailCloseButton.Pressed += CloseDetail;
        topRow.AddChild(_detailTitleLabel);
        topRow.AddChild(_detailCloseButton);
        column.AddChild(topRow);

        _detailBodyLabel = CreateLabel("DeckPreviewDetailBody", string.Empty, 16);
        _detailBodyLabel.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(_detailBodyLabel);

        _detailPositionLabel = CreateLabel("DeckPreviewDetailPosition", string.Empty, 15);
        _detailPositionLabel.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(_detailPositionLabel);

        _detailPreviousButton = new Button
        {
            Name = "DeckPreviewDetailPreviousButton",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewDetailsPrevious),
            CustomMinimumSize = new Vector2(116, 44),
        };
        _detailPreviousButton.Pressed += () => ShowRelativeDetail(-1);
        _detailPreviousButton.AnchorLeft = 0f;
        _detailPreviousButton.AnchorTop = 0.5f;
        _detailPreviousButton.AnchorRight = 0f;
        _detailPreviousButton.AnchorBottom = 0.5f;
        _detailPreviousButton.Position = new Vector2(32, -22);
        _detailLayer.AddChild(_detailPreviousButton);

        _detailNextButton = new Button
        {
            Name = "DeckPreviewDetailNextButton",
            Text = LocalizationService.Text(LocalizationKeys.DeckPreviewDetailsNext),
            CustomMinimumSize = new Vector2(116, 44),
        };
        _detailNextButton.Pressed += () => ShowRelativeDetail(1);
        _detailNextButton.AnchorLeft = 1f;
        _detailNextButton.AnchorTop = 0.5f;
        _detailNextButton.AnchorRight = 1f;
        _detailNextButton.AnchorBottom = 0.5f;
        _detailNextButton.Position = new Vector2(-148, -22);
        _detailLayer.AddChild(_detailNextButton);
    }

    private void AddSortButton(HFlowContainer row, DeckPreviewSort sort)
    {
        var button = new Button
        {
            Name = $"DeckPreviewSort{sort}",
            CustomMinimumSize = new Vector2(132, 36),
        };
        button.Pressed += () => ApplySort(sort);
        _sortButtons[sort] = button;
        row.AddChild(button);
    }

    private void ApplySort(DeckPreviewSort sort)
    {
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

        var button = new Button
        {
            Name = $"DeckCard_{card.InstanceId}",
            Text =
                $"{Localize(card.NameKey)}\n"
                + $"{LocalizationService.Format(LocalizationKeys.BattleCardCost, card.Cost)} · {target}\n"
                + $"{type} · {state}\n"
                + $"{tags}\n\n"
                + Localize(card.DescriptionKey),
            TooltipText = card.InstanceId,
            CustomMinimumSize = new Vector2(MinimumCardWidth, 220),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
        };
        button.SetMeta("card_instance_id", card.InstanceId);
        button.Pressed += () => OpenDetail(visibleIndex);
        button.AddThemeFontSizeOverride("font_size", 14);
        button.AddThemeColorOverride("font_color", FrostText);
        button.AddThemeStyleboxOverride("normal", CreateCardStyle(card.Kind));
        return button;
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

    private static string FormatTarget(CardTargetType targetType)
    {
        return targetType switch
        {
            CardTargetType.Enemy => LocalizationService.Text(LocalizationKeys.BattleTargetEnemy),
            CardTargetType.Self => LocalizationService.Text(LocalizationKeys.BattleTargetSelf),
            _ => LocalizationService.Text(LocalizationKeys.BattleTargetNone),
        };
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

    private static Label CreateLabel(string name, string text, int fontSize)
    {
        var label = new Label
        {
            Name = name,
            Text = text,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", FrostText);
        return label;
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

    private static StyleBoxFlat CreateCardStyle(CardKind kind)
    {
        var style = new StyleBoxFlat
        {
            BgColor = kind switch
            {
                CardKind.Dark => new Color(0.24f, 0.035f, 0.05f, 0.98f),
                CardKind.Echo => new Color(0.045f, 0.18f, 0.27f, 0.98f),
                _ => new Color(0.12f, 0.14f, 0.17f, 0.98f),
            },
            BorderColor = kind switch
            {
                CardKind.Dark => new Color(0.8f, 0.11f, 0.16f, 0.95f),
                CardKind.Echo => new Color(0.24f, 0.68f, 0.94f, 0.95f),
                _ => BorderColor,
            },
            ContentMarginLeft = 12,
            ContentMarginTop = 12,
            ContentMarginRight = 12,
            ContentMarginBottom = 12,
        };
        style.SetBorderWidthAll(2);
        style.SetCornerRadiusAll(7);
        return style;
    }

    private enum DeckPreviewSort
    {
        Obtained,
        Type,
        Cost,
        Name,
    }

    private sealed record DeckPreviewCard(DeckCardSnapshot Card, int ObtainedOrder);
}
