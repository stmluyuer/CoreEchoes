using System.Collections.Generic;
using Godot;

public enum AudioRequestCategory
{
    Bgm,
    Sfx,
    Ui,
}

/**
 * 表现层音频入口。
 * 负责建立轻量总线、应用用户音量偏好，并记录播放意图；不裁定玩法结果。
 */
public partial class AudioManager : Node
{
    public const string MasterBusName = "Master";
    public const string BgmBusName = "BGM";
    public const string SfxBusName = "SFX";
    public const string UiBusName = "UI";
    public const string MainMenuBgmId = "main_menu";
    public const string PlaceholderHitId = "placeholder_hit";
    public const string UiConfirmId = "ui_confirm";
    public const string UiCancelId = "ui_cancel";

    private const float MutedVolumeDb = -80.0f;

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

    private AudioStreamPlayer _bgmPlayer;
    private AudioStreamPlayer _sfxPlayer;
    private AudioStreamPlayer _uiPlayer;

    public AudioRequestCategory? LastRequestCategory { get; private set; }
    public string LastRequestId { get; private set; } = string.Empty;
    public string LastRequestBusName { get; private set; } = string.Empty;
    public string LastRequestResourcePath { get; private set; } = string.Empty;

    public override void _Ready()
    {
        EnsureAudioBuses();
        EnsurePlayers();
        ApplySettings(UserSettingsStore.Load());
    }

    public static void EnsureAudioBuses()
    {
        EnsureBus(BgmBusName);
        EnsureBus(SfxBusName);
        EnsureBus(UiBusName);
    }

    public void ApplySettings(UserSettings settings)
    {
        ApplySettingsToBuses(settings);
    }

    public static void ApplySettingsToBuses(UserSettings settings)
    {
        EnsureAudioBuses();
        SetBusLinearVolume(MasterBusName, settings.MasterVolume);
        SetBusLinearVolume(BgmBusName, settings.BgmVolume);
        SetBusLinearVolume(SfxBusName, settings.SfxVolume);
        SetBusLinearVolume(UiBusName, settings.UiVolume);
    }

    public bool RequestBgm(string musicId)
    {
        return RequestAudio(AudioRequestCategory.Bgm, musicId, BgmBusName, BgmResources, GetBgmPlayer());
    }

    public bool RequestSfx(string soundId)
    {
        return RequestAudio(AudioRequestCategory.Sfx, soundId, SfxBusName, SfxResources, GetSfxPlayer());
    }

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
        var volumeDb = clampedVolume <= 0.0f ? MutedVolumeDb : Mathf.LinearToDb(clampedVolume);
        AudioServer.SetBusVolumeDb(busIndex, volumeDb);
    }
}
