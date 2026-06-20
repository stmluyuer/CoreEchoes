using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using EarthcoreEchoes.Game.Combat;

/// <summary>
/// 运行时调试控制台。
/// 作为全局 autoload，按 <c>console</c> 输入动作下拉调出；提供只读命令，
/// 不绕过 Runtime 修改权威状态，符合 Debug 控制台设计的数据边界约束。
/// </summary>
public partial class RuntimeConsole : CanvasLayer
{
    // 终端配色，偏向Ubuntu配色
    private static readonly Color BackgroundColor = new("#300a24f2");
    private static readonly Color BorderColor = new("#5e2750");
    private static readonly Color ForegroundColor = new("#eeeeec");
    private static readonly Color PromptColor = new("#4e9a06");
    //private static readonly Color PathColor = new("#3465a4");

    private const string PromptText = "dev@coreechoes";

    // 控制台统一字号，比默认大一些以便运行时阅读。
    private const int FontSize = 20;
    private const int CompactFontSize = 16;
    private const int MaxLogEntries = 200;
    private const int MaxEventEntries = 200;
    private const int DefaultEventsCount = 10;
    private const int DefaultLogsCount = 20;
    private const bool TraceEnabled = false;
    private const bool AllowMutatingCommands = false;
    private const bool ConsoleEnabledInExport = false;

    private Control _root;
    private PanelContainer _panel;
    private RichTextLabel _output;
    private LineEdit _input;
    private bool _consoleVisible;
    private bool _consoleEnabled;
    private Font _monoFont;
    private int _currentFontSize = FontSize;
    private IRuntimeDebugProvider _debugProvider;

    private readonly Dictionary<string, RuntimeConsoleCommand> _commands = new();
    private readonly List<RuntimeConsoleLogEntry> _logs = new();
    private readonly List<RuntimeConsoleEventEntry> _events = new();
    private readonly List<string> _history = new();
    private readonly List<string> _printedLines = new();
    private int _historyCursor = -1;

    /// <summary>
    /// 控制台当前是否可见
    /// <remarks>供测试与其他系统查询，避免重复处理输入。</remarks>
    /// </summary>
    public bool IsConsoleVisible => _consoleVisible;

    public bool IsConsoleEnabled => _consoleEnabled;

    public string OutputTextForSmokeTest => string.Join("\n", _printedLines);

    public int HistoryCountForSmokeTest => _history.Count;
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;  // 始终处理
        Layer = 128;
        _consoleEnabled = ShouldEnableConsole();
        
        // 构建UI
        BuildUi();
        // 注册内置命令
        RegisterBuiltinCommands();
        SetConsoleVisible(false);  // 默认隐藏

        if (!InputMap.HasAction(InputActions.Console))
        {
            GD.PushWarning($"InputMap action is missing: {InputActions.Console}");
        }

        AppendLog(RuntimeConsoleLogLevel.Info, "console", _consoleEnabled
            ? "runtime console enabled"
            : "runtime console disabled for export build");
    }
    
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed(InputActions.Console))
        {
            if (!_consoleEnabled)
            {
                AppendLog(RuntimeConsoleLogLevel.Warn, "console", "console toggle ignored because diagnostics are disabled");
                GetViewport().SetInputAsHandled();
                return;
            }

            Toggle();
            GetViewport().SetInputAsHandled();
        }
        
        if (_consoleVisible && @event.IsActionPressed(InputActions.Cancel))
        {
            SetConsoleVisible(false);
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>
    /// 切换控制台显隐。
    /// </summary>
    public void Toggle() => SetConsoleVisible(!_consoleVisible);

    /// <summary>
    /// 注册当前活跃 Runtime 的只读诊断来源。
    /// </summary>
    public void RegisterDebugProvider(IRuntimeDebugProvider provider)
    {
        _debugProvider = provider;
        AppendLog(RuntimeConsoleLogLevel.Info, "runtime", provider is null
            ? "debug provider cleared"
            : $"debug provider registered: {provider.ProviderName}");
    }

    /// <summary>
    /// 取消指定诊断来源，避免场景退出后控制台继续读取旧 Runtime。
    /// </summary>
    public void UnregisterDebugProvider(IRuntimeDebugProvider provider)
    {
        if (provider is null || !ReferenceEquals(_debugProvider, provider))
        {
            return;
        }

        AppendLog(RuntimeConsoleLogLevel.Info, "runtime", $"debug provider unregistered: {provider.ProviderName}");
        _debugProvider = null;
    }

    /// <summary>
    /// 记录 Runtime / Core 事件摘要，供 events 命令查看。
    /// </summary>
    public void RecordRuntimeEvents(IReadOnlyList<EarthcoreEchoes.Core.Combat.CombatEvent> events, string source)
    {
        if (events is null || events.Count == 0)
        {
            return;
        }

        foreach (var item in events)
        {
            AppendEvent(new RuntimeConsoleEventEntry(
                Time.GetTicksMsec(),
                string.IsNullOrWhiteSpace(source) ? "runtime" : source,
                item.Type.ToString(),
                item.Amount,
                item.SourceCardInstanceId ?? string.Empty,
                item.TargetId ?? string.Empty,
                string.Empty,
                FormatCombatEvent(item)
            ));
        }
    }

    /// <summary>
    /// 执行一行命令并返回是否命中已注册命令。行为与回车提交一致。
    /// </summary>
    /// <param name="line">命令行文本，例如 <c>"echo hello"</c>。</param>
    /// <returns>命中已注册命令返回 true；空行或未知命令返回 false。</returns>
    public bool Execute(string line)
    {
        string trimmed = (line ?? string.Empty).Trim();
        Print($"[color=#4e9a06]{PromptText}[/color]:[color=#3465a4]~[/color]$ {trimmed}");

        if (trimmed.Length == 0)
        {
            return false;
        }

        string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string command = parts[0].ToLowerInvariant();
        string[] commandArgs = parts.Length > 1 ? parts[1..] : Array.Empty<string>();
        AddHistory(trimmed);
        AppendLog(RuntimeConsoleLogLevel.Info, "console", $"command executed: {command}");

        if (_commands.TryGetValue(command, out var registeredCommand))
        {
            string result;
            try
            {
                result = registeredCommand.Handler(commandArgs);
            }
            catch (Exception exception)
            {
                result = $"[color=#cc0000]command failed:[/color] {Sanitize(exception.Message)}";
                AppendLog(RuntimeConsoleLogLevel.Error, "console", $"command failed: {command}");
            }

            if (!string.IsNullOrEmpty(result))
            {
                Print(result);
            }

            return true;
        }

        Print($"[color=#cc0000]command not found:[/color] {command}");
        AppendLog(RuntimeConsoleLogLevel.Warn, "console", $"unknown command: {command}");
        return false;
    }

    /// <summary>
    /// 把一行文本追加到控制台输出区。
    /// </summary>
    /// <param name="line">要追加的文本，支持富文本格式。</param>
    public void Print(string line)
    {
        var sanitized = Sanitize(line);
        _printedLines.Add(sanitized);
        _output?.AppendText(sanitized + "\n");
    }

    private void SetConsoleVisible(bool value)
    {
        if (value && !_consoleEnabled)
        {
            return;
        }

        _consoleVisible = value;
        if (_root is not null)
        {
            _root.Visible = value;
        }
        
        if (value)
        {
            RefreshResponsiveLayout();
            _input?.Clear();
            _input?.GrabFocus();
        }
        else
        {
            _input?.ReleaseFocus();
        }
    }

    private void RegisterBuiltinCommands()
    {
        RegisterCommand("help", "显示命令列表。", _ =>
        {
            var lines = new List<string> { "available commands:" };
            var names = new List<string>(_commands.Keys);
            names.Sort(StringComparer.Ordinal);
            foreach (var name in names)
            {
                lines.Add($"  {name,-8} {_commands[name].Description}");
            }

            lines.Add($"mutating commands: {(AllowMutatingCommands ? "enabled" : "disabled")}");
            return string.Join("\n", lines);
        });
        RegisterCommand("clear", "清空输出。", _ =>
        {
            _printedLines.Clear();
            _output.Clear();
            return string.Empty;
        });
        RegisterCommand("echo", "回显参数。", args => string.Join(" ", args));
        RegisterCommand("version", "显示 Godot 版本。", _ =>
            $"CoreEchoes: developing, Godot: {Engine.GetVersionInfo()["string"]}");
        RegisterCommand("exit", "关闭控制台。", _ =>
        {
            SetConsoleVisible(false);
            return string.Empty;
        });
        RegisterCommand("status", "显示控制台和 provider 状态。", _ => FormatStatus());
        RegisterCommand("combat", "显示战斗摘要。", _ => WithSnapshot(FormatCombat));
        RegisterCommand("player", "显示玩家摘要。", _ => WithSnapshot(FormatPlayer));
        RegisterCommand("cards", "显示手牌和牌堆摘要。", _ => WithSnapshot(FormatCards));
        RegisterCommand("enemies", "显示敌人摘要。", _ => WithSnapshot(FormatEnemies));
        RegisterCommand("run", "显示下潜 Run 摘要。", _ => WithSnapshot(FormatRun));
        RegisterCommand("reward", "显示奖励摘要。", _ => WithSnapshot(FormatReward));
        RegisterCommand("shop", "显示商店摘要。", _ => WithSnapshot(FormatShop));
        RegisterCommand("pkey", "显示 P 键 / 印记摘要。", _ => WithSnapshot(FormatPKey));
        RegisterCommand("finale", "显示终局摘要。", _ => WithSnapshot(FormatFinale));
        RegisterCommand("events", "显示最近事件：events [count]。", FormatEventsCommand);
        RegisterCommand("logs", "显示日志：logs [level] [count]。", FormatLogsCommand);
    }

    private void OnInputGuiInput(InputEvent @event)
    {
        // 只处理回车按下（含小键盘回车）；其余按键交给 LineEdit 正常输入。
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        if (key.Keycode is Key.Up)
        {
            RecallHistory(-1);
            _input.AcceptEvent();
            return;
        }

        if (key.Keycode is Key.Down)
        {
            RecallHistory(1);
            _input.AcceptEvent();
            return;
        }

        if (key.Keycode is not (Key.Enter or Key.KpEnter))
        {
            return;
        }

        string text = _input.Text;
        _input.Clear();
        Execute(text);

        // 消费这次回车，阻止 LineEdit 的默认提交流程退出编辑态；焦点保持在输入框，可连续输入。
        _input.AcceptEvent();
    }

    private void RegisterCommand(string name, string description, Func<string[], string> handler)
    {
        _commands[name] = new RuntimeConsoleCommand(description, handler);
    }

    private string WithSnapshot(Func<CombatSnapshot, string> formatter)
    {
        if (_debugProvider is null)
        {
            return "[color=#c4a000]no active Runtime provider.[/color]";
        }

        if (!_debugProvider.TryGetSnapshot(out var snapshot, out var reason))
        {
            return $"[color=#c4a000]Runtime snapshot unavailable:[/color] {Sanitize(reason)}";
        }

        return formatter(snapshot);
    }

    private string FormatStatus()
    {
        var scene = GetTree()?.CurrentScene?.SceneFilePath ?? "none";
        var paused = GetTree()?.Paused == true ? "yes" : "no";
        var provider = _debugProvider?.ProviderName ?? "none";
        var snapshotState = "none";
        if (_debugProvider is not null)
        {
            snapshotState = _debugProvider.TryGetSnapshot(out _, out var reason)
                ? "available"
                : $"unavailable ({reason})";
        }

        return string.Join("\n",
            $"scene {scene}",
            $"paused {paused} | visible {_consoleVisible} | enabled {_consoleEnabled}",
            $"provider {provider} | snapshot {snapshotState}",
            $"commands {_commands.Count} | logs {_logs.Count}/{MaxLogEntries} | events {_events.Count}/{MaxEventEntries}",
            $"trace {(TraceEnabled ? "on" : "off")} | mutating {(AllowMutatingCommands ? "on" : "off")}");
    }

    private static string FormatCombat(CombatSnapshot snapshot)
    {
        var enemy = snapshot.Enemies.Count > 0 ? snapshot.Enemies[0] : null;
        return string.Join("\n",
            $"turn {snapshot.TurnNumber} | phase {snapshot.Phase} | outcome {snapshot.Outcome} | heat {snapshot.Heat} {snapshot.HeatStage}",
            $"player HP {snapshot.Player.Health}/{snapshot.Player.MaxHealth} | block {snapshot.Player.Block} | AP {snapshot.Player.ActionPoints}/{snapshot.Player.MaxActionPoints}",
            $"piles draw {snapshot.DrawPileCount} | hand {snapshot.Hand.Count} | discard {snapshot.DiscardPileCount}",
            enemy is null
                ? "enemy none"
                : $"enemy {enemy.Id} HP {enemy.Health}/{enemy.MaxHealth} | block {enemy.Block} | freeze {enemy.FreezeStacks} | intent {enemy.IntentId} {enemy.IntentDamage}");
    }

    private static string FormatPlayer(CombatSnapshot snapshot)
    {
        return string.Join("\n",
            $"HP {snapshot.Player.Health}/{snapshot.Player.MaxHealth} | block {snapshot.Player.Block}",
            $"AP {snapshot.Player.ActionPoints}/{snapshot.Player.MaxActionPoints} | death_pending {snapshot.IsDeathPending} | reason {snapshot.DeathReason}");
    }

    private static string FormatCards(CombatSnapshot snapshot)
    {
        var hand = snapshot.Hand.Count == 0
            ? "hand empty"
            : "hand " + string.Join(", ", snapshot.Hand.Select(card => $"{card.CardId}:{card.Cost}"));
        return string.Join("\n",
            $"draw {snapshot.DrawPileCount} | hand {snapshot.Hand.Count} | discard {snapshot.DiscardPileCount}",
            hand);
    }

    private static string FormatEnemies(CombatSnapshot snapshot)
    {
        if (snapshot.Enemies.Count == 0)
        {
            return "enemies none";
        }

        var lines = new List<string>();
        foreach (var enemy in snapshot.Enemies)
        {
            lines.Add($"{enemy.Id} HP {enemy.Health}/{enemy.MaxHealth} | block {enemy.Block} | freeze {enemy.FreezeStacks} | intent {enemy.IntentId} {enemy.IntentDamage}");
        }

        return string.Join("\n", lines);
    }

    private static string FormatRun(CombatSnapshot snapshot)
    {
        var run = snapshot.Run;
        return string.Join("\n",
            $"layer {run.CurrentLayer} | region {run.Region} | encounter {run.EncounterType} | id {run.EncounterId}",
            $"enemy {Empty(run.EnemyId)} | event {run.EventId} | completed {run.IsCurrentEncounterCompleted}",
            $"turn_heat +{run.TurnStartHeatIncrease} | finale_route {run.FinaleRoute}");
    }

    private static string FormatReward(CombatSnapshot snapshot)
    {
        var reward = snapshot.Progression.Reward;
        var candidates = reward.Candidates.Count == 0
            ? "none"
            : string.Join(", ", reward.Candidates.Select(item => $"{item.CandidateId}:{item.CardId}:{item.Kind}"));
        return string.Join("\n",
            $"gold_reward {reward.GoldAmount} | available {reward.IsAvailable} | claimed {reward.IsClaimed}",
            $"candidates {candidates}");
    }

    private static string FormatShop(CombatSnapshot snapshot)
    {
        var shop = snapshot.Progression.Shop;
        var items = shop.Items.Count == 0
            ? "none"
            : string.Join(", ", shop.Items.Select(item => $"{item.ItemId}:{item.CardId}:{item.Price}G:{(item.IsPurchased ? "sold" : "open")}"));
        return string.Join("\n",
            $"gold {snapshot.Progression.Gold} | deck {snapshot.Progression.Deck.Count}",
            $"shop active {shop.IsActive} | upgrade_used {shop.UpgradeUsed} | remove_used {shop.RemoveUsed}",
            $"items {items}");
    }

    private static string FormatPKey(CombatSnapshot snapshot)
    {
        var temptation = snapshot.Temptation;
        var records = temptation.BossRecoveryRecordTypes.Count == 0
            ? "none"
            : string.Join(", ", temptation.BossRecoveryRecordTypes);
        return string.Join("\n",
            $"touched {temptation.HasTouchedPKeyThisRun} | touches {temptation.PKeyTouchCount} | marks {temptation.HeartMarks} | echo {temptation.RestraintEcho}",
            $"pending {temptation.PendingPKeyConfirmation} | shop_active {temptation.IsShopVisitActive} | shop_touched {temptation.HasTouchedPKeyThisShopVisit}",
            $"death_revival {temptation.DeathRevivalUsed} | death_rejected {temptation.DeathRejected}",
            $"boss_records {temptation.BossRecoveryRecordCount}: {records}");
    }

    private static string FormatFinale(CombatSnapshot snapshot)
    {
        var finale = snapshot.Finale;
        var abilities = finale.BossAbilities.Count == 0
            ? "none"
            : string.Join(", ", finale.BossAbilities);
        return string.Join("\n",
            $"phase {finale.Phase} | route {finale.Route} | ending {finale.Ending}",
            $"boss HP {finale.BossHealth}/{finale.BossMaxHealth} | rebirth {finale.BossRebirthAvailable} | abilities {abilities}",
            $"trial round {finale.TrialCurrentRound} | completed {finale.TrialCompletedRounds}/{finale.TrialRequiredRounds}");
    }

    private string FormatEventsCommand(string[] args)
    {
        var count = ParseCount(args, 0, DefaultEventsCount, 1, 50);
        if (_events.Count == 0)
        {
            return "events none";
        }

        var start = Math.Max(0, _events.Count - count);
        var lines = new List<string>();
        for (var index = start; index < _events.Count; index++)
        {
            var item = _events[index];
            lines.Add($"{FormatTicks(item.Ticks)} [{item.Source}] {item.EventType} amount {item.Amount} source {Empty(item.SourceId)} target {Empty(item.TargetId)} card {Empty(item.CardId)} | {item.Summary}");
        }

        return string.Join("\n", lines);
    }

    private string FormatLogsCommand(string[] args)
    {
        var minimumLevel = RuntimeConsoleLogLevel.Info;
        var countArgIndex = 0;
        if (args.Length > 0 && TryParseLevel(args[0], out var parsedLevel))
        {
            minimumLevel = parsedLevel;
            countArgIndex = 1;
        }

        var count = ParseCount(args, countArgIndex, DefaultLogsCount, 1, 100);
        var filtered = _logs.FindAll(item => item.Level >= minimumLevel);
        if (filtered.Count == 0)
        {
            return $"logs none >= {minimumLevel.ToString().ToLowerInvariant()}";
        }

        var start = Math.Max(0, filtered.Count - count);
        var lines = new List<string>();
        for (var index = start; index < filtered.Count; index++)
        {
            var item = filtered[index];
            lines.Add($"{FormatTicks(item.Ticks)} {item.Level.ToString().ToLowerInvariant()} [{item.Category}] {item.Message}");
        }

        return string.Join("\n", lines);
    }

    private void AddHistory(string command)
    {
        if (_history.Count == 0 || _history[^1] != command)
        {
            _history.Add(command);
        }

        _historyCursor = _history.Count;
    }

    private void RecallHistory(int direction)
    {
        if (_history.Count == 0)
        {
            return;
        }

        _historyCursor = Math.Clamp(_historyCursor + direction, 0, _history.Count);
        _input.Text = _historyCursor >= _history.Count ? string.Empty : _history[_historyCursor];
        _input.CaretColumn = _input.Text.Length;
    }

    private void AppendLog(RuntimeConsoleLogLevel level, string category, string message)
    {
        if (level == RuntimeConsoleLogLevel.Trace && !TraceEnabled)
        {
            return;
        }

        _logs.Add(new RuntimeConsoleLogEntry(Time.GetTicksMsec(), level, category, Sanitize(message)));
        if (_logs.Count > MaxLogEntries)
        {
            _logs.RemoveAt(0);
        }
    }

    private void AppendEvent(RuntimeConsoleEventEntry entry)
    {
        _events.Add(entry with { Summary = Sanitize(entry.Summary) });
        if (_events.Count > MaxEventEntries)
        {
            _events.RemoveAt(0);
        }
    }

    private static int ParseCount(string[] args, int index, int fallback, int min, int max)
    {
        if (args.Length <= index || !int.TryParse(args[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return fallback;
        }

        return Math.Clamp(value, min, max);
    }

    private static bool TryParseLevel(string text, out RuntimeConsoleLogLevel level)
    {
        switch ((text ?? string.Empty).ToLowerInvariant())
        {
            case "trace":
                level = RuntimeConsoleLogLevel.Trace;
                return true;
            case "info":
                level = RuntimeConsoleLogLevel.Info;
                return true;
            case "warn":
            case "warning":
                level = RuntimeConsoleLogLevel.Warn;
                return true;
            case "error":
                level = RuntimeConsoleLogLevel.Error;
                return true;
            default:
                level = RuntimeConsoleLogLevel.Info;
                return false;
        }
    }

    private static string FormatCombatEvent(EarthcoreEchoes.Core.Combat.CombatEvent item)
    {
        return item.Amount == 0
            ? item.Type.ToString()
            : $"{item.Type}:{item.Amount.ToString(CultureInfo.InvariantCulture)}";
    }

    private static string FormatTicks(ulong ticks)
    {
        return $"{(ticks / 1000.0).ToString("0.000", CultureInfo.InvariantCulture)}s";
    }

    private static string Empty(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "-" : value;
    }

    private static string Sanitize(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var sanitized = value
            .Replace(ProjectSettings.GlobalizePath("res://"), "res://", StringComparison.OrdinalIgnoreCase)
            .Replace("\\", "/", StringComparison.Ordinal);

        foreach (var keyword in new[] { "password", "token", "secret", "apikey", "api_key", "certificate", "private_key" })
        {
            var index = sanitized.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
            {
                return $"[filtered sensitive diagnostic: {keyword}]";
            }
        }

        return sanitized;
    }

    private static bool ShouldEnableConsole()
    {
        if (OS.HasFeature("editor") || OS.IsDebugBuild())
        {
            return true;
        }

        return ConsoleEnabledInExport;
    }

    private void RefreshResponsiveLayout()
    {
        if (_panel is null)
        {
            return;
        }

        var size = GetViewport().GetVisibleRect().Size;
        _panel.CustomMinimumSize = new Vector2(
            Math.Min(900.0f, Math.Max(320.0f, size.X * 0.92f)),
            Math.Min(520.0f, Math.Max(250.0f, size.Y * 0.82f))
        );

        var fontSize = size.X < 760.0f ? CompactFontSize : FontSize;
        if (fontSize == _currentFontSize)
        {
            return;
        }

        _currentFontSize = fontSize;
        _output?.AddThemeFontSizeOverride("normal_font_size", fontSize);
        _input?.AddThemeFontSizeOverride("font_size", fontSize);
    }

    #region UI构建

    private void BuildUi()
    {
        // 全屏铺一层透明根，用于居中承载控制台面板并拦截鼠标。
        _root = new Control
        {
            Name = "ConsoleRoot",
            MouseFilter = Control.MouseFilterEnum.Stop,
            ProcessMode = ProcessModeEnum.Always,
        };
        _root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(_root);

        // CenterContainer 让面板在屏幕正中央。
        var center = new CenterContainer();
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        center.MouseFilter = Control.MouseFilterEnum.Ignore;
        _root.AddChild(center);

        _panel = new PanelContainer
        {
            Name = "Panel",
        };
        _panel.AddThemeStyleboxOverride("panel", BuildPanelStyle());
        center.AddChild(_panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        _panel.AddChild(margin);

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 4);
        margin.AddChild(vbox);

        _monoFont = BuildMonoFont();

        _output = new RichTextLabel
        {
            Name = "Output",
            BbcodeEnabled = true,
            ScrollFollowing = true,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            FocusMode = Control.FocusModeEnum.None,
        };
        _output.AddThemeColorOverride("default_color", ForegroundColor);
        _output.AddThemeFontOverride("normal_font", _monoFont);
        _output.AddThemeFontSizeOverride("normal_font_size", FontSize);
        vbox.AddChild(_output);

        var promptRow = new HBoxContainer();
        promptRow.AddThemeConstantOverride("separation", 6);
        vbox.AddChild(promptRow);

        var promptLabel = new Label
        {
            Text = $"{PromptText}:~$",
        };
        promptLabel.AddThemeColorOverride("font_color", PromptColor);
        promptLabel.AddThemeFontOverride("font", _monoFont);
        promptLabel.AddThemeFontSizeOverride("font_size", FontSize);
        promptRow.AddChild(promptLabel);

        _input = new LineEdit
        {
            Name = "Input",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CaretBlink = true,
        };
        _input.AddThemeColorOverride("font_color", ForegroundColor);
        _input.AddThemeColorOverride("caret_color", ForegroundColor);
        _input.AddThemeFontOverride("font", _monoFont);
        _input.AddThemeFontSizeOverride("font_size", FontSize);
        _input.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
        _input.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        // 不用 TextSubmitted 信号：它在提交后会让 LineEdit 退出按键接收态，
        // 表现为“必须再点一下输入栏才能继续输入”。改为自己在 GuiInput 拦截回车，
        // 提交后立刻消费事件，LineEdit 默认提交流程不再打断编辑态，焦点持续可输入。
        _input.GuiInput += OnInputGuiInput;
        promptRow.AddChild(_input);

        Print("[color=#eeeeec]CoreEchoes debug console. type 'help' for commands.[/color]");
        RefreshResponsiveLayout();
    }

    private static StyleBoxFlat BuildPanelStyle()
    {
        var style = new StyleBoxFlat
        {
            BgColor = BackgroundColor,
            BorderColor = BorderColor,
        };
        style.SetBorderWidthAll(2);
        style.SetCornerRadiusAll(6);
        style.SetContentMarginAll(4);
        return style;
    }

    private static Font BuildMonoFont()
    {
        // 用系统等宽字体，优先 Ubuntu 终端常见字族，缺失时回退到通用 monospace。
        return new SystemFont
        {
            FontNames = new[] { "Ubuntu Mono", "DejaVu Sans Mono", "Consolas", "monospace" },
        };
    }

    #endregion

    private sealed record RuntimeConsoleCommand(string Description, Func<string[], string> Handler);

    private sealed record RuntimeConsoleLogEntry(ulong Ticks, RuntimeConsoleLogLevel Level, string Category, string Message);

    private sealed record RuntimeConsoleEventEntry(
        ulong Ticks,
        string Source,
        string EventType,
        int Amount,
        string SourceId,
        string TargetId,
        string CardId,
        string Summary
    );

    private enum RuntimeConsoleLogLevel
    {
        Trace = 0,
        Info = 1,
        Warn = 2,
        Error = 3
    }
}
