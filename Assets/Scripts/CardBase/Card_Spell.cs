using System;
using System.Collections.Generic;

public class Card_Spell : CardBase {
    public Card_Spell(CardData data, Player player) : base(data, player) {
        TurnStart();
    }

    public override void TurnStart() {
        SetTurn = false;
    }
}