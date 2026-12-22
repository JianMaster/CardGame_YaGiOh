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
            // 陷阱破坏
            ["006"] = () => new Effect()
            {
                SpellSpeed = 2,
                Actions = new List<IEffectAction>() {
                    new EffectAction_Destroy(
                        cardSelector:new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1),ZoneType.Monster,ZoneType.SpellTrap),
                        isTarget:true,
                        hasCondition:true,
                        conditions:new[]
                        {
                            new ConditionAction_Count(new PlayerSelector_Self(), new Value_Const(1),ZoneType.Hand),
                            new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1),ZoneType.Monster,ZoneType.SpellTrap),
                        },
                        hasCost:true,
                        cost:new CostAction_Card(ZoneType.Hand, ZoneType.GY, new PlayerSelector_Self(), new Value_Const(1))),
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