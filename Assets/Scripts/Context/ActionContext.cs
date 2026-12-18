using System.Collections.Generic;

public class ActionContext
{
    public bool nextPhase = false;
    public Player player;
    public Player opponent;
    public CardBase selectedCard = null;
    public Zone? toZone;
    public CardBase targetCard = null;

    // バトルに関するcontext
    public bool isDirectAttack;

    public ActionContext(Player player, Player opponent)
    {
        this.player = player;
        this.opponent = opponent;
    }

    public void Reset()
    {
        selectedCard = null;
        toZone = null;
        targetCard = null;
        isDirectAttack = false;
    }
}