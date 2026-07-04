using System;
using Godot;

public partial class ShopHudSmokeValidation : Control
{
	private const string BattleHudScenePath = "res://ui/combat/battle_hud.tscn";
	private const string ResultFileName = "shop_hud_smoke_result.txt";
	private BattleHud _hud;

	public override async void _Ready()
	{
		try
		{
			await RunSmoke();
		}
		catch (Exception exception)
		{
			WriteResult($"FAILED\n{exception}");
			GD.PushError($"[ShopHudSmokeValidation] {exception.Message}");
			GetTree().Quit(1);
		}
	}

	private async System.Threading.Tasks.Task RunSmoke()
	{
		LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.EnglishLanguage });
		SetAnchorsPreset(LayoutPreset.FullRect);
		SetOffsetsPreset(LayoutPreset.FullRect);

		var scene = ResourceLoader.Load<PackedScene>(BattleHudScenePath);
		_hud = scene.Instantiate<BattleHud>();
		AddChild(_hud);
		_hud.SetAnchorsPreset(LayoutPreset.FullRect);
		_hud.SetOffsetsPreset(LayoutPreset.FullRect);
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		_hud.StartNewRunForSmokeTest(16);
		await AdvanceToFirstShop();

		Assert(_hud.ProgressStatusText.Contains("Miner's Lamp Shop"), "Shop state should be presented as an in-world shop.");
		Assert(_hud.ProgressStatusText.Contains("Choose one card"), "Shop state should explain the one-pick shelf flow.");
		Assert(_hud.ShopCardsUseHandCardTemplateForSmokeTest, "Shop stock should reuse the hand card PackedScene template.");
		Assert(!_hud.HasFlowActionForSmokeTest("shop_upgrade"), "Shop should no longer expose an upgrade action.");
		Assert(!_hud.HasFlowActionForSmokeTest("shop_remove"), "Shop should no longer expose a remove-card action.");
		Assert(_hud.HasFlowActionForSmokeTest("leave_shop"), "Shop should still expose the leave action.");
		Assert(_hud.GetFlowActionTextForSmokeTest("leave_shop").Contains("Skip Purchase"), "Shop leave should be a secondary skip-purchase action.");

		WriteResult("PASSED");
		GD.Print("[ShopHudSmokeValidation] Passed.");
		GetTree().Quit();
	}

	private async System.Threading.Tasks.Task AdvanceToFirstShop()
	{
		for (var guard = 0; guard < 20; guard++)
		{
			await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
			var snapshot = _hud.SnapshotForSmokeTest;
			switch (snapshot.Run.EncounterType)
			{
				case EarthcoreEchoes.Core.Combat.RunEncounterType.NormalCombat:
				case EarthcoreEchoes.Core.Combat.RunEncounterType.EliteCombat:
					_hud.CompleteCurrentCombatForRunSmokeTest();
					Assert(_hud.HasFlowActionForSmokeTest("skip_reward"), $"Reward action missing on layer {snapshot.Run.CurrentLayer}.");
					_hud.PressFlowActionForSmokeTest("skip_reward");
					Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer + 1, $"Reward should auto-continue after layer {snapshot.Run.CurrentLayer}.");
					break;
				case EarthcoreEchoes.Core.Combat.RunEncounterType.Event:
					var action = _hud.HasFlowActionForSmokeTest("event_careful") ? "event_careful" :
						_hud.HasFlowActionForSmokeTest("event_dig") ? "event_dig" :
						_hud.HasFlowActionForSmokeTest("event_ignore") ? "event_ignore" :
						string.Empty;
					Assert(!string.IsNullOrWhiteSpace(action), $"Event action missing on layer {snapshot.Run.CurrentLayer}.");
					_hud.PressFlowActionForSmokeTest(action);
					Assert(_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer + 1, $"Event should auto-continue after layer {snapshot.Run.CurrentLayer}.");
					break;
				case EarthcoreEchoes.Core.Combat.RunEncounterType.Shop:
					return;
				default:
					throw new InvalidOperationException($"Unexpected encounter before shop: {snapshot.Run.EncounterType}.");
			}

			if (_hud.SnapshotForSmokeTest.Run.CurrentLayer == snapshot.Run.CurrentLayer)
			{
				Assert(_hud.HasFlowActionForSmokeTest("continue_run"), $"Continue action missing after layer {snapshot.Run.CurrentLayer}.");
				_hud.PressFlowActionForSmokeTest("continue_run");
			}
		}

		throw new InvalidOperationException("Could not reach a shop encounter during smoke validation.");
	}

	private void Assert(bool condition, string message)
	{
		if (condition)
		{
			return;
		}

		GD.PushError($"[ShopHudSmokeValidation] {message}");
		GetTree().Quit(1);
		throw new InvalidOperationException(message);
	}

	private static void WriteResult(string text)
	{
		var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
		DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

		using var file = FileAccess.Open($"{outputDirectory}/{ResultFileName}", FileAccess.ModeFlags.Write);
		file?.StoreString(text);
	}
}
