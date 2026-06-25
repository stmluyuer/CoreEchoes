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
    /// Core 读取它作为唯一默认下潜脚本数据源。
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
        var path = ResolveRunScriptPath();
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var root = document.RootElement;
        if (!root.TryGetProperty("encounters", out var encountersElement)
            || encountersElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException($"{RunScriptDataPath} must define an encounters array.");
        }

        var encounters = new List<RunEncounterDefinition>();
        foreach (var item in encountersElement.EnumerateArray())
        {
            if (!TryReadEncounter(item, out var encounter))
            {
                throw new InvalidOperationException($"{RunScriptDataPath} contains an invalid encounter definition.");
            }

            encounters.Add(encounter);
        }

        if (encounters.Count == 0)
        {
            throw new InvalidOperationException($"{RunScriptDataPath} must define at least one encounter.");
        }

        return new RunScriptData(Array.AsReadOnly(encounters.OrderBy(item => item.Layer).ToArray()), IsDataFileLoaded: true);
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
        if (File.Exists(currentDirectoryPath))
        {
            return currentDirectoryPath;
        }

        throw new FileNotFoundException($"Required run script data file is missing: {RunScriptDataPath}", RunScriptDataPath);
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
    );
}
