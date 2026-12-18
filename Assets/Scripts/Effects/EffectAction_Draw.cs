public class EffectAction_Draw : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;
    public EffectAction_Draw(IPlayerSelector selector, IValue value)
    {
        _selector = selector;
        _value = value;
    }
    public void Excute(EffectContext ctx)
    {
        ctx.duelAction.Draw(_selector.Select(ctx), _value.GetValue(ctx));
    }
}