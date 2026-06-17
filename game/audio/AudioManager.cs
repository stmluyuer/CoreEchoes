using System.Collections.Generic;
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

    private const float MutedVolumeDb = -80.0f;

    // 当前阶段使用轻量资源表集中声明音频 ID，后续正式资源接入时可迁移到数据配置。
    private static readonly Dictionary<string, string> BgmResources = new()
    {
        [MainMenuBgmId] = "res://assets/audio/music/main_menu_loop.wav",
    };

    private static readonly Dictionary<string, string> SfxResources = new()
    {
        [PlaceholderHitId] = "res://assets/audio/sfx/placeholder_hit.wav",
    };

    private static readonly Dictionary<string, string> UiResources = new()
    {
        [UiConfirmId] = "res://assets/audio/sfx/ui/ui_confirm.wav",
        [UiCancelId] = "res://assets/audio/sfx/ui/ui_cancel.wav",
    };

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
    /// Godot Autoload 就绪入口。
    /// 初始化总线和播放器，并立即应用本机用户音量偏好。
    /// </summary>
    public override void _Ready()
    {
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
        return RequestAudio(AudioRequestCategory.Bgm, musicId, BgmBusName, BgmResources, GetBgmPlayer());
    }

    /// <summary>
    /// 请求播放游戏表现音效。
    /// </summary>
    /// <param name="soundId">资源表中的音效 ID。</param>
    /// <returns>请求成功播放时返回 true。</returns>
    public bool RequestSfx(string soundId)
    {
        return RequestAudio(AudioRequestCategory.Sfx, soundId, SfxBusName, SfxResources, GetSfxPlayer());
    }

    /// <summary>
    /// 请求播放 UI 交互音效。
    /// </summary>
    /// <param name="soundId">资源表中的 UI 音效 ID。</param>
    /// <returns>请求成功播放时返回 true。</returns>
    public bool RequestUiSound(string soundId)
    {
        return RequestAudio(AudioRequestCategory.Ui, soundId, UiBusName, UiResources, GetUiPlayer());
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
}
