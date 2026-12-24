using System;
using System.Collections.Generic;

public static class ActionQuery
{
    public static List<IPlayerAction> GetAvailableAction(Card card, Player player, GameState state)
    {
        if (!state.CanQueryAction)
            return null;
        // 奪われたカードとフェルト魔法を考えない
        if (player != state.CurOperator || card.Owner != player)
            return null;

        var list = new List<IPlayerAction>();
        var avalSet = GetAction(card.CardType);
        foreach (ActionType actionType in avalSet)
        {
            if (TryGetAction(actionType, out var action, card, player, state))
            {
                list.Add(action);
            }
        }
        return list;
    }

    public static bool TryGetAction(ActionType actionType, out IPlayerAction outAction, Card card, Player player, GameState state)
    {
        var action = _actionMap[actionType](state, card);
        bool rulePass = action.CheckRule(card, player, state);
        bool effectPass = true;
        
        if (card.HasEffect && actionType == ActionType.Activate)
        {
            effectPass = card.Effect.CheckCanActivate(state, card);
        }

        bool pass = rulePass && effectPass;
        outAction = pass ? action : null;

        return pass;
    }

    static readonly Dictionary<ActionType, Func<GameState, Card, IPlayerAction>> _actionMap = new() {
        { ActionType.NormalSummon, (state, card) => new Action_NormalSummon(state, card)},
        { ActionType.Attack, (state, card) => new Action_Attack(state, card)},
        { ActionType.Activate, (state, card) => new Action_Activate(state, card)},
        { ActionType.Set, (state, card) => new Action_Set(state, card)},
    };

    static List<ActionType> GetAction(CardType cardType)
    {
        return cardType switch
        {
            CardType.Monster => _defaultMonsterAction,
            CardType.Spell => _defaultSpellTrapAction,
            CardType.Trap => _defaultSpellTrapAction,
            _ => new(),
        };
    }

    static readonly List<ActionType> _defaultMonsterAction = new() {
        ActionType.NormalSummon,
        ActionType.Activate,
        ActionType.Attack,
        ActionType.Set,
    };
    static readonly List<ActionType> _defaultSpellTrapAction = new() {
        ActionType.Activate,
        ActionType.Set,
    };

}