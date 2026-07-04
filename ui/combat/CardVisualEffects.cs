using System;
using EarthcoreEchoes.Core.Combat;
using Godot;

/// <summary>
/// 卡牌专属表现效果入口。
/// 只修改可视材质，不参与卡牌规则、费用、目标或结算。
/// </summary>
public static class CardVisualEffects
{
	public const string CardDissolveShaderPath = "res://ui/shaders/card_dissolve.gdshader";

	public static void ApplyCardArtMaterial(TextureRect art, string cardId, string logSource)
	{
		if (art is null)
		{
			return;
		}

		if (!ShouldUseDissolve(cardId))
		{
			art.Material = null;
			return;
		}

		var shader = ResourceLoader.Load<Shader>(CardDissolveShaderPath);
		if (shader is null)
		{
			GD.PushWarning($"[{logSource}] Missing card dissolve shader: {CardDissolveShaderPath}");
			art.Material = null;
			return;
		}

		var material = new ShaderMaterial { Shader = shader };
		material.SetShaderParameter("threshold", 0.34f);
		material.SetShaderParameter("edge_width", 0.2f);
		material.SetShaderParameter("noise_scale", 8.5f);
		material.SetShaderParameter("flow_speed", 0.11f);
		material.SetShaderParameter("pulse_strength", 0.055f);
		material.SetShaderParameter("pulse_speed", 2.2f);
		material.SetShaderParameter("edge_color_inner", new Color(0.42f, 0.93f, 1.0f, 0.95f));
		material.SetShaderParameter("edge_color_outer", new Color(0.94f, 0.98f, 1.0f, 0.74f));
		art.Material = material;
	}

	public static bool UsesDissolveMaterial(TextureRect art)
	{
		return art?.Material is ShaderMaterial material
			&& string.Equals(material.Shader?.ResourcePath, CardDissolveShaderPath, StringComparison.Ordinal);
	}

	private static bool ShouldUseDissolve(string cardId)
	{
		return string.Equals(cardId, CardIds.StillnessEcho, StringComparison.Ordinal);
	}
}
