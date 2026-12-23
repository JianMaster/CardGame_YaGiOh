public class EffectAction_Draw : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;
    public EffectAction_Draw(IPlayerSelector selector, IValue value,
    IConditionAction[] conditions = null, ICostAction cost = null) : base(conditions, cost)
    {
        _selector = selector;
        _value = value;
    }

    public override void Excute(EffectContext ctx)
    {
        DuelAction.Draw(_selector.Select(ctx), _value.GetValue(ctx));
    }
}