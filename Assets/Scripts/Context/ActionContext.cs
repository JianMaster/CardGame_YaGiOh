using System.Collections.Generic;

public class ActionContext
{
    public GameState state;
    public bool nextPhase = false;
    public Player player;
    public Player opponent;
    public Card selectedCard = null;
    public Zone? toZone;
    public Card targetCard = null;

    // バトルに関するcontext
    public bool isDirectAttack;

    public ActionContext(GameState state)
    {
        this.state = state;
        player = state.CurOperator;
        opponent = state.CurOpponent;
    }

    public void Reset()
    {
        selectedCard = null;
        toZone = null;
        targetCard = null;
        isDirectAttack = false;
    }
}