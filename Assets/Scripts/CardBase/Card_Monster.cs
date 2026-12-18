using System;
using System.Collections.Generic;

public class Card_Monster
{
    Card _card;
    public Card Card => _card;
    public MonsterAttribute Attribute { get; protected set; }
    public MonsterType Type { get; protected set; }
    public MonterPosition Position { get; protected set; }
    public int Level { get; protected set; }
    public int Atk { get; protected set; }
    public int Def { get; protected set; }

    public int AttackCount { get; private set; }
    public int ChangePositionCount { get; private set; }

    public Card_Monster(Card card)
    {
        _card = card;
        CardData data = card.Data;
        Attribute = data.attribute;
        Type = data.type;
        Level = data.level;
        Atk = data.atk;
        Def = data.def;
        TurnStart();
    }

    public void ChangePosition(MonterPosition position)
    {
        ChangePositionCount++;
        Position = position;
    }

    public void BeforeAttack(bool isAttacker) { }

    public void AfterAttack(bool isAttacker)
    {
        if (isAttacker)
        {
            AttackCount++;
        }
    }

    public void TurnStart()
    {
        AttackCount = 0;
        ChangePositionCount = 0;
    }
}