using Godot;

/// <summary>
/// user://settings.json 的轻量读写入口。
/// 读取失败或文件损坏时回退默认偏好，避免配置问题阻止项目启动。
/// </summary>
public static class UserSettingsStore
{
    /// <summary>
    /// Godot 用户目录下的默认配置文件路径。
    /// </summary>
    public const string DefaultPath = "user://settings.json";

    /// <summary>
    /// 从指定路径读取用户偏好。
    /// </summary>
    /// <param name="path">Godot 可识别的配置文件路径。</param>
    /// <returns>读取成功时返回文件内容，失败时返回默认偏好。</returns>
    public static UserSettings Load(string path = DefaultPath)
    {
        if (!FileAccess.FileExists(path))
        {
            return UserSettings.Default;
        }

        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        return file is null ? UserSettings.Default : UserSettings.FromJson(file.GetAsText());
    }

    /// <summary>
    /// 将用户偏好写入指定路径。
    /// </summary>
    /// <param name="settings">要保存的用户偏好。</param>
    /// <param name="path">Godot 可识别的配置文件路径。</param>
    /// <returns>返回 Godot 文件写入结果。</returns>
    public static Error Save(UserSettings settings, string path = DefaultPath)
    {
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        if (file is null)
        {
            return FileAccess.GetOpenError();
        }

        file.StoreString(settings.ToJson());
        return Error.Ok;
    }
}
