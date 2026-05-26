using Godot;

public partial class InputDebugAdapter : Node
{
    public int CapturedRequestCount { get; private set; }

    public override void _Ready()
    {
        foreach (var action in InputActions.All)
        {
            if (!InputMap.HasAction(action))
            {
                GD.PushWarning($"InputMap action is missing: {action}");
            }
        }

        GD.Print("[InputDebugAdapter] Ready. Listening for generic input requests.");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        foreach (var action in InputActions.All)
        {
            if (@event.IsActionPressed(action))
            {
                LogRequest(action, true);
            }
            else if (@event.IsActionReleased(action))
            {
                LogRequest(action, false);
            }
        }
    }

    private void LogRequest(StringName action, bool pressed)
    {
        CapturedRequestCount++;
        GD.Print($"[InputDebugAdapter] request action={action} pressed={pressed}");
    }
}
