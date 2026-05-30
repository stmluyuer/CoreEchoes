using System;
using System.Collections.Generic;
using Godot;

/**
 * Godot TranslationServer 的轻量接入层。
 * 负责从 CSV 注册翻译、按配置解析 locale，并给 UI 提供缺 key 安全回退。
 */
public static class LocalizationService
{
    public const string TranslationsCsvPath = "res://assets/localization/ui.csv";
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

        var translations = LoadTranslationsFromCsv(TranslationsCsvPath);
        foreach (var translation in translations)
        {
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

    private static List<Translation> LoadTranslationsFromCsv(string path)
    {
        var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        if (file is null)
        {
            GD.PushError($"[LocalizationService] Could not open translations CSV: {path}");
            return new List<Translation>();
        }

        using (file)
        {
            var header = file.GetCsvLine();
            if (header.Length < 2 || header[0] != "keys")
            {
                GD.PushError($"[LocalizationService] Invalid translations CSV header: {path}");
                return new List<Translation>();
            }

            var translationsByLocale = new Dictionary<string, Translation>(StringComparer.Ordinal);
            for (var index = 1; index < header.Length; index++)
            {
                var locale = header[index];
                if (!ExplicitLanguages.Contains(locale))
                {
                    continue;
                }

                translationsByLocale[locale] = new Translation { Locale = locale };
            }

            while (!file.EofReached())
            {
                var row = file.GetCsvLine();
                if (row.Length == 0 || string.IsNullOrWhiteSpace(row[0]))
                {
                    continue;
                }

                var key = row[0];
                for (var index = 1; index < header.Length && index < row.Length; index++)
                {
                    var locale = header[index];
                    if (!translationsByLocale.TryGetValue(locale, out var translation))
                    {
                        continue;
                    }

                    translation.AddMessage(new StringName(key), new StringName(row[index]));
                }
            }

            return new List<Translation>(translationsByLocale.Values);
        }
    }
}
