using Godot;

/**
 * 主菜单控制器。
 * 挂在 main_menu 根 Control 上，连接开始按钮并请求进入游戏占位场景；不保存玩法状态。
 */
public partial class MainMenu : Control
{
    [Export]
    public NodePath StartButtonPath { get; set; } = "StartButton";

    private Button _startButton;

    public override void _Ready()
    {
        _startButton = GetNodeOrNull<Button>(StartButtonPath);
        if (_startButton is null)
        {
            GD.PushError($"[MainMenu] Missing StartButton at path: {StartButtonPath}");
            return;
        }

        _startButton.Pressed += RequestStartGame;
        _startButton.GrabFocus();
        GD.Print("[MainMenu] Ready.");
    }

    private void RequestStartGame()
    {
        SceneRouter.RequestStartGame(this);
    }
}
