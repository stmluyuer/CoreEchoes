using Godot;

/**
 * 配置管理冒烟验证入口。
 * 挂在 config_smoke_validation 场景根节点上，确认用户配置默认值、JSON 校验和 user:// 路径契约。
 */
public partial class ConfigSmokeValidation : Node
{
    public override void _Ready()
    {
        Assert(UserSettingsStore.DefaultPath == "user://settings.json", "Default settings path should be user://settings.json.");

        var defaults = UserSettings.Default;
        Assert(defaults.SchemaVersion == 1, "Default schema version should be 1.");
        Assert(Mathf.IsEqualApprox(defaults.MasterVolume, 1.0f), "Default master volume should be 1.0.");
        Assert(Mathf.IsEqualApprox(defaults.BgmVolume, 0.8f), "Default BGM volume should be 0.8.");
        Assert(Mathf.IsEqualApprox(defaults.SfxVolume, 0.9f), "Default SFX volume should be 0.9.");
        Assert(Mathf.IsEqualApprox(defaults.UiVolume, 0.8f), "Default UI volume should be 0.8.");
        Assert(defaults.WindowMode == "windowed", "Default window mode should be windowed.");
        Assert(defaults.ResolutionWidth == 1920, "Default resolution width should be 1920.");
        Assert(defaults.ResolutionHeight == 1080, "Default resolution height should be 1080.");
        Assert(defaults.Language == "zh_CN", "Default language should be zh_CN.");

        var missingFields = UserSettings.FromJson("""
            {
              "master_volume": 0.25,
              "window_mode": "fullscreen"
            }
            """);
        Assert(Mathf.IsEqualApprox(missingFields.MasterVolume, 0.25f), "Valid present fields should be preserved.");
        Assert(Mathf.IsEqualApprox(missingFields.BgmVolume, 0.8f), "Missing BGM volume should fall back to default.");
        Assert(missingFields.WindowMode == "fullscreen", "Valid window mode should be preserved.");
        Assert(missingFields.ResolutionWidth == 1920, "Missing resolution width should fall back to default.");

        var invalidFields = UserSettings.FromJson("""
            {
              "schema_version": -1,
              "master_volume": 1.7,
              "bgm_volume": -0.2,
              "sfx_volume": "loud",
              "ui_volume": 0.5,
              "window_mode": "floating",
              "resolution_width": -1280,
              "resolution_height": "large",
              "language": "pirate"
            }
            """);
        Assert(invalidFields.SchemaVersion == 1, "Invalid schema version should fall back to 1.");
        Assert(Mathf.IsEqualApprox(invalidFields.MasterVolume, 1.0f), "Master volume should clamp to 1.0.");
        Assert(Mathf.IsEqualApprox(invalidFields.BgmVolume, 0.0f), "BGM volume should clamp to 0.0.");
        Assert(Mathf.IsEqualApprox(invalidFields.SfxVolume, 0.9f), "Invalid SFX volume type should fall back to default.");
        Assert(Mathf.IsEqualApprox(invalidFields.UiVolume, 0.5f), "Valid UI volume should be preserved.");
        Assert(invalidFields.WindowMode == "windowed", "Unknown window mode should fall back to default.");
        Assert(invalidFields.ResolutionWidth == 1920, "Invalid resolution width should fall back to default.");
        Assert(invalidFields.ResolutionHeight == 1080, "Invalid resolution height should fall back to default.");
        Assert(invalidFields.Language == "zh_CN", "Unknown language should fall back to default Chinese.");

        var corrupted = UserSettings.FromJson("{ not json");
        Assert(corrupted == UserSettings.Default, "Corrupted JSON should fall back to defaults.");

        var serialized = defaults.ToJson();
        Assert(serialized.Contains("\"schema_version\""), "Serialized settings should use snake_case schema_version.");
        Assert(serialized.Contains("\"master_volume\""), "Serialized settings should use snake_case master_volume.");

        GD.Print("[ConfigSmokeValidation] Passed.");
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[ConfigSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
