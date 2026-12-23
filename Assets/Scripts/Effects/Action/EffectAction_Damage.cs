public class EffectAction_Damage : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;
    public EffectAction_Damage(IPlayerSelector selector, IValue value, 
    IConditionAction[] conditions = null, ICostAction cost = null) : base(conditions, cost)
    {
        _selector = selector;
        _value = value;
    }

    public override void Excute(EffectContext ctx)
    {
        DuelAction.Damage(ctx.activator, _selector.Select(ctx), _value.GetValue(ctx), DamageType.Effect, ctx.srcCard);
    }
}