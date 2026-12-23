using System;
using System.Collections.Generic;
using System.Linq;

public class EffectAction_Destroy : IEffectAction
{
    public EffectAction_Destroy(ICardSelector cardSelector, bool isTarget,
    IConditionAction[] conditions = null, ICostAction cost = null) : base(conditions, cost)
    {
        CardSelector = cardSelector;
        IsTarget = isTarget;
    }

    public override void Excute(EffectContext ctx)
    {
        DuelAction.Destroy(ctx.targetCards.ToArray());
    }
}