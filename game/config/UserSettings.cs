using System;
using System.Collections.Generic;
using System.Text.Json;

/// <summary>
/// 本机用户偏好配置契约。
/// 只保存音量、窗口、分辨率和语言等公开偏好，不承载玩法存档或规则状态。
/// </summary>
/// <param name="SchemaVersion">配置结构版本，用于后续兼容迁移。</param>
/// <param name="MasterVolume">主音量，范围为 0 到 1。</param>
/// <param name="BgmVolume">音乐音量，范围为 0 到 1。</param>
/// <param name="SfxVolume">音效音量，范围为 0 到 1。</param>
/// <param name="UiVolume">UI 音效音量，范围为 0 到 1。</param>
/// <param name="WindowMode">窗口模式配置值。</param>
/// <param name="ResolutionWidth">窗口分辨率宽度。</param>
/// <param name="ResolutionHeight">窗口分辨率高度。</param>
/// <param name="Language">语言配置值，可为 auto 或项目支持的明确 locale。</param>
public readonly record struct UserSettings(
    int SchemaVersion,
    float MasterVolume,
    float BgmVolume,
    float SfxVolume,
    float UiVolume,
    string WindowMode,
    int ResolutionWidth,
    int ResolutionHeight,
    string Language
)
{
    // 反序列化时只接受项目当前 UI 支持的窗口模式，避免损坏配置进入 DisplayServer。
    private static readonly HashSet<string> AllowedWindowModes = new(StringComparer.Ordinal)
    {
        "windowed",
        "fullscreen",
        "borderless_fullscreen",
    };

    // 语言值和 LocalizationService 保持一致，非法值回退默认配置。
    private static readonly HashSet<string> AllowedLanguages = new(StringComparer.Ordinal)
    {
        "auto",
        "zh_CN",
        "en",
    };

    /// <summary>
    /// 新用户或配置读取失败时使用的默认偏好。
    /// </summary>
    public static UserSettings Default => new(
        SchemaVersion: 1,
        MasterVolume: 1.0f,
        BgmVolume: 0.8f,
        SfxVolume: 0.9f,
        UiVolume: 0.8f,
        WindowMode: "windowed",
        ResolutionWidth: 1920,
        ResolutionHeight: 1080,
        Language: "zh_CN"
    );

    /// <summary>
    /// 从 JSON 文本读取用户偏好。
    /// 解析失败、类型不匹配或值越界时按字段回退默认值。
    /// </summary>
    /// <param name="json">user://settings.json 的文本内容。</param>
    /// <returns>安全归一化后的用户偏好。</returns>
    public static UserSettings FromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Default;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return Default;
            }

            var root = document.RootElement;
            var defaults = Default;

            return new UserSettings(
                SchemaVersion: ReadPositiveInt(root, "schema_version", defaults.SchemaVersion),
                MasterVolume: ReadVolume(root, "master_volume", defaults.MasterVolume),
                BgmVolume: ReadVolume(root, "bgm_volume", defaults.BgmVolume),
                SfxVolume: ReadVolume(root, "sfx_volume", defaults.SfxVolume),
                UiVolume: ReadVolume(root, "ui_volume", defaults.UiVolume),
                WindowMode: ReadAllowedString(root, "window_mode", defaults.WindowMode, AllowedWindowModes),
                ResolutionWidth: ReadPositiveInt(root, "resolution_width", defaults.ResolutionWidth),
                ResolutionHeight: ReadPositiveInt(root, "resolution_height", defaults.ResolutionHeight),
                Language: ReadAllowedString(root, "language", defaults.Language, AllowedLanguages)
            );
        }
        catch (JsonException)
        {
            return Default;
        }
    }

    /// <summary>
    /// 将用户偏好序列化为可读 JSON。
    /// </summary>
    /// <returns>用于写入 user://settings.json 的文本。</returns>
    public string ToJson()
    {
        var values = new Dictionary<string, object>
        {
            ["schema_version"] = SchemaVersion,
            ["master_volume"] = MasterVolume,
            ["bgm_volume"] = BgmVolume,
            ["sfx_volume"] = SfxVolume,
            ["ui_volume"] = UiVolume,
            ["window_mode"] = WindowMode,
            ["resolution_width"] = ResolutionWidth,
            ["resolution_height"] = ResolutionHeight,
            ["language"] = Language,
        };

        return JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = true });
    }

    private static int ReadPositiveInt(JsonElement root, string propertyName, int fallback)
    {
        if (!root.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return fallback;
        }

        return value.TryGetInt32(out var number) && number > 0 ? number : fallback;
    }

    private static float ReadVolume(JsonElement root, string propertyName, float fallback)
    {
        if (!root.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return fallback;
        }

        if (!value.TryGetSingle(out var volume))
        {
            return fallback;
        }

        return Math.Clamp(volume, 0.0f, 1.0f);
    }

    private static string ReadAllowedString(
        JsonElement root,
        string propertyName,
        string fallback,
        HashSet<string> allowedValues
    )
    {
        if (!root.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return fallback;
        }

        var text = value.GetString();
        return text is not null && allowedValues.Contains(text) ? text : fallback;
    }
}
