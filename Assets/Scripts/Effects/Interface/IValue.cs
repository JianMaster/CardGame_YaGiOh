public interface IValue
{
    int GetValue(EffectContext ctx);
    int GetCheckValue(GameState state);
}