using System;
using System.Collections.Generic;

// 卡牌效果表。卡牌数值在 Resources/Data/Card/{id}.asset
// 所有效果都是 1回合1次（Effect.IsActivated 在回合开始时重置）
public static class CardScripts
{
    static Dictionary<string, Func<Effect>> _cardEffects;
    static CardScripts()
    {
        _cardEffects = new Dictionary<string, Func<Effect>>()
        {
            // ===== 怪兽效果 =====

            // 火眼术羊（速度1）：给与对方300伤害，自己回复300
            ["011"] = () => new Effect()
            {
                SpellSpeed = 1,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(300)),
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(300)),
                }
            },
            // 白须祭羊（速度1）：自己回复500
            ["012"] = () => new Effect()
            {
                SpellSpeed = 1,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(500)),
                }
            },
            // 黑鳞龙羊（速度2）：丢弃1张手牌，给与对方500伤害
            ["013"] = () => new Effect()
            {
                SpellSpeed = 2,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Self(), new Value_Const(1), ZoneType.Hand),
                },
                Cost = new CostAction_Card(ZoneType.Hand, ZoneType.GY, new PlayerSelector_Self(), new Value_Const(1)),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(500)),
                }
            },

            // ===== 魔法 =====

            // 角焰（速度1）：给与对方500伤害
            ["003"] = () => new Effect()
            {
                SpellSpeed = 1,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(500)),
                }
            },
            // 羊奶（速度1）：自己回复1000
            ["004"] = () => new Effect()
            {
                SpellSpeed = 1,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(1000)),
                }
            },
            // 牧场丰收（速度1）：抽1张，自己回复500
            ["005"] = () => new Effect()
            {
                SpellSpeed = 1,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Draw(new PlayerSelector_Self(), new Value_Const(1)),
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(500)),
                }
            },
            // 山崩（速度1）：以对方1只怪兽为对象破坏，给与对方300伤害
            ["014"] = () => new Effect()
            {
                SpellSpeed = 1,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
                },
                CardSelector = new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Destroy(),
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(300)),
                }
            },
            // 山谷疾风（速度2）：以对方1张魔法·陷阱卡为对象破坏
            ["015"] = () => new Effect()
            {
                SpellSpeed = 2,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.SpellTrap),
                },
                CardSelector = new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.SpellTrap),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Destroy(),
                }
            },
            // 换草（速度1）：丢弃1张手牌，抽2张
            ["016"] = () => new Effect()
            {
                SpellSpeed = 1,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Self(), new Value_Const(1), ZoneType.Hand),
                },
                Cost = new CostAction_Card(ZoneType.Hand, ZoneType.GY, new PlayerSelector_Self(), new Value_Const(1)),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Draw(new PlayerSelector_Self(), new Value_Const(2)),
                }
            },
            // 篝火祭（速度1）：把自己1只怪兽送去墓地，给与对方1000伤害，自己抽1张
            ["017"] = () => new Effect()
            {
                SpellSpeed = 1,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Self(), new Value_Const(1), ZoneType.Monster),
                },
                Cost = new CostAction_Card(ZoneType.Monster, ZoneType.GY, new PlayerSelector_Self(), new Value_Const(1)),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(1000)),
                    new EffectAction_Draw(new PlayerSelector_Self(), new Value_Const(1)),
                }
            },

            // ===== 陷阱 =====

            // 羊圈陷阱（速度2）：丢弃1张手牌，以对方场上1张卡为对象破坏
            ["006"] = () => new Effect()
            {
                SpellSpeed = 2,
                Conditions = new[]
                {
                    new ConditionAction_Count(new PlayerSelector_Self(), new Value_Const(1), ZoneType.Hand),
                    new ConditionAction_Count(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster, ZoneType.SpellTrap),
                },
                Cost = new CostAction_Card(ZoneType.Hand, ZoneType.GY, new PlayerSelector_Self(), new Value_Const(1)),
                CardSelector = new CardSelector_Zone(new PlayerSelector_Opponent(), new Value_Const(1), ZoneType.Monster, ZoneType.SpellTrap),
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Destroy(),
                }
            },
            // 顶角反击（速度2）：给与对方800伤害
            ["018"] = () => new Effect()
            {
                SpellSpeed = 2,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Damage(new PlayerSelector_Opponent(), new Value_Const(800)),
                }
            },
            // 羊群庇护（速度2）：自己回复1000
            ["019"] = () => new Effect()
            {
                SpellSpeed = 2,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Heal(new PlayerSelector_Self(), new Value_Const(1000)),
                }
            },
            // 储草（速度2）：抽1张
            ["020"] = () => new Effect()
            {
                SpellSpeed = 2,
                EffectActions = new List<IEffectAction>() {
                    new EffectAction_Draw(new PlayerSelector_Self(), new Value_Const(1)),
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
