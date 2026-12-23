public struct DamageEvent
{
    public DamageType type;
    public Player source;
    public Player target;
    public Card sourceCard;
    public int damage;
}
public struct ChangeOperatorEvent
{
    public Player player;
    public ChangeOperatorEvent(Player player)
    {
        this.player = player;
    }
}