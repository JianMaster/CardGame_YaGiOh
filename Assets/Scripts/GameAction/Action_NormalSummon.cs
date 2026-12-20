using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction
{
    public ActionType Type { get; } = ActionType.NormalSummon;
    public bool NeedChoose => true;
    Player _curPlayer;
    Card _card;
    Zone _toZone;

    public void Init(ActionContext ctx)
    {
        _curPlayer = ctx.player;
        _card = ctx.selectedCard;
        _toZone = ctx.toZone.Value;
    }

    public bool CheckRule(Card card, Player player, GameState state)
    {
        if (!card.IsType(CardType.Monster))
        {
            return false;
        }

        return card.Zone.type == ZoneType.Hand &&
        state.CurPhase == Phase.Main1 &&
        player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT &&
        player.GetAvailableZoneCount(card.FieldZone) > 0;

    }

    public void Execute()
    {
        if (_toZone == null)
        {
            Debug.LogError("No zone selected for normal summon.");
            return;
        }
        _curPlayer.OnNormalSummon();
        DuelAction.NormalSummon(_card, _toZone);
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.NormalSummon), _curPlayer.ID, _card.Name, _toZone.slot));
    }

    public ZoneType GetTargetType()
    {
        return ZoneType.Monster;
    }
}
