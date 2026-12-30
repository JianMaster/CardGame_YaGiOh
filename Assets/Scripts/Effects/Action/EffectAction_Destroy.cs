using System.Linq;

public class EffectAction_Destroy : IEffectAction
{
    public void Excute(EffectContext ctx)
    {
        DuelAction.Destroy(ctx.targetCards.ToArray());
    }
}
