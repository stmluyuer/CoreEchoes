using Godot;

/**
 * user://settings.json 的轻量读写入口。
 * 读取失败或文件损坏时回退默认偏好，避免配置问题阻止项目启动。
 */
public static class UserSettingsStore
{
    public const string DefaultPath = "user://settings.json";

    public static UserSettings Load(string path = DefaultPath)
    {
        if (!FileAccess.FileExists(path))
        {
            return UserSettings.Default;
        }

        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        return file is null ? UserSettings.Default : UserSettings.FromJson(file.GetAsText());
    }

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
