using Godot;

/**
 * 本地化冒烟验证入口。
 * 确认配置语言可以驱动 Godot TranslationServer，并覆盖中文 / 英文基础 UI 文案。
 */
public partial class LocalizationSmokeValidation : Node
{
    public override void _Ready()
    {
        AssertImportedTranslationResourcesLoad();

        var zhSettings = UserSettings.Default with { Language = "zh_CN" };
        var zhLocale = LocalizationService.ApplySettings(zhSettings);
        Assert(zhLocale == "zh_CN", "zh_CN setting should apply zh_CN locale.");
        Assert(LocalizationService.Text(LocalizationKeys.MainMenuStart) == "开始", "Start button should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.OptionsTitle) == "选项", "Options title should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.LanguageChinese) == "简体中文", "Chinese language choice should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.SettingsDisplayWindowed) == "窗口", "Windowed mode should translate to Chinese.");
        Assert(
            LocalizationService.Text(LocalizationKeys.SettingsDisplayBorderlessFullscreen) == "无边框全屏",
            "Borderless fullscreen mode should translate to Chinese."
        );

        var enSettings = UserSettings.Default with { Language = "en" };
        var enLocale = LocalizationService.ApplySettings(enSettings);
        Assert(enLocale == "en", "en setting should apply en locale.");
        Assert(LocalizationService.Text(LocalizationKeys.MainMenuStart) == "Start", "Start button should translate to English.");
        Assert(LocalizationService.Text(LocalizationKeys.OptionsTitle) == "Options", "Options title should translate to English.");
        Assert(
            LocalizationService.Text(LocalizationKeys.LanguageChinese) == "Simplified Chinese",
            "Chinese language choice should translate to English."
        );
        Assert(LocalizationService.Text(LocalizationKeys.SettingsDisplayWindowed) == "Windowed", "Windowed mode should translate to English.");
        Assert(
            LocalizationService.Text(LocalizationKeys.SettingsDisplayBorderlessFullscreen) == "Borderless Fullscreen",
            "Borderless fullscreen mode should translate to English."
        );

        var nextFromEnglish = LocalizationService.GetNextExplicitLanguage(enSettings);
        Assert(nextFromEnglish == "zh_CN", "Toggling from English should select Chinese.");

        var nextFromChinese = LocalizationService.GetNextExplicitLanguage(zhSettings);
        Assert(nextFromChinese == "en", "Toggling from Chinese should select English.");

        Assert(LocalizationService.Text("UNKNOWN_LOCALIZATION_KEY") == "UNKNOWN_LOCALIZATION_KEY", "Missing keys should fall back to key text.");

        GD.Print("[LocalizationSmokeValidation] Passed.");
    }

    private static void AssertImportedTranslationResourcesLoad()
    {
        foreach (var path in LocalizationService.TranslationResourcePaths)
        {
            var translation = ResourceLoader.Load<Translation>(path);
            Assert(translation is not null, $"Imported Translation resource should load: {path}");
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[LocalizationSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
