using Godot;

/// <summary>
/// 用于替代背景、立绘、P 键图标和全屏闪光图片的纯代码表现控件。
/// 只消费稳定表现 ID，不读取图片资源，也不参与玩法规则。
/// </summary>
public partial class CodeDrawnPresentationPlaceholder : Control
{
	public enum PresentationKind
	{
		Backdrop,
		Portrait,
		PKey,
		Flash,
	}

	private string _visualId = "placeholder";
	private PresentationKind _kind;

	[Export]
	public PresentationKind Kind
	{
		get => _kind;
		set
		{
			_kind = value;
			QueueRedraw();
		}
	}

	[Export]
	public string VisualId
	{
		get => _visualId;
		set
		{
			_visualId = string.IsNullOrWhiteSpace(value) ? "placeholder" : value.Trim();
			SetMeta("visual_id", _visualId);
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;
		SetMeta("visual_id", _visualId);
		QueueRedraw();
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

		var hash = StableHash(_visualId);
		var accent = ResolveAccent(_visualId, hash);
		switch (_kind)
		{
			case PresentationKind.Portrait:
				DrawPortrait(hash, accent);
				break;
			case PresentationKind.PKey:
				DrawPKey(hash, accent);
				break;
			case PresentationKind.Flash:
				DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.92f, 0.08f, 0.06f, 0.72f));
				break;
			default:
				DrawBackdrop(hash, accent);
				break;
		}
	}

	private void DrawBackdrop(uint hash, Color accent)
	{
		var baseColor = Color.Color8(
			(byte)(5 + hash % 12),
			(byte)(10 + (hash >> 5) % 16),
			(byte)(18 + (hash >> 10) % 24)
		);
		DrawRect(new Rect2(Vector2.Zero, Size), baseColor);

		var center = new Vector2(Size.X * (0.55f + (hash % 20) / 100.0f), Size.Y * 0.48f);
		for (var ring = 5; ring >= 1; ring--)
		{
			var radius = Mathf.Min(Size.X, Size.Y) * (0.07f + ring * 0.055f);
			DrawCircle(center, radius, accent with { A = 0.025f + ring * 0.018f });
		}

		var ridge = new[]
		{
			new Vector2(0.0f, Size.Y * 0.72f),
			new Vector2(Size.X * 0.16f, Size.Y * 0.48f),
			new Vector2(Size.X * 0.34f, Size.Y * 0.68f),
			new Vector2(Size.X * 0.53f, Size.Y * 0.40f),
			new Vector2(Size.X * 0.72f, Size.Y * 0.66f),
			new Vector2(Size.X, Size.Y * 0.43f),
			new Vector2(Size.X, Size.Y),
			new Vector2(0.0f, Size.Y),
		};
		DrawColoredPolygon(ridge, new Color(0.015f, 0.035f, 0.05f, 0.9f));
		for (var index = 1; index <= 4; index++)
		{
			var y = Size.Y * index / 5.0f;
			DrawLine(new Vector2(0.0f, y), new Vector2(Size.X, y - Size.Y * 0.04f), accent with { A = 0.10f }, 1.0f);
		}
	}

	private void DrawPortrait(uint hash, Color accent)
	{
		DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.015f, 0.03f, 0.045f, 0.86f));
		var center = new Vector2(Size.X * 0.5f, Size.Y * 0.46f);
		var radius = Mathf.Min(Size.X, Size.Y) * 0.16f;
		DrawCircle(center - new Vector2(0.0f, radius * 0.9f), radius * 0.58f, accent with { A = 0.34f });
		var body = new[]
		{
			center + new Vector2(0.0f, -radius * 0.45f),
			center + new Vector2(radius * 1.25f, radius * 1.35f),
			center + new Vector2(0.0f, radius * 0.95f),
			center + new Vector2(-radius * 1.25f, radius * 1.35f),
		};
		DrawColoredPolygon(body, accent with { A = 0.18f });
		DrawPolyline([body[0], body[1], body[2], body[3], body[0]], accent, 2.0f, true);
		var spokeCount = 3 + (int)(hash % 4);
		for (var index = 0; index < spokeCount; index++)
		{
			var angle = Mathf.Tau * index / spokeCount;
			var direction = Vector2.FromAngle(angle);
			DrawLine(center, center + direction * radius * 1.45f, accent with { A = 0.5f }, 1.0f);
		}
	}

	private void DrawPKey(uint hash, Color accent)
	{
		var center = Size * 0.5f;
		var radius = Mathf.Min(Size.X, Size.Y) * 0.42f;
		DrawCircle(center, radius, new Color(0.02f, 0.025f, 0.035f, 0.94f));
		DrawArc(center, radius, 0.0f, Mathf.Tau, 48, accent, 4.0f, true);
		DrawArc(center, radius * 0.74f, -Mathf.Pi * 0.75f, Mathf.Pi * 0.75f, 32, accent with { A = 0.55f }, 2.0f, true);
		var tickCount = 6 + (int)(hash % 4);
		for (var index = 0; index < tickCount; index++)
		{
			var angle = Mathf.Tau * index / tickCount;
			var direction = Vector2.FromAngle(angle);
			DrawLine(center + direction * radius * 0.84f, center + direction * radius, accent, 2.0f);
		}
	}

	private static Color ResolveAccent(string visualId, uint hash)
	{
		if (visualId.Contains("near_death") || visualId.Contains("high_risk") || visualId.Contains("ending.death"))
		{
			return new Color(1.0f, 0.22f, 0.16f);
		}

		if (visualId.Contains("danger") || visualId.Contains("scorching"))
		{
			return new Color(1.0f, 0.48f, 0.22f);
		}

		return (hash % 3u) switch
		{
			0 => new Color(0.28f, 0.88f, 1.0f),
			1 => new Color(0.54f, 0.68f, 1.0f),
			_ => new Color(0.42f, 1.0f, 0.78f),
		};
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
