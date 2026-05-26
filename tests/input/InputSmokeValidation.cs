using Godot;

public partial class InputSmokeValidation : Node
{
    public override void _Ready()
    {
        var adapter = new InputDebugAdapter();
        AddChild(adapter);

        foreach (var action in InputActions.All)
        {
            Assert(InputMap.HasAction(action), $"InputMap action is missing: {action}");
            Assert(InputMap.ActionGetEvents(action).Count > 0, $"InputMap action has no events: {action}");

            adapter._UnhandledInput(new InputEventAction { Action = action, Pressed = true });
            adapter._UnhandledInput(new InputEventAction { Action = action, Pressed = false });
        }

        var expectedRequests = InputActions.All.Length * 2;
        Assert(
            adapter.CapturedRequestCount == expectedRequests,
            $"Expected {expectedRequests} input requests, got {adapter.CapturedRequestCount}."
        );

        GD.Print($"[InputSmokeValidation] Passed. requests={adapter.CapturedRequestCount}");
    }

    private void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[InputSmokeValidation] {message}");
        GetTree().Quit(1);
    }
}
