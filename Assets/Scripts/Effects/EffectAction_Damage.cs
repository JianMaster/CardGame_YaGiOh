public class EffectAction_Damage : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;
    public EffectAction_Damage(IPlayerSelector selector, IValue value)
    {
        _selector = selector;
        _value = value;
    }
    public void Excute(EffectContext ctx)
    {
        ctx.duelAction.Damage(ctx.activater, _selector.Select(ctx), _value.GetValue(ctx), DamageType.Effect, ctx.srcCard);
    }
}