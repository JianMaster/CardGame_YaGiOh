public class ConditionAction_Count : IConditionAction
{
    IValue _value;
    IPlayerSelector _selector;
    ZoneType[] _types;
    public ConditionAction_Count(IPlayerSelector selector, IValue value, params ZoneType[] types)
    {
        _value = value;
        _selector = selector;
        _types = types;
    }
    public bool Check(GameState state, Card src)
    {
        var value = _value.GetCheckValue(state);
        var player = _selector.CheckSelect(state);

        // 发动卡自身不计入（从手牌发动时它还在手牌里）
        return player.GetCardsWithout(src, _types).Count >= value;
    }
}