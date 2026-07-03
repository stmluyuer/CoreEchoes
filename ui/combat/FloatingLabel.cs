using Godot;

/// <summary>
/// 战斗飘字：调用者先 AddChild，再设置 GlobalPosition，最后调用 StartAnimation。
/// 动画结束后自动 QueueFree。
/// </summary>
public partial class FloatingLabel : Control
{
	private static readonly Color OutlineColor = new(0f, 0f, 0f, 0.75f);
	private const float FloatDistance = 60f;
	private const float TotalDuration = 0.85f;
	private const float FadeDelay = 0.3f;
	private const float FadeDuration = TotalDuration - FadeDelay;

	public void Init(string text, Color color, int fontSize = 22)
	{
		var label = new Label
		{
			Text = text,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.Off,
			MouseFilter = MouseFilterEnum.Ignore,
			CustomMinimumSize = new Vector2(80, 36),
		};
		label.AddThemeColorOverride("font_color", color);
		label.AddThemeColorOverride("font_outline_color", OutlineColor);
		label.AddThemeConstantOverride("outline_size", 5);
		label.AddThemeFontSizeOverride("font_size", fontSize);
		label.Position = Vector2.Zero;

		MouseFilter = MouseFilterEnum.Ignore;
		ZIndex = 100;
		CustomMinimumSize = new Vector2(80, 36);

		AddChild(label);
	}

	/// <summary>
	/// 在 GlobalPosition 被外部设置之后调用，以当前坐标为起点启动飘字动画。
	/// </summary>
	public void StartAnimation()
	{
		var tween = CreateTween();
		tween.SetParallel();
		tween.TweenProperty(this, "position", Position + new Vector2(0f, -FloatDistance), TotalDuration)
			.SetEase(Tween.EaseType.Out)
			.SetTrans(Tween.TransitionType.Cubic);
		tween.TweenProperty(this, "modulate:a", 0f, FadeDuration)
			.SetDelay(FadeDelay)
			.SetEase(Tween.EaseType.In)
			.SetTrans(Tween.TransitionType.Quad);
		tween.Finished += () => QueueFree();
	}
}
