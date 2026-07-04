using Godot;

/**
 * 本地化冒烟验证入口。
 * 确认配置语言可以驱动 Godot TranslationServer，并覆盖中文 / 英文基础 UI 文案。
 */
public partial class LocalizationSmokeValidation : Node
{
    private const string ResultFileName = "localization_smoke_result.txt";

    public override void _Ready()
    {
        AssertImportedTranslationResourcesLoad();

        var zhSettings = UserSettings.Default with { Language = "zh_CN" };
        var zhLocale = LocalizationService.ApplySettings(zhSettings);
        Assert(zhLocale == "zh_CN", "zh_CN setting should apply zh_CN locale.");
        Assert(LocalizationService.Text(LocalizationKeys.MainMenuStart) == "开始下潜", "Start button should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.OptionsTitle) == "选项", "Options title should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.LanguageChinese) == "简体中文", "Chinese language choice should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.LanguageEnglish) == "英语", "English language choice should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.SettingsDisplayWindowed) == "窗口", "Windowed mode should translate to Chinese.");
        Assert(
            LocalizationService.Text(LocalizationKeys.SettingsDisplayBorderlessFullscreen) == "无边框全屏",
            "Borderless fullscreen mode should translate to Chinese."
        );
        Assert(
            LocalizationService.Format(LocalizationKeys.BattleHeatStatus, 72, LocalizationService.Text(LocalizationKeys.BattleHeatStageHigh)) == "热值 72/100",
            "Battle heat status should translate and format in Chinese."
        );
        Assert(LocalizationService.Text(LocalizationKeys.BattleWhisperIdle) == "它沉在角落里。", "Battle whisper should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleDragNoActionPoints) == "行动点不足。", "Drag feedback should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleRewardChooseCard) == "选择一张卡", "Reward title should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleCardArchetypeAttack) == "攻击", "Card archetype should translate to Chinese.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleEnemyStatusFrozen) == "冰冻", "Enemy status should translate to Chinese.");
        Assert(LocalizationService.Text("card.ice_blade.name") == "冰刃", "Card name should translate to Chinese.");
        Assert(LocalizationService.Text("enemy.heat_rock_worm.name") == "熔脉潜蠕", "Enemy name should translate to Chinese.");
        Assert(LocalizationService.Text("enemy.earthcore_shadow.name") == "地心之影", "Boss enemy name should translate to Chinese.");
        Assert(LocalizationService.Text("run.event.cracked_supply_chest") == "裂开的补给箱", "Run event name should translate to Chinese.");

        var enSettings = UserSettings.Default with { Language = "en" };
        var enLocale = LocalizationService.ApplySettings(enSettings);
        Assert(enLocale == "en", "en setting should apply en locale.");
        Assert(LocalizationService.Text(LocalizationKeys.MainMenuStart) == "Begin Descent", "Start button should translate to English.");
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
        Assert(
            LocalizationService.Format(LocalizationKeys.BattleHeatStatus, 72, LocalizationService.Text(LocalizationKeys.BattleHeatStageHigh)) == "Heat 72/100",
            "Battle heat status should translate and format in English."
        );
        Assert(LocalizationService.Text(LocalizationKeys.BattleWhisperIdle) == "It waits in the corner.", "Battle whisper should translate to English.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleDragNoActionPoints) == "Not enough action points.", "Drag feedback should translate to English.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleRewardChooseCard) == "Choose a Card", "Reward title should translate to English.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleCardArchetypeAttack) == "Attack", "Card archetype should translate to English.");
        Assert(LocalizationService.Text(LocalizationKeys.BattleEnemyStatusFrozen) == "Frozen", "Enemy status should translate to English.");
        Assert(LocalizationService.Text("card.ice_blade.name") == "Ice Blade", "Card name should translate to English.");
        Assert(LocalizationService.Text("enemy.heat_rock_worm.name") == "Lava Vein Crawler", "Enemy name should translate to English.");
        Assert(LocalizationService.Text("enemy.earthcore_shadow.name") == "Earthcore Shadow", "Boss enemy name should translate to English.");
        Assert(LocalizationService.Text("run.event.cracked_supply_chest") == "Cracked Supply Chest", "Run event name should translate to English.");

        var nextFromEnglish = LocalizationService.GetNextExplicitLanguage(enSettings);
        Assert(nextFromEnglish == "zh_CN", "Toggling from English should select Chinese.");

        var nextFromChinese = LocalizationService.GetNextExplicitLanguage(zhSettings);
        Assert(nextFromChinese == "en", "Toggling from Chinese should select English.");

        Assert(LocalizationService.Text("UNKNOWN_LOCALIZATION_KEY") == "UNKNOWN_LOCALIZATION_KEY", "Missing keys should fall back to key text.");

        WriteResult("PASSED");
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
        WriteResult($"FAILED\n{message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }

    private static void WriteResult(string text)
    {
        var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
        DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

        using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
        file?.StoreString(text);
    }
}
