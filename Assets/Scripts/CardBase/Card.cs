using System;
using System.Collections.Generic;

public class Card
{
    CardData _data;
    Effect _effect;
    Card_Monster _monster;

    public Player Owner { get; protected set; }
    public Zone Zone { get; protected set; }
    public ZoneType FieldZone => CardType == CardType.Monster ? ZoneType.Monster : ZoneType.SpellTrap;
    public bool OnField => Zone.type == FieldZone;

    public CardFace Face { get; protected set; } = CardFace.FaceDown;
    public bool IsFront => Face == CardFace.FaceUp;
    public bool IsSetTurn { get; protected set; } = false;

    public string ID { get; protected set; }
    public string Name { get; protected set; }
    public CardType CardType { get; protected set; }
    public CardData Data => _data;
    public Effect Effect => _effect;
    public Card_Monster Monster => _monster;
    public bool IsMonster => _monster != null;
    public bool HasEffect => _effect != null;
    public int EffectSpeed => Effect.SpellSpeed;

    public Card(CardData data, Player belong)
    {
        _data = data;
        Owner = belong;
        ID = data.id;
        Name = data.cardName;
        CardType = data.cardType;
        if (CardType == CardType.Monster)
        {
            _monster = new Card_Monster(this);
        }
    }

    internal void InitEffect(Effect effect)
    {
        _effect = effect;
    }

    public bool IsType(CardType cardType)
    {
        return CardType == cardType;
    }

    internal void ChangeZone(int id, ZoneType type, int slot)
    {
        Zone = new Zone()
        {
            id = id,
            type = type,
            slot = slot
        };
    }

    internal void ChangeFace(CardFace face)
    {
        Face = face;
        if (face == CardFace.FaceDown)
        {
            IsSetTurn = true;
        }
    }

    internal void ChangePosition(MonterPosition position)
    {
        _monster?.ChangePosition(position);
    }
    internal void TurnStart()
    {
        IsSetTurn = false;
        _monster?.TurnStart();
        _effect?.TurnStart();
    }
    public string ShowInfo()
    {
        return Name;
    }

}
