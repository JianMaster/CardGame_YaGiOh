using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction
{
    public ActionType Type { get; } = ActionType.NormalSummon;

    public bool CheckRule(Card card, Player player, GameState state)
    {
        if (card.IsType(CardType.Monster))
        {
            return false;
        }

        return card.Zone.type == ZoneType.Hand &&
        state.CurPhase == Phase.Main1 &&
        player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT &&
        player.GetAvailableZoneCount(card.FieldZone) > 0;

    }

    public ActionStep GetNextStep(ActionContext ctx)
    {
        return ActionStep.Zone;
    }

    public IReadOnlyList<Card> GetTargetOptions(ActionContext ctx)
    {
        return new List<Card>();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx)
    {
        return ctx.player.GetAvailableZone(ctx.selectedCard.FieldZone);
    }

    public void Execute(ActionContext ctx, DuelAction duelAction)
    {
        var card = ctx.selectedCard;
        var player = ctx.player;
        var toZone = ctx.toZone;
        if (!toZone.HasValue)
        {
            Debug.LogError("No zone selected for normal summon.");
            return;
        }
        player.OnNormalSummon();
        duelAction.NormalSummon(card, toZone.Value);
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.NormalSummon), player.ID, card.Name, toZone.Value.slot));
    }

}
