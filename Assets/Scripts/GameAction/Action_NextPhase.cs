using System.Threading.Tasks;

public class Action_NextPhase : IPlayerAction
{
    GameState _state;
    public ActionType Type => ActionType.NextPhase;
    public bool NeedSelect => false;
    public Action_NextPhase(GameState state)
    {
        _state = state;
    }

    public bool CheckRule(Card card, Player player, GameState state)
    {
        return false;
    }

    public Task Execute()
    {
        _state.NextPhase();
        if (_state.CurPhase == Phase.Draw && _state.Turn != 1)
        {
            DuelAction.Draw(_state.TurnOwner, GameDefines.DRAW_CARD_COUNT);
        }
        return Task.CompletedTask;
    }

    public async Task SelectTarget()
    {
        await Task.CompletedTask;
    }
}