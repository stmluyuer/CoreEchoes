using Godot;

/**
 * 通用输入动作名称集合。
 * 保存 project.godot 中预启动阶段约定的动作名，供输入适配器和 UI/验证脚本共享。
 */
public static class InputActions
{
    public static readonly StringName MoveLeft = "move_left";
    public static readonly StringName MoveRight = "move_right";
    public static readonly StringName MoveUp = "move_up";
    public static readonly StringName MoveDown = "move_down";
    public static readonly StringName Confirm = "confirm";
    public static readonly StringName Cancel = "cancel";
    public static readonly StringName Pause = "pause";
    public static readonly StringName PPressed = "p_pressed";

    public static readonly StringName[] All =
    {
        MoveLeft,
        MoveRight,
        MoveUp,
        MoveDown,
        Confirm,
        Cancel,
        Pause,
        PPressed,
    };
}
