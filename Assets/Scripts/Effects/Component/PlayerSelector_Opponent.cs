public class PlayerSelector_Opponent : IPlayerSelector
{
    public Player Select(EffectContext ctx)
    {
        return ctx.opponent;
    }

    public Player CheckSelect(GameState state)
    {
        return state.CurOpponent;
    }
}