using System;
using System.Collections.Generic;

public class Card_Trap : CardBase {
    public Card_Trap(CardData data, Player belong) : base(data, belong) {
        TurnStart();
    }

    public override void TurnStart() {
        SetTurn = false;
    }
}