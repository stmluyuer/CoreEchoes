/**
 * UI 本地化 key 常量。
 * 新增可见 UI 文案时优先追加 key，避免脚本和场景散落裸字符串。
 */
public static class LocalizationKeys
{
    public const string MainMenuTitle = "UI_MAIN_TITLE";
    public const string MainMenuSubtitle = "UI_MAIN_SUBTITLE";
    public const string MainMenuStart = "UI_MAIN_START";
    public const string MainMenuOptions = "UI_MAIN_OPTIONS";
    public const string MainMenuQuit = "UI_MAIN_QUIT";
    public const string MainMenuHint = "UI_MAIN_HINT";

    public const string OptionsTitle = "UI_OPTIONS_TITLE";
    public const string OptionsClose = "UI_OPTIONS_CLOSE";
    public const string OptionsSettings = "UI_OPTIONS_SETTINGS";
    public const string OptionsControls = "UI_OPTIONS_CONTROLS";
    public const string OptionsDisplay = "UI_OPTIONS_DISPLAY";
    public const string OptionsCredits = "UI_OPTIONS_CREDITS";
    public const string OptionsPlaceholder = "UI_OPTIONS_PLACEHOLDER";
    public const string SettingsLanguageTitle = "UI_SETTINGS_LANGUAGE_TITLE";
    public const string LanguageAuto = "UI_LANGUAGE_AUTO";
    public const string LanguageChinese = "UI_LANGUAGE_CHINESE";
    public const string LanguageEnglish = "UI_LANGUAGE_ENGLISH";
    public const string SettingsAudioMaster = "UI_SETTINGS_AUDIO_MASTER";
    public const string SettingsAudioBgm = "UI_SETTINGS_AUDIO_BGM";
    public const string SettingsAudioSfx = "UI_SETTINGS_AUDIO_SFX";
    public const string SettingsAudioUi = "UI_SETTINGS_AUDIO_UI";
    public const string SettingsDisplayMode = "UI_SETTINGS_DISPLAY_MODE";
    public const string SettingsDisplayWindowed = "UI_SETTINGS_DISPLAY_WINDOWED";
    public const string SettingsDisplayFullscreen = "UI_SETTINGS_DISPLAY_FULLSCREEN";
    public const string SettingsDisplayBorderlessFullscreen = "UI_SETTINGS_DISPLAY_BORDERLESS_FULLSCREEN";
    public const string SettingsDisplayResolution = "UI_SETTINGS_DISPLAY_RESOLUTION";
    public const string SettingsDisplayResolution1920 = "UI_SETTINGS_DISPLAY_RESOLUTION_1920";
    public const string SettingsDisplayResolution1280 = "UI_SETTINGS_DISPLAY_RESOLUTION_1280";
    public const string SettingsDisplayCurrentResolution = "UI_SETTINGS_DISPLAY_CURRENT_RESOLUTION";
    public const string SettingsSaved = "UI_SETTINGS_SAVED";
    public const string SettingsSaveFailed = "UI_SETTINGS_SAVE_FAILED";

    public const string GameSceneTitle = "UI_GAME_SCENE_TITLE";
    public const string GameSceneState = "UI_GAME_SCENE_STATE";
    public const string GameArea = "UI_GAME_AREA";
    public const string GameObjective = "UI_GAME_OBJECTIVE";
    public const string GameStatus = "UI_GAME_STATUS";
    public const string GameReturnMainMenu = "UI_GAME_RETURN_MAIN_MENU";

    public const string HudArea = "UI_HUD_AREA";
    public const string HudObjective = "UI_HUD_OBJECTIVE";
    public const string HudStatus = "UI_HUD_STATUS";
    public const string HudToast = "UI_HUD_TOAST";
    public const string HudPause = "UI_HUD_PAUSE";
    public const string HudModalTitle = "UI_HUD_MODAL_TITLE";
    public const string HudModalBody = "UI_HUD_MODAL_BODY";
    public const string HudClose = "UI_HUD_CLOSE";

    public const string PauseTitle = "UI_PAUSE_TITLE";
    public const string PauseResume = "UI_PAUSE_RESUME";
    public const string PauseMainMenu = "UI_PAUSE_MAIN_MENU";

    public const string ToastReady = "UI_TOAST_READY";
    public const string ToastPaused = "UI_TOAST_PAUSED";
    public const string ToastResumed = "UI_TOAST_RESUMED";
}
