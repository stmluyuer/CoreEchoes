using System;
using Godot;

/// <summary>
/// 战斗 HUD 的独立结束回合控件。
/// 视觉可以在局部自由移动，输入仍由原生 Button 负责，避免父级 Container 重写坐标。
/// </summary>
public partial class EndTurnControl : Control
{
	public enum PresentationState
	{
		Hidden,
		Disabled,
		Ready,
		Emphasized,
	}

	private static readonly Color ReadyModulate = Colors.White;
	private static readonly Color DisabledModulate = new(0.56f, 0.58f, 0.54f, 0.82f);
	private static readonly Color HiddenModulate = new(1f, 1f, 1f, 0f);
	private static readonly Color EmphasizedGlowModulate = new(0.95f, 0.86f, 0.48f, 0.38f);
	private static readonly Vector2 HiddenVisualOffset = new(28f, 40f);
	private static readonly Vector2 ReadyVisualOffset = Vector2.Zero;
	private const float ReadyScale = 1.0f;
	private const float HoverScale = ReadyScale;
	private const float PressedScale = 0.965f;
	private const double StateTweenDuration = 0.14;
	private const double ButtonTweenDuration = 0.08;

	[Export] public NodePath VisualsPath { get; set; } = "Visuals";
	[Export] public NodePath GlowPath { get; set; } = "Visuals/Glow";
	[Export] public NodePath FramePath { get; set; } = "Visuals/Frame";
	[Export] public NodePath LabelPath { get; set; } = "Visuals/LabelCenter/Label";
	[Export] public NodePath FocusRingPath { get; set; } = "FocusRing";
	[Export] public NodePath InputButtonPath { get; set; } = "InputButton";

	private Control _visuals;
	private TextureRect _glow;
	private TextureRect _frame;
	private Label _label;
	private Panel _focusRing;
	private Button _inputButton;
	private Tween _stateTween;
	private Tween _buttonTween;
	private bool _requestQueued;
	private string _labelText = string.Empty;

	public PresentationState CurrentState { get; private set; } = PresentationState.Hidden;

	public bool InputButtonAvailableForSmokeTest => _inputButton is not null && IsInstanceValid(_inputButton);

	public bool InputEnabledForSmokeTest =>
		InputButtonAvailableForSmokeTest && !_inputButton.Disabled && _inputButton.Visible;

	public bool InputDisabledForSmokeTest =>
		InputButtonAvailableForSmokeTest && _inputButton.Disabled;

	public event Action EndTurnRequested = delegate { };

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;

		_visuals = GetNodeOrNull<Control>(VisualsPath);
		_glow = GetNodeOrNull<TextureRect>(GlowPath);
		_frame = GetNodeOrNull<TextureRect>(FramePath);
		_label = GetNodeOrNull<Label>(LabelPath);
		_focusRing = GetNodeOrNull<Panel>(FocusRingPath);
		_inputButton = GetNodeOrNull<Button>(InputButtonPath);

		if (_visuals is not null)
		{
			_visuals.MouseFilter = MouseFilterEnum.Ignore;
			_visuals.PivotOffset = Size / 2.0f;
		}

		if (_glow is not null)
		{
			_glow.MouseFilter = MouseFilterEnum.Ignore;
			_glow.Visible = false;
			_glow.Modulate = EmphasizedGlowModulate;
		}

		if (_frame is not null)
		{
			_frame.MouseFilter = MouseFilterEnum.Ignore;
		}

		if (_label is not null)
		{
			_label.MouseFilter = MouseFilterEnum.Ignore;
			_label.Text = string.IsNullOrWhiteSpace(_labelText) ? _label.Text : _labelText;
		}

		ConfigureFocusRing();
		ConfigureInputButton();
		SetPresentationState(CurrentState, animate: false);
	}

	public void SetLabel(string text)
	{
		_labelText = text ?? string.Empty;
		if (_label is not null)
		{
			_label.Text = _labelText;
		}

		if (_inputButton is not null)
		{
			_inputButton.TooltipText = _labelText;
		}
	}

	public void SetVisualAssets(Texture2D frameTexture, Texture2D glowTexture = null)
	{
		if (_frame is not null)
		{
			_frame.Texture = frameTexture;
		}

		if (_glow is not null)
		{
			_glow.Texture = glowTexture ?? frameTexture;
		}
	}

	public void SetPresentationState(PresentationState state, bool animate = true)
	{
		CurrentState = state;

		if (_inputButton is not null)
		{
			_inputButton.Disabled = state is PresentationState.Hidden or PresentationState.Disabled;
			_inputButton.Visible = state != PresentationState.Hidden;
		}

		if (_glow is not null)
		{
			_glow.Visible = state == PresentationState.Emphasized;
		}

		var visible = state != PresentationState.Hidden;
		var targetModulate = state switch
		{
			PresentationState.Hidden => HiddenModulate,
			PresentationState.Disabled => DisabledModulate,
			PresentationState.Emphasized => ReadyModulate,
			_ => ReadyModulate,
		};
		var targetPosition = state == PresentationState.Hidden ? HiddenVisualOffset : ReadyVisualOffset;

		Visible = visible;
		_stateTween?.Kill();
		if (!animate || _visuals is null || !IsInsideTree())
		{
			Modulate = targetModulate;
			if (_visuals is not null)
			{
				_visuals.Position = targetPosition;
				_visuals.Scale = Vector2.One * ReadyScale;
			}
			return;
		}

		_stateTween = CreateTween();
		_stateTween.SetParallel(true);
		_stateTween.TweenProperty(this, "modulate", targetModulate, StateTweenDuration);
		_stateTween.TweenProperty(_visuals, "position", targetPosition, StateTweenDuration);
		_stateTween.TweenProperty(_visuals, "scale", Vector2.One * ReadyScale, StateTweenDuration);
	}

	private void ConfigureInputButton()
	{
		if (_inputButton is null)
		{
			return;
		}

		_inputButton.Text = string.Empty;
		_inputButton.TooltipText = string.IsNullOrWhiteSpace(_labelText) ? "End Turn" : _labelText;
		_inputButton.FocusMode = FocusModeEnum.All;
		_inputButton.MouseFilter = MouseFilterEnum.Stop;
		_inputButton.MouseDefaultCursorShape = CursorShape.PointingHand;
		_inputButton.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
		_inputButton.AddThemeStyleboxOverride("hover", new StyleBoxEmpty());
		_inputButton.AddThemeStyleboxOverride("pressed", new StyleBoxEmpty());
		_inputButton.AddThemeStyleboxOverride("disabled", new StyleBoxEmpty());
		_inputButton.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
		_inputButton.Pressed += HandlePressed;
		_inputButton.MouseEntered += () => AnimateButtonScale(HoverScale);
		_inputButton.MouseExited += () => AnimateButtonScale(ReadyScale);
		_inputButton.ButtonDown += () => AnimateButtonScale(PressedScale);
		_inputButton.ButtonUp += () => AnimateButtonScale(HoverScale);
		_inputButton.FocusEntered += () =>
		{
			if (_focusRing is not null)
			{
				_focusRing.Visible = true;
			}
		};
		_inputButton.FocusExited += () =>
		{
			if (_focusRing is not null)
			{
				_focusRing.Visible = false;
			}
		};
	}

	private void ConfigureFocusRing()
	{
		if (_focusRing is null)
		{
			return;
		}

		var style = new StyleBoxFlat
		{
			BgColor = new Color(0f, 0f, 0f, 0f),
			BorderColor = new Color(0.95f, 0.86f, 0.48f, 0.82f),
		};
		style.SetBorderWidthAll(2);
		style.SetCornerRadiusAll(12);
		_focusRing.AddThemeStyleboxOverride("panel", style);
		_focusRing.MouseFilter = MouseFilterEnum.Ignore;
		_focusRing.Visible = false;
	}

	private void HandlePressed()
	{
		if (_requestQueued || CurrentState is PresentationState.Hidden or PresentationState.Disabled)
		{
			return;
		}

		_requestQueued = true;
		EndTurnRequested.Invoke();
		CallDeferred(nameof(ClearRequestQueued));
	}

	private void ClearRequestQueued()
	{
		_requestQueued = false;
	}

	private void AnimateButtonScale(float scale)
	{
		if (_visuals is null || CurrentState is PresentationState.Hidden or PresentationState.Disabled)
		{
			return;
		}

		_buttonTween?.Kill();
		if (!IsInsideTree())
		{
			_visuals.Scale = Vector2.One * scale;
			return;
		}

		_buttonTween = CreateTween();
		_buttonTween.TweenProperty(_visuals, "scale", Vector2.One * scale, ButtonTweenDuration);
	}
}
