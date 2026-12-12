using System;
using System.Collections.Generic;

public class Card_Spell : CardBase {
    public Card_Spell(CardData data, Player player) : base(data, player) {
        TurnStart();
    }

    public override void Set() {
        Face = CardFace.FaceDown;
        SetTurn = true;
    }

    public override void Flip() {
        Face = CardFace.FaceUp;
    }


    public override void TurnStart() {
        SetTurn = false;
    }

    public override bool CheckRule(ActionType actionType, GameState state) {
        if (Owner != state.CurOperator) {
            return false;
        }

        return actionType switch {
            ActionType.Activate => CanActivate(state),
            _ => false,
        };
    }

    bool CanActivate(GameState state) {
        if (Zone.type == ZoneType.Hand) {
            return Owner.GetAvailableZone(ZoneType.SpellTrap).Count > 0;
        }
        
        return true;
    }
}