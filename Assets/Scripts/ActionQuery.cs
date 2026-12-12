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

    List<ActionType> GetAction(CardBase card) {
        return card.CardType switch {
            CardType.Monster => _defaultMonsterAction,
            CardType.Spell => _defaultSpellAction,
            CardType.Trap => _defaultTrapAction,
            _ => new(),
        };
    }

    public List<IPlayerAction> GetAvailableAction(CardBase card, Player player, GameState state) {
        var avalSet = GetAction(card);
        List<IPlayerAction> list = new();
        foreach (var actionType in avalSet) {
            IPlayerAction action = _actionMap[actionType];
            bool rulePass = action.CheckRule(player, state);
            bool cardPass = card.CheckRule(actionType, state);
            bool effectPass = true;
            if (card.HasEffect) {
                // effectPass = card.Effect.CheckCanActive(actionType, context);
            }
            if (rulePass && cardPass && effectPass) {
                list.Add(action);
            }
        }
        return list;
    }

    List<ActionType> _defaultMonsterAction = new() {
        ActionType.NormalSummon,
        ActionType.Attack,
        ActionType.Activate,
        // ActionType.SpecialSummon,
        // ActionType.ChangePosition,
        // ActionType.MonsterSet,
    };
    List<ActionType> _defaultSpellAction = new() {
        ActionType.Activate,
        // ActionType.SpellTrapSet,
    };
    List<ActionType> _defaultTrapAction = new() {
        ActionType.Activate,
        // ActionType.SpellTrapSet,
    };
}