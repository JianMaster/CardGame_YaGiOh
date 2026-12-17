using System;
using System.Collections.Generic;

public abstract class CardBase
{
    protected CardData _data;
    protected Effect _effect;

    public Player Owner { get; protected set; }
    public Zone Zone { get; protected set; }
    public ZoneType FieldZone => CardType == CardType.Monster ? ZoneType.Monster : ZoneType.SpellTrap;
    public bool OnField => Zone.type == FieldZone;

    public CardFace Face { get; protected set; }
    public bool SetTurn { get; protected set; }
    public bool SetAndDown => SetTurn && Face == CardFace.FaceDown;

    public string ID { get; protected set; }
    public string Name { get; protected set; }
    public CardType CardType { get; protected set; }
    public CardData Data => _data;
    public Effect Effect => _effect;
    public bool HasEffect => _effect != null;
    public int EffectSpeed => Effect.SpellSpeed;
    public bool NeedSet => CardType == CardType.Trap;
    public bool EffectNeedZone => CardType != CardType.Monster;

    public CardBase(CardData data, Player belong)
    {
        _data = data;
        Owner = belong;
        ID = data.id;
        Name = data.cardName;
        CardType = data.cardType;
    }

    public void InitEffect(Effect effect)
    {
        _effect = effect;
    }

    public void ChangeZone(ZoneType type, int slot)
    {
        Zone = new Zone()
        {
            type = type,
            slot = slot
        };
    }

    public void ChangeFace(CardFace face)
    {
        Face = face;
        if (face == CardFace.FaceDown)
        {
            SetTurn = true;
        }
    }
    public abstract void TurnStart();
    public virtual string ShowInfo()
    {
        return Name;
    }

}
