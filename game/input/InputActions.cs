using Godot;

public static class InputActions
{
    public static readonly StringName MoveLeft = "move_left";
    public static readonly StringName MoveRight = "move_right";
    public static readonly StringName MoveUp = "move_up";
    public static readonly StringName MoveDown = "move_down";
    public static readonly StringName Confirm = "confirm";
    public static readonly StringName Cancel = "cancel";
    public static readonly StringName Pause = "pause";

    public static readonly StringName[] All =
    {
        MoveLeft,
        MoveRight,
        MoveUp,
        MoveDown,
        Confirm,
        Cancel,
        Pause,
    };
}
