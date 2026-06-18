using System;
using System.Collections.Generic;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

/// <summary>
/// 战斗初始化工厂。
/// 负责创建 F012 首切片的默认玩家、初始牌组、手牌和第一种敌人。
/// </summary>
public static class CombatStarter
{
    /// <summary>
    /// 第一版玩家最大生命值。
    /// </summary>
    public const int PlayerMaxHealth = 60;

    /// <summary>
    /// 第一版玩家每回合基础行动点。
    /// </summary>
    public const int PlayerBaseActionPoints = 3;

    /// <summary>
    /// 第一版玩家回合基础抽牌数。
    /// </summary>
    public const int OpeningHandSize = 5;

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
            new[] { CreateHeatRockWorm() },
            heat: 0,
            CombatPhase.PlayerTurn,
            CombatOutcome.InProgress,
            turnNumber: 1
        );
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

    // 第一版普通敌人占位：固定攻击意图，便于先验证出牌、护盾和敌人伤害流程。
    private static EnemyCombatState CreateHeatRockWorm()
    {
        return new EnemyCombatState(
            "heat_rock_worm",
            "enemy.heat_rock_worm.name",
            MaxHealth: 24,
            Health: 24,
            Block: 0,
            FreezeStacks: 0,
            new EnemyIntent("attack", Damage: 6)
        );
    }
}
