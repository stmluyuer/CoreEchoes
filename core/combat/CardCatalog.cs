using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 首批战斗卡牌 ID。
/// 这些稳定 ID 同时服务规则、快照、本地化和调试日志。
/// </summary>
public static class CardIds
{
    /// <summary>
    /// 冰刃：单体伤害，并产出待接入的降热事件。
    /// </summary>
    public const string IceBlade = "ice_blade";

    /// <summary>
    /// 冰盾：获得格挡，并产出待接入的降热事件。
    /// </summary>
    public const string IceShield = "ice_shield";

    /// <summary>
    /// 冰之呼吸：抽牌，并产出待接入的降热事件。
    /// </summary>
    public const string IceBreath = "ice_breath";

    /// <summary>
    /// 水波流：单体伤害并施加冻结。
    /// </summary>
    public const string WaterFlow = "water_flow";

    public const string FrostSlash = "frost_slash";
    public const string ShatterIce = "shatter_ice";
    public const string FrostArmor = "frost_armor";
    public const string ColdEntanglement = "cold_entanglement";
    public const string ColdSurge = "cold_surge";
    public const string FrozenBlood = "frozen_blood";
    public const string SteadyDescent = "steady_descent";
    public const string RecenterBreath = "recenter_breath";

    public const string HeartClaw = "heart_claw";
    public const string BlackBloodReturn = "black_blood_return";
    public const string BorrowedCold = "borrowed_cold";
    public const string EchoTrade = "echo_trade";

    public const string CalmEcho = "calm_echo";
    public const string GuardHeart = "guard_heart";
    public const string SurfaceMemory = "surface_memory";
}

public enum CardKind
{
    Normal,
    Dark,
    Echo
}

/// <summary>
/// 卡牌目标类型。
/// Core 用它校验目标请求，UI 只能据此做预览和提示。
/// </summary>
public enum CardTargetType
{
    /// <summary>
    /// 需要选择一个存活敌人。
    /// </summary>
    Enemy,

    /// <summary>
    /// 作用于玩家自身。
    /// </summary>
    Self,

    /// <summary>
    /// 不需要目标。
    /// </summary>
    None
}

/// <summary>
/// 卡牌构筑流派标签。
/// 用于奖励三选一预览和候选去重，不直接裁定卡牌效果。
/// </summary>
public enum CardArchetype
{
    Attack,
    Block,
    Cooling,
    Freeze,
    Draw,
    Economy,
    DarkDebt,
    RestraintEcho
}

/// <summary>
/// 第一版卡牌效果分类。
/// 当前结算仍按卡牌 ID 分派，分类用于快照、UI 和后续数据化迁移。
/// </summary>
public enum CardEffectType
{
    /// <summary>
    /// 造成伤害。
    /// </summary>
    Damage,

    /// <summary>
    /// 获得格挡。
    /// </summary>
    GainBlock,

    /// <summary>
    /// 抽牌。
    /// </summary>
    Draw,

    /// <summary>
    /// 造成伤害并施加冻结。
    /// </summary>
    DamageAndFreeze,

    Unimplemented
}

/// <summary>
/// 卡牌定义。
/// 记录打牌校验和表现层展示需要的稳定数据，不持有运行时实例状态。
/// </summary>
/// <param name="Id">卡牌定义 ID。</param>
/// <param name="NameKey">卡牌名称本地化 key。</param>
/// <param name="DescriptionKey">卡牌效果描述本地化 key。</param>
/// <param name="Cost">打出卡牌消耗的行动点。</param>
/// <param name="TargetType">卡牌目标类型。</param>
/// <param name="EffectType">卡牌效果分类。</param>
/// <param name="Kind">卡牌来源类型，用于奖励、商店和解锁卡池。</param>
/// <param name="Archetypes">构筑标签，第一项作为奖励候选多样性主标签。</param>
/// <param name="IsCombatEffectImplemented">该卡牌当前是否拥有可执行战斗效果。</param>
public sealed record CardDefinition(
    string Id,
    string NameKey,
    string DescriptionKey,
    int Cost,
    CardTargetType TargetType,
    CardEffectType EffectType,
    CardKind Kind = CardKind.Normal,
    IReadOnlyList<CardArchetype> Archetypes = null!,
    bool IsCombatEffectImplemented = false
);

/// <summary>
/// 首批卡牌定义目录。
/// 数据来自提交到仓库的玩法 JSON；缺失或非法时直接失败，避免静默使用过期硬编码。
/// </summary>
public static class CardCatalog
{
    /// <summary>
    /// 提交到仓库的默认卡牌玩法数据。
    /// Core 读取它作为唯一默认卡牌数据源。
    /// </summary>
    public const string CardDataPath = "assets/data/gameplay/cards.json";

    private static readonly CardCatalogData CatalogData = LoadCatalogData();

    public static readonly IReadOnlyList<string> NormalCardIds = CatalogData.NormalCardIds;

    /// <summary>
    /// 新局初始牌组使用的卡牌定义。
    /// 商店售卖池和战斗奖励池会排除这些基础牌，避免成长入口给出开局已经拥有的通用工具牌。
    /// </summary>
    public static readonly IReadOnlyList<string> InitialCardIds = CatalogData.InitialCardIds;

    public static readonly IReadOnlyList<string> InitialDeckCardIds = CatalogData.InitialDeckCardIds;

    /// <summary>
    /// 牌组成长入口可获得的普通卡牌池。
    /// 奖励和商店都使用该池，保持它们都不包含初始牌。
    /// </summary>
    public static readonly IReadOnlyList<string> ProgressionNormalCardIds = CatalogData.ProgressionNormalCardIds;

    /// <summary>
    /// 商店可售卖的普通卡牌池。
    /// 仍保持普通卡类型，但不包含初始牌组卡牌。
    /// </summary>
    public static readonly IReadOnlyList<string> ShopNormalCardIds = ProgressionNormalCardIds;

    /// <summary>
    /// 战斗奖励可出现的普通卡牌池。
    /// </summary>
    public static readonly IReadOnlyList<string> RewardNormalCardIds = ProgressionNormalCardIds;

    public static readonly IReadOnlyList<string> DarkCardIds = CatalogData.DarkCardIds;

    public static readonly IReadOnlyList<string> EchoCardIds = CatalogData.EchoCardIds;

    private static readonly Dictionary<string, CardDefinition> Definitions = new(CatalogData.Definitions);
    private static readonly IReadOnlyDictionary<string, CardDefinition> ReadOnlyDefinitions =
        new ReadOnlyDictionary<string, CardDefinition>(Definitions);

    /// <summary>
    /// 最近一次初始化是否成功读取了卡牌数据文件。
    /// 用于 Core 测试验证迁移后的数据入口确实生效。
    /// </summary>
    public static bool IsDataFileLoaded => CatalogData.IsDataFileLoaded;

    /// <summary>
    /// 当前已注册的全部卡牌定义。
    /// </summary>
    public static IReadOnlyDictionary<string, CardDefinition> All => ReadOnlyDefinitions;

    /// <summary>
    /// 根据卡牌 ID 读取定义。
    /// 未知 ID 代表规则数据错误，直接抛出异常让测试和开发阶段尽早暴露。
    /// </summary>
    /// <param name="id">卡牌定义 ID。</param>
    /// <returns>对应的卡牌定义。</returns>
    public static CardDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out var definition))
        {
            return definition;
        }

        throw new ArgumentException($"Unknown card id: {id}", nameof(id));
    }

    private static CardCatalogData LoadCatalogData()
    {
        var path = ResolveRequiredDataPath(CardDataPath);

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            var normal = ReadStringList(root, "normalCardIds");
            var initial = ReadStringList(root, "initialCardIds");
            var initialDeck = ReadInitialDeck(root);
            var dark = ReadStringList(root, "darkCardIds");
            var echo = ReadStringList(root, "echoCardIds");
            var definitions = ReadDefinitions(root);
            var progression = normal.Where(cardId => !initial.Contains(cardId)).ToArray();

            if (normal.Count == 0 || initial.Count == 0 || initialDeck.Count == 0 || dark.Count == 0 || echo.Count == 0 || definitions.Count == 0)
            {
                throw new InvalidOperationException("Card catalog pools and definitions must not be empty.");
            }

            if (!normal.Concat(initial).Concat(initialDeck).Concat(dark).Concat(echo).All(definitions.ContainsKey))
            {
                throw new InvalidOperationException("Card catalog pools reference unknown card ids.");
            }

            if (!initialDeck.All(initial.Contains))
            {
                throw new InvalidOperationException("initialDeck entries must be listed in initialCardIds.");
            }

            return new CardCatalogData(
                AsReadOnly(normal),
                AsReadOnly(initial),
                AsReadOnly(initialDeck),
                AsReadOnly(progression),
                AsReadOnly(dark),
                AsReadOnly(echo),
                definitions,
                IsDataFileLoaded: true
            );
        }
        catch (IOException)
        {
            throw;
        }
        catch (JsonException)
        {
            throw;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
    }

    private static string ResolveRequiredDataPath(string relativePath)
    {
        if (File.Exists(relativePath))
        {
            return relativePath;
        }

        var baseDirectoryPath = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (File.Exists(baseDirectoryPath))
        {
            return baseDirectoryPath;
        }

        var currentDirectoryPath = Path.Combine(Environment.CurrentDirectory, relativePath);
        if (File.Exists(currentDirectoryPath))
        {
            return currentDirectoryPath;
        }

        throw new FileNotFoundException($"Required card catalog data file is missing: {relativePath}", relativePath);
    }

    private static IReadOnlyList<string> ReadStringList(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var array) || array.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException($"{propertyName} must be an array.");
        }

        var items = array.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .ToArray();

        if (items.Length == 0)
        {
            throw new InvalidOperationException($"{propertyName} must not be empty.");
        }

        return AsReadOnly(items);
    }

    private static IReadOnlyList<string> ReadInitialDeck(JsonElement root)
    {
        if (!root.TryGetProperty("initialDeck", out var array) || array.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("initialDeck must be an array.");
        }

        var cards = new List<string>();
        foreach (var item in array.EnumerateArray())
        {
            if (!TryReadString(item, "cardId", out var cardId)
                || !TryReadPositiveInt(item, "count", out var count))
            {
                throw new InvalidOperationException("initialDeck entries must include cardId and positive count.");
            }

            for (var index = 0; index < count; index++)
            {
                cards.Add(cardId);
            }
        }

        if (cards.Count == 0)
        {
            throw new InvalidOperationException("initialDeck must not be empty.");
        }

        return AsReadOnly(cards);
    }

    private static Dictionary<string, CardDefinition> ReadDefinitions(JsonElement root)
    {
        if (!root.TryGetProperty("cards", out var array) || array.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("cards must be an array.");
        }

        var definitions = new Dictionary<string, CardDefinition>();
        foreach (var item in array.EnumerateArray())
        {
            if (!TryReadDefinition(item, out var definition))
            {
                throw new InvalidOperationException("Card definition is missing required fields or enum values.");
            }

            definitions[definition.Id] = definition;
        }

        if (definitions.Count == 0)
        {
            throw new InvalidOperationException("cards must not be empty.");
        }

        return definitions;
    }

    private static bool TryReadDefinition(JsonElement item, out CardDefinition definition)
    {
        definition = null!;

        if (!TryReadString(item, "id", out var id)
            || !TryReadString(item, "nameKey", out var nameKey)
            || !TryReadString(item, "descriptionKey", out var descriptionKey)
            || !TryReadInt(item, "cost", out var cost)
            || !TryReadEnum(item, "targetType", out CardTargetType targetType)
            || !TryReadEnum(item, "effectType", out CardEffectType effectType)
            || !TryReadEnum(item, "kind", out CardKind kind)
            || !TryReadArchetypes(item, out var archetypes))
        {
            return false;
        }

        var isImplemented = !item.TryGetProperty("isCombatEffectImplemented", out var implementedValue)
            || implementedValue.ValueKind != JsonValueKind.False;

        definition = new CardDefinition(
            id,
            nameKey,
            descriptionKey,
            cost,
            targetType,
            effectType,
            kind,
            archetypes,
            isImplemented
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

    private static bool TryReadInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value >= 0;
    }

    private static bool TryReadPositiveInt(JsonElement item, string propertyName, out int value)
    {
        value = 0;
        return item.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.Number
            && property.TryGetInt32(out value)
            && value > 0;
    }

    private static bool TryReadEnum<TEnum>(JsonElement item, string propertyName, out TEnum value)
        where TEnum : struct
    {
        value = default;
        return TryReadString(item, propertyName, out var text)
            && Enum.TryParse(text, ignoreCase: false, out value);
    }

    private static bool TryReadArchetypes(JsonElement item, out IReadOnlyList<CardArchetype> archetypes)
    {
        archetypes = Array.Empty<CardArchetype>();
        if (!item.TryGetProperty("archetypes", out var array) || array.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        var values = new List<CardArchetype>();
        foreach (var entry in array.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.String
                || !Enum.TryParse(entry.GetString(), ignoreCase: false, out CardArchetype archetype))
            {
                return false;
            }

            values.Add(archetype);
        }

        if (values.Count == 0)
        {
            return false;
        }

        archetypes = AsReadOnly(values);
        return true;
    }

    private static IReadOnlyList<string> AsReadOnly(IEnumerable<string> items)
    {
        return Array.AsReadOnly(items.ToArray());
    }

    private static IReadOnlyList<CardArchetype> AsReadOnly(IEnumerable<CardArchetype> items)
    {
        return Array.AsReadOnly(items.ToArray());
    }

    private sealed record CardCatalogData(
        IReadOnlyList<string> NormalCardIds,
        IReadOnlyList<string> InitialCardIds,
        IReadOnlyList<string> InitialDeckCardIds,
        IReadOnlyList<string> ProgressionNormalCardIds,
        IReadOnlyList<string> DarkCardIds,
        IReadOnlyList<string> EchoCardIds,
        IReadOnlyDictionary<string, CardDefinition> Definitions,
        bool IsDataFileLoaded
    );
}
