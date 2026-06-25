#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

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
    /// <summary>
    /// 提交到仓库的默认下潜脚本数据。
    /// Core 优先读取它；读取失败时回退到内置默认值。
    /// </summary>
    public const string RunScriptDataPath = "assets/data/gameplay/run_script.json";

    private static readonly RunScriptData DefaultRunScript = LoadDefaultRunScript();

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

    public static bool IsRunScriptDataFileLoaded => DefaultRunScript.IsDataFileLoaded;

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
        return DefaultRunScript.Encounters;
    }

    private static RunScriptData LoadDefaultRunScript()
    {
        var fallback = RunScriptData.Default;
        var path = ResolveRunScriptPath();
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return fallback;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            if (!root.TryGetProperty("encounters", out var encountersElement)
                || encountersElement.ValueKind != JsonValueKind.Array)
            {
                return fallback;
            }

            var encounters = new List<RunEncounterDefinition>();
            foreach (var item in encountersElement.EnumerateArray())
            {
                if (!TryReadEncounter(item, out var encounter))
                {
                    return fallback;
                }

                encounters.Add(encounter);
            }

            return encounters.Count == 0
                ? fallback
                : new RunScriptData(Array.AsReadOnly(encounters.OrderBy(item => item.Layer).ToArray()), IsDataFileLoaded: true);
        }
        catch (IOException)
        {
            return fallback;
        }
        catch (JsonException)
        {
            return fallback;
        }
        catch (InvalidOperationException)
        {
            return fallback;
        }
    }

    private static string ResolveRunScriptPath()
    {
        if (File.Exists(RunScriptDataPath))
        {
            return RunScriptDataPath;
        }

        var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, RunScriptDataPath);
        if (File.Exists(baseDirectoryPath))
        {
            return baseDirectoryPath;
        }

        var currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, RunScriptDataPath);
        return File.Exists(currentDirectoryPath) ? currentDirectoryPath : string.Empty;
    }

    private static bool TryReadEncounter(JsonElement item, out RunEncounterDefinition encounter)
    {
        encounter = null!;
        if (!TryReadPositiveInt(item, "layer", out var layer)
            || !TryReadEnum(item, "region", out RunRegion region)
            || !TryReadEnum(item, "type", out RunEncounterType type)
            || !TryReadString(item, "encounterId", out var encounterId)
            || !TryReadString(item, "nameKey", out var nameKey)
            || !TryReadNonNegativeInt(item, "turnStartHeatIncrease", out var heatIncrease))
        {
            return false;
        }

        var enemyId = ReadOptionalString(item, "enemyId");
        var eventId = RunEventId.None;
        if (item.TryGetProperty("eventId", out var eventIdElement)
            && eventIdElement.ValueKind == JsonValueKind.String
            && !Enum.TryParse(eventIdElement.GetString(), ignoreCase: false, out eventId))
        {
            return false;
        }

        encounter = new RunEncounterDefinition(
            layer,
            region,
            type,
            encounterId,
            nameKey,
            enemyId,
            eventId,
            heatIncrease
        );
        return true;
    }

    private static bool TryReadString(JsonElement item, string propertyName, out string value)
    {
        value = string.Empty;
        if (!item.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = property.GetString() ?? string.Empty;
        return !string.IsNullOrWhiteSpace(value);
    }

    private static string ReadOptionalString(JsonElement item, string propertyName)
    {
        return item.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private static bool TryReadPositiveInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value > 0;
    }

    private static bool TryReadNonNegativeInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value >= 0;
    }

    private static bool TryReadEnum<TEnum>(JsonElement item, string propertyName, out TEnum value)
        where TEnum : struct
    {
        value = default;
        return TryReadString(item, propertyName, out var text)
            && Enum.TryParse(text, ignoreCase: false, out value);
    }

    private sealed record RunScriptData(
        IReadOnlyList<RunEncounterDefinition> Encounters,
        bool IsDataFileLoaded
    )
    {
        public static RunScriptData Default => new(
            Array.AsReadOnly(new[]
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
            }),
            IsDataFileLoaded: false
        );
    }
}
