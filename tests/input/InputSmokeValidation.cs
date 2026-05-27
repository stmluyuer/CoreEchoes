using Godot;

/**
 * 输入系统冒烟验证入口。
 * 挂在 input_smoke_validation 场景根节点上，确认输入动作已配置且能被调试适配器记录为请求。
 */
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

            // 直接构造动作事件，验证适配器逻辑而不依赖人工按键。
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
