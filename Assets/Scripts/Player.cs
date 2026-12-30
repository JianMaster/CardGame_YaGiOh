using System;
using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public int ID { get; private set; }
    public int LifePoint { get; private set; } = GameDefines.LIFEPOINT;
    PlayerData _data;
    Dictionary<ZoneType, List<Card>> _zone;
    List<Card> _hand = new();
    List<Card> _deck = new();
    // List<Card> _extraDeck = new();
    List<Card> _GY = new();
    List<Card> _monsterZone = new() { null, null, null, null, null };
    List<Card> _spellTrapZone = new() { null, null, null, null, null };
    Dictionary<ZoneType, int> _zoneSlotDic;

    public int NormalSummonCount { get; private set; }

    public Player(int id, PlayerData data)
    {
        ID = id;
        _data = data;
        _zone = new() {
            {ZoneType.Deck, _deck},
            {ZoneType.Hand, _hand},
            {ZoneType.GY, _GY},
            {ZoneType.Monster, _monsterZone},
            {ZoneType.SpellTrap, _spellTrapZone},
        };
        _zoneSlotDic = new()
        {
            {ZoneType.Monster, _monsterZone.Count},
            {ZoneType.SpellTrap, _spellTrapZone.Count},
        };

        string[] cardIds = data.Deck.Split(' ');
        foreach (var cardId in cardIds)
        {
            Card card = CardFactory.CreateInstance(cardId, this);
            if (card != null)
            {
                _deck.Add(card);
                card.ChangeZone(ID, ZoneType.Deck, _deck.Count - 1);
            }
        }
    }

    internal void MoveCard(Card card, ZoneType to, int toSlot = -1)
    {
        ZoneType from = card.Zone.type;
        int fromId = card.Zone.slot;
        List<Card> fromZone = _zone[from];
        List<Card> toZone = _zone[to];
        bool fromField = from == ZoneType.Monster || from == ZoneType.SpellTrap;
        bool toField = to == ZoneType.Monster || to == ZoneType.SpellTrap;
        if (fromField)
        {
            fromZone[fromId] = null;
        }
        else
        {
            fromZone.RemoveAt(fromId);
        }

        if (toField && toSlot != -1)
        {
            toZone[toSlot] = card;
        }
        else
        {
            toZone.Add(card);
        }

        if (_zoneSlotDic.ContainsKey(from)) _zoneSlotDic[from]++;
        if (_zoneSlotDic.ContainsKey(to)) _zoneSlotDic[to]--;

        RecalcuteCardPos(to);
        RecalcuteCardPos(from);
    }

    void RecalcuteCardPos(ZoneType zoneType)
    {
        List<Card> zone = _zone[zoneType];
        for (int i = 0; i < zone.Count; ++i)
        {
            zone[i]?.ChangeZone(ID, zoneType, i);
        }
    }


    internal void TurnStart()
    {
        NormalSummonCount = 0;
        _hand.ForEach(card => card.TurnStart());
        _GY.ForEach(card => card.TurnStart());
        _monsterZone.ForEach(card => card?.TurnStart());
        _spellTrapZone.ForEach(card => card?.TurnStart());
    }

    internal void TurnEnd() { }

    internal void ChangeHp(int value)
    {
        LifePoint += value;
        Log($"生命变化：{value}, 生命值剩余{LifePoint}");
        if (LifePoint <= 0)
        {
            Log($"游戏结束");
        }
    }

    public void CheckHandLimit()
    {
        if (_hand.Count > GameDefines.MAX_HAND_COUNT)
        {
            Log($"当前手牌{_hand.Count}, 执行弃牌处理");
        }
    }

    public IReadOnlyList<Card> GetZone(ZoneType zoneType)
    {
        if (_zone.TryGetValue(zoneType, out var cards))
        {
            return cards;
        }
        return new List<Card>();
    }
    public IReadOnlyList<Card> GetCardsWithout(Card excludedCard, params ZoneType[] zoneTypes)
    {
        List<Card> cards = new();
        foreach (var zoneType in zoneTypes)
        {
            var list = GetZone(zoneType);
            foreach (var card in list)
            {
                if (card != null && card != excludedCard)
                {
                    cards.Add(card);
                }
            }
        }

        return cards;
    }

    public IReadOnlyList<Card> GetCards(params ZoneType[] zoneTypes)
    {
        var cards = GetCardsWithout(null, zoneTypes);
        return cards;
    }

    public int GetAvailableZoneCount(ZoneType zoneType)
    {
        if (_zoneSlotDic.TryGetValue(zoneType, out int count))
        {
            return count;
        }

        return 0;
    }
    public IReadOnlyList<Zone> GetAvailableZone(ZoneType zoneType)
    {
        List<Zone> zones = new();
        for (int i = 0; i < _zone[zoneType].Count; ++i)
        {
            if (_zone[zoneType][i] == null)
            {
                zones.Add(new()
                {
                    id = ID,
                    type = zoneType,
                    slot = i
                });
            }
        }

        Log($"当前可用区域：" + string.Join(" ", zones));
        return zones;
    }

    internal void OnNormalSummon()
    {
        NormalSummonCount++;
    }

    public IReadOnlyList<Card> GetAttackTarget()
    {
        List<Card> targets = new();
        for (int i = 0; i < _monsterZone.Count; ++i)
        {
            if (_monsterZone[i] != null)
            {
                targets.Add(_monsterZone[i]);
            }
        }

        if (targets.Count == 0)
        {
            // 没有攻击目标，则攻击玩家
            // CardBase player = new Card_Monster(new CardData(), this);
            // player.ChangeZone(ZoneType.Monster, GameDefines.PLAYER_ZONE);
            // targets.Add(player);
        }

        return targets;
    }

    public void Log(string txt)
    {
        Debug.Log($"Player{ID}:   " + txt);
    }

}
