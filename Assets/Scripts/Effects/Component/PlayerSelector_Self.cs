public class PlayerSelector_Self : IPlayerSelector
{
    public Player Select(EffectContext ctx)
    {
        return ctx.activator;
    }

    public Player CheckSelect(GameState state)
    {
        return state.CurOperator;
    }
}