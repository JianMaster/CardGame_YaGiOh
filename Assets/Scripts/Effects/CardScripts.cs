using System;
using System.Collections.Generic;

public static class CardScripts
{
    static Dictionary<string, Func<Effect>> _cardEffects;
    static CardScripts()
    {
        _cardEffects = new Dictionary<string, Func<Effect>>()
        {
            // 火球
            ["003"] = () => new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(500))
                }
            },
            // 治疗
            ["004"] = () => new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(500))
                }
            },
            // 强欲之壶
            ["005"] = () => new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Draw(new PlayerSelector_Self(), new Value_Const(2))
                }
            },
            ["006"] = () => new Effect()
            {
                SpellSpeed = 2,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Draw(new PlayerSelector_Opponent(), new Value_Const(2))
                }
            },
        };
    }
    public static Effect GetEffect(string cardId)
    {
        if (_cardEffects.TryGetValue(cardId, out var create))
        {
            return create.Invoke();
        }
        return null;
    }
}