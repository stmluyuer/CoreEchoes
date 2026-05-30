using System;
using System.Collections.Generic;
using System.Text.Json;

/**
 * 本机用户偏好配置契约。
 * 只保存音量、窗口、分辨率和语言等公开偏好，不承载玩法存档或规则状态。
 */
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
    private static readonly HashSet<string> AllowedWindowModes = new(StringComparer.Ordinal)
    {
        "windowed",
        "fullscreen",
        "borderless_fullscreen",
    };

    private static readonly HashSet<string> AllowedLanguages = new(StringComparer.Ordinal)
    {
        "auto",
        "zh_CN",
        "en",
    };

    public static UserSettings Default => new(
        SchemaVersion: 1,
        MasterVolume: 1.0f,
        BgmVolume: 0.8f,
        SfxVolume: 0.9f,
        UiVolume: 0.8f,
        WindowMode: "windowed",
        ResolutionWidth: 1920,
        ResolutionHeight: 1080,
        Language: "auto"
    );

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
