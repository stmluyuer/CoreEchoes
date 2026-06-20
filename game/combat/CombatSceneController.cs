using EarthcoreEchoes.Game.Combat;
using Godot;

/// <summary>
/// 正式战斗场景控制器。
/// 负责启动本地战斗 Runtime、把快照交给正式 Battle HUD，并处理返回主菜单请求。
/// </summary>
public partial class CombatSceneController : Control
{
    /// <summary>
    /// 正式战斗 HUD 节点路径。
    /// </summary>
    [Export]
    public NodePath BattleHudPath { get; set; } = "BattleHud";

    /// <summary>
    /// 返回主菜单按钮路径；首版用于手动测试和通关检查快速退出。
    /// </summary>
    [Export]
    public NodePath ReturnButtonPath { get; set; } = "ReturnToMenuButton";

    /// <summary>
    /// 默认战斗随机种子，保证入口冒烟可复现。
    /// </summary>
    [Export]
    public int DefaultCombatSeed { get; set; } = 16;

    private RunFlowRuntime _runFlowRuntime;
    private BattleHud _battleHud;
    private Button _returnButton;

    public bool HasStartedCombatForSmokeTest { get; private set; }

    public string PlayerStatusTextForSmokeTest => _battleHud?.PlayerStatusText ?? string.Empty;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        SetOffsetsPreset(LayoutPreset.FullRect);
        LocalizationService.ApplySettings(UserSettingsStore.Load());

        _battleHud = GetNodeOrNull<BattleHud>(BattleHudPath);
        if (_battleHud is null)
        {
            GD.PushError($"[CombatSceneController] Missing BattleHud at path: {BattleHudPath}");
            return;
        }

        _returnButton = GetNodeOrNull<Button>(ReturnButtonPath);
        if (_returnButton is null)
        {
            GD.PushError($"[CombatSceneController] Missing ReturnToMenuButton at path: {ReturnButtonPath}");
            return;
        }

        _returnButton.Pressed += RequestMainMenu;
        _returnButton.Text = LocalizationService.Text(LocalizationKeys.GameReturnMainMenu);
        _returnButton.TooltipText = LocalizationService.Text(LocalizationKeys.GameReturnMainMenu);

        _runFlowRuntime = new RunFlowRuntime();
        _battleHud.AttachRunFlowRuntime(_runFlowRuntime);
        _battleHud.ReturnToMenuRequested += RequestMainMenu;
        _runFlowRuntime.StartNewRun(DefaultCombatSeed);
        HasStartedCombatForSmokeTest = true;

        GD.Print("[CombatSceneController] Ready.");
    }

    private void RequestMainMenu()
    {
        SceneRouter.RequestMainMenu(this);
    }
}
