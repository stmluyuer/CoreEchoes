using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

/// <summary>
/// Godot TranslationServer 的轻量接入层。
/// 负责注册导入后的 Translation 资源、按配置解析 locale，并给 UI 提供缺 key 安全回退。
/// </summary>
public static class LocalizationService
{
    /// <summary>
    /// 当前会注册到 TranslationServer 的本地化资源路径。
    /// </summary>
    public static readonly string[] TranslationResourcePaths =
    {
        "res://assets/localization/ui.en.translation",
        "res://assets/localization/ui.zh_CN.translation",
    };

    /// <summary>
    /// 跟随系统语言的用户配置值。
    /// </summary>
    public const string AutoLanguage = "auto";

    /// <summary>
    /// 简体中文 locale。
    /// </summary>
    public const string ChineseLanguage = "zh_CN";

    /// <summary>
    /// 英文 locale。
    /// </summary>
    public const string EnglishLanguage = "en";

    // 只允许玩家在选项里切换明确支持的语言，auto 由 ResolveLocale 解析到实际 locale。
    private static readonly HashSet<string> ExplicitLanguages = new(StringComparer.Ordinal)
    {
        ChineseLanguage,
        EnglishLanguage,
    };

    // TranslationServer 是全局状态，注册动作只需要执行一次。
    private static bool _translationsRegistered;

    /// <summary>
    /// 根据用户配置应用当前语言。
    /// </summary>
    /// <param name="settings">本机用户偏好。</param>
    /// <returns>实际应用到 TranslationServer 的 locale。</returns>
    public static string ApplySettings(UserSettings settings)
    {
        EnsureTranslationsRegistered();

        var locale = ResolveLocale(settings.Language);
        TranslationServer.SetLocale(locale);
        return locale;
    }

    /// <summary>
    /// 注册项目内置的 Translation 资源。
    /// 重复调用是安全的，避免不同 UI 入口各自关心初始化顺序。
    /// </summary>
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

    /// <summary>
    /// 将用户配置中的语言值解析为项目实际支持的 locale。
    /// </summary>
    /// <param name="language">用户配置语言值，可为 auto 或明确 locale。</param>
    /// <returns>项目支持的实际 locale。</returns>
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

    /// <summary>
    /// 取得下一个可显式选择的语言。
    /// </summary>
    /// <param name="settings">当前用户偏好。</param>
    /// <returns>简体中文和英文之间切换后的 locale。</returns>
    public static string GetNextExplicitLanguage(UserSettings settings)
    {
        var current = ResolveLocale(settings.Language);
        return current == ChineseLanguage ? EnglishLanguage : ChineseLanguage;
    }

    /// <summary>
    /// 读取本地化文本。
    /// </summary>
    /// <param name="key">本地化 key。</param>
    /// <returns>翻译结果；缺失或空白时返回 key，便于验证场景暴露问题。</returns>
    public static string Text(string key)
    {
        EnsureTranslationsRegistered();

        var translated = TranslationServer.Translate(new StringName(key)).ToString();
        return string.IsNullOrWhiteSpace(translated) ? key : translated;
    }

    /// <summary>
    /// 读取并格式化带参数的本地化文本。
    /// </summary>
    /// <param name="key">本地化 key。</param>
    /// <param name="args">格式化参数。</param>
    /// <returns>格式化后的翻译文本；缺 key 时以 key 自身作为格式模板。</returns>
    public static string Format(string key, params object[] args)
    {
        return string.Format(CultureInfo.InvariantCulture, Text(key), args);
    }
}
