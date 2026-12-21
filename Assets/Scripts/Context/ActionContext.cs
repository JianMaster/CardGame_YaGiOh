using System.Collections.Generic;

public class ActionContext
{
    public GameState state;
    public Player player;
    public Player opponent;
    public Card selectedCard = null;

    public ActionContext(GameState state)
    {
        this.state = state;
        player = state.CurOperator;
        opponent = state.CurOpponent;
    }
}