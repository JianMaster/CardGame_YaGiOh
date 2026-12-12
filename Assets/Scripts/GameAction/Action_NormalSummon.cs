using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction {
    public ActionType Type { get; } = ActionType.NormalSummon;

    public bool CheckRule(Player player, GameState state) {
        if (state.CurPhase == Phase.Main1 &&
            player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT &&
            player.GetAvailableZone(ZoneType.Monster).Count > 0) {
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
