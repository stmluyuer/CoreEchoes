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
    private const bool ConsoleEnabledInExport = false;

    private Control _root;
    private PanelContainer _panel;
    private RichTextLabel _output;
    private LineEdit _input;
    private bool _consoleVisible;
    private bool _consoleEnabled;
    private bool _allowMutatingCommands;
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

    public static string SanitizeForSmokeTest(string value, string projectRoot)
    {
        return Sanitize(value, projectRoot);
    }
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;  // 始终处理
        Layer = 128;
        _consoleEnabled = ShouldEnableConsole();
        _allowMutatingCommands = ShouldAllowMutatingCommands();
        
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
    /// 主动收起控制台，用于场景切换等不应保留调试面板焦点的流程。
    /// </summary>
    public void Close() => SetConsoleVisible(false);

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

            lines.Add($"debug commands: {(_allowMutatingCommands ? "enabled" : "disabled")}");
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
        RegisterCommand("combat", "显示战斗摘要；Debug 可用 combat win|reset [seed]。", args => args.Length == 0 ? WithSnapshot(FormatCombat) : HandleDebugCommand("combat", args));
        RegisterCommand("player", "显示玩家摘要。", _ => WithSnapshot(FormatPlayer));
        RegisterCommand("cards", "显示手牌和牌堆摘要。", _ => WithSnapshot(FormatCards));
        RegisterCommand("enemies", "显示敌人摘要。", _ => WithSnapshot(FormatEnemies));
        RegisterCommand("run", "显示下潜 Run 摘要；Debug 可用 run next [seed]。", args => args.Length == 0 ? WithSnapshot(FormatRun) : HandleDebugCommand("run", args));
        RegisterCommand("reward", "显示奖励摘要；Debug 可用 reward generate [seed]。", args => args.Length == 0 ? WithSnapshot(FormatReward) : HandleDebugCommand("reward", args));
        RegisterCommand("shop", "显示商店摘要；Debug 可用 shop open [seed]。", args => args.Length == 0 ? WithSnapshot(FormatShop) : HandleDebugCommand("shop", args));
        RegisterCommand("pkey", "显示 P 键 / 印记摘要；Debug 可用 pkey touch|marks|echo。", args => args.Length == 0 ? WithSnapshot(FormatPKey) : HandleDebugCommand("pkey", args));
        RegisterCommand("finale", "显示终局摘要；Debug 可用 finale enter。", args => args.Length == 0 ? WithSnapshot(FormatFinale) : HandleDebugCommand("finale", args));
        RegisterCommand("events", "显示最近事件：events [count]。", FormatEventsCommand);
        RegisterCommand("logs", "显示日志：logs [level] [count]。", FormatLogsCommand);
        RegisterDebugCommands();
    }

    private void RegisterDebugCommands()
    {
        if (!_allowMutatingCommands)
        {
            return;
        }

        RegisterCommand("snapshot", "开发期检查点：snapshot save|restore|clear。", args => HandleDebugCommand("snapshot", args));
        RegisterCommand("heat", "开发期设置热值：heat <0-100>。", args => HandleDebugCommand("heat", args));
        RegisterCommand("hp", "开发期设置玩家生命：hp <0-max>。", args => HandleDebugCommand("hp", args));
        RegisterCommand("gold", "开发期设置金币：gold <0-999>。", args => HandleDebugCommand("gold", args));
        RegisterCommand("deck", "开发期牌组辅助：deck add <card_id>。", args => HandleDebugCommand("deck", args));
        RegisterCommand("enemy", "开发期敌人辅助：enemy kill all。", args => HandleDebugCommand("enemy", args));
        RegisterCommand("dump", "开发期输出诊断：dump combat|run|all。", args => HandleDebugCommand("dump", args));
        RegisterCommand("screenshot", "开发期保存截图：screenshot <name>。", args => HandleDebugCommand("screenshot", args));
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
            $"debug target {(_debugProvider is IRuntimeDebugCommandTarget ? "available" : "none")} | checkpoint {((_debugProvider as IRuntimeDebugCommandTarget)?.HasCheckpoint == true ? "saved" : "empty")}",
            $"commands {_commands.Count} | logs {_logs.Count}/{MaxLogEntries} | events {_events.Count}/{MaxEventEntries}",
            $"trace {(TraceEnabled ? "on" : "off")} | mutating {(_allowMutatingCommands ? "on" : "off")}");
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
                : $"enemy {enemy.Id} HP {enemy.Health}/{enemy.MaxHealth} | block {enemy.Block} | freeze {enemy.FreezeStacks} | skip {enemy.FrozenTurnSkips} | intent {enemy.IntentId} {enemy.IntentDamage}");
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
            lines.Add($"{enemy.Id} HP {enemy.Health}/{enemy.MaxHealth} | block {enemy.Block} | freeze {enemy.FreezeStacks} | skip {enemy.FrozenTurnSkips} | intent {enemy.IntentId} {enemy.IntentDamage}");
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

    private string HandleDebugCommand(string command, string[] commandArgs)
    {
        if (!_allowMutatingCommands)
        {
            return "disabled: debug commands are not available.";
        }

        var args = new string[commandArgs.Length + 1];
        args[0] = command;
        Array.Copy(commandArgs, 0, args, 1, commandArgs.Length);

        if (args.Length == 0 || IsArg(args, 0, "help"))
        {
            return FormatDebugHelp();
        }

        if (IsArg(args, 0, "status"))
        {
            return FormatDebugStatus();
        }

        if (IsArg(args, 0, "dump"))
        {
            return FormatDebugDump(args);
        }

        if (IsArg(args, 0, "screenshot"))
        {
            return SaveDebugScreenshot(args);
        }

        if (!TryGetDebugTarget(out var target, out var unavailable))
        {
            return unavailable;
        }

        if (IsArg(args, 0, "snapshot"))
        {
            return HandleDebugSnapshot(args, target);
        }

        if (!EnsureMutatingCommandsAvailable(out var disabled))
        {
            return disabled;
        }

        try
        {
            if (IsArg(args, 0, "heat"))
            {
                return RequireInt(args, 1, 0, 100, "heat", value => FormatDebugResult("heat", target.SetHeat(value)));
            }

            if (IsArg(args, 0, "hp"))
            {
                var max = GetCurrentSnapshot()?.Player.MaxHealth ?? 60;
                return RequireInt(args, 1, 0, max, "hp", value => FormatDebugResult("hp", target.SetPlayerHealth(value)));
            }

            if (IsArg(args, 0, "gold"))
            {
                return RequireInt(args, 1, 0, 999, "gold", value => FormatDebugResult("gold", target.SetGold(value)));
            }

            if (IsArg(args, 0, "pkey"))
            {
                return HandleDebugPKey(args, target);
            }

            if (IsArg(args, 0, "combat"))
            {
                return HandleDebugCombat(args, target);
            }

            if (IsArg(args, 0, "run"))
            {
                return HandleDebugRun(args, target);
            }

            if (IsArg(args, 0, "finale"))
            {
                return HandleDebugFinale(args, target);
            }

            if (IsArg(args, 0, "reward"))
            {
                return HandleDebugReward(args, target);
            }

            if (IsArg(args, 0, "shop"))
            {
                return HandleDebugShop(args, target);
            }

            if (IsArg(args, 0, "deck"))
            {
                return HandleDebugDeck(args, target);
            }

            if (IsArg(args, 0, "enemy"))
            {
                return HandleDebugEnemy(args, target);
            }
        }
        catch (Exception exception)
        {
            AppendLog(RuntimeConsoleLogLevel.Error, "debug", $"debug command failed: {Sanitize(exception.Message)}");
            return $"[color=#cc0000]debug error:[/color] {Sanitize(exception.Message)}";
        }

        return $"[color=#cc0000]debug error:[/color] unknown command '{Sanitize(args[0])}'. use help.";
    }

    private string FormatDebugHelp()
    {
        return string.Join("\n",
            "debug commands (development only):",
            $"  mutating: {(_allowMutatingCommands ? "enabled" : "disabled")}",
            "  status",
            "  snapshot save|restore|clear",
            "  heat <0-100> | hp <0-max> | gold <0-999>",
            "  pkey touch | pkey marks <0-9> | pkey echo <0-9>",
            "  combat win | combat reset [seed]",
            "  run next [seed] | finale enter",
            "  reward generate [seed] | shop open [seed]",
            "  deck add <card_id> | enemy kill all",
            "  dump combat|run|all | screenshot <name>",
            "all mutations go through Runtime/Core debug entry points and log [debug mutation].");
    }

    private string FormatDebugStatus()
    {
        var target = _debugProvider as IRuntimeDebugCommandTarget;
        return string.Join("\n",
            $"mutating {(_allowMutatingCommands ? "enabled" : "disabled")}",
            $"provider {_debugProvider?.ProviderName ?? "none"}",
            $"debug target {(target is null ? "none" : "available")}",
            $"checkpoint {(target?.HasCheckpoint == true ? "saved" : "empty")}");
    }

    private string HandleDebugSnapshot(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length < 2)
        {
            return "[color=#cc0000]debug error:[/color] usage: snapshot save|restore|clear";
        }

        if (IsArg(args, 1, "save"))
        {
            if (!EnsureMutatingCommandsAvailable(out var disabled))
            {
                return disabled;
            }

            target.SaveCheckpoint();
            AppendDebugMutationLog("snapshot save", null);
            return "[debug mutation] checkpoint saved.";
        }

        if (IsArg(args, 1, "restore"))
        {
            if (!EnsureMutatingCommandsAvailable(out var disabled))
            {
                return disabled;
            }

            var result = target.RestoreCheckpoint();
            return FormatDebugResult("snapshot restore", result);
        }

        if (IsArg(args, 1, "clear"))
        {
            return "checkpoint clear is not available in the single-checkpoint MVP; save again to overwrite.";
        }

        return "[color=#cc0000]debug error:[/color] usage: snapshot save|restore|clear";
    }

    private string HandleDebugPKey(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length < 2)
        {
            return "[color=#cc0000]debug error:[/color] usage: pkey touch|marks <0-9>|echo <0-9>";
        }

        if (IsArg(args, 1, "touch"))
        {
            return FormatDebugResult("pkey touch", target.TouchPKey());
        }

        if (IsArg(args, 1, "marks"))
        {
            return RequireInt(args, 2, 0, 9, "marks", value => FormatDebugResult("pkey marks", target.SetHeartMarks(value)));
        }

        if (IsArg(args, 1, "echo"))
        {
            return RequireInt(args, 2, 0, 9, "echo", value => FormatDebugResult("pkey echo", target.SetRestraintEcho(value)));
        }

        return "[color=#cc0000]debug error:[/color] usage: pkey touch|marks <0-9>|echo <0-9>";
    }

    private string HandleDebugCombat(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length < 2)
        {
            return "[color=#cc0000]debug error:[/color] usage: combat win|reset [seed]";
        }

        if (IsArg(args, 1, "win"))
        {
            return FormatDebugResult("combat win", target.CompleteCombat());
        }

        if (IsArg(args, 1, "reset"))
        {
            var seed = ParseOptionalInt(args, 2, 0, "seed");
            return FormatDebugResult("combat reset", target.ResetCombat(seed));
        }

        return "[color=#cc0000]debug error:[/color] usage: combat win|reset [seed]";
    }

    private string HandleDebugRun(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 2 && IsArg(args, 1, "next"))
        {
            var seed = ParseOptionalInt(args, 2, 0, "seed");
            return FormatDebugResult("run next", target.RunNext(seed));
        }

        return "[color=#cc0000]debug error:[/color] usage: run next [seed]";
    }

    private string HandleDebugFinale(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 2 && IsArg(args, 1, "enter"))
        {
            return FormatDebugResult("finale enter", target.EnterFinale());
        }

        return "[color=#cc0000]debug error:[/color] usage: finale enter";
    }

    private string HandleDebugReward(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 2 && IsArg(args, 1, "generate"))
        {
            var seed = ParseOptionalInt(args, 2, 0, "seed");
            return FormatDebugResult("reward generate", target.GenerateReward(seed));
        }

        return "[color=#cc0000]debug error:[/color] usage: reward generate [seed]";
    }

    private string HandleDebugShop(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 2 && IsArg(args, 1, "open"))
        {
            var seed = ParseOptionalInt(args, 2, 0, "seed");
            return FormatDebugResult("shop open", target.OpenShop(seed));
        }

        return "[color=#cc0000]debug error:[/color] usage: shop open [seed]";
    }

    private string HandleDebugDeck(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 3 && IsArg(args, 1, "add"))
        {
            return FormatDebugResult("deck add", target.AddDeckCard(args[2]));
        }

        return "[color=#cc0000]debug error:[/color] usage: deck add <card_id>";
    }

    private string HandleDebugEnemy(string[] args, IRuntimeDebugCommandTarget target)
    {
        if (args.Length >= 3 && IsArg(args, 1, "kill") && IsArg(args, 2, "all"))
        {
            return FormatDebugResult("enemy kill all", target.KillAllEnemies());
        }

        return "[color=#cc0000]debug error:[/color] usage: enemy kill all";
    }

    private string FormatDebugDump(string[] args)
    {
        if (args.Length < 2)
        {
            return "[color=#cc0000]debug error:[/color] usage: dump combat|run|all";
        }

        return IsArg(args, 1, "combat") ? WithSnapshot(FormatCombat)
            : IsArg(args, 1, "run") ? WithSnapshot(snapshot => string.Join("\n", FormatRun(snapshot), FormatPKey(snapshot), FormatFinale(snapshot)))
            : IsArg(args, 1, "all") ? WithSnapshot(snapshot => string.Join("\n", FormatCombat(snapshot), FormatRun(snapshot), FormatReward(snapshot), FormatShop(snapshot), FormatPKey(snapshot), FormatFinale(snapshot)))
            : "[color=#cc0000]debug error:[/color] usage: dump combat|run|all";
    }

    private string SaveDebugScreenshot(string[] args)
    {
        if (!_allowMutatingCommands)
        {
            return "disabled: debug commands are not available.";
        }

        if (args.Length < 2 || string.IsNullOrWhiteSpace(args[1]))
        {
            return "[color=#cc0000]debug error:[/color] usage: screenshot <name>";
        }

        var name = SanitizeFileName(args[1]);
        if (string.IsNullOrWhiteSpace(name))
        {
            return "[color=#cc0000]debug error:[/color] screenshot name contains no safe characters.";
        }

        var directory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(directory);
        var path = $"{directory}/{name}.png";
        var image = GetViewport().GetTexture().GetImage();
        var error = image.SavePng(path);
        if (error != Error.Ok)
        {
            return $"[color=#cc0000]debug error:[/color] screenshot failed: {error}";
        }

        AppendDebugMutationLog($"screenshot {name}", null);
        return $"[debug mutation] screenshot saved: res://screenshots/{name}.png";
    }

    private string FormatDebugResult(string label, CombatRuntimeResult result)
    {
        AppendDebugMutationLog(label, result);
        if (!result.Accepted)
        {
            return $"[debug mutation] rejected {label}: {result.RejectionReason}";
        }

        return string.Join("\n",
            $"[debug mutation] accepted {label}",
            $"heat {result.Snapshot.Heat} | hp {result.Snapshot.Player.Health}/{result.Snapshot.Player.MaxHealth} | gold {result.Snapshot.Progression.Gold}",
            $"layer {result.Snapshot.Run.CurrentLayer} {result.Snapshot.Run.EncounterType} completed {result.Snapshot.Run.IsCurrentEncounterCompleted}",
            $"marks {result.Snapshot.Temptation.HeartMarks} | echo {result.Snapshot.Temptation.RestraintEcho} | finale {result.Snapshot.Finale.Phase} {result.Snapshot.Finale.Route}");
    }

    private void AppendDebugMutationLog(string label, CombatRuntimeResult result)
    {
        var accepted = result?.Accepted.ToString(CultureInfo.InvariantCulture) ?? "True";
        var summary = result is null
            ? $"[debug mutation] {label} accepted {accepted}"
            : $"[debug mutation] {label} accepted {accepted} heat {result.Snapshot.Heat} hp {result.Snapshot.Player.Health} gold {result.Snapshot.Progression.Gold}";
        AppendLog(RuntimeConsoleLogLevel.Warn, "debug", summary);

        if (result?.Events is { Count: > 0 })
        {
            RecordRuntimeEvents(result.Events, "debug");
        }
    }

    private bool TryGetDebugTarget(out IRuntimeDebugCommandTarget target, out string message)
    {
        target = _debugProvider as IRuntimeDebugCommandTarget;
        if (target is not null)
        {
            message = string.Empty;
            return true;
        }

        message = "[color=#c4a000]no active mutable Runtime debug target.[/color]";
        return false;
    }

    private bool EnsureMutatingCommandsAvailable(out string message)
    {
        if (_allowMutatingCommands)
        {
            message = string.Empty;
            return true;
        }

        message = "disabled: debug commands are not available.";
        return false;
    }

    private CombatSnapshot GetCurrentSnapshot()
    {
        return _debugProvider is not null && _debugProvider.TryGetSnapshot(out var snapshot, out _)
            ? snapshot
            : null;
    }

    private static string RequireInt(string[] args, int index, int min, int max, string label, Func<int, string> action)
    {
        if (args.Length <= index
            || !int.TryParse(args[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            || value < min
            || value > max)
        {
            return $"[color=#cc0000]debug error:[/color] {label} must be between {min} and {max}.";
        }

        return action(value);
    }

    private static int ParseOptionalInt(string[] args, int index, int fallback, string label)
    {
        if (args.Length <= index)
        {
            return fallback;
        }

        if (int.TryParse(args[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        throw new ArgumentException($"{label} must be an integer.");
    }

    private static bool IsArg(string[] args, int index, string expected)
    {
        return args.Length > index && string.Equals(args[index], expected, StringComparison.OrdinalIgnoreCase);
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
        return Sanitize(value, ProjectSettings.GlobalizePath("res://"));
    }

    private static string Sanitize(string value, string projectRoot)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var sanitized = value;
        if (!string.IsNullOrEmpty(projectRoot))
        {
            sanitized = sanitized.Replace(projectRoot, "res://", StringComparison.OrdinalIgnoreCase);
        }

        sanitized = sanitized.Replace("\\", "/", StringComparison.Ordinal);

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

    private static string SanitizeFileName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var chars = value
            .Select(ch => char.IsLetterOrDigit(ch) || ch is '_' or '-' ? ch : '_')
            .ToArray();
        return new string(chars).Trim('_');
    }

    private static bool ShouldEnableConsole()
    {
        if (IsDevelopmentBuild())
        {
            return true;
        }

        return ConsoleEnabledInExport;
    }

    private static bool ShouldAllowMutatingCommands()
    {
        return IsDevelopmentBuild();
    }

    private static bool IsDevelopmentBuild()
    {
        return OS.HasFeature("editor") || OS.HasFeature("debug");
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
