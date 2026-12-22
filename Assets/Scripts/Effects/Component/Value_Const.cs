public class Value_Const : IValue
{
    int _value;
    public Value_Const(int value)
    {
        _value = value;
    }
    public int GetValue(EffectContext ctx)
    {
        return _value;
    }

    public int GetCheckValue(GameState state)
    {
        return _value;
    }
}