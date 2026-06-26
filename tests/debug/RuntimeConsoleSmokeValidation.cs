using System;
using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// 运行时调试控制台冒烟验证。
/// 覆盖空 provider、只读 Runtime provider、项目快照命令、事件缓冲和日志筛选。
/// </summary>
public partial class RuntimeConsoleSmokeValidation : Control
{
    private const string ResultFileName = "runtime_console_smoke_result.txt";

    public override async void _Ready()
    {
        try
        {
            await RunSmoke();
        }
        catch (Exception exception)
        {
            WriteResult($"FAILED\n{exception}");
            GD.PushError($"[RuntimeConsoleSmokeValidation] {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private async System.Threading.Tasks.Task RunSmoke()
    {
        var console = GetNodeOrNull<RuntimeConsole>("/root/RuntimeConsole");
        Assert(console is not null, "RuntimeConsole autoload should exist.");
        Assert(console.IsConsoleEnabled, "RuntimeConsole should be enabled in editor or debug runs.");
        Assert(
            RuntimeConsole.SanitizeForSmokeTest("L:\\GodotPorject\\CoreEchoes\\game\\debug\\RuntimeConsole.cs", string.Empty)
                == "L:/GodotPorject/CoreEchoes/game/debug/RuntimeConsole.cs",
            "Sanitize should tolerate empty project roots from exported startup paths.");

        console.Execute("clear");
        console.Toggle();
        Assert(console.IsConsoleVisible, "Toggle should open the console.");
        console.Close();
        Assert(!console.IsConsoleVisible, "Close should hide the console.");
        console.Toggle();
        Assert(console.IsConsoleVisible, "Toggle should reopen the console after Close.");
        console.Toggle();
        Assert(!console.IsConsoleVisible, "Second toggle should close the console.");

        console.Execute("status");
        AssertOutputContains(console, "provider none", "Status should show empty provider.");

        console.Execute("combat");
        AssertOutputContains(console, "no active Runtime provider", "Combat command should handle empty provider.");

        var runtime = new RunFlowRuntime();
        var provider = new CombatRuntimeDebugProvider("Smoke.RunFlowRuntime", runtime);
        console.RegisterDebugProvider(provider);

        console.Execute("status");
        AssertOutputContains(console, "snapshot unavailable", "Provider should report unavailable snapshot before run start.");

        var snapshot = runtime.StartNewRun(16);
        Assert(snapshot.TurnNumber == 1, "RunFlowRuntime should start a deterministic combat.");

        console.Execute("status");
        AssertOutputContains(console, "Smoke.RunFlowRuntime", "Status should show registered provider.");
        AssertOutputContains(console, "snapshot available", "Status should show available snapshot.");

        console.Execute("combat");
        AssertOutputContains(console, "turn 1", "Combat command should show current turn.");
        AssertOutputContains(console, "heat 0", "Combat command should show heat.");

        console.Execute("player");
        AssertOutputContains(console, "HP 60/60", "Player command should show health.");

        console.Execute("cards");
        AssertOutputContains(console, "hand", "Cards command should show hand summary.");

        console.Execute("enemies");
        AssertOutputContains(console, "intent", "Enemies command should show enemy intent.");

        console.Execute("run");
        AssertOutputContains(console, "layer 1", "Run command should show current layer.");

        console.Execute("reward");
        AssertOutputContains(console, "available False", "Reward command should show reward availability.");

        console.Execute("shop");
        AssertOutputContains(console, "shop active False", "Shop command should show inactive shop state.");

        console.Execute("pkey");
        AssertOutputContains(console, "touches 0", "P key command should show untouched state.");

        console.Execute("finale");
        AssertOutputContains(console, "phase NotStarted", "Finale command should show initial finale phase.");

        var request = runtime.RequestCombatPKeyTouch();
        console.RecordRuntimeEvents(request.Events, "runtime_console_smoke");
        var confirm = runtime.ConfirmCombatPKeyTouch();
        console.RecordRuntimeEvents(confirm.Events, "runtime_console_smoke");

        console.Execute("pkey");
        AssertOutputContains(console, "marks 1", "P key command should refresh from provider snapshot.");

        console.Execute("help");
        AssertOutputContains(console, "debug commands", "Help should list debug command mode.");

        console.Execute("status");
        AssertOutputContains(console, "debug target available", "Debug status should show mutable target.");

        console.Execute("snapshot save");
        AssertOutputContains(console, "checkpoint saved", "Debug snapshot save should report success.");

        console.Execute("heat 90");
        AssertOutputContains(console, "accepted heat", "Debug heat should mutate through Runtime.");
        console.Execute("combat");
        AssertOutputContains(console, "heat 90", "Combat command should show debug heat.");

        console.Execute("hp 5");
        AssertOutputContains(console, "accepted hp", "Debug hp should mutate through Runtime.");
        console.Execute("player");
        AssertOutputContains(console, "HP 5/60", "Player command should show debug hp.");

        console.Execute("gold 200");
        console.Execute("shop");
        AssertOutputContains(console, "gold 200", "Shop command should show debug gold.");

        console.Execute("pkey marks 3");
        console.Execute("pkey");
        AssertOutputContains(console, "marks 3", "P key command should show debug marks.");

        console.Execute("snapshot restore");
        console.Execute("combat");
        AssertOutputContains(console, "heat 0", "Snapshot restore should restore heat.");

        console.Execute("heat 999");
        AssertOutputContains(console, "heat must be between 0 and 100", "Invalid debug heat should be rejected.");

        console.Execute("combat win");
        AssertOutputContains(console, "accepted combat win", "Debug combat win should be accepted.");
        console.Execute("reward");
        AssertOutputContains(console, "available True", "Debug combat win should enter reward chain.");

        console.Execute("events 50");
        AssertOutputContains(console, "PKey", "Events command should show recorded P key events.");

        var missingAccepted = console.Execute("missing_command");
        Assert(!missingAccepted, "Unknown command should return false.");
        console.Execute("logs warn 20");
        AssertOutputContains(console, "unknown command: missing_command", "Warn logs should include unknown command.");
        AssertOutputContains(console, "[debug mutation]", "Warn logs should include debug mutation records.");

        Assert(console.HistoryCountForSmokeTest >= 24, "Command history should record executed commands.");

        console.UnregisterDebugProvider(provider);
        console.Execute("status");
        AssertOutputContains(console, "provider none", "Unregister should clear provider.");

        console.Toggle();
        Assert(console.IsConsoleVisible, "Scene change regression setup should open the console.");
        WriteResult("RUNNING_SCENE_CHANGE_CHECK");

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var sentinel = new SceneChangeSentinel();
        GetTree().Root.AddChild(sentinel);
        var sceneChange = SceneRouter.RequestStartGame(this);
        Assert(sceneChange == Error.Ok, $"Scene change should be accepted. Error={sceneChange}");
    }

    private static void AssertOutputContains(RuntimeConsole console, string expected, string message)
    {
        Assert(console.OutputTextForSmokeTest.Contains(expected, StringComparison.Ordinal), message);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);
        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }

    private sealed partial class SceneChangeSentinel : Node
    {
        private int _framesRemaining = 3;

        public override void _Process(double delta)
        {
            if (--_framesRemaining > 0)
            {
                return;
            }

            try
            {
                var console = GetNodeOrNull<RuntimeConsole>("/root/RuntimeConsole");
                Assert(console is not null, "RuntimeConsole autoload should survive scene changes.");
                Assert(!console.IsConsoleVisible, "RuntimeConsole should close before starting the game scene.");
                WriteResult("PASSED");
                GD.Print("[RuntimeConsoleSmokeValidation] Passed.");
                GetTree().Quit();
            }
            catch (Exception exception)
            {
                WriteResult($"FAILED\n{exception}");
                GD.PushError($"[RuntimeConsoleSmokeValidation] {exception.Message}");
                GetTree().Quit(1);
            }
        }
    }
}
