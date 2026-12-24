using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Action_NormalSummon : IPlayerAction
{
    public ActionType Type { get; } = ActionType.NormalSummon;
    public bool NeedSelect => true;
    Player _curPlayer;
    Card _card;
    Zone _toZone;

    public Action_NormalSummon(GameState gameState, Card card)
    {
        _curPlayer = gameState.CurOperator;
        _card = card;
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

    public Task Execute()
    {
        _curPlayer.OnNormalSummon();
        DuelAction.NormalSummon(_card, _toZone);
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.NormalSummon), _curPlayer.ID, _card.Name, _toZone.slot));
        return Task.CompletedTask;
    }

    public async Task SelectTarget()
    {
        var targets = _curPlayer.GetAvailableZone(_card.FieldZone);
        _toZone = await DuelAction.Select(targets, true);
    }
}
