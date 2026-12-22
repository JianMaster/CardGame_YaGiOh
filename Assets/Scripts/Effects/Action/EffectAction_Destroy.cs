using System;
using System.Collections.Generic;
using System.Linq;

public class EffectAction_Destroy : IEffectAction
{
    public EffectAction_Destroy(ICardSelector cardSelector, bool isTarget,
    bool hasCondition = false, IConditionAction[] conditions = null,
    bool hasCost = false, ICostAction cost = null)
    {
        CardSelector = cardSelector;
        IsTarget = isTarget;
        HasCondition = hasCondition;
        Conditions = conditions;
        Cost = cost;
        HasCost = hasCost;
    }


    public bool IsTarget { get; protected set; }
    public ICardSelector CardSelector { get; protected set; }
    public bool HasCondition { get; protected set; }
    public IConditionAction[] Conditions { get; protected set; }
    public bool HasCost { get; protected set; }
    public ICostAction Cost { get; protected set; }

    public void Excute(EffectContext ctx)
    {
        DuelAction.Destroy(ctx.targetCards.ToArray());
    }
}