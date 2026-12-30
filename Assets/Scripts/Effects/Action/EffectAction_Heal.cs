public class EffectAction_Heal : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;

    public EffectAction_Heal(IPlayerSelector selector, IValue value)
    {
        _selector = selector;
        _value = value;
    }

    public void Excute(EffectContext ctx)
    {
        DuelAction.Heal(ctx.activator, _selector.Select(ctx), _value.GetValue(ctx), ctx.srcCard);
    }
}
