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
    private const string DefaultThemePath = "res://ui/common/default_theme.tres";
    private const string BackgroundTexturePath = "res://assets/ui/placeholders/combat/battle_cave_background_placeholder.png";
    private const string PlayerTexturePath = "res://assets/ui/placeholders/combat/player_explorer_placeholder.png";
    private const string EnemyTexturePath = "res://assets/ui/placeholders/combat/enemy_heat_rock_worm_placeholder.png";
    private const string IceBladeCardArtPath = "res://assets/ui/placeholders/combat/card_ice_blade_placeholder.png";
    private const string IceShieldCardArtPath = "res://assets/ui/placeholders/combat/card_ice_shield_placeholder.png";
    private const string IceBreathCardArtPath = "res://assets/ui/placeholders/combat/card_ice_breath_placeholder.png";
    private const string WaterFlowCardArtPath = "res://assets/ui/placeholders/combat/card_water_wave_placeholder.png";

    private readonly CombatRuntime _runtime = new();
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
    private Label _deckStatusLabel;
    private Label _feedbackLabel;
    private GridContainer _handGrid;
    private Button _endTurnButton;
    private CombatSnapshot _snapshot;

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
    /// 反馈文本，供 Godot 冒烟验证读取。
    /// </summary>
    public string FeedbackText => _feedbackLabel?.Text ?? string.Empty;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        BuildLayout();
        StartCombat(DefaultSeed);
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
    /// 冒烟验证入口：请求结束回合。
    /// </summary>
    public void EndTurnForSmokeTest()
    {
        RequestEndTurn();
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

        var margin = new MarginContainer();
        FillRect(margin);
        margin.AddThemeConstantOverride("margin_left", 20);
        margin.AddThemeConstantOverride("margin_top", 18);
        margin.AddThemeConstantOverride("margin_right", 20);
        margin.AddThemeConstantOverride("margin_bottom", 18);
        AddChild(margin);

        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddChild(scroll);

        var root = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        root.AddThemeConstantOverride("separation", 12);
        scroll.AddChild(root);

        BuildHeader(root);
        BuildCombatRows(root);
        BuildHandPanel(root);
        BuildFeedback(root);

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

    private void BuildCombatRows(VBoxContainer root)
    {
        var combatRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        combatRow.AddThemeConstantOverride("separation", 12);
        root.AddChild(combatRow);

        combatRow.AddChild(CreateActorPanel(
            "Explorer",
            PlayerTexturePath,
            out _playerStatusLabel
        ));
        combatRow.AddChild(CreateActorPanel(
            "Heat Rock Worm",
            EnemyTexturePath,
            out _enemyStatusLabel
        ));
    }

    private Control CreateActorPanel(string title, string texturePath, out Label statusLabel)
    {
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(260, 150),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_bottom", 10);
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
        _snapshot = snapshot;
        _phaseLabel.Text = $"Turn {snapshot.TurnNumber} / {snapshot.Phase} / {snapshot.Outcome}";
        _playerStatusLabel.Text = $"Turn {snapshot.TurnNumber}\nHP {snapshot.Player.Health}/{snapshot.Player.MaxHealth}\nBlock {snapshot.Player.Block}\nAP {snapshot.Player.ActionPoints}/{snapshot.Player.MaxActionPoints}";
        _enemyStatusLabel.Text = FormatEnemyStatus(snapshot);
        _deckStatusLabel.Text = $"Draw {snapshot.DrawPileCount} / Discard {snapshot.DiscardPileCount}";
        _endTurnButton.Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn;

        RefreshHand(snapshot);
    }

    private string FormatEnemyStatus(CombatSnapshot snapshot)
    {
        if (snapshot.Enemies.Count == 0)
        {
            return "No enemies.";
        }

        var enemy = snapshot.Enemies[0];
        return $"HP {enemy.Health}/{enemy.MaxHealth}\nBlock {enemy.Block}\nFreeze {enemy.FreezeStacks}\nIntent {enemy.IntentId} {enemy.IntentDamage}";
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
            CustomMinimumSize = new Vector2(148, 184),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Disabled = snapshot.Outcome != CombatOutcome.InProgress || snapshot.Phase != CombatPhase.PlayerTurn
        };
        button.AddChild(CreateCardContent(card, cardName));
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
            CustomMinimumSize = new Vector2(104, 96),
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

    private void RequestPlayCard(CardCombatSnapshot card)
    {
        var targetId = card.TargetType == CardTargetType.Enemy && _snapshot.Enemies.Count > 0
            ? _snapshot.Enemies[0].Id
            : string.Empty;
        ApplyRuntimeResult(_runtime.PlayCard(card.InstanceId, targetId));
    }

    private void RequestEndTurn()
    {
        ApplyRuntimeResult(_runtime.EndTurn());
    }

    private void ApplyRuntimeResult(CombatRuntimeResult result)
    {
        ApplySnapshot(result.Snapshot);

        if (!result.Accepted)
        {
            SetFeedback($"Rejected: {result.RejectionReason}");
            return;
        }

        SetFeedback(FormatEvents(result.Events));
    }

    private string FormatEvents(IReadOnlyList<CombatEvent> events)
    {
        if (events.Count == 0)
        {
            return "Resolved.";
        }

        return string.Join("  |  ", events.Select(item => $"{item.Type}:{item.Amount}"));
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
        _handGrid.Columns = width < 760.0f ? 2 : 5;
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
