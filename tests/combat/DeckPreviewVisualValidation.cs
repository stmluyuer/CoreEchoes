using System;
using Godot;

/// <summary>
/// Focused visual smoke for deck preview card sizing.
/// It avoids the broad HUD assertions so card layout can be inspected independently.
/// </summary>
public partial class DeckPreviewVisualValidation : Control
{
	private const string BattleHudScenePath = "res://ui/combat/battle_hud.tscn";
	private const string ResultFileName = "deck_preview_visual_result.txt";
	private static readonly Vector2 ExpectedCardSize = new(112f, 168f);
	private BattleHud _hud;

	public override async void _Ready()
	{
		try
		{
			await RunSmoke();
			WriteResult("PASSED");
			GD.Print("[DeckPreviewVisualValidation] Passed.");
			GetTree().Quit();
		}
		catch (Exception exception)
		{
			WriteResult($"FAILED\n{exception}");
			GD.PushError($"[DeckPreviewVisualValidation] {exception.Message}");
			GetTree().Quit(1);
		}
	}

	private async System.Threading.Tasks.Task RunSmoke()
	{
		LocalizationService.ApplySettings(UserSettings.Default with { Language = LocalizationService.ChineseLanguage });
		DisplayServer.WindowSetSize(new Vector2I(1200, 600));
		SetAnchorsPreset(LayoutPreset.FullRect);
		SetOffsetsPreset(LayoutPreset.FullRect);

		Assert(ResourceLoader.Exists(BattleHudScenePath, "PackedScene"), "Battle HUD scene is missing.");
		var packedScene = ResourceLoader.Load<PackedScene>(BattleHudScenePath);
		Assert(packedScene is not null, $"Could not load PackedScene: {BattleHudScenePath}");

		_hud = packedScene.Instantiate<BattleHud>();
		_hud.SetAnchorsPreset(LayoutPreset.FullRect);
		_hud.SetOffsetsPreset(LayoutPreset.FullRect);
		AddChild(_hud);

		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		var snapshot = _hud.StartDefaultCombatForSmokeTest(12);
		_hud.OpenDeckPreviewForSmokeTest();

		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		Assert(_hud.DeckPreviewOpenForSmokeTest, "Deck preview should open.");
		Assert(_hud.DeckPreviewCardCountForSmokeTest == snapshot.Progression.Deck.Count, "Deck preview should show every deck card.");
		Assert(_hud.DeckPreviewCardsUseHandCardTemplateForSmokeTest, "Deck preview cards should use the hand card scene.");

		var actualSize = _hud.DeckPreviewFirstCardSizeForSmokeTest;
		Assert(Mathf.Abs(actualSize.X - ExpectedCardSize.X) <= 1f, $"Preview card width should stay {ExpectedCardSize.X}. Actual={actualSize}");
		Assert(Mathf.Abs(actualSize.Y - ExpectedCardSize.Y) <= 1f, $"Preview card height should stay {ExpectedCardSize.Y}. Actual={actualSize}");
		Assert(Mathf.Abs((actualSize.Y / actualSize.X) - 1.5f) <= 0.02f, $"Preview card aspect should stay 2:3. Actual={actualSize}");

		await SaveViewportScreenshot("battle_hud_deck_overview_1200x600.png");
	}

	private async System.Threading.Tasks.Task SaveViewportScreenshot(string fileName)
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		var outputDirectory = ProjectSettings.GlobalizePath("res://screenshots");
		DirAccess.MakeDirRecursiveAbsolute(outputDirectory);

		var outputPath = $"{outputDirectory}/{fileName}";
		var result = GetViewport().GetTexture().GetImage().SavePng(outputPath);
		Assert(result == Error.Ok, $"Could not save screenshot: {outputPath}. Error={result}");
		GD.Print($"[DeckPreviewVisualValidation] Screenshot saved: {outputPath}");
	}

	private void Assert(bool condition, string message)
	{
		if (condition)
		{
			return;
		}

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
