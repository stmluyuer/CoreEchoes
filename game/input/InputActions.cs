using Godot;

/// <summary>
/// 通用输入动作名称集合。
/// 保存 project.godot 中预启动阶段约定的动作名，供输入适配器和 UI/验证脚本共享。
/// </summary>
public static class InputActions
{
    /// <summary>
    /// 向左移动请求。
    /// </summary>
    public static readonly StringName MoveLeft = "move_left";

    /// <summary>
    /// 向右移动请求。
    /// </summary>
    public static readonly StringName MoveRight = "move_right";

    /// <summary>
    /// 向上移动请求。
    /// </summary>
    public static readonly StringName MoveUp = "move_up";

    /// <summary>
    /// 向下移动请求。
    /// </summary>
    public static readonly StringName MoveDown = "move_down";

    /// <summary>
    /// 确认请求。
    /// </summary>
    public static readonly StringName Confirm = "confirm";

    /// <summary>
    /// 取消或返回请求。
    /// </summary>
    public static readonly StringName Cancel = "cancel";

    /// <summary>
    /// 暂停切换请求。
    /// </summary>
    public static readonly StringName Pause = "pause";

    /// <summary>
    /// 远端已有的 P 键物理输入动作，保留兼容。
    /// </summary>
    public static readonly StringName PPressed = "p_pressed";

    /// <summary>
    /// 触碰它的请求。只表达玩家意图，具体收益和代价由 Core 裁定。
    /// </summary>
    public static readonly StringName Temptation = "temptation";
    
    /// <summary>
    /// 调出运行时控制台的请求
    /// </summary>
    public static readonly StringName Console = "console";

    /// <summary>
    /// 当前通用输入适配器需要校验和监听的全部动作。
    /// </summary>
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
        Temptation,
        Console,
    };
}
