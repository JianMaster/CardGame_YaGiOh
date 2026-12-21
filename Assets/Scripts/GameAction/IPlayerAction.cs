using System.Threading.Tasks;

public interface IPlayerAction
{
    void Init(ActionContext ctx);
    ActionType Type { get; }
    bool NeedSelect { get; }
    bool CheckRule(Card card, Player player, GameState state);
    Task SelectTarget();
    void Execute();
}
