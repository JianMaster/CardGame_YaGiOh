using System.Collections.Generic;
using System.Threading.Tasks;

public class CardSelector_Zone : ICardSelector
{
    ZoneType[] _zoneTypes;
    IPlayerSelector _playerSelector;
    IValue _value; // 今は一枚しか選べない
    public CardSelector_Zone(IPlayerSelector playerSelector, IValue value, params ZoneType[] types)
    {
        _zoneTypes = types;
        _playerSelector = playerSelector;
        _value = value;
    }
    public async Task<IReadOnlyList<Card>> Select(EffectContext ctx)
    {
        var player = _playerSelector.Select(ctx);
        var cards = player.GetCards(_zoneTypes);
        var targetCard = await DuelAction.SelectTarget(cards, false);

        var list = new List<Card>();
        list.Add(targetCard);
        return list;
    }
}