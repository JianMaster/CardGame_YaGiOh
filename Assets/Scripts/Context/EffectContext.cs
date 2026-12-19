public class EffectContext
{
    public Player activater;
    public Player opponent;
    public Card srcCard;
    public Card targetCard;
    public Zone activeZone;

    public EffectContext(ActionContext ctx)
    {
        activater = ctx.player;
        opponent = ctx.opponent;
        srcCard = ctx.selectedCard;
        targetCard = ctx.targetCard;
        activeZone = ctx.toZone ?? srcCard.Zone;
    }
}