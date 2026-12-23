public abstract class IEffectAction
{
    public bool IsActivated { get; protected set; } = false;
    public void SetActivated(bool activated) => IsActivated = activated;
    public bool IsTarget { get; protected set; } = false;
    public ICardSelector CardSelector { get; protected set; }
    public IConditionAction[] Conditions { get; protected set; }
    public ICostAction Cost { get; protected set; }
    abstract public void Excute(EffectContext ctx);

    public IEffectAction(IConditionAction[] conditions = null, ICostAction cost = null)
    {
        Conditions = conditions;
        Cost = cost;
    }
}