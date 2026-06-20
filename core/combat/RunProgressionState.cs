#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EarthcoreEchoes.Core.Combat;

public static class RunProgressionRules
{
    public const int InitialGold = 0;
    public const int NormalCombatGoldReward = 30;
    public const int RewardCardChoiceCount = 3;
    public const int NormalCardPrice = 30;
    public const int UpgradePrice = 50;
    public const int RemovePrice = 40;
    public const int MinimumDeckSize = 5;
    public const int EchoUnlockRestraintEcho = 2;
}

public sealed record DeckCardInstance(
    string InstanceId,
    string CardId,
    bool IsUpgraded = false
);

public sealed record RewardCardCandidate(
    string CandidateId,
    string CardId
);

public sealed class CombatRewardState
{
    private readonly List<RewardCardCandidate> _candidates = new();
    private readonly ReadOnlyCollection<RewardCardCandidate> _candidatesView;

    public CombatRewardState()
    {
        _candidatesView = _candidates.AsReadOnly();
    }

    public bool IsAvailable { get; internal set; }

    public bool IsClaimed { get; internal set; }

    public int GoldAmount { get; internal set; }

    public IReadOnlyList<RewardCardCandidate> Candidates => _candidatesView;

    internal void SetCandidates(IEnumerable<RewardCardCandidate> candidates)
    {
        _candidates.Clear();
        _candidates.AddRange(candidates);
    }

    internal void Clear()
    {
        IsAvailable = false;
        IsClaimed = false;
        GoldAmount = 0;
        _candidates.Clear();
    }
}

public sealed record ShopCardItem(
    string ItemId,
    string CardId,
    int Price,
    bool IsPurchased = false
);

public sealed class ShopState
{
    private readonly List<ShopCardItem> _items = new();
    private readonly ReadOnlyCollection<ShopCardItem> _itemsView;

    public ShopState()
    {
        _itemsView = _items.AsReadOnly();
    }

    public bool IsActive { get; internal set; }

    public bool UpgradeUsed { get; internal set; }

    public bool RemoveUsed { get; internal set; }

    public IReadOnlyList<ShopCardItem> Items => _itemsView;

    internal void SetItems(IEnumerable<ShopCardItem> items)
    {
        _items.Clear();
        _items.AddRange(items);
    }

    internal void ReplaceItem(int index, ShopCardItem item)
    {
        _items[index] = item;
    }

    internal void Clear()
    {
        IsActive = false;
        UpgradeUsed = false;
        RemoveUsed = false;
        _items.Clear();
    }
}

public sealed class RunProgressionState
{
    private readonly List<DeckCardInstance> _deck;
    private readonly ReadOnlyCollection<DeckCardInstance> _deckView;
    private int _nextDeckInstanceNumber;

    public RunProgressionState(
        int gold,
        IReadOnlyList<DeckCardInstance> deck,
        int nextDeckInstanceNumber
    )
    {
        Gold = Math.Max(0, gold);
        _deck = deck.ToList();
        _deckView = _deck.AsReadOnly();
        _nextDeckInstanceNumber = Math.Max(nextDeckInstanceNumber, _deck.Count + 1);
        Reward = new CombatRewardState();
        Shop = new ShopState();
    }

    public int Gold { get; internal set; }

    public IReadOnlyList<DeckCardInstance> Deck => _deckView;

    public CombatRewardState Reward { get; }

    public ShopState Shop { get; }

    internal int NextDeckInstanceNumber => _nextDeckInstanceNumber;

    public static RunProgressionState CreateDefault()
    {
        var deck = new List<DeckCardInstance>();
        AddInitialCards(deck, CardIds.IceBlade, 4);
        AddInitialCards(deck, CardIds.IceShield, 3);
        AddInitialCards(deck, CardIds.IceBreath, 2);
        AddInitialCards(deck, CardIds.WaterFlow, 1);
        return new RunProgressionState(RunProgressionRules.InitialGold, deck, deck.Count + 1);
    }

    internal DeckCardInstance AddCard(string cardId)
    {
        _ = CardCatalog.Get(cardId);
        var card = new DeckCardInstance(CreateDeckInstanceId(cardId), cardId);
        _deck.Add(card);
        return card;
    }

    internal bool TryRemoveCard(string instanceId, out DeckCardInstance removedCard)
    {
        var index = _deck.FindIndex(card => card.InstanceId == instanceId);
        if (index < 0)
        {
            removedCard = null!;
            return false;
        }

        removedCard = _deck[index];
        _deck.RemoveAt(index);
        return true;
    }

    internal bool TryUpgradeCard(string instanceId, out DeckCardInstance upgradedCard)
    {
        var index = _deck.FindIndex(card => card.InstanceId == instanceId);
        if (index < 0)
        {
            upgradedCard = null!;
            return false;
        }

        upgradedCard = _deck[index] with { IsUpgraded = true };
        _deck[index] = upgradedCard;
        return true;
    }

    internal DeckCardInstance? FindDeckCard(string instanceId)
    {
        return _deck.FirstOrDefault(card => card.InstanceId == instanceId);
    }

    private string CreateDeckInstanceId(string cardId)
    {
        return $"deck_{cardId}_{_nextDeckInstanceNumber++}";
    }

    private static void AddInitialCards(List<DeckCardInstance> deck, string cardId, int count)
    {
        for (var index = 0; index < count; index++)
        {
            deck.Add(new DeckCardInstance($"deck_{cardId}_{index + 1}", cardId));
        }
    }
}
