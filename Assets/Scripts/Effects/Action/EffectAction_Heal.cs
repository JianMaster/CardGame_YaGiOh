public class EffectAction_Heal : IEffectAction
{
    IPlayerSelector _selector;
    IValue _value;

    public EffectAction_Heal(IPlayerSelector selector, IValue value,
    bool hasCondition = false, IConditionAction[] conditions = null,
    bool hasCost = false, ICostAction cost = null)
    {
        _selector = selector;
        _value = value;
        HasCondition = hasCondition;
        Conditions = conditions;
        Cost = cost;
        HasCost = hasCost;
    }

    public bool IsTarget { get; protected set; } = false;
    public ICardSelector CardSelector { get; protected set; }
    public bool HasCost { get; protected set; }
    public bool HasCondition { get; protected set; }
    public IConditionAction[] Conditions { get; protected set; }
    public ICostAction Cost { get; protected set; }

    public void Excute(EffectContext ctx)
    {
        DuelAction.Heal(ctx.activater, _selector.Select(ctx), _value.GetValue(ctx), ctx.srcCard);
    }
}