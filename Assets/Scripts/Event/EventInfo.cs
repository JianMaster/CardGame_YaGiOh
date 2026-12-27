public class DamageEvent
{
    public DamageType type;
    public Player source;
    public Player target;
    public Card sourceCard;
    public int damage;
}
public class ChangeOperatorEvent
{
    public Player player;
}

public class MoveCardEvent
{
    public Player player;
    public Card card;
    public Zone from;
    public Zone to;
}