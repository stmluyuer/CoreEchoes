using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

/// <summary>
/// 音频请求分类。
/// 用于区分音乐、游戏音效和 UI 音效的资源表与音量总线。
/// </summary>
public enum AudioRequestCategory
{
	/// <summary>
	/// 背景音乐请求。
	/// </summary>
	Bgm,

	/// <summary>
	/// 游戏表现音效请求。
	/// </summary>
	Sfx,

	/// <summary>
	/// UI 交互音效请求。
	/// </summary>
	Ui,
}

/// <summary>
/// 表现层音频入口。
/// 负责建立轻量总线、应用用户音量偏好，并记录播放意图；不裁定玩法结果。
/// </summary>
public partial class AudioManager : Node
{
	/// <summary>
	/// Godot 默认主总线名称。
	/// </summary>
	public const string MasterBusName = "Master";

	/// <summary>
	/// 背景音乐总线名称。
	/// </summary>
	public const string BgmBusName = "BGM";

	/// <summary>
	/// 游戏音效总线名称。
	/// </summary>
	public const string SfxBusName = "SFX";

	/// <summary>
	/// UI 音效总线名称。
	/// </summary>
	public const string UiBusName = "UI";

	/// <summary>
	/// 主菜单占位音乐资源 ID。
	/// </summary>
	public const string MainMenuBgmId = "main_menu";

	/// <summary>
	/// 占位命中音效资源 ID。
	/// </summary>
	public const string PlaceholderHitId = "placeholder_hit";

	/// <summary>
	/// UI 确认音效资源 ID。
	/// </summary>
	public const string UiConfirmId = "ui_confirm";

	/// <summary>
	/// UI 取消音效资源 ID。
	/// </summary>
	public const string UiCancelId = "ui_cancel";

	/// <summary>
	/// 提交到仓库的表现层音频资源映射。
	/// 运行时优先读取它；读取失败时回退到内置默认表，避免资源配置问题阻止启动。
	/// </summary>
	public const string AudioManifestPath = "res://assets/data/presentation/audio_manifest.json";

	public const string CombatBgmId = "combat_cavern";
	public const string BossBgmId = "boss_debt_reclaim";
	public const string TrialBgmId = "true_trial_echo";
	public const string EndingBgmId = "ending_screen";
	public const string CardDrawId = "card_draw";
	public const string CardPlayGenericId = "card_play_generic";
	public const string IceAttackId = "ice_attack";
	public const string IceShieldId = "ice_shield";
	public const string HeatDownId = "heat_down";
	public const string DrawActionGainId = "draw_action_gain";
	public const string FreezeApplyId = "freeze_apply";
	public const string FreezeShatterId = "freeze_shatter";
	public const string PlayerHurtId = "player_hurt";
	public const string EnemyHurtId = "enemy_hurt";
	public const string EnemyDeathId = "enemy_death";
	public const string HeatRiseId = "heat_rise";
	public const string HeatHighWarningId = "heat_high_warning";
	public const string PKeyLowHumId = "p_key_low_hum";
	public const string PKeyHeartbeatId = "p_key_heartbeat";
	public const string TouchItMomentId = "touch_it_moment";
	public const string DarkCardPlayId = "dark_card_play";
	public const string HeartMarkGainId = "heart_mark_gain";
	public const string RestraintEchoGainId = "restraint_echo_gain";
	public const string ShopOpenId = "shop_open";
	public const string ShopPurchaseUpgradeId = "shop_purchase_upgrade";
	public const string EventOpenId = "event_open";
	public const string EventTouchItId = "event_touch_it";
	public const string BossEntranceId = "boss_entrance";
	public const string BossReclaimTriggerId = "boss_reclaim_trigger";
	public const string BossEarthcoreRebirthId = "boss_earthcore_rebirth";
	public const string TrueTrialTurnChimeId = "true_trial_turn_chime";
	public const string EndingDeathStingerId = "ending_death_stinger";
	public const string EndingIncompleteTruthStingerId = "ending_incomplete_truth_stinger";
	public const string EndingTrueStingerId = "ending_true_stinger";

	private const float MutedVolumeDb = -80.0f;

	// 内置表只作为 manifest 缺失或损坏时的兜底；正常运行使用 audio_manifest.json。
	private static readonly Dictionary<string, string> DefaultBgmResources = new()
	{
		[MainMenuBgmId] = "res://assets/audio/music/main_menu_theme.ogg",
		[CombatBgmId] = "res://assets/audio/music/combat_cavern_loop.ogg",
		[BossBgmId] = "res://assets/audio/music/boss_debt_reclaim_loop.ogg",
		[TrialBgmId] = "res://assets/audio/music/true_trial_echo_loop.ogg",
		[EndingBgmId] = "res://assets/audio/music/ending_screen_loop.ogg",
	};

	private static readonly Dictionary<string, string> DefaultSfxResources = new()
	{
		[PlaceholderHitId] = "res://assets/audio/sfx/placeholder_hit.wav",
		[CardDrawId] = "res://assets/audio/sfx/card_draw.wav",
		[CardPlayGenericId] = "res://assets/audio/sfx/card_play_generic.wav",
		[IceAttackId] = "res://assets/audio/sfx/ice_attack.wav",
		[IceShieldId] = "res://assets/audio/sfx/ice_shield.wav",
		[HeatDownId] = "res://assets/audio/sfx/heat_down.wav",
		[DrawActionGainId] = "res://assets/audio/sfx/draw_action_gain.wav",
		[FreezeApplyId] = "res://assets/audio/sfx/freeze_apply.wav",
		[FreezeShatterId] = "res://assets/audio/sfx/freeze_shatter.wav",
		[PlayerHurtId] = "res://assets/audio/sfx/player_hurt.wav",
		[EnemyHurtId] = "res://assets/audio/sfx/enemy_hurt.wav",
		[EnemyDeathId] = "res://assets/audio/sfx/enemy_death.wav",
		[HeatRiseId] = "res://assets/audio/sfx/heat_rise.wav",
		[HeatHighWarningId] = "res://assets/audio/sfx/heat_high_warning.wav",
		[PKeyLowHumId] = "res://assets/audio/sfx/p_key_low_hum.wav",
		[PKeyHeartbeatId] = "res://assets/audio/sfx/p_key_heartbeat.wav",
		[TouchItMomentId] = "res://assets/audio/sfx/touch_it_moment.wav",
		[DarkCardPlayId] = "res://assets/audio/sfx/dark_card_play.wav",
		[HeartMarkGainId] = "res://assets/audio/sfx/heart_mark_gain.wav",
		[RestraintEchoGainId] = "res://assets/audio/sfx/restraint_echo_gain.wav",
		[ShopOpenId] = "res://assets/audio/sfx/shop_open.wav",
		[ShopPurchaseUpgradeId] = "res://assets/audio/sfx/shop_purchase_upgrade.wav",
		[EventOpenId] = "res://assets/audio/sfx/event_open.wav",
		[EventTouchItId] = "res://assets/audio/sfx/event_touch_it.wav",
		[BossEntranceId] = "res://assets/audio/sfx/boss_entrance.wav",
		[BossReclaimTriggerId] = "res://assets/audio/sfx/boss_reclaim_trigger.wav",
		[BossEarthcoreRebirthId] = "res://assets/audio/sfx/boss_earthcore_rebirth.wav",
		[TrueTrialTurnChimeId] = "res://assets/audio/sfx/true_trial_turn_chime.wav",
		[EndingDeathStingerId] = "res://assets/audio/sfx/ending_death_stinger.wav",
		[EndingIncompleteTruthStingerId] = "res://assets/audio/sfx/ending_incomplete_truth_stinger.wav",
		[EndingTrueStingerId] = "res://assets/audio/sfx/ending_true_stinger.wav",
	};

	private static readonly Dictionary<string, string> DefaultUiResources = new()
	{
		[UiConfirmId] = "res://assets/audio/sfx/ui/ui_confirm_gem.wav",
		[UiCancelId] = "res://assets/audio/sfx/ui/ui_cancel_stone.wav",
	};

	private Dictionary<string, string> _bgmResources = new(DefaultBgmResources);
	private Dictionary<string, string> _sfxResources = new(DefaultSfxResources);
	private Dictionary<string, string> _uiResources = new(DefaultUiResources);

	// Autoload 节点在运行时创建播放器，避免每个场景重复铺 AudioStreamPlayer。
	private AudioStreamPlayer _bgmPlayer;
	private AudioStreamPlayer _sfxPlayer;
	private AudioStreamPlayer _uiPlayer;

	/// <summary>
	/// 最近一次音频请求分类，用于测试和调试面板观察。
	/// </summary>
	public AudioRequestCategory? LastRequestCategory { get; private set; }

	/// <summary>
	/// 最近一次音频请求 ID，用于测试和调试面板观察。
	/// </summary>
	public string LastRequestId { get; private set; } = string.Empty;

	/// <summary>
	/// 最近一次音频请求使用的总线名称。
	/// </summary>
	public string LastRequestBusName { get; private set; } = string.Empty;

	/// <summary>
	/// 最近一次成功加载的音频资源路径。
	/// </summary>
	public string LastRequestResourcePath { get; private set; } = string.Empty;

	/// <summary>
	/// 最近一次初始化是否成功读取了音频 manifest。
	/// 用于 smoke 验证迁移后的数据入口确实生效。
	/// </summary>
	public bool IsAudioManifestLoaded { get; private set; }

	/// <summary>
	/// Godot Autoload 就绪入口。
	/// 初始化总线和播放器，并立即应用本机用户音量偏好。
	/// </summary>
	public override void _Ready()
	{
		AudioServer.SetBusMute(AudioServer.GetBusIndex(MasterBusName), true);
		LoadAudioManifest();
		EnsureAudioBuses();
		EnsurePlayers();
		ApplySettings(UserSettingsStore.Load());
	}

	/// <summary>
	/// 确保项目需要的音频总线存在。
	/// 可被设置界面或测试重复调用，内部会复用已有总线。
	/// </summary>
	public static void EnsureAudioBuses()
	{
		EnsureBus(BgmBusName);
		EnsureBus(SfxBusName);
		EnsureBus(UiBusName);
	}

	/// <summary>
	/// 将用户音量偏好应用到音频总线。
	/// </summary>
	/// <param name="settings">本机用户偏好。</param>
	public void ApplySettings(UserSettings settings)
	{
		ApplySettingsToBuses(settings);
	}

	/// <summary>
	/// 将用户音量偏好应用到 Godot AudioServer。
	/// </summary>
	/// <param name="settings">本机用户偏好。</param>
	public static void ApplySettingsToBuses(UserSettings settings)
	{
		EnsureAudioBuses();
		SetBusLinearVolume(MasterBusName, settings.MasterVolume);
		SetBusLinearVolume(BgmBusName, settings.BgmVolume);
		SetBusLinearVolume(SfxBusName, settings.SfxVolume);
		SetBusLinearVolume(UiBusName, settings.UiVolume);
	}

	/// <summary>
	/// 请求播放背景音乐。
	/// </summary>
	/// <param name="musicId">资源表中的音乐 ID。</param>
	/// <returns>请求成功播放时返回 true。</returns>
	public bool RequestBgm(string musicId)
	{
		return RequestAudio(AudioRequestCategory.Bgm, musicId, BgmBusName, _bgmResources, GetBgmPlayer());
	}

	/// <summary>
	/// 请求播放游戏表现音效。
	/// </summary>
	/// <param name="soundId">资源表中的音效 ID。</param>
	/// <returns>请求成功播放时返回 true。</returns>
	public bool RequestSfx(string soundId)
	{
		return RequestAudio(AudioRequestCategory.Sfx, soundId, SfxBusName, _sfxResources, GetSfxPlayer());
	}

	/// <summary>
	/// 请求播放 UI 交互音效。
	/// </summary>
	/// <param name="soundId">资源表中的 UI 音效 ID。</param>
	/// <returns>请求成功播放时返回 true。</returns>
	public bool RequestUiSound(string soundId)
	{
		return RequestAudio(AudioRequestCategory.Ui, soundId, UiBusName, _uiResources, GetUiPlayer());
	}

	private void LoadAudioManifest()
	{
		IsAudioManifestLoaded = false;

		if (!FileAccess.FileExists(AudioManifestPath))
		{
			GD.Print($"[AudioManager] Audio manifest not found. Using built-in defaults: {AudioManifestPath}");
			return;
		}

		using var file = FileAccess.Open(AudioManifestPath, FileAccess.ModeFlags.Read);
		if (file is null)
		{
			GD.Print($"[AudioManager] Could not open audio manifest. Using built-in defaults: {AudioManifestPath}");
			return;
		}

		if (!TryParseAudioManifest(file.GetAsText(), out var manifest))
		{
			GD.Print($"[AudioManager] Invalid audio manifest. Using built-in defaults: {AudioManifestPath}");
			return;
		}

		_bgmResources = manifest.Bgm;
		_sfxResources = manifest.Sfx;
		_uiResources = manifest.Ui;
		IsAudioManifestLoaded = true;
	}

	private static bool TryParseAudioManifest(string json, out AudioResourceManifest manifest)
	{
		manifest = AudioResourceManifest.Default;

		if (string.IsNullOrWhiteSpace(json))
		{
			return false;
		}

		try
		{
			using var document = JsonDocument.Parse(json);
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				return false;
			}

			var bgm = ReadManifestCategory(root, "bgm");
			var sfx = ReadManifestCategory(root, "sfx");
			var ui = ReadManifestCategory(root, "ui");
			if (bgm.Count == 0 || sfx.Count == 0 || ui.Count == 0)
			{
				return false;
			}

			manifest = new AudioResourceManifest(bgm, sfx, ui);
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static Dictionary<string, string> ReadManifestCategory(JsonElement root, string propertyName)
	{
		var resources = new Dictionary<string, string>();
		if (!root.TryGetProperty(propertyName, out var category) || category.ValueKind != JsonValueKind.Object)
		{
			return resources;
		}

		foreach (var item in category.EnumerateObject())
		{
			if (item.Value.ValueKind != JsonValueKind.String)
			{
				continue;
			}

			var resourcePath = item.Value.GetString();
			if (string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(resourcePath))
			{
				continue;
			}

			resources[item.Name] = resourcePath;
		}

		return resources;
	}

	private bool RequestAudio(
		AudioRequestCategory category,
		string audioId,
		string busName,
		Dictionary<string, string> resources,
		AudioStreamPlayer player
	)
	{
		LastRequestCategory = category;
		LastRequestId = audioId ?? string.Empty;
		LastRequestBusName = busName;
		LastRequestResourcePath = string.Empty;

		if (string.IsNullOrWhiteSpace(audioId))
		{
			GD.Print($"[AudioManager] Ignored empty {category} audio request.");
			return false;
		}

		var busIndex = AudioServer.GetBusIndex(busName);
		if (busIndex < 0)
		{
			GD.Print($"[AudioManager] Missing audio bus '{busName}' for request '{audioId}'.");
			return false;
		}

		if (!resources.TryGetValue(audioId, out var resourcePath))
		{
			GD.Print($"[AudioManager] No audio resource configured for {category} id '{audioId}'.");
			return false;
		}

		var stream = ResourceLoader.Load<AudioStream>(resourcePath);
		if (stream is null)
		{
			GD.Print($"[AudioManager] Could not load audio resource for {category} id '{audioId}': {resourcePath}");
			return false;
		}

		if (stream is AudioStreamWav wav && category == AudioRequestCategory.Bgm)
		{
			// 当前占位 BGM 使用 wav 资源，运行时开启循环即可满足主菜单冒烟验证。
			wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
		}
		else if (stream is AudioStreamOggVorbis ogg && category == AudioRequestCategory.Bgm)
		{
			ogg.Loop = true;
		}

		player.Bus = busName;
		player.Stream = stream;
		player.Play();
		LastRequestResourcePath = resourcePath;
		return true;
	}

	private void EnsurePlayers()
	{
		_bgmPlayer ??= CreatePlayer("BgmPlayer", BgmBusName);
		_sfxPlayer ??= CreatePlayer("SfxPlayer", SfxBusName);
		_uiPlayer ??= CreatePlayer("UiPlayer", UiBusName);
	}

	private AudioStreamPlayer GetBgmPlayer()
	{
		EnsurePlayers();
		return _bgmPlayer;
	}

	private AudioStreamPlayer GetSfxPlayer()
	{
		EnsurePlayers();
		return _sfxPlayer;
	}

	private AudioStreamPlayer GetUiPlayer()
	{
		EnsurePlayers();
		return _uiPlayer;
	}

	private AudioStreamPlayer CreatePlayer(string nodeName, string busName)
	{
		var player = new AudioStreamPlayer
		{
			Name = nodeName,
			Bus = busName,
		};

		AddChild(player);
		return player;
	}

	private static void EnsureBus(string busName)
	{
		var existingIndex = AudioServer.GetBusIndex(busName);
		if (existingIndex >= 0)
		{
			AudioServer.SetBusSend(existingIndex, MasterBusName);
			return;
		}

		var newIndex = AudioServer.GetBusCount();
		AudioServer.AddBus(newIndex);
		AudioServer.SetBusName(newIndex, busName);
		AudioServer.SetBusSend(newIndex, MasterBusName);
	}

	private static void SetBusLinearVolume(string busName, float linearVolume)
	{
		var busIndex = AudioServer.GetBusIndex(busName);
		if (busIndex < 0)
		{
			GD.Print($"[AudioManager] Could not apply volume. Missing audio bus '{busName}'.");
			return;
		}

		var clampedVolume = Mathf.Clamp(linearVolume, 0.0f, 1.0f);
		// Godot 总线使用分贝值；配置层保存 0 到 1 的线性音量方便 UI 展示。
		var volumeDb = clampedVolume <= 0.0f ? MutedVolumeDb : Mathf.LinearToDb(clampedVolume);
		AudioServer.SetBusVolumeDb(busIndex, volumeDb);
	}

	private sealed record AudioResourceManifest(
		Dictionary<string, string> Bgm,
		Dictionary<string, string> Sfx,
		Dictionary<string, string> Ui
	)
	{
		public static AudioResourceManifest Default => new(
			new Dictionary<string, string>(DefaultBgmResources),
			new Dictionary<string, string>(DefaultSfxResources),
			new Dictionary<string, string>(DefaultUiResources)
		);
	}
}
