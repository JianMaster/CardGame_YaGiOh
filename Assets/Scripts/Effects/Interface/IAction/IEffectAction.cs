public interface IEffectAction
{
    bool IsTarget { get;}
    bool HasCost { get; }
    bool HasCondition { get; }
    ICardSelector CardSelector { get; }
    IConditionAction[] Conditions { get; }
    ICostAction Cost { get; }
    void Excute(EffectContext ctx);
}