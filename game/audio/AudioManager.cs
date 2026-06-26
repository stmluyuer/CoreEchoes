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
	/// 运行时读取它作为唯一默认音频资源映射。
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
	private const float MinResourceGainDb = -24.0f;
	private const float MaxResourceGainDb = 12.0f;

	private Dictionary<string, AudioResourceEntry> _bgmResources = new();
	private Dictionary<string, AudioResourceEntry> _sfxResources = new();
	private Dictionary<string, AudioResourceEntry> _uiResources = new();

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
	/// 最近一次成功应用的单资源基础增益，单位为分贝。
	/// </summary>
	public float LastRequestGainDb { get; private set; }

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
		EnsureBusAudible(MasterBusName);
		EnsureBusAudible(BgmBusName);
		EnsureBusAudible(SfxBusName);
		EnsureBusAudible(UiBusName);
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
			throw new InvalidOperationException($"Audio manifest not found: {AudioManifestPath}");
		}

		using var file = FileAccess.Open(AudioManifestPath, FileAccess.ModeFlags.Read);
		if (file is null)
		{
			throw new InvalidOperationException($"Could not open audio manifest: {AudioManifestPath}");
		}

		if (!TryParseAudioManifest(file.GetAsText(), out var manifest))
		{
			throw new InvalidOperationException($"Invalid audio manifest: {AudioManifestPath}");
		}

		_bgmResources = manifest.Bgm;
		_sfxResources = manifest.Sfx;
		_uiResources = manifest.Ui;
		IsAudioManifestLoaded = true;
	}

	private static bool TryParseAudioManifest(string json, out AudioResourceManifest manifest)
	{
		manifest = null;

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

	private static Dictionary<string, AudioResourceEntry> ReadManifestCategory(JsonElement root, string propertyName)
	{
		var resources = new Dictionary<string, AudioResourceEntry>();
		if (!root.TryGetProperty(propertyName, out var category) || category.ValueKind != JsonValueKind.Object)
		{
			return resources;
		}

		foreach (var item in category.EnumerateObject())
		{
			if (string.IsNullOrWhiteSpace(item.Name) || !TryReadAudioResourceEntry(item.Value, out var entry))
			{
				continue;
			}

			resources[item.Name] = entry;
		}

		return resources;
	}

	private static bool TryReadAudioResourceEntry(JsonElement value, out AudioResourceEntry entry)
	{
		entry = null;

		if (value.ValueKind == JsonValueKind.String)
		{
			var resourcePath = value.GetString();
			if (string.IsNullOrWhiteSpace(resourcePath))
			{
				return false;
			}

			entry = new AudioResourceEntry(resourcePath, 0.0f);
			return true;
		}

		if (value.ValueKind != JsonValueKind.Object)
		{
			return false;
		}

		if (!value.TryGetProperty("path", out var pathElement) || pathElement.ValueKind != JsonValueKind.String)
		{
			return false;
		}

		var path = pathElement.GetString();
		if (string.IsNullOrWhiteSpace(path))
		{
			return false;
		}

		var gainDb = 0.0f;
		if (value.TryGetProperty("gain_db", out var gainElement) && gainElement.ValueKind == JsonValueKind.Number)
		{
			if (!gainElement.TryGetSingle(out gainDb))
			{
				return false;
			}

			gainDb = Mathf.Clamp(gainDb, MinResourceGainDb, MaxResourceGainDb);
		}

		entry = new AudioResourceEntry(path, gainDb);
		return true;
	}

	private bool RequestAudio(
		AudioRequestCategory category,
		string audioId,
		string busName,
		Dictionary<string, AudioResourceEntry> resources,
		AudioStreamPlayer player
	)
	{
		LastRequestCategory = category;
		LastRequestId = audioId ?? string.Empty;
		LastRequestBusName = busName;
		LastRequestResourcePath = string.Empty;
		LastRequestGainDb = 0.0f;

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

		if (!resources.TryGetValue(audioId, out var entry))
		{
			GD.Print($"[AudioManager] No audio resource configured for {category} id '{audioId}'.");
			return false;
		}

		var stream = ResourceLoader.Load<AudioStream>(entry.Path);
		if (stream is null)
		{
			GD.Print($"[AudioManager] Could not load audio resource for {category} id '{audioId}': {entry.Path}");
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
		player.VolumeDb = entry.GainDb;
		player.Play();
		LastRequestResourcePath = entry.Path;
		LastRequestGainDb = entry.GainDb;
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

	private static void EnsureBusAudible(string busName)
	{
		var busIndex = AudioServer.GetBusIndex(busName);
		if (busIndex < 0)
		{
			GD.Print($"[AudioManager] Could not unmute. Missing audio bus '{busName}'.");
			return;
		}

		AudioServer.SetBusMute(busIndex, false);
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
		Dictionary<string, AudioResourceEntry> Bgm,
		Dictionary<string, AudioResourceEntry> Sfx,
		Dictionary<string, AudioResourceEntry> Ui
	);

	private sealed record AudioResourceEntry(string Path, float GainDb);
}
