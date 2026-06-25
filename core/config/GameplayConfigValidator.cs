using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using EarthcoreEchoes.Core.Combat;

namespace EarthcoreEchoes.Core.Config;

/// <summary>
/// 默认玩法 JSON 的轻量一致性校验器。
/// 它只报告配置结构和跨文件引用问题，不裁定战斗规则结果。
/// </summary>
public static class GameplayConfigValidator
{
    public static GameplayConfigValidationResult ValidateDefaultFiles(string rootDirectory = "")
    {
        var issues = new List<GameplayConfigIssue>();
        var root = string.IsNullOrWhiteSpace(rootDirectory) ? Environment.CurrentDirectory : rootDirectory;

        var cardIds = ValidateCards(root, issues);
        var enemyIds = ValidateEnemies(root, issues);
        ValidatePlayer(root, issues);
        ValidateRunScript(root, enemyIds, issues);
        ValidateProgression(root, issues);
        ValidateHeat(root, issues);

        if (cardIds.Count == 0)
        {
            issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, "cards.json must expose at least one card id."));
        }

        return new GameplayConfigValidationResult(issues);
    }

    private static HashSet<string> ValidateCards(string root, List<GameplayConfigIssue> issues)
    {
        var cardIds = new HashSet<string>(StringComparer.Ordinal);
        if (!TryReadRoot(root, CardCatalog.CardDataPath, issues, out var document))
        {
            return cardIds;
        }

        using (document)
        {
            var rootElement = document.RootElement;
            if (!TryReadArray(rootElement, "cards", CardCatalog.CardDataPath, issues, out var cards))
            {
                return cardIds;
            }

            foreach (var card in cards.EnumerateArray())
            {
                if (!TryReadRequiredString(card, "id", CardCatalog.CardDataPath, issues, out var id))
                {
                    continue;
                }

                if (!cardIds.Add(id))
                {
                    issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, $"Duplicate card id: {id}."));
                }

                _ = TryReadRequiredString(card, "nameKey", CardCatalog.CardDataPath, issues, out _);
                _ = TryReadRequiredString(card, "descriptionKey", CardCatalog.CardDataPath, issues, out _);
                _ = TryReadNonNegativeInt(card, "cost", CardCatalog.CardDataPath, issues, out _);
                _ = TryReadEnum<CardTargetType>(card, "targetType", CardCatalog.CardDataPath, issues, out _);
                _ = TryReadEnum<CardEffectType>(card, "effectType", CardCatalog.CardDataPath, issues, out _);
                _ = TryReadEnum<CardKind>(card, "kind", CardCatalog.CardDataPath, issues, out _);
                ValidateEnumArray<CardArchetype>(card, "archetypes", CardCatalog.CardDataPath, issues);
            }

            ValidateCardPool(rootElement, "normalCardIds", CardKind.Normal, cardIds, issues);
            ValidateCardPool(rootElement, "initialCardIds", CardKind.Normal, cardIds, issues);
            ValidateInitialDeck(rootElement, cardIds, issues);
            ValidateCardPool(rootElement, "darkCardIds", CardKind.Dark, cardIds, issues);
            ValidateCardPool(rootElement, "echoCardIds", CardKind.Echo, cardIds, issues);
        }

        return cardIds;
    }

    private static HashSet<string> ValidateEnemies(string root, List<GameplayConfigIssue> issues)
    {
        var enemyIds = new HashSet<string>(StringComparer.Ordinal);
        if (!TryReadRoot(root, CombatStarter.EnemyDataPath, issues, out var document))
        {
            return enemyIds;
        }

        using (document)
        {
            if (!TryReadArray(document.RootElement, "enemies", CombatStarter.EnemyDataPath, issues, out var enemies))
            {
                return enemyIds;
            }

            foreach (var enemy in enemies.EnumerateArray())
            {
                if (!TryReadRequiredString(enemy, "id", CombatStarter.EnemyDataPath, issues, out var id))
                {
                    continue;
                }

                if (!enemyIds.Add(id))
                {
                    issues.Add(new GameplayConfigIssue(CombatStarter.EnemyDataPath, $"Duplicate enemy id: {id}."));
                }

                _ = TryReadRequiredString(enemy, "nameKey", CombatStarter.EnemyDataPath, issues, out _);
                _ = TryReadPositiveInt(enemy, "maxHealth", CombatStarter.EnemyDataPath, issues, out _);
                _ = TryReadRequiredString(enemy, "intentId", CombatStarter.EnemyDataPath, issues, out _);
                _ = TryReadNonNegativeInt(enemy, "intentDamage", CombatStarter.EnemyDataPath, issues, out _);
            }
        }

        return enemyIds;
    }

    private static void ValidatePlayer(string root, List<GameplayConfigIssue> issues)
    {
        if (!TryReadRoot(root, CombatStarter.PlayerDataPath, issues, out var document))
        {
            return;
        }

        using (document)
        {
            var rootElement = document.RootElement;
            _ = TryReadPositiveInt(rootElement, "maxHealth", CombatStarter.PlayerDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "baseActionPoints", CombatStarter.PlayerDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "openingHandSize", CombatStarter.PlayerDataPath, issues, out _);
        }
    }

    private static void ValidateRunScript(string root, HashSet<string> enemyIds, List<GameplayConfigIssue> issues)
    {
        if (!TryReadRoot(root, RunState.RunScriptDataPath, issues, out var document))
        {
            return;
        }

        using (document)
        {
            if (!TryReadArray(document.RootElement, "encounters", RunState.RunScriptDataPath, issues, out var encounters))
            {
                return;
            }

            var layers = new HashSet<int>();
            var encounterIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var encounter in encounters.EnumerateArray())
            {
                if (TryReadPositiveInt(encounter, "layer", RunState.RunScriptDataPath, issues, out var layer)
                    && !layers.Add(layer))
                {
                    issues.Add(new GameplayConfigIssue(RunState.RunScriptDataPath, $"Duplicate run layer: {layer}."));
                }

                if (TryReadRequiredString(encounter, "encounterId", RunState.RunScriptDataPath, issues, out var encounterId)
                    && !encounterIds.Add(encounterId))
                {
                    issues.Add(new GameplayConfigIssue(RunState.RunScriptDataPath, $"Duplicate encounter id: {encounterId}."));
                }

                _ = TryReadEnum<RunRegion>(encounter, "region", RunState.RunScriptDataPath, issues, out _);
                _ = TryReadRequiredString(encounter, "nameKey", RunState.RunScriptDataPath, issues, out _);
                _ = TryReadNonNegativeInt(encounter, "turnStartHeatIncrease", RunState.RunScriptDataPath, issues, out _);

                if (!TryReadEnum<RunEncounterType>(encounter, "type", RunState.RunScriptDataPath, issues, out var type))
                {
                    continue;
                }

                ValidateRunEncounterShape(encounter, type, enemyIds, issues);
            }
        }
    }

    private static void ValidateProgression(string root, List<GameplayConfigIssue> issues)
    {
        if (!TryReadRoot(root, RunProgressionRules.ProgressionDataPath, issues, out var document))
        {
            return;
        }

        using (document)
        {
            var rootElement = document.RootElement;
            _ = TryReadNonNegativeInt(rootElement, "initialGold", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "normalCombatGoldReward", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "rewardCardChoiceCount", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "normalCardPrice", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "upgradePrice", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "removePrice", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "minimumDeckSize", RunProgressionRules.ProgressionDataPath, issues, out _);
            _ = TryReadPositiveInt(rootElement, "echoUnlockRestraintEcho", RunProgressionRules.ProgressionDataPath, issues, out _);
        }
    }

    private static void ValidateHeat(string root, List<GameplayConfigIssue> issues)
    {
        if (!TryReadRoot(root, CombatHeatRules.HeatDataPath, issues, out var document))
        {
            return;
        }

        using (document)
        {
            var rootElement = document.RootElement;
            var hasMin = TryReadNonNegativeInt(rootElement, "minHeat", CombatHeatRules.HeatDataPath, issues, out var minHeat);
            var hasMax = TryReadPositiveInt(rootElement, "maxHeat", CombatHeatRules.HeatDataPath, issues, out var maxHeat);
            _ = TryReadNonNegativeInt(rootElement, "heatOnDepthEnter", CombatHeatRules.HeatDataPath, issues, out _);
            var hasMedium = TryReadPositiveInt(rootElement, "mediumHeatStart", CombatHeatRules.HeatDataPath, issues, out var medium);
            var hasHigh = TryReadPositiveInt(rootElement, "highHeatStart", CombatHeatRules.HeatDataPath, issues, out var high);
            _ = TryReadNonNegativeInt(rootElement, "mediumHeatDamage", CombatHeatRules.HeatDataPath, issues, out _);
            _ = TryReadNonNegativeInt(rootElement, "highHeatDamage", CombatHeatRules.HeatDataPath, issues, out _);
            _ = TryReadNonNegativeInt(rootElement, "highHeatDrawPenalty", CombatHeatRules.HeatDataPath, issues, out _);
            var hasMinTurn = TryReadNonNegativeInt(rootElement, "minTurnStartHeatIncrease", CombatHeatRules.HeatDataPath, issues, out var minTurn);
            var hasMaxTurn = TryReadNonNegativeInt(rootElement, "maxTurnStartHeatIncrease", CombatHeatRules.HeatDataPath, issues, out var maxTurn);

            if (hasMin && hasMedium && hasHigh && hasMax && !(minHeat < medium && medium < high && high < maxHeat))
            {
                issues.Add(new GameplayConfigIssue(CombatHeatRules.HeatDataPath, "Heat thresholds must satisfy minHeat < mediumHeatStart < highHeatStart < maxHeat."));
            }

            if (hasMinTurn && hasMaxTurn && minTurn > maxTurn)
            {
                issues.Add(new GameplayConfigIssue(CombatHeatRules.HeatDataPath, "minTurnStartHeatIncrease must be <= maxTurnStartHeatIncrease."));
            }
        }
    }

    private static void ValidateCardPool(
        JsonElement root,
        string propertyName,
        CardKind expectedKind,
        HashSet<string> cardIds,
        List<GameplayConfigIssue> issues
    )
    {
        if (!TryReadArray(root, propertyName, CardCatalog.CardDataPath, issues, out var pool))
        {
            return;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in pool.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(item.GetString()))
            {
                issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, $"{propertyName} must contain non-empty string ids."));
                continue;
            }

            var cardId = item.GetString()!;
            if (!seen.Add(cardId))
            {
                issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, $"{propertyName} contains duplicate id: {cardId}."));
            }

            if (!cardIds.Contains(cardId))
            {
                issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, $"{propertyName} references unknown card id: {cardId}."));
            }
        }
    }

    private static void ValidateInitialDeck(
        JsonElement root,
        HashSet<string> cardIds,
        List<GameplayConfigIssue> issues
    )
    {
        if (!TryReadArray(root, "initialDeck", CardCatalog.CardDataPath, issues, out var deck))
        {
            return;
        }

        foreach (var item in deck.EnumerateArray())
        {
            if (!TryReadRequiredString(item, "cardId", CardCatalog.CardDataPath, issues, out var cardId))
            {
                continue;
            }

            if (!cardIds.Contains(cardId))
            {
                issues.Add(new GameplayConfigIssue(CardCatalog.CardDataPath, $"initialDeck references unknown card id: {cardId}."));
            }

            _ = TryReadPositiveInt(item, "count", CardCatalog.CardDataPath, issues, out _);
        }
    }

    private static void ValidateRunEncounterShape(
        JsonElement encounter,
        RunEncounterType type,
        HashSet<string> enemyIds,
        List<GameplayConfigIssue> issues
    )
    {
        if (type is RunEncounterType.NormalCombat or RunEncounterType.EliteCombat)
        {
            if (!TryReadRequiredString(encounter, "enemyId", RunState.RunScriptDataPath, issues, out var enemyId))
            {
                return;
            }

            if (!enemyIds.Contains(enemyId))
            {
                issues.Add(new GameplayConfigIssue(RunState.RunScriptDataPath, $"Encounter references unknown enemy id: {enemyId}."));
            }

            return;
        }

        if (type == RunEncounterType.Event)
        {
            _ = TryReadEnum<RunEventId>(encounter, "eventId", RunState.RunScriptDataPath, issues, out _);
        }
    }

    private static bool TryReadRoot(
        string root,
        string relativePath,
        List<GameplayConfigIssue> issues,
        out JsonDocument document
    )
    {
        document = null!;
        var path = Path.Combine(root, relativePath);
        if (!File.Exists(path))
        {
            issues.Add(new GameplayConfigIssue(relativePath, "File does not exist."));
            return false;
        }

        try
        {
            document = JsonDocument.Parse(File.ReadAllText(path));
            return true;
        }
        catch (IOException exception)
        {
            issues.Add(new GameplayConfigIssue(relativePath, $"Unable to read file: {exception.Message}"));
            return false;
        }
        catch (JsonException exception)
        {
            issues.Add(new GameplayConfigIssue(relativePath, $"Invalid JSON: {exception.Message}"));
            return false;
        }
    }

    private static bool TryReadArray(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out JsonElement array
    )
    {
        if (!item.TryGetProperty(propertyName, out array) || array.ValueKind != JsonValueKind.Array)
        {
            issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be an array."));
            return false;
        }

        if (array.GetArrayLength() == 0)
        {
            issues.Add(new GameplayConfigIssue(source, $"{propertyName} must not be empty."));
            return false;
        }

        return true;
    }

    private static bool TryReadRequiredString(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out string value
    )
    {
        value = string.Empty;
        if (!item.TryGetProperty(propertyName, out var property)
            || property.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(property.GetString()))
        {
            issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be a non-empty string."));
            return false;
        }

        value = property.GetString()!;
        return true;
    }

    private static bool TryReadPositiveInt(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out int value
    )
    {
        if (TryReadInt(item, propertyName, source, issues, out value) && value > 0)
        {
            return true;
        }

        issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be a positive integer."));
        return false;
    }

    private static bool TryReadNonNegativeInt(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out int value
    )
    {
        if (TryReadInt(item, propertyName, source, issues, out value) && value >= 0)
        {
            return true;
        }

        issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be a non-negative integer."));
        return false;
    }

    private static bool TryReadInt(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out int value
    )
    {
        value = 0;
        if (item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value))
        {
            return true;
        }

        issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be an integer."));
        return false;
    }

    private static bool TryReadEnum<TEnum>(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues,
        out TEnum value
    )
        where TEnum : struct
    {
        value = default;
        if (TryReadRequiredString(item, propertyName, source, issues, out var text)
            && Enum.TryParse(text, ignoreCase: false, out value))
        {
            return true;
        }

        issues.Add(new GameplayConfigIssue(source, $"{propertyName} must be a valid {typeof(TEnum).Name} value."));
        return false;
    }

    private static void ValidateEnumArray<TEnum>(
        JsonElement item,
        string propertyName,
        string source,
        List<GameplayConfigIssue> issues
    )
        where TEnum : struct
    {
        if (!TryReadArray(item, propertyName, source, issues, out var array))
        {
            return;
        }

        foreach (var entry in array.EnumerateArray())
        {
            if (entry.ValueKind == JsonValueKind.String
                && Enum.TryParse<TEnum>(entry.GetString(), ignoreCase: false, out _))
            {
                continue;
            }

            issues.Add(new GameplayConfigIssue(source, $"{propertyName} must contain valid {typeof(TEnum).Name} values."));
        }
    }
}

public sealed record GameplayConfigIssue(string Source, string Message);

public sealed class GameplayConfigValidationResult
{
    private readonly ReadOnlyCollection<GameplayConfigIssue> _issues;

    public GameplayConfigValidationResult(IEnumerable<GameplayConfigIssue> issues)
    {
        _issues = issues.ToList().AsReadOnly();
    }

    public bool IsValid => _issues.Count == 0;

    public IReadOnlyList<GameplayConfigIssue> Issues => _issues;
}
