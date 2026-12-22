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
    public bool Check(GameState state)
    {
        var value = _value.GetCheckValue(state);
        var player = _selector.CheckSelect(state);

        return value >= player.GetCards(_types).Count;
    }
}