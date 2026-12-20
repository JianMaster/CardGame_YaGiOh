using System;
using System.Collections.Generic;

public class ActionQuery
{
    Dictionary<ActionType, Func<IPlayerAction>> _actionMap;
    public ActionQuery()
    {
        _actionMap = new() {
            { ActionType.NormalSummon,()  => new Action_NormalSummon() },
            { ActionType.Attack, ()=>new Action_Attack() },
            { ActionType.Activate, ()=>new Action_Activate() },
            { ActionType.Set, ()=>new Action_Set() },
        };
    }

    public List<ActionType> GetAvailableAction(Card card, Player player, GameState state)
    {
        List<ActionType> list = new();
        if (player != state.CurOperator || card.Owner != player)
        { // 奪われたカードとフェルト魔法を考えない
            return list;
        }
        var avalSet = Enum.GetValues(typeof(ActionType));
        foreach (ActionType actionType in avalSet)
        {
            ActionType action = _actionMap[actionType];
            bool rulePass = action.CheckRule(card, player, state);
            bool effectPass = true;
            if (card.HasEffect)
            {
                effectPass = card.Effect.CheckRule(actionType, state);
            }
            if (rulePass && effectPass)
            {
                list.Add(action);
            }
        }
        return list;
    }
}