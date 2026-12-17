using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction {
    public ActionType Type { get; } = ActionType.NormalSummon;

    public bool CheckRule(CardBase card, Player player, GameState state) {
        if (card is not Card_Monster) {
            return false;
        }
        Card_Monster monster = card as Card_Monster;
        return monster.Zone.type == ZoneType.Hand &&
        state.CurPhase == Phase.Main1 &&
        player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT &&
        player.GetAvailableZoneCount(card.FieldZone) > 0;

    }

    public ActionStep GetNextStep(ActionContext ctx) {
        return ActionStep.Zone;
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx) {
        return new List<CardBase>();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx) {
        return ctx.player.GetAvailableZone(ctx.selectedCard.FieldZone);
    }

    public void Execute(ActionContext ctx, DuelAction duelAction) {
        var card = ctx.selectedCard as Card_Monster;
        var player = ctx.player;
        var toZone = ctx.toZone;
        if (!toZone.HasValue) {
            Debug.LogError("No zone selected for normal summon.");
            return;
        }
        player.OnSummon();
        card.OnNormalSummon();
        player.MoveCard(card, toZone.Value.type, toZone.Value.slot);
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.NormalSummon), player.ID, card.Name, toZone.Value.slot));
    }

}
