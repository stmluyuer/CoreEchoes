/// <summary>
/// UI 本地化 key 常量。
/// 新增可见 UI 文案时优先追加 key，避免脚本和场景散落裸字符串。
/// </summary>
public static class LocalizationKeys
{
    // 主菜单文案。
    public const string MainMenuTitle = "UI_MAIN_TITLE";
    public const string MainMenuSubtitle = "UI_MAIN_SUBTITLE";
    public const string MainMenuStart = "UI_MAIN_START";
    public const string MainMenuOptions = "UI_MAIN_OPTIONS";
    public const string MainMenuQuit = "UI_MAIN_QUIT";
    public const string MainMenuHint = "UI_MAIN_HINT";

    // 选项面板和设置页文案。
    public const string OptionsTitle = "UI_OPTIONS_TITLE";
    public const string OptionsClose = "UI_OPTIONS_CLOSE";
    public const string OptionsSettings = "UI_OPTIONS_SETTINGS";
    public const string OptionsControls = "UI_OPTIONS_CONTROLS";
    public const string OptionsDisplay = "UI_OPTIONS_DISPLAY";
    public const string OptionsCredits = "UI_OPTIONS_CREDITS";
    public const string OptionsCreditsMembers = "UI_OPTIONS_CREDITS_MEMBERS";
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

    // 游戏占位场景文案。
    public const string GameSceneTitle = "UI_GAME_SCENE_TITLE";
    public const string GameSceneState = "UI_GAME_SCENE_STATE";
    public const string GameArea = "UI_GAME_AREA";
    public const string GameObjective = "UI_GAME_OBJECTIVE";
    public const string GameStatus = "UI_GAME_STATUS";
    public const string GameReturnMainMenu = "UI_GAME_RETURN_MAIN_MENU";

    // HUD 和弹层文案。
    public const string HudArea = "UI_HUD_AREA";
    public const string HudObjective = "UI_HUD_OBJECTIVE";
    public const string HudStatus = "UI_HUD_STATUS";
    public const string HudToast = "UI_HUD_TOAST";
    public const string HudPause = "UI_HUD_PAUSE";
    public const string HudModalTitle = "UI_HUD_MODAL_TITLE";
    public const string HudModalBody = "UI_HUD_MODAL_BODY";
    public const string HudClose = "UI_HUD_CLOSE";

    // 正式战斗 HUD 状态与控件文案。
    public const string BattlePlayerStatus = "UI_BATTLE_PLAYER_STATUS";
    public const string BattleHpStatus = "UI_BATTLE_HP_STATUS";
    public const string BattleShieldStatus = "UI_BATTLE_SHIELD_STATUS";
    public const string BattleHeatStatus = "UI_BATTLE_HEAT_STATUS";
    public const string BattleRunStatus = "UI_BATTLE_RUN_STATUS";
    public const string BattleGoldStatus = "UI_BATTLE_GOLD_STATUS";
    public const string BattleActionPointStatus = "UI_BATTLE_AP_STATUS";
    public const string BattleDrawPileStatus = "UI_BATTLE_DRAW_PILE_STATUS";
    public const string BattleDiscardPileStatus = "UI_BATTLE_DISCARD_PILE_STATUS";
    public const string BattlePause = "UI_BATTLE_PAUSE";
    public const string BattleEndTurn = "UI_BATTLE_END_TURN";
    public const string BattleEnemyNone = "UI_BATTLE_ENEMY_NONE";
    public const string BattleEnemyIntent = "UI_BATTLE_ENEMY_INTENT";
    public const string BattleCardCost = "UI_BATTLE_CARD_COST";
    public const string BattleCardTooltip = "UI_BATTLE_CARD_TOOLTIP";
    public const string BattlePKeyTooltip = "UI_BATTLE_PKEY_TOOLTIP";
    public const string BattlePKeyHint = "UI_BATTLE_PKEY_HINT";
    public const string BattlePKeyConfirmHint = "UI_BATTLE_PKEY_CONFIRM_HINT";
    public const string BattleHeartMarkStatus = "UI_BATTLE_HEART_MARK_STATUS";
    public const string BattleRestraintEchoStatus = "UI_BATTLE_RESTRAINT_ECHO_STATUS";
    public const string BattleFeedbackWaiting = "UI_BATTLE_FEEDBACK_WAITING";
    public const string BattleFeedbackAccepted = "UI_BATTLE_FEEDBACK_ACCEPTED";
    public const string BattleFeedbackRejected = "UI_BATTLE_FEEDBACK_REJECTED";
    public const string BattleFeedbackNoRuntime = "UI_BATTLE_FEEDBACK_NO_RUNTIME";
    public const string BattleFeedbackNoCard = "UI_BATTLE_FEEDBACK_NO_CARD";
    public const string BattleFeedbackNoEnemyCard = "UI_BATTLE_FEEDBACK_NO_ENEMY_CARD";
    public const string BattleFeedbackNoSnapshot = "UI_BATTLE_FEEDBACK_NO_SNAPSHOT";
    public const string BattleFeedbackPKeyUnavailable = "UI_BATTLE_FEEDBACK_PKEY_UNAVAILABLE";
    public const string BattleFeedbackShopGiftChoices = "UI_BATTLE_FEEDBACK_SHOP_GIFT_CHOICES";
    public const string BattleFeedbackPKeyMouse = "UI_BATTLE_FEEDBACK_PKEY_MOUSE";
    public const string BattleDragCancelled = "UI_BATTLE_DRAG_CANCELLED";
    public const string BattleDragCancelledWithReason = "UI_BATTLE_DRAG_CANCELLED_WITH_REASON";
    public const string BattleDragNoActionPoints = "UI_BATTLE_DRAG_NO_ACTION_POINTS";
    public const string BattleDragEnemyRequired = "UI_BATTLE_DRAG_ENEMY_REQUIRED";
    public const string BattleDragBattlefieldRequired = "UI_BATTLE_DRAG_BATTLEFIELD_REQUIRED";
    public const string BattleDragReleaseEnemy = "UI_BATTLE_DRAG_RELEASE_ENEMY";
    public const string BattleDragReleaseBattlefield = "UI_BATTLE_DRAG_RELEASE_BATTLEFIELD";
    public const string BattleDragReleaseCancel = "UI_BATTLE_DRAG_RELEASE_CANCEL";
    public const string BattleRewardChooseCard = "UI_BATTLE_REWARD_CHOOSE_CARD";
    public const string BattleCardTooltipArchetypes = "UI_BATTLE_CARD_TOOLTIP_ARCHETYPES";
    public const string BattleCardTooltipEffect = "UI_BATTLE_CARD_TOOLTIP_EFFECT";
    public const string BattleCardTooltipUnimplemented = "UI_BATTLE_CARD_TOOLTIP_UNIMPLEMENTED";
    public const string BattleCardKindNormal = "UI_BATTLE_CARD_KIND_NORMAL";
    public const string BattleCardKindDark = "UI_BATTLE_CARD_KIND_DARK";
    public const string BattleCardKindEcho = "UI_BATTLE_CARD_KIND_ECHO";
    public const string BattleCardArchetypeAttack = "UI_BATTLE_CARD_ARCHETYPE_ATTACK";
    public const string BattleCardArchetypeBlock = "UI_BATTLE_CARD_ARCHETYPE_BLOCK";
    public const string BattleCardArchetypeCooling = "UI_BATTLE_CARD_ARCHETYPE_COOLING";
    public const string BattleCardArchetypeFreeze = "UI_BATTLE_CARD_ARCHETYPE_FREEZE";
    public const string BattleCardArchetypeDraw = "UI_BATTLE_CARD_ARCHETYPE_DRAW";
    public const string BattleCardArchetypeEconomy = "UI_BATTLE_CARD_ARCHETYPE_ECONOMY";
    public const string BattleCardArchetypeDarkDebt = "UI_BATTLE_CARD_ARCHETYPE_DARK_DEBT";
    public const string BattleCardArchetypeRestraintEcho = "UI_BATTLE_CARD_ARCHETYPE_RESTRAINT_ECHO";
    public const string BattleEnemyStatusFreeze = "UI_BATTLE_ENEMY_STATUS_FREEZE";
    public const string BattleEnemyStatusFrozen = "UI_BATTLE_ENEMY_STATUS_FROZEN";
    public const string BattleProgressCombat = "UI_BATTLE_PROGRESS_COMBAT";
    public const string BattleProgressWaiting = "UI_BATTLE_PROGRESS_WAITING";
    public const string BattleProgressFlow = "UI_BATTLE_PROGRESS_FLOW";
    public const string BattleProgressReward = "UI_BATTLE_PROGRESS_REWARD";
    public const string BattleProgressRewardAvailable = "UI_BATTLE_PROGRESS_REWARD_AVAILABLE";
    public const string BattleProgressRewardClaimed = "UI_BATTLE_PROGRESS_REWARD_CLAIMED";
    public const string BattleProgressShop = "UI_BATTLE_PROGRESS_SHOP";
    public const string BattleProgressShopTitle = "UI_BATTLE_PROGRESS_SHOP_TITLE";
    public const string BattleProgressShopHint = "UI_BATTLE_PROGRESS_SHOP_HINT";
    public const string BattleProgressShopUpgradeAvailable = "UI_BATTLE_PROGRESS_SHOP_UPGRADE_AVAILABLE";
    public const string BattleProgressShopUpgradeUsed = "UI_BATTLE_PROGRESS_SHOP_UPGRADE_USED";
    public const string BattleProgressShopRemoveAvailable = "UI_BATTLE_PROGRESS_SHOP_REMOVE_AVAILABLE";
    public const string BattleProgressShopRemoveUsed = "UI_BATTLE_PROGRESS_SHOP_REMOVE_USED";
    public const string BattleFlowReturnMenu = "UI_BATTLE_FLOW_RETURN_MENU";
    public const string BattleFlowRejectDeath = "UI_BATTLE_FLOW_REJECT_DEATH";
    public const string BattleFlowAdvanceTrial = "UI_BATTLE_FLOW_ADVANCE_TRIAL";
    public const string BattleFlowEnterFinale = "UI_BATTLE_FLOW_ENTER_FINALE";
    public const string BattleFlowChooseReward = "UI_BATTLE_FLOW_CHOOSE_REWARD";
    public const string BattleFlowSkipReward = "UI_BATTLE_FLOW_SKIP_REWARD";
    public const string BattleFlowContinueRun = "UI_BATTLE_FLOW_CONTINUE_RUN";
    public const string BattleEventCarefulOpen = "UI_BATTLE_EVENT_CAREFUL_OPEN";
    public const string BattleEventCoolWithIce = "UI_BATTLE_EVENT_COOL_WITH_ICE";
    public const string BattleEventTouchIt = "UI_BATTLE_EVENT_TOUCH_IT";
    public const string BattleEventDig = "UI_BATTLE_EVENT_DIG";
    public const string BattleEventLeave = "UI_BATTLE_EVENT_LEAVE";
    public const string BattleEventIgnoreAltar = "UI_BATTLE_EVENT_IGNORE_ALTAR";
    public const string BattleEventOfferCard = "UI_BATTLE_EVENT_OFFER_CARD";
    public const string BattleEventCrackedSupplyChestDescription = "UI_BATTLE_EVENT_DESC_CRACKED_SUPPLY_CHEST";
    public const string BattleEventTrappedExplorerDescription = "UI_BATTLE_EVENT_DESC_TRAPPED_EXPLORER";
    public const string BattleEventSilentAltarDescription = "UI_BATTLE_EVENT_DESC_SILENT_ALTAR";
    public const string BattleEventCarefulOpenDetail = "UI_BATTLE_EVENT_DETAIL_CAREFUL_OPEN";
    public const string BattleEventCoolWithIceDetail = "UI_BATTLE_EVENT_DETAIL_COOL_WITH_ICE";
    public const string BattleEventTouchItChestDetail = "UI_BATTLE_EVENT_DETAIL_TOUCH_IT_CHEST";
    public const string BattleEventDigDetail = "UI_BATTLE_EVENT_DETAIL_DIG";
    public const string BattleEventLeaveDetail = "UI_BATTLE_EVENT_DETAIL_LEAVE";
    public const string BattleEventTouchItExplorerDetail = "UI_BATTLE_EVENT_DETAIL_TOUCH_IT_EXPLORER";
    public const string BattleEventIgnoreAltarDetail = "UI_BATTLE_EVENT_DETAIL_IGNORE_ALTAR";
    public const string BattleEventOfferCardDetail = "UI_BATTLE_EVENT_DETAIL_OFFER_CARD";
    public const string BattleEventTouchItAltarDetail = "UI_BATTLE_EVENT_DETAIL_TOUCH_IT_ALTAR";
    public const string BattleShopBuyCard = "UI_BATTLE_SHOP_BUY_CARD";
    public const string BattleShopUpgradeFirst = "UI_BATTLE_SHOP_UPGRADE_FIRST";
    public const string BattleShopRemoveFirst = "UI_BATTLE_SHOP_REMOVE_FIRST";
    public const string BattleShopGiftDarkCard = "UI_BATTLE_SHOP_GIFT_DARK_CARD";
    public const string BattleShopGiftHeal = "UI_BATTLE_SHOP_GIFT_HEAL";
    public const string BattleShopGiftClearHeat = "UI_BATTLE_SHOP_GIFT_CLEAR_HEAT";
    public const string BattleShopLeave = "UI_BATTLE_SHOP_LEAVE";
    public const string BattleShopSkipPurchase = "UI_BATTLE_SHOP_SKIP_PURCHASE";
    public const string BattleShopInsufficientGold = "UI_BATTLE_SHOP_INSUFFICIENT_GOLD";
    public const string BattleHeatStageLow = "UI_BATTLE_HEAT_STAGE_LOW";
    public const string BattleHeatStageMedium = "UI_BATTLE_HEAT_STAGE_MEDIUM";
    public const string BattleHeatStageHigh = "UI_BATTLE_HEAT_STAGE_HIGH";
    public const string BattleHeatStageDeath = "UI_BATTLE_HEAT_STAGE_DEATH";
    public const string BattleEncounterNormal = "UI_BATTLE_ENCOUNTER_NORMAL";
    public const string BattleEncounterElite = "UI_BATTLE_ENCOUNTER_ELITE";
    public const string BattleEncounterEvent = "UI_BATTLE_ENCOUNTER_EVENT";
    public const string BattleEncounterFinaleEntrance = "UI_BATTLE_ENCOUNTER_FINALE_ENTRANCE";
    public const string BattleFinaleNotStarted = "UI_BATTLE_FINALE_NOT_STARTED";
    public const string BattleFinaleBoss = "UI_BATTLE_FINALE_BOSS";
    public const string BattleFinaleTrial = "UI_BATTLE_FINALE_TRIAL";
    public const string BattleFinaleEnding = "UI_BATTLE_FINALE_ENDING";
    public const string BattleFinaleFallback = "UI_BATTLE_FINALE_FALLBACK";
    public const string BattleTargetEnemy = "UI_BATTLE_TARGET_ENEMY";
    public const string BattleTargetSelf = "UI_BATTLE_TARGET_SELF";
    public const string BattleTargetNone = "UI_BATTLE_TARGET_NONE";

    // F022 卡组预览文案。
    public const string DeckPreviewOpen = "UI_DECK_PREVIEW_OPEN";
    public const string DeckPreviewTitle = "UI_DECK_PREVIEW_TITLE";
    public const string DeckPreviewClose = "UI_DECK_PREVIEW_CLOSE";
    public const string DeckPreviewSummary = "UI_DECK_PREVIEW_SUMMARY";
    public const string DeckPreviewContextDeck = "UI_DECK_PREVIEW_CONTEXT_DECK";
    public const string DeckPreviewContextDraw = "UI_DECK_PREVIEW_CONTEXT_DRAW";
    public const string DeckPreviewContextDiscard = "UI_DECK_PREVIEW_CONTEXT_DISCARD";
    public const string DeckPreviewDrawOrderHidden = "UI_DECK_PREVIEW_DRAW_ORDER_HIDDEN";
    public const string DeckPreviewEmpty = "UI_DECK_PREVIEW_EMPTY";
    public const string DeckPreviewSortObtained = "UI_DECK_PREVIEW_SORT_OBTAINED";
    public const string DeckPreviewSortType = "UI_DECK_PREVIEW_SORT_TYPE";
    public const string DeckPreviewSortCost = "UI_DECK_PREVIEW_SORT_COST";
    public const string DeckPreviewSortName = "UI_DECK_PREVIEW_SORT_NAME";
    public const string DeckPreviewSortAscending = "UI_DECK_PREVIEW_SORT_ASCENDING";
    public const string DeckPreviewSortDescending = "UI_DECK_PREVIEW_SORT_DESCENDING";
    public const string DeckPreviewStateBase = "UI_DECK_PREVIEW_STATE_BASE";
    public const string DeckPreviewStateUpgraded = "UI_DECK_PREVIEW_STATE_UPGRADED";
    public const string DeckPreviewStateNormal = "UI_DECK_PREVIEW_STATE_NORMAL";
    public const string DeckPreviewStateDark = "UI_DECK_PREVIEW_STATE_DARK";
    public const string DeckPreviewStateEcho = "UI_DECK_PREVIEW_STATE_ECHO";
    public const string DeckPreviewShowUpgrades = "UI_DECK_PREVIEW_SHOW_UPGRADES";
    public const string DeckPreviewDetailsPrevious = "UI_DECK_PREVIEW_DETAILS_PREVIOUS";
    public const string DeckPreviewDetailsNext = "UI_DECK_PREVIEW_DETAILS_NEXT";
    public const string DeckPreviewDetailsPosition = "UI_DECK_PREVIEW_DETAILS_POSITION";
    public const string DeckPreviewArchetypes = "UI_DECK_PREVIEW_ARCHETYPES";
    public const string DeckPreviewEffect = "UI_DECK_PREVIEW_EFFECT";
    public const string DeckPreviewCardInstance = "UI_DECK_PREVIEW_CARD_INSTANCE";
    public const string DeckPreviewUpgradePreviewNotice = "UI_DECK_PREVIEW_UPGRADE_PREVIEW_NOTICE";
    public const string DeckPreviewUpgradePreviewOff = "UI_DECK_PREVIEW_UPGRADE_PREVIEW_OFF";

    // 战斗 HUD 低语文案 key。
    public const string BattleWhisperIdle = "UI_BATTLE_WHISPER_IDLE";
    public const string BattleWhisperHeatHigh = "UI_BATTLE_WHISPER_HEAT_HIGH";
    public const string BattleWhisperLowHealth = "UI_BATTLE_WHISPER_LOW_HEALTH";
    public const string BattleWhisperDeath = "UI_BATTLE_WHISPER_DEATH";
    public const string BattleWhisperConfirm = "UI_BATTLE_WHISPER_CONFIRM";
    public const string BattleWhisperMarked = "UI_BATTLE_WHISPER_MARKED";
    public const string BattleWhisperEcho = "UI_BATTLE_WHISPER_ECHO";

    // 暂停菜单文案。
    public const string PauseTitle = "UI_PAUSE_TITLE";
    public const string PauseResume = "UI_PAUSE_RESUME";
    public const string PauseMainMenu = "UI_PAUSE_MAIN_MENU";

    // 通用 Toast 文案。
    public const string ToastReady = "UI_TOAST_READY";
    public const string ToastPaused = "UI_TOAST_PAUSED";
    public const string ToastResumed = "UI_TOAST_RESUMED";
}
