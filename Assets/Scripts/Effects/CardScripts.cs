using System.Collections.Generic;

public static class CardScripts
{
    static Dictionary<string, Effect> _cardEffects;
    static CardScripts()
    {
        _cardEffects = new Dictionary<string, Effect>()
        {
            // 火球
            ["003"] = new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Damage(new Selector_Opponent(), new Value_Const(500))
                }
            },
            // 治疗
            ["004"] = new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Heal(new Selector_Self(), new Value_Const(500))
                }
            },
            // 强欲之壶
            ["005"] = new Effect()
            {
                SpellSpeed = 1,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Draw(new Selector_Self(), new Value_Const(2))
                }
            }
        };
    }
    public static Effect GetEffect(string cardId)
    {
        if (_cardEffects.TryGetValue(cardId, out var effect))
        {
            return effect;
        }
        return null;
    }
}