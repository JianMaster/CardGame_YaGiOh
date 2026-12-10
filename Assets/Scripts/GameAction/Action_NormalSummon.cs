using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction {
    public ActionType Type { get; } = ActionType.NormalSummon;

    public bool CanUse(CardBase card, Player player, GameState state) {
        Phase phase = state.CurPhase;
        if (card.Zone.type == ZoneType.Hand &&
            phase == Phase.Main1 &&
            player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT) {
            return true;
        }

        return false;
    }

    public ActionStep GetNextStep(ActionContext ctx) {
        return ActionStep.Zone;
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx) {
        return new List<CardBase>();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx) {
        return ctx.player.GetAvailableZone(ZoneType.Monster);
    }

    public void Execute(ActionContext ctx, DuelAction duelAction) {
        var card = ctx.selectedCard as Card_Monster;
        var player = ctx.player;
        var toZone = ctx.toZone;
        if(!toZone.HasValue) {
            Debug.LogError("No zone selected for normal summon.");
            return;
        }
        player.OnNormalSummon();
        card.OnNormalSummon();
        player.MoveCard(card, toZone.Value.type, toZone.Value.slot);
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.NormalSummon), player.ID, card.Name, toZone.Value.slot));
    }

}
