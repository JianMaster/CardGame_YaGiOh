using System.Collections.Generic;

public class Action_Set : IPlayerAction
{
    public ActionType Type => ActionType.Set;

    public bool CheckRule(CardBase card, Player player, GameState state)
    {
        return state.CurPhase == Phase.Main1 && card.Zone.type == ZoneType.Hand;
    }

    public void Execute(ActionContext ctx, DuelAction duelAction)
    {
        var card = ctx.selectedCard;
        var p = ctx.player;
        var to = ctx.toZone.Value;
        p.MoveCard(card, to.type, to.slot);
        duelAction.Set(card);
        if (card is Card_Monster monster) {
            monster.ChangePosition(MonterPosition.Defense);
        }
        
    }

    public ActionStep GetNextStep(ActionContext ctx)
    {
        return ActionStep.Zone;
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx)
    {
        throw new System.NotImplementedException();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx)
    {
        if (ctx.selectedCard.CardType == CardType.Monster)
        {
            return ctx.player.GetAvailableZone(ZoneType.Monster);
        }
        else
        {
            return ctx.player.GetAvailableZone(ZoneType.SpellTrap);
        }
    }
}