using System;
using System.Collections.Generic;
using Godot;

/**
 * Godot TranslationServer 的轻量接入层。
 * 负责注册导入后的 Translation 资源、按配置解析 locale，并给 UI 提供缺 key 安全回退。
 */
public static class LocalizationService
{
    public static readonly string[] TranslationResourcePaths =
    {
        "res://assets/localization/ui.en.translation",
        "res://assets/localization/ui.zh_CN.translation",
    };

    public const string AutoLanguage = "auto";
    public const string ChineseLanguage = "zh_CN";
    public const string EnglishLanguage = "en";

    private static readonly HashSet<string> ExplicitLanguages = new(StringComparer.Ordinal)
    {
        ChineseLanguage,
        EnglishLanguage,
    };

    private static bool _translationsRegistered;

    public static string ApplySettings(UserSettings settings)
    {
        EnsureTranslationsRegistered();

        var locale = ResolveLocale(settings.Language);
        TranslationServer.SetLocale(locale);
        return locale;
    }

    public static void EnsureTranslationsRegistered()
    {
        if (_translationsRegistered)
        {
            return;
        }

        foreach (var path in TranslationResourcePaths)
        {
            var translation = ResourceLoader.Load<Translation>(path);
            if (translation is null)
            {
                GD.PushError($"[LocalizationService] Could not load Translation resource: {path}");
                continue;
            }

            TranslationServer.AddTranslation(translation);
        }

        _translationsRegistered = true;
    }

    public static string ResolveLocale(string language)
    {
        if (ExplicitLanguages.Contains(language))
        {
            return language;
        }

        var systemLocale = OS.GetLocale();
        return systemLocale.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
            ? ChineseLanguage
            : EnglishLanguage;
    }

    public static string GetNextExplicitLanguage(UserSettings settings)
    {
        var current = ResolveLocale(settings.Language);
        return current == ChineseLanguage ? EnglishLanguage : ChineseLanguage;
    }

    public static string Text(string key)
    {
        EnsureTranslationsRegistered();

        var translated = TranslationServer.Translate(new StringName(key)).ToString();
        return string.IsNullOrWhiteSpace(translated) ? key : translated;
    }
}
