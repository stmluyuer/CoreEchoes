#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 终局阶段。
/// Core 用它区分尚未进入终局、Boss、试炼和结局展示状态。
/// </summary>
public enum FinalePhase
{
    NotStarted,
    Boss,
    Trial,
    Ending
}

/// <summary>
/// Jam 版结局类型。
/// </summary>
public enum FinaleEndingType
{
    None,
    Death,
    IncompleteTruth,
    TrueEnding
}

/// <summary>
/// 地心之影可拥有的结构化能力。
/// UI 只能展示这些能力，具体效果仍由 Core 结算。
/// </summary>
public enum FinaleBossAbility
{
    TurnStartHeat,
    HighDamageStrike,
    ClearFreeze,
    DrawSuppression,
    SecondPhaseHeatRise,
    HeartRebirth,
    HeatBloodRecovery,
    ExtraAction
}

/// <summary>
/// 地心之影 Boss 状态。
/// </summary>
public sealed class FinaleBossState
{
    private readonly List<FinaleBossAbility> _abilities;
    private readonly ReadOnlyCollection<FinaleBossAbility> _abilitiesView;

    public FinaleBossState(int maxHealth, IReadOnlyList<FinaleBossAbility> abilities)
    {
        MaxHealth = Math.Max(1, maxHealth);
        Health = MaxHealth;
        _abilities = abilities.Distinct().ToList();
        _abilitiesView = _abilities.AsReadOnly();
        RebirthAvailable = _abilities.Contains(FinaleBossAbility.HeartRebirth);
    }

    public int MaxHealth { get; }

    public int Health { get; internal set; }

    public bool RebirthAvailable { get; internal set; }

    public IReadOnlyList<FinaleBossAbility> Abilities => _abilitiesView;

    public bool HasAbility(FinaleBossAbility ability)
    {
        return _abilities.Contains(ability);
    }
}

/// <summary>
/// 地心回响试炼状态。
/// </summary>
public sealed class FinaleTrialState
{
    public const int RequiredCompletedRounds = 5;

    public int CurrentRound { get; internal set; } = 1;

    public int CompletedRounds { get; internal set; }
}

/// <summary>
/// 本局终局状态。
/// </summary>
public sealed class FinaleState
{
    public FinalePhase Phase { get; internal set; }

    public FinaleEndingType Ending { get; internal set; }

    public RunFinaleRoute Route { get; internal set; } = RunFinaleRoute.Unknown;

    public FinaleBossState Boss { get; internal set; } = new(1, Array.Empty<FinaleBossAbility>());

    public FinaleTrialState Trial { get; internal set; } = new();
}
