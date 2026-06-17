# C# 注释风格模板

本模板用于给 AI 或协作者参考：在本项目编写或修改 C# 代码时，注释应帮助读者理解职责、意图、边界和关键流程，而不是逐行翻译代码。

## 总体原则

- 优先使用简洁中文注释。
- 类、公开属性、公开方法、复杂私有方法和关键状态变量应说明“负责什么”。
- 复杂流程、特殊分支、引擎生命周期、事件订阅、缓存、延迟初始化等位置应说明“为什么这样做”。
- 简单自解释代码不需要注释。
- 不写“把 A 赋值给 B”这类机械翻译式注释。
- XML 文档注释用于类、公开 API、可复用方法或参数含义容易误解的位置。
- 普通 `//` 注释用于局部流程、关键状态变量和需要解释原因的实现细节。

## 推荐结构

```csharp
using Godot;

/// <summary>
/// 组件/系统的核心职责。
/// 说明它挂在哪里、由谁调用、负责哪一层，不在这里描述无关实现细节。
/// </summary>
public partial class ExampleView : Control
{
	// 与运行时状态强相关、后续流程会依赖的缓存或标记。
	private Label _titleLabel;
	private bool _isReady;

	/// <summary>
	/// 可在 Inspector 配置的参数。
	/// 说明取值含义、单位或边界，而不是重复属性名。
	/// </summary>
	[Export]
	public float FadeDuration { get; set; } = 0.25f;

	public override void _Ready()
	{
		// Godot 节点引用在 _Ready 后才稳定，统一在这里缓存。
		_titleLabel = GetNode<Label>("%TitleLabel");
		_isReady = true;
	}

	/// <summary>
	/// 刷新界面文本。
	/// </summary>
	/// <param name="title">要显示给玩家的标题文本。</param>
	public void SetTitle(string title)
	{
		if (!_isReady)
		{
			return;
		}

		_titleLabel.Text = title;
	}

	// 本地辅助函数：只在当前类内部使用，用于隔离一段有业务含义的计算。
	private Color ResolveTitleColor(bool isHighlighted)
	{
		return isHighlighted ? Colors.Gold : Colors.White;
	}
}
```

## 什么时候该写注释

- 代码表达的是玩法规则、UI 状态机、动画阶段、资源加载策略或 Godot 生命周期约束。
- 一个字段的含义不是类型和名字能完全说明的，例如缓存、锁、节流、来源标记、一次性状态。
- 一个条件分支是在保护边界情况，例如禁用状态、节点未就绪、重复事件、空牌堆、死亡状态。
- 一个方法会被场景、UI、测试或其他系统复用。
- 为了保持架构边界，某段代码刻意不处理某类规则或副作用。

## 什么时候不要写注释

```csharp
// 错误示例：无意义逐行翻译。
count += 1; // count 加 1

// 错误示例：重复类型和变量名。
private int _health; // 生命值整数

// 错误示例：承诺未来但没有实际约束。
// TODO: 以后优化
```

更好的写法：

```csharp
// 回合结束时才统一结算死亡，避免单张卡牌效果中途打断后续连锁。
pendingDeathCheck = true;
```

## XML 文档注释模板

```csharp
/// <summary>
/// 一句话说明方法做什么。
/// 第二句说明调用时机、规则边界或重要副作用。
/// </summary>
/// <param name="state">参与计算的当前状态。</param>
/// <param name="cardId">要打出的卡牌 ID。</param>
/// <returns>返回计算后的结果；不要在这里修改 UI。</returns>
public PlayResult TryPlayCard(CombatState state, string cardId)
{
	// 示例实现
}
```

## 普通注释模板

```csharp
// 缓存原始字体颜色，后续会临时覆盖主题颜色。
private Color _baseFontColor;

// 这里不直接修改生命值，只发出请求；真实规则由 Core 统一裁定。
combatPresenter.RequestPlayCard(cardId);
```

## 交付前自检

- 注释是否解释了职责、原因或边界。
- 注释是否与当前代码一致，没有过期承诺。
- 是否存在逐行翻译式注释。
- 公开 API 是否有必要的 XML 文档注释。
- 关键状态变量和复杂流程是否足够容易读懂。
