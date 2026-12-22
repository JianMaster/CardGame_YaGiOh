using System.Threading.Tasks;

public class CostAction_Card : ICostAction
{
    ZoneType _from;
    ZoneType _to;
    IPlayerSelector _selector;
    IValue _value;
    public CostAction_Card(ZoneType from, ZoneType to, IPlayerSelector selector, IValue value)
    {
        _from = from;
        _to = to;
        _selector = selector;
        _value = value;
    }
    public async Task PayCost(EffectContext ctx)
    {
        var player = _selector.Select(ctx);
        var cards = player.GetCardsWithout(ctx.srcCard, _from);
        var targetCard = await DuelAction.Select(cards, false); // 今は一枚しか選べない
        DuelAction.MoveCard(player, targetCard, _to);
    }
}