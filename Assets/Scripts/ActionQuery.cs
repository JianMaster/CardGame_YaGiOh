using System;
using System.Collections.Generic;

public class ActionQuery {
    Dictionary<ActionType, IPlayerAction> _actionMap;
    public ActionQuery() {
        _actionMap = new() {
            { ActionType.NormalSummon, new Action_NormalSummon() },
            { ActionType.Attack, new Action_Attack() },
            { ActionType.Activate, new Action_Activate() },
        };
    }

    public List<IPlayerAction> GetAvailableAction(CardBase card, Player player, GameState state) {
        if (player != state.CurOperator || card.Owner != player) { // 奪われたカードとフェルト魔法を考えない
            return new();
        }
        var avalSet = Enum.GetValues(typeof(ActionType));
        List<IPlayerAction> list = new();
        foreach (ActionType actionType in avalSet) {
            IPlayerAction action = _actionMap[actionType];
            bool rulePass = action.CheckRule(card, player, state);
            bool cardPass = card.CheckRule(actionType, state);
            bool effectPass = true;
            if (card.HasEffect) {
                effectPass = card.Effect.CheckRule(actionType, state);
            }
            if (rulePass && cardPass && effectPass) {
                list.Add(action);
            }
        }
        return list;
    }
}