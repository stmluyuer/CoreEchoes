#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

public enum RunRegion
{
    ShallowMine,
    ScorchingCavern,
    HeartCore
}

public enum RunEncounterType
{
    NormalCombat,
    Event,
    Shop,
    EliteCombat,
    FinaleEntrance
}

public enum RunFinaleRoute
{
    Unknown,
    Boss,
    Trial
}

public enum RunEventId
{
    None,
    CrackedSupplyChest,
    TrappedExplorer,
    SilentAltar
}

public enum RunEventOptionId
{
    CarefulOpen,
    CoolWithIce,
    TouchIt,
    Dig,
    Leave,
    IgnoreAltar,
    OfferCard
}

public static class EnemyIds
{
    public const string HeatRockWorm = "heat_rock_worm";
    public const string CaveBat = "cave_bat";
    public const string StoneGolem = "stone_golem";
    public const string AshPriest = "ash_priest";
    public const string BlackIceGuard = "black_ice_guard";
    public const string EarthcoreShadow = "earthcore_shadow";
    public const string EchoTrial = "echo_trial";
}

public sealed record RunEncounterDefinition(
    int Layer,
    RunRegion Region,
    RunEncounterType Type,
    string EncounterId,
    string NameKey,
    string EnemyId = "",
    RunEventId EventId = RunEventId.None,
    int TurnStartHeatIncrease = 0
);

public sealed class RunState
{
    private readonly List<RunEncounterDefinition> _script;
    private readonly ReadOnlyCollection<RunEncounterDefinition> _scriptView;

    public RunState(IReadOnlyList<RunEncounterDefinition> script, int currentLayer, bool isCurrentEncounterCompleted = false)
    {
        if (script.Count == 0)
        {
            throw new ArgumentException("Run script must contain at least one encounter.", nameof(script));
        }

        _script = script.OrderBy(item => item.Layer).ToList();
        _scriptView = _script.AsReadOnly();
        CurrentLayer = Math.Clamp(currentLayer, _script[0].Layer, _script[^1].Layer);
        IsCurrentEncounterCompleted = isCurrentEncounterCompleted;
        FinaleRoute = RunFinaleRoute.Unknown;
    }

    public int CurrentLayer { get; internal set; }

    public bool IsCurrentEncounterCompleted { get; internal set; }

    public RunFinaleRoute FinaleRoute { get; internal set; }

    public IReadOnlyList<RunEncounterDefinition> Script => _scriptView;

    public RunEncounterDefinition CurrentEncounter => _script.First(item => item.Layer == CurrentLayer);

    public bool IsAtFinalLayer => CurrentLayer >= _script[^1].Layer;

    public static RunState CreateDefault()
    {
        return new RunState(CreateDefaultScript(), currentLayer: 1);
    }

    public static RunState CreateForValidation(RunEncounterDefinition encounter, bool completed = false)
    {
        return new RunState(new[] { encounter }, encounter.Layer, completed);
    }

    public static IReadOnlyList<RunEncounterDefinition> CreateDefaultScript()
    {
        return new[]
        {
            new RunEncounterDefinition(1, RunRegion.ShallowMine, RunEncounterType.NormalCombat, "normal_heat_rock_worm", "run.encounter.heat_rock_worm", EnemyIds.HeatRockWorm, TurnStartHeatIncrease: 0),
            new RunEncounterDefinition(2, RunRegion.ShallowMine, RunEncounterType.NormalCombat, "normal_cave_bat", "run.encounter.cave_bat", EnemyIds.CaveBat, TurnStartHeatIncrease: 1),
            new RunEncounterDefinition(3, RunRegion.ShallowMine, RunEncounterType.Event, "event_cracked_supply_chest", "run.event.cracked_supply_chest", EventId: RunEventId.CrackedSupplyChest, TurnStartHeatIncrease: 1),
            new RunEncounterDefinition(4, RunRegion.ScorchingCavern, RunEncounterType.NormalCombat, "normal_stone_golem", "run.encounter.stone_golem", EnemyIds.StoneGolem, TurnStartHeatIncrease: 2),
            new RunEncounterDefinition(5, RunRegion.ScorchingCavern, RunEncounterType.Shop, "shop_scorching_cavern", "run.encounter.shop", TurnStartHeatIncrease: 2),
            new RunEncounterDefinition(6, RunRegion.ScorchingCavern, RunEncounterType.Event, "event_trapped_explorer", "run.event.trapped_explorer", EventId: RunEventId.TrappedExplorer, TurnStartHeatIncrease: 3),
            new RunEncounterDefinition(7, RunRegion.ScorchingCavern, RunEncounterType.EliteCombat, "elite_black_ice_guard", "run.encounter.black_ice_guard", EnemyIds.BlackIceGuard, TurnStartHeatIncrease: 3),
            new RunEncounterDefinition(8, RunRegion.HeartCore, RunEncounterType.Shop, "shop_heart_core", "run.encounter.heart_core_shop", TurnStartHeatIncrease: 4),
            new RunEncounterDefinition(9, RunRegion.HeartCore, RunEncounterType.FinaleEntrance, "finale_entrance", "run.encounter.finale", TurnStartHeatIncrease: 4)
        };
    }
}
