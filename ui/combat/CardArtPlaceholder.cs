using System;
using Godot;

/// <summary>
/// 卡牌中央图区的纯代码占位表现。
/// 只根据稳定卡牌 ID 绘制颜色和几何符号，不加载纹理，也不参与任何卡牌规则。
/// </summary>
public partial class CardArtPlaceholder : Control
{
	private static readonly Color[] AccentPalette =
	[
		new Color(0.27f, 0.86f, 1.0f),
		new Color(0.42f, 0.67f, 1.0f),
		new Color(0.45f, 1.0f, 0.82f),
		new Color(0.78f, 0.55f, 1.0f),
		new Color(1.0f, 0.48f, 0.58f),
		new Color(1.0f, 0.75f, 0.35f),
	];

	private string _cardId = "card";
	private Label _codeLabel;

	public string CardId
	{
		get => _cardId;
		set
		{
			_cardId = string.IsNullOrWhiteSpace(value) ? "card" : value.Trim();
			RefreshVisual();
		}
	}

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		_codeLabel = new Label
		{
			Name = "CardCode",
			MouseFilter = MouseFilterEnum.Ignore,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
		};
		_codeLabel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_codeLabel.AddThemeColorOverride("font_shadow_color", new Color(0.0f, 0.04f, 0.08f, 0.9f));
		_codeLabel.AddThemeConstantOverride("shadow_offset_x", 1);
		_codeLabel.AddThemeConstantOverride("shadow_offset_y", 2);
		_codeLabel.AddThemeFontSizeOverride("font_size", 18);
		AddChild(_codeLabel);
		RefreshVisual();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized)
		{
			QueueRedraw();
		}
	}

	public override void _Draw()
	{
		if (Size.X <= 0.0f || Size.Y <= 0.0f)
		{
			return;
		}

		var hash = StableHash(_cardId);
		var accent = AccentPalette[hash % (uint)AccentPalette.Length];
		var rect = new Rect2(Vector2.Zero, Size);
		DrawRect(rect, new Color(0.02f, 0.055f, 0.085f, 0.96f));
		DrawRect(rect.Grow(-1.0f), accent with { A = 0.26f }, false, 2.0f);

		var center = rect.GetCenter();
		var radius = Mathf.Min(Size.X, Size.Y) * 0.25f;
		DrawGeometry(hash % 3u, center, radius, accent);

		var stripeColor = accent with { A = 0.22f };
		for (var index = 0; index < 3; index++)
		{
			var y = Size.Y * (0.18f + index * 0.32f);
			var offset = (hash >> (index * 3)) % 11u;
			DrawLine(new Vector2(5.0f + offset, y), new Vector2(Size.X - 5.0f, y), stripeColor, 1.0f);
		}
	}

	private void DrawGeometry(uint shape, Vector2 center, float radius, Color accent)
	{
		switch (shape)
		{
			case 0:
				DrawCircle(center, radius, accent with { A = 0.18f });
				DrawArc(center, radius, 0.0f, Mathf.Tau, 24, accent, 2.0f, true);
				DrawLine(center - new Vector2(radius, 0.0f), center + new Vector2(radius, 0.0f), accent, 2.0f);
				DrawLine(center - new Vector2(0.0f, radius), center + new Vector2(0.0f, radius), accent, 2.0f);
				break;
			case 1:
				var diamond = new[]
				{
					center + new Vector2(0.0f, -radius),
					center + new Vector2(radius, 0.0f),
					center + new Vector2(0.0f, radius),
					center + new Vector2(-radius, 0.0f),
				};
				DrawColoredPolygon(diamond, accent with { A = 0.16f });
				DrawPolyline([diamond[0], diamond[1], diamond[2], diamond[3], diamond[0]], accent, 2.0f, true);
				break;
			default:
				var triangle = new[]
				{
					center + new Vector2(0.0f, -radius),
					center + new Vector2(radius * 0.9f, radius * 0.75f),
					center + new Vector2(-radius * 0.9f, radius * 0.75f),
				};
				DrawColoredPolygon(triangle, accent with { A = 0.16f });
				DrawPolyline([triangle[0], triangle[1], triangle[2], triangle[0]], accent, 2.0f, true);
				break;
		}
	}

	private void RefreshVisual()
	{
		if (_codeLabel is not null)
		{
			_codeLabel.Text = BuildCode(_cardId);
			_codeLabel.AddThemeColorOverride("font_color", AccentPalette[StableHash(_cardId) % (uint)AccentPalette.Length]);
		}

		SetMeta("card_id", _cardId);
		QueueRedraw();
	}

	private static string BuildCode(string cardId)
	{
		var parts = cardId.Split('_', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (parts.Length == 0)
		{
			return "?";
		}

		var code = string.Empty;
		foreach (var part in parts)
		{
			code += char.ToUpperInvariant(part[0]);
			if (code.Length == 3)
			{
				break;
			}
		}

		return code;
	}

	private static uint StableHash(string value)
	{
		var hash = 2166136261u;
		foreach (var character in value)
		{
			hash ^= character;
			hash *= 16777619u;
		}

		return hash;
	}
}
