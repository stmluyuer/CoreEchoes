using Godot;

/**
 * 通用游戏按钮控件。
 * 挂在可交互 Button 节点上，统一键盘焦点和鼠标手型反馈，保持菜单按钮基础体验一致。
 */
public partial class GameButton : Button
{
    public override void _Ready()
    {
        FocusMode = FocusModeEnum.All;
        MouseDefaultCursorShape = CursorShape.PointingHand;
    }
}
