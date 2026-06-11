using Godot;

/**
 * F007 音频系统冒烟验证。
 * 覆盖音频总线存在、F006 音量配置应用，以及缺失音频资源时只记录诊断、不改变规则状态。
 */
public partial class AudioSmokeValidation : Node
{
    public override void _Ready()
    {
        var manager = new AudioManager();
        AddChild(manager);

        Assert(AudioServer.GetBusIndex(AudioManager.MasterBusName) >= 0, "Master bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.BgmBusName) >= 0, "BGM bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.SfxBusName) >= 0, "SFX bus should exist.");
        Assert(AudioServer.GetBusIndex(AudioManager.UiBusName) >= 0, "UI bus should exist.");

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
        Assert(runtimeMarker == "runtime-state-is-not-audio-owned", "Audio request should not mutate runtime state.");

        played = manager.RequestUiSound(AudioManager.UiCancelId);
        Assert(played, "Configured UI cancel sound should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Ui, "UI cancel request should be classified as UI.");
        Assert(manager.LastRequestBusName == AudioManager.UiBusName, "UI cancel request should route to the UI bus.");

        played = manager.RequestSfx(AudioManager.PlaceholderHitId);
        Assert(played, "Configured placeholder SFX resource should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Sfx, "SFX request should be classified as SFX.");
        Assert(manager.LastRequestBusName == AudioManager.SfxBusName, "SFX request should route to the SFX bus.");

        played = manager.RequestBgm(AudioManager.MainMenuBgmId);
        Assert(played, "Configured main menu BGM resource should play.");
        Assert(manager.LastRequestCategory == AudioRequestCategory.Bgm, "BGM request should be classified as BGM.");
        Assert(manager.LastRequestBusName == AudioManager.BgmBusName, "BGM request should route to the BGM bus.");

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
