using System.Collections.Generic;

public class EffectContext
{
    public Player activater;
    public Player opponent;
    public Card srcCard;
    public IReadOnlyList<Card> targetCards;
    public Zone activeZone;
}