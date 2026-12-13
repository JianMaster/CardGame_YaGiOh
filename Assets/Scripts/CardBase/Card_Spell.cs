using System;
using System.Collections.Generic;

public class Card_Spell : CardBase {
    public Card_Spell(CardData data, Player player) : base(data, player) {
        TurnStart();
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
            ActionType.Set => CanSet(state),
            _ => false,
        };
    }

    bool CanSet(GameState state)
    {
        return Owner.GetAvailableZone(ZoneType.SpellTrap).Count > 0;
    }

    bool CanActivate(GameState state) {
        if (Effect.SpellSpeed == 1) {
            if (state.CurPhase != Phase.Main1) {
                return false;
            }
            if (Zone.type == ZoneType.Hand) {
                return Owner.GetAvailableZone(ZoneType.SpellTrap).Count > 0;
            }

            return Face == CardFace.FaceDown && Zone.type == ZoneType.SpellTrap;
        }
        else {
            return Zone.type == ZoneType.SpellTrap && !SetAndDown;
        }
    }
}