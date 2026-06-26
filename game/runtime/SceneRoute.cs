/// <summary>
/// 场景路由枚举。
/// 作为菜单和正式玩法场景之间的稳定语义入口，避免 UI 直接散写场景路径。
/// </summary>
public enum SceneRoute
{
    /// <summary>
    /// 主菜单场景。
    /// </summary>
    MainMenu,

    /// <summary>
    /// 正式战斗场景。
    /// </summary>
    Combat,
}
