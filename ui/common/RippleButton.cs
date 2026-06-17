using Godot;

/**
 * 带 hover 涟漪动效的通用按钮控件。
 * 用法：把本脚本挂在 Button 节点上。
 * 效果：鼠标进入时，从光标所在位置生成一个圆形涟漪，平滑放大到铺满整个按钮；鼠标离开时缩回。
 */
public partial class RippleButton : GameButton
{
	// 涟漪扩散/收缩的动画时长
	[Export]
	public float RippleDuration { get; set; } = 0.45f;

	// 涟漪填充透明度（0~1）
	[Export]
	public float RippleAlpha { get; set; } = 0.47f;

	/// <summary>
	/// 涟漪覆盖颜色
	/// Alpha=0 时自动取按钮字体色；在 Inspector 设置一个不透明颜色即可启用颜色进行覆盖。
	/// </summary>
	[Export]
	public Color RippleColorOverride { get; set; } = new Color(0, 0, 0, 0);

	// 涟漪绘制层 / 涟漪层
	private RippleLayer _ripple;
	private Label _label;
	private Color _fontColor;

	public override void _Ready()
	{
		base._Ready();
		
		ClipContents = true;  // 开启剪裁，防止涟漪在动画放大过程中超出按钮边界，绘制到按钮外部

		// 缓存字体颜色，后面会发生改动
		_fontColor = GetThemeColor("font_color");

		// 涟漪层：铺满按钮、忽略鼠标、画在文字之下。
		_ripple = new RippleLayer
		{
			Name = "RippleLayer",
			MouseFilter = MouseFilterEnum.Ignore,
		};
		_ripple.SetAnchorsPreset(LayoutPreset.FullRect);
		AddChild(_ripple, false, InternalMode.Front);

		// 文字层：把引擎绘制的文字替换为顶层子 Label，确保它在涟漪之上。
		_label = new Label
		{
			Name = "RippleLabel",
			Text = Text,
			MouseFilter = MouseFilterEnum.Ignore,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
		};
		_label.SetAnchorsPreset(LayoutPreset.FullRect);
		AddChild(_label, false, InternalMode.Front);  //后加入的文字层，盖在涟漪层之上
		// 子 Label 设置为缓存的字体颜色
		_label.AddThemeColorOverride("font_color", _fontColor);

		// 隐藏引擎自带的文字绘制，避免和子 Label 重复。
		AddThemeColorOverride("font_color", new Color(0, 0, 0, 0));
		AddThemeColorOverride("font_hover_color", new Color(0, 0, 0, 0));
		AddThemeColorOverride("font_pressed_color", new Color(0, 0, 0, 0));
		AddThemeColorOverride("font_focus_color", new Color(0, 0, 0, 0));
		AddThemeColorOverride("font_disabled_color", new Color(0, 0, 0, 0));

		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
	}

	public override void _ExitTree()
	{
		MouseEntered -= OnMouseEntered;
		MouseExited -= OnMouseExited;
	}

	// 当外部修改 Text 时同步到子 Label。
	public override void _Process(double delta)
	{
		if (_label != null && _label.Text != Text)
		{
			_label.Text = Text;
		}
	}

	private void OnMouseEntered()
	{
		if (Disabled)
		{
			return;
		}

		// 启动一次涟漪动画
		_ripple.Begin(GetLocalMousePosition(), ResolveRippleColor(), RippleDuration);
	}

	private void OnMouseExited()
	{
		_ripple.End();
	}

	/// <summary>
	/// 辅助函数：获取涟漪应该使用的颜色
	/// </summary>
	/// <returns></returns>
	private Color ResolveRippleColor()
	{
		Color baseColor = RippleColorOverride.A > 0f
			? RippleColorOverride
			: _fontColor;
		return new Color(baseColor.R, baseColor.G, baseColor.B, RippleAlpha);
	}
}

/**
 * 涟漪绘制层 / 涟漪层
 * 负责保存起点、按时长把半径从 0 扩散到铺满（或收缩回 0），并逐帧重绘。
 * 单独成一个 Control，使绘制位于按钮背景之上、文字 Label 之下。
 */
public partial class RippleLayer : Control
{
	private Vector2 _origin;	 // 涟漪的圆心
	private Color _color = Colors.White;
	private float _duration = 0.45f;
	private float _radius;		 // 涟漪的实际半径，每帧根据 _targetRadius 渐变更新。
	private float _targetRadius; // 涟漪要趋近的目标半径，扩散时是“铺满按钮所需的最大半径”，收缩时是 0。
	private bool _expanding;     // 当前是否在扩散

	/// <summary>
	/// 开始一次涟漪动画
	/// </summary>
	/// <param name="origin">涟漪圆心，通常是鼠标进入按钮时的局部坐标</param>
	/// <param name="color">涟漪填充色（含透明度）</param>
	/// <param name="duration">扩散到铺满所需时间，单位秒</param>
	public void Begin(Vector2 origin, Color color, float duration)
	{
		_origin = origin;
		_color = color;
		_duration = Mathf.Max(duration, 0f);
		_expanding = true;
		_targetRadius = MaxRadiusFrom(_origin);
		SetProcess(true);
	}

	/// <summary>
	/// 开始一次涟漪收缩动画
	/// <remarks>让半径从当前值缩回0</remarks>
	/// </summary>
	public void End()
	{
		_expanding = false;
		_targetRadius = 0f;
		SetProcess(true);
	}

	public override void _Process(double delta)
	{
		// 时长为 0 表示“无动画，直接跳变”，常用于调试或特殊需求。
		if (_duration <= 0f)
		{
			_radius = _targetRadius;
		}
		else
		{
			float maxSpan = Mathf.Max(MaxRadiusFrom(_origin), 1f);
			float step = (maxSpan / _duration) * (float)delta;
			_radius = Mathf.MoveToward(_radius, _targetRadius, step);
		}

		// 半径发生变化，请求重绘
		QueueRedraw();

		// 半径已经趋近0，涟漪已消失，关闭帧处理
		if (!_expanding && _radius <= 0.001f)
		{
			_radius = 0f;
			SetProcess(false);
		}
	}

	/// <summary>
	/// 实际的圆形绘制
	/// </summary>
	public override void _Draw()
	{
		if (_radius <= 0.001f)
		{
			return;
		}

		// ease-out：把线性进度映射成先快后慢的扩散观感。
		float maxSpan = Mathf.Max(MaxRadiusFrom(_origin), 1f);
		float linear = Mathf.Clamp(_radius / maxSpan, 0f, 1f);
		float eased = 1f - Mathf.Pow(1f - linear, 2f);
		DrawCircle(_origin, eased * maxSpan, _color);
	}

	/// <summary>
	/// 辅助函数：计算从 point 出发，覆盖一个按钮区域所需的最小半径
	/// </summary>
	/// <param name="point"></param>
	/// <returns></returns>
	private float MaxRadiusFrom(Vector2 point)
	{
		Vector2 s = Size;
		float dx = Mathf.Max(point.X, s.X - point.X);
		float dy = Mathf.Max(point.Y, s.Y - point.Y);
		return Mathf.Sqrt((dx * dx) + (dy * dy));
	}
}
