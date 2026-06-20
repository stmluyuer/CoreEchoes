using System;
using System.Collections.Generic;
using Godot;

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

    private Control _root;
    private RichTextLabel _output;
    private LineEdit _input;
    private bool _consoleVisible;

    private readonly Dictionary<string, Func<string[], string>> _commands = new();

    /// <summary>
    /// 控制台当前是否可见
    /// <remarks>供测试与其他系统查询，避免重复处理输入。</remarks>
    /// </summary>
    public bool IsConsoleVisible => _consoleVisible;
    
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;  // 始终处理
        Layer = 128;
        
        // 构建UI
        BuildUi();
        // 注册内置命令
        RegisterBuiltinCommands();
        SetConsoleVisible(false);  // 默认隐藏

        if (!InputMap.HasAction(InputActions.Console))
        {
            GD.PushWarning($"InputMap action is missing: {InputActions.Console}");
        }
    }
    
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed(InputActions.Console))
        {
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

        if (_commands.TryGetValue(command, out var handler))
        {
            string result = handler(commandArgs);
            if (!string.IsNullOrEmpty(result))
            {
                Print(result);
            }

            return true;
        }

        Print($"[color=#cc0000]command not found:[/color] {command}");
        return false;
    }

    /// <summary>
    /// 把一行文本追加到控制台输出区。
    /// </summary>
    /// <param name="line">要追加的文本，支持富文本格式。</param>
    public void Print(string line)
    {
        _output?.AppendText(line + "\n");
    }

    private void SetConsoleVisible(bool value)
    {
        _consoleVisible = value;
        if (_root is not null)
        {
            _root.Visible = value;
        }
        
        if (value)
        {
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
        _commands["help"] = _ =>
        {
            var names = new List<string>(_commands.Keys);
            names.Sort();
            return "available commands: " + string.Join(", ", names);
        };
        _commands["clear"] = _ =>
        {
            _output.Clear();
            return string.Empty;
        };
        _commands["echo"] = args => string.Join(" ", args);
        _commands["version"] = _ =>
            $"CoreEchoes: developing, Godot: {Engine.GetVersionInfo()["string"]})";
        _commands["quit"] = _ =>
        {
            SetConsoleVisible(false);
            return string.Empty;
        };
        _commands["exit"] = _commands["quit"];
    }

    private void OnInputGuiInput(InputEvent @event)
    {
        // 只处理回车按下（含小键盘回车）；其余按键交给 LineEdit 正常输入。
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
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

        var panel = new PanelContainer
        {
            Name = "Panel",
            CustomMinimumSize = new Vector2(900, 520),
        };
        panel.AddThemeStyleboxOverride("panel", BuildPanelStyle());
        center.AddChild(panel);

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        panel.AddChild(margin);

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 4);
        margin.AddChild(vbox);

        var monoFont = BuildMonoFont();

        _output = new RichTextLabel
        {
            Name = "Output",
            BbcodeEnabled = true,
            ScrollFollowing = true,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            FocusMode = Control.FocusModeEnum.None,
        };
        _output.AddThemeColorOverride("default_color", ForegroundColor);
        _output.AddThemeFontOverride("normal_font", monoFont);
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
        promptLabel.AddThemeFontOverride("font", monoFont);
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
        _input.AddThemeFontOverride("font", monoFont);
        _input.AddThemeFontSizeOverride("font_size", FontSize);
        _input.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
        _input.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        // 不用 TextSubmitted 信号：它在提交后会让 LineEdit 退出按键接收态，
        // 表现为“必须再点一下输入栏才能继续输入”。改为自己在 GuiInput 拦截回车，
        // 提交后立刻消费事件，LineEdit 默认提交流程不再打断编辑态，焦点持续可输入。
        _input.GuiInput += OnInputGuiInput;
        promptRow.AddChild(_input);

        Print("[color=#eeeeec]CoreEchoes debug console. type 'help' for commands.[/color]");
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
}
