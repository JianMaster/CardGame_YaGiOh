public class PlayerSelector_Self : IPlayerSelector
{
    public Player Select(EffectContext ctx)
    {
        return ctx.activater;
    }

    public Player CheckSelect(GameState state)
    {
        return state.CurOperator;
    }
}