using System.Collections.Generic;
using System.Threading.Tasks;

public class Action_Set : IPlayerAction
{
    public ActionType Type => ActionType.Set;
    public bool NeedSelect => true;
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
        return state.CurPhase == Phase.Main1 &&
        card.Zone.type == ZoneType.Hand &&
        (card.CardType != CardType.Monster || player.NormalSummonCount < GameDefines.SUMMON_NORMAL_COUNT) &&
        player.GetAvailableZoneCount(card.FieldZone) > 0;
    }

    public void Execute()
    {
        if (_card.IsType(CardType.Monster))
        {
            _curPlayer.OnNormalSummon();
        }
        DuelAction.Set(_card, _toZone);
    }

    public async Task SelectTarget()
    {
        var targets = _curPlayer.GetAvailableZone(ZoneType.Monster);
        _toZone = await DuelAction.SelectTarget(targets, true);
    }
}