using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerFieldView : MonoBehaviour
{
    [SerializeField] SlotView[] _monsterSlots;
    [SerializeField] SlotView[] _spellTrapSlots;
    [SerializeField] Transform _hand;
    [SerializeField] Transform _deck;
    [SerializeField] Transform _GY;
    [SerializeField] TextMesh _deckCount;
    [SerializeField] TextMesh _GYCount;

    Player _player;
    Dictionary<Card, CardView> _cardDic = new();
    public IReadOnlyList<SlotView> MonsterSlots => _monsterSlots;
    public IReadOnlyList<SlotView> SpellTrapSlots => _spellTrapSlots;
    public Transform Hand => _hand;
    public Transform Deck => _deck;
    public Transform GY => _GY;

    public event Action<Zone> SlotClicked;

    public void Init(Player player)
    {
        _player = player;
        InitSlots(_monsterSlots, ZoneType.Monster);
        InitSlots(_spellTrapSlots, ZoneType.SpellTrap);
    }

    public void AddCard(Card card, CardView cardView)
    {
        _cardDic.Add(card, cardView);
        cardView.PlaceCard(Deck.position);
    }

    public void Refresh()
    {
        _deckCount.text = _player.GetZone(ZoneType.Deck).Count.ToString();
        _GYCount.text = _player.GetZone(ZoneType.GY).Count.ToString();
        HandSort();
    }

    void InitSlots(SlotView[] slots, ZoneType type)
    {
        for (int i = 0; i < slots.Length; ++i)
        {
            slots[i].Init(new Zone() { id = _player.ID, type = type, slot = i });
            slots[i].Clicked += (zone) => SlotClicked?.Invoke(zone);
        }
    }

    IReadOnlyList<CardView> GetHand()
    {
        return _player.GetZone(ZoneType.Hand).Select(card => _cardDic[card]).ToList();
    }
    public void SetIsShowHand(bool isShow)
    {
        foreach (var view in GetHand())
        {
            view.ShowFront(isShow);
        }
    }

    void HandSort()
    {
        var handlist = GetHand();
        int count = handlist.Count;
        float offset = 1.2f;
        float start = offset * ((count - 1) / 2.0f);

        for (int i = 0; i < count; ++i)
        {
            var pos = handlist[i].transform.position;
            handlist[i].PlaceCard(new(i * offset - start, pos.y, pos.z));
        }
    }
}
