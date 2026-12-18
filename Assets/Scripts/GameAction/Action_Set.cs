using System.Collections.Generic;

public class Action_Set : IPlayerAction
{
    public ActionType Type => ActionType.Set;

    public bool CheckRule(Card card, Player player, GameState state)
    {
        return state.CurPhase == Phase.Main1 &&
        card.Zone.type == ZoneType.Hand &&
        (card.CardType != CardType.Monster || player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT) &&
        player.GetAvailableZoneCount(card.FieldZone) > 0;
    }

    public void Execute(ActionContext ctx, DuelAction duelAction)
    {
        var card = ctx.selectedCard;
        var p = ctx.player;
        var to = ctx.toZone.Value;

        if (card.IsType(CardType.Monster))
        {
            p.OnNormalSummon();
        }
        duelAction.Set(card, to);

    }

    public ActionStep GetNextStep(ActionContext ctx)
    {
        return ActionStep.Zone;
    }

    public IReadOnlyList<Card> GetTargetOptions(ActionContext ctx)
    {
        throw new System.NotImplementedException();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx)
    {
        return ctx.player.GetAvailableZone(ctx.selectedCard.FieldZone);
    }
}