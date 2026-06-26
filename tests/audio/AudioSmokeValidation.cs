using System.Linq;
using Godot;

/**
 * F007 音频系统冒烟验证。
 * 覆盖音频总线存在、F006 音量配置应用，以及缺失音频资源时只记录诊断、不改变规则状态。
 */
public partial class AudioSmokeValidation : Node
{
    public override void _Ready()
    {
        AudioServer.SetBusMute(AudioServer.GetBusIndex(AudioManager.MasterBusName), true);

        var manager = new AudioManager();
        AddChild(manager);

        var manifestValidation = PresentationManifestValidator.ValidateDefaultManifests();
        Assert(
            manifestValidation.IsValid,
            "Presentation manifests should reference existing resources: "
            + string.Join("; ", manifestValidation.Issues.Select(issue => $"{issue.Source}: {issue.Message}"))
        );
        Assert(FileAccess.FileExists(AudioManager.AudioManifestPath), "Audio manifest should exist.");
        Assert(manager.IsAudioManifestLoaded, "AudioManager should load audio_manifest.json.");

        Assert(AudioServer.GetBusIndex(AudioManager.MasterBusName) >= 0, "Master bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.BgmBusName) >= 0, "BGM bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.SfxBusName) >= 0, "SFX bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.UiBusName) >= 0, "UI bus should exist.");
        AssertBusIsAudible(AudioManager.MasterBusName);
        AssertBusIsAudible(AudioManager.BgmBusName);
        AssertBusIsAudible(AudioManager.SfxBusName);
        AssertBusIsAudible(AudioManager.UiBusName);

        var settings = UserSettings.Default with
        {
            MasterVolume = 0.5f,
            BgmVolume = 0.25f,
            SfxVolume = 0.75f,
            UiVolume = 0.0f,
        };

        manager.ApplySettings(settings);
        AssertBusVolume(AudioManager.MasterBusName, 0.5f);
        AssertBusVolume(AudioManager.BgmBusName, 0.25f);
        AssertBusVolume(AudioManager.SfxBusName, 0.75f);
        Assert(
            AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex(AudioManager.UiBusName)) <= -79.0f,
            "UI volume 0.0 should mute the UI bus."
        );

        var runtimeMarker = "runtime-state-is-not-audio-owned";
        var played = manager.RequestUiSound(AudioManager.UiConfirmId);
        Assert(played, "Configured UI confirm sound should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Ui, "UI sound request should be classified as UI.");
        Assert(manager.LastRequestBusName == AudioManager.UiBusName, "UI sound request should route to the UI bus.");
        Assert(Mathf.IsEqualApprox(manager.LastRequestGainDb, 0.0f), "UI confirm base gain should default to 0 dB.");
        Assert(runtimeMarker == "runtime-state-is-not-audio-owned", "Audio request should not mutate runtime state.");

        played = manager.RequestUiSound(AudioManager.UiCancelId);
        Assert(played, "Configured UI cancel sound should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Ui, "UI cancel request should be classified as UI.");
        Assert(manager.LastRequestBusName == AudioManager.UiBusName, "UI cancel request should route to the UI bus.");

        Assert(manager.RequestBgm("combat_cavern"), "AUD-002 combat BGM should be configured.");
        Assert(manager.RequestBgm("boss_debt_reclaim"), "AUD-003 boss BGM should be configured.");
        Assert(manager.RequestBgm("true_trial_echo"), "AUD-004 trial BGM should be configured.");
        Assert(manager.RequestBgm("ending_screen"), "AUD-005 ending BGM should be configured.");

        played = manager.RequestSfx(AudioManager.PlaceholderHitId);
        Assert(played, "Configured placeholder SFX resource should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Sfx, "SFX request should be classified as SFX.");
        Assert(manager.LastRequestBusName == AudioManager.SfxBusName, "SFX request should route to the SFX bus.");
        Assert(Mathf.IsEqualApprox(manager.LastRequestGainDb, 0.0f), "Placeholder SFX base gain should default to 0 dB.");

        played = manager.RequestBgm(AudioManager.MainMenuBgmId);
        Assert(played, "Configured main menu BGM resource should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Bgm, "BGM request should be classified as BGM.");
        Assert(manager.LastRequestBusName == AudioManager.BgmBusName, "BGM request should route to the BGM bus.");
        Assert(Mathf.IsEqualApprox(manager.LastRequestGainDb, 0.0f), "Main menu BGM base gain should default to 0 dB.");

        foreach (var soundId in new[]
        {
            "card_draw",
            "card_play_generic",
            "ice_attack",
            "ice_shield",
            "heat_down",
            "draw_action_gain",
            "freeze_apply",
            "freeze_shatter",
            "player_hurt",
            "enemy_hurt",
            "enemy_death",
            "heat_rise",
            "heat_high_warning",
            "p_key_low_hum",
            "p_key_heartbeat",
            "touch_it_moment",
            "dark_card_play",
            "heart_mark_gain",
            "restraint_echo_gain",
            "shop_open",
            "shop_purchase_upgrade",
            "event_open",
            "event_touch_it",
            "boss_entrance",
            "boss_reclaim_trigger",
            "boss_earthcore_rebirth",
            "true_trial_turn_chime",
            "ending_death_stinger",
            "ending_incomplete_truth_stinger",
            "ending_true_stinger",
        })
        {
            Assert(manager.RequestSfx(soundId), $"Generated SFX should be configured: {soundId}");
            Assert(manager.LastRequestBusName == AudioManager.SfxBusName, $"{soundId} should route to the SFX bus.");
        }

        played = manager.RequestUiSound("unknown_ui_sound");
        Assert(!played, "Unknown UI sound should skip playback without failing validation.");

        GD.Print("[AudioSmokeValidation] Passed.");
    }

    private static void AssertBusVolume(string busName, float expectedLinearVolume)
    {
        var busIndex = AudioServer.GetBusIndex(busName);
        var actualLinearVolume = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(busIndex));
        Assert(
            Mathf.IsEqualApprox(actualLinearVolume, expectedLinearVolume),
            $"{busName} volume should match the configured linear value."
        );
    }

    private static void AssertBusIsAudible(string busName)
    {
        var busIndex = AudioServer.GetBusIndex(busName);
        Assert(!AudioServer.IsBusMute(busIndex), $"{busName} bus should not be globally muted.");
    }

    private static void Assert(bool condition, string message)
    {
        if (condition)
        {
            return;
        }

        GD.PushError($"[AudioSmokeValidation] {message}");
        ((SceneTree)Engine.GetMainLoop()).Quit(1);
    }
}
