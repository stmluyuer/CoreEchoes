using Godot;

/**
 * 输入调试适配器。
 * 挂在验证场景或临时调试节点上，把 Godot 输入事件转换为可观察的请求日志，不直接修改游戏权威状态。
 */
public partial class InputDebugAdapter : Node
{
    public int CapturedRequestCount { get; private set; }

    public override void _Ready()
    {
        // 启动时检查映射是否存在，尽早暴露 project.godot 输入配置缺失。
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
