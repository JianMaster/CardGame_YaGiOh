using System;
using System.Collections.Generic;

public class Card_Trap : CardBase {
    public Card_Trap(CardData data, Player belong) : base(data, belong) {
        TurnStart();
    }

    public override void TurnStart() {
        SetTurn = false;
    }

    public override bool CheckRule(ActionType actionType, GameState state) {
        return actionType switch {
            ActionType.Activate => CanActivate(state),
            _ => false,
        };
    }

    bool CanActivate(GameState state) {
        return !SetAndDown && Zone.type == ZoneType.SpellTrap;
    }
}