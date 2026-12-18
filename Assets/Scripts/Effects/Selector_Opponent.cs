public class Selector_Opponent : IPlayerSelector
{
    public Player Select(EffectContext ctx)
    {
        return ctx.opponent;
    }
}