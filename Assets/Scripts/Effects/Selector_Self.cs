public class Selector_Self : IPlayerSelector
{
    public Player Select(EffectContext ctx)
    {
        return ctx.activater;
    }
}