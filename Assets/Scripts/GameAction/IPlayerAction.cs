using System.Threading.Tasks;

public interface IPlayerAction
{
    ActionType Type { get; }
    bool NeedSelect { get; }
    bool CheckRule(Card card, Player player, GameState state);
    Task SelectTarget();
    Task Execute();
}
