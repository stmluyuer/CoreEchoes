using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 战斗初始化工厂。
/// 负责创建 F012 首切片的默认玩家、初始牌组、手牌和第一种敌人。
/// </summary>
public static class CombatStarter
{
    /// <summary>
    /// 提交到仓库的默认玩家战斗数据。
    /// Core 优先读取它；读取失败时回退到内置默认值。
    /// </summary>
    public const string PlayerDataPath = "assets/data/gameplay/player.json";

    /// <summary>
    /// 提交到仓库的默认敌人战斗数据。
    /// Core 优先读取它；读取失败时回退到内置默认值。
    /// </summary>
    public const string EnemyDataPath = "assets/data/gameplay/enemies.json";

    private static readonly PlayerCombatDefaults PlayerDefaults = LoadPlayerDefaults();
    private static readonly EnemyCatalogData EnemyCatalog = LoadEnemyCatalog();

    public static int PlayerMaxHealth => PlayerDefaults.MaxHealth;

    public static int PlayerBaseActionPoints => PlayerDefaults.BaseActionPoints;

    public static int OpeningHandSize => PlayerDefaults.OpeningHandSize;

    public static bool IsPlayerDataFileLoaded => PlayerDefaults.IsDataFileLoaded;

    public static bool IsEnemyDataFileLoaded => EnemyCatalog.IsDataFileLoaded;

    /// <summary>
    /// 创建默认战斗状态。
    /// 当前用于一场普通战斗的最小规则验证，包含初始牌组和热岩虫敌人。
    /// </summary>
    /// <param name="seed">洗牌随机种子，用于测试稳定复现。</param>
    /// <returns>已抽初始手牌的战斗状态。</returns>
    public static CombatState StartDefault(int seed = 0)
    {
        var deck = CreateInitialDeck();
        Shuffle(deck, seed);

        // 开局从洗好的初始牌组抽牌，剩余部分保留在抽牌堆。
        var handCount = Math.Min(OpeningHandSize, deck.Count);
        var hand = deck.Take(handCount).ToList();
        var drawPile = deck.Skip(handCount).ToList();

        return new CombatState(
            new PlayerCombatState(
                PlayerMaxHealth,
                PlayerMaxHealth,
                PlayerBaseActionPoints,
                PlayerBaseActionPoints,
                Block: 0
            ),
            new CombatPiles(drawPile, hand, Array.Empty<CardInstance>()),
            new[] { CreateEnemy(EnemyIds.HeatRockWorm) },
            heat: 0,
            CombatPhase.PlayerTurn,
            CombatOutcome.InProgress,
            turnNumber: 1
        );
    }

    public static CombatPiles CreatePilesFromProgression(RunProgressionState progression, int seed = 0)
    {
        var deck = progression.Deck
            .Select(card => new CardInstance(card.InstanceId, card.CardId))
            .ToList();
        Shuffle(deck, seed);
        var handCount = Math.Min(OpeningHandSize, deck.Count);
        var hand = deck.Take(handCount).ToList();
        var drawPile = deck.Skip(handCount).ToList();
        return new CombatPiles(drawPile, hand, Array.Empty<CardInstance>());
    }

    public static EnemyCombatState CreateEnemy(string enemyId)
    {
        if (!EnemyCatalog.Definitions.TryGetValue(enemyId, out var definition))
        {
            throw new ArgumentException($"Unknown enemy id: {enemyId}", nameof(enemyId));
        }

        return new EnemyCombatState(
            definition.Id,
            definition.NameKey,
            definition.MaxHealth,
            definition.MaxHealth,
            Block: 0,
            FreezeStacks: 0,
            new EnemyIntent(definition.IntentId, definition.IntentDamage)
        );
    }

    private static PlayerCombatDefaults LoadPlayerDefaults()
    {
        var defaults = PlayerCombatDefaults.Default;
        var path = ResolveDataPath(PlayerDataPath);
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return defaults;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            return TryReadPositiveInt(root, "maxHealth", out var maxHealth)
                && TryReadPositiveInt(root, "baseActionPoints", out var actionPoints)
                && TryReadPositiveInt(root, "openingHandSize", out var openingHandSize)
                ? new PlayerCombatDefaults(maxHealth, actionPoints, openingHandSize, IsDataFileLoaded: true)
                : defaults;
        }
        catch (IOException)
        {
            return defaults;
        }
        catch (JsonException)
        {
            return defaults;
        }
        catch (InvalidOperationException)
        {
            return defaults;
        }
    }

    private static EnemyCatalogData LoadEnemyCatalog()
    {
        var defaults = EnemyCatalogData.Default;
        var path = ResolveDataPath(EnemyDataPath);
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return defaults;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            if (!root.TryGetProperty("enemies", out var array) || array.ValueKind != JsonValueKind.Array)
            {
                return defaults;
            }

            var definitions = new Dictionary<string, EnemyCombatDefinition>();
            foreach (var item in array.EnumerateArray())
            {
                if (!TryReadEnemyDefinition(item, out var definition))
                {
                    return defaults;
                }

                definitions[definition.Id] = definition;
            }

            return definitions.Count == 0
                ? defaults
                : new EnemyCatalogData(definitions, IsDataFileLoaded: true);
        }
        catch (IOException)
        {
            return defaults;
        }
        catch (JsonException)
        {
            return defaults;
        }
        catch (InvalidOperationException)
        {
            return defaults;
        }
    }

    private static string ResolveDataPath(string path)
    {
        if (File.Exists(path))
        {
            return path;
        }

        var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, path);
        if (File.Exists(baseDirectoryPath))
        {
            return baseDirectoryPath;
        }

        var currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, path);
        return File.Exists(currentDirectoryPath) ? currentDirectoryPath : string.Empty;
    }

    private static bool TryReadEnemyDefinition(JsonElement item, out EnemyCombatDefinition definition)
    {
        definition = null!;
        if (!TryReadString(item, "id", out var id)
            || !TryReadString(item, "nameKey", out var nameKey)
            || !TryReadPositiveInt(item, "maxHealth", out var maxHealth)
            || !TryReadString(item, "intentId", out var intentId)
            || !TryReadNonNegativeInt(item, "intentDamage", out var intentDamage))
        {
            return false;
        }

        definition = new EnemyCombatDefinition(id, nameKey, maxHealth, intentId, intentDamage);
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

    // F012 首切片的 10 张初始牌组：4 冰刃、3 冰盾、2 冰之呼吸、1 水波流。
    private static List<CardInstance> CreateInitialDeck()
    {
        var deck = new List<CardInstance>();
        AddCards(deck, CardIds.IceBlade, 4);
        AddCards(deck, CardIds.IceShield, 3);
        AddCards(deck, CardIds.IceBreath, 2);
        AddCards(deck, CardIds.WaterFlow, 1);
        return deck;
    }

    // InstanceId 通过卡牌 ID 加序号生成，保证同名卡也能在手牌中被精确选择。
    private static void AddCards(List<CardInstance> deck, string cardId, int count)
    {
        for (var index = 0; index < count; index++)
        {
            deck.Add(new CardInstance($"{cardId}_{index + 1}", cardId));
        }
    }

    // 使用 Fisher-Yates 洗牌，并允许测试传入固定 seed 复现牌序。
    private static void Shuffle<T>(IList<T> items, int seed)
    {
        var random = new Random(seed);
        for (var index = items.Count - 1; index > 0; index--)
        {
            var swapIndex = random.Next(index + 1);
            (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
        }
    }

    private sealed record PlayerCombatDefaults(
        int MaxHealth,
        int BaseActionPoints,
        int OpeningHandSize,
        bool IsDataFileLoaded
    )
    {
        public static PlayerCombatDefaults Default => new(60, 3, 5, IsDataFileLoaded: false);
    }

    private sealed record EnemyCombatDefinition(
        string Id,
        string NameKey,
        int MaxHealth,
        string IntentId,
        int IntentDamage
    );

    private sealed record EnemyCatalogData(
        IReadOnlyDictionary<string, EnemyCombatDefinition> Definitions,
        bool IsDataFileLoaded
    )
    {
        public static EnemyCatalogData Default => new(
            new Dictionary<string, EnemyCombatDefinition>
            {
                [EnemyIds.HeatRockWorm] = new(
                    EnemyIds.HeatRockWorm,
                    "enemy.heat_rock_worm.name",
                    24,
                    "attack",
                    6
                ),
                [EnemyIds.CaveBat] = new(
                    EnemyIds.CaveBat,
                    "enemy.cave_bat.name",
                    18,
                    "attack_break_block",
                    4
                ),
                [EnemyIds.StoneGolem] = new(
                    EnemyIds.StoneGolem,
                    "enemy.stone_golem.name",
                    42,
                    "heavy_attack",
                    10
                ),
                [EnemyIds.AshPriest] = new(
                    EnemyIds.AshPriest,
                    "enemy.ash_priest.name",
                    30,
                    "heat_preach",
                    7
                ),
                [EnemyIds.BlackIceGuard] = new(
                    EnemyIds.BlackIceGuard,
                    "enemy.black_ice_guard.name",
                    56,
                    "elite_strike",
                    10
                ),
                [EnemyIds.EarthcoreShadow] = new(
                    EnemyIds.EarthcoreShadow,
                    "enemy.earthcore_shadow.name",
                    120,
                    "shadow_strike",
                    12
                ),
                [EnemyIds.EchoTrial] = new(
                    EnemyIds.EchoTrial,
                    "enemy.echo_trial.name",
                    999,
                    "heat_trial",
                    0
                ),
            },
            IsDataFileLoaded: false
        );
    }

}
