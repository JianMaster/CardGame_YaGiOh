using System;
using System.Collections.Generic;
using UnityEngine;
public partial class TextData
{
    private TextData()
    {
        _texts_ZH = new() {
            {Text_ID.Draw, "player{0},抽取{1}张, 当前手牌{2}"},
            {Text_ID.DrawInfo, "卡牌信息{0}"},
            {Text_ID.NormalSummon, "player{0},通常召唤{1}到区域{2}"},
            {Text_ID.Battle_1, "战斗1"},
            {Text_ID.SelectCommand_1, "当前选择对象: {0}"},
            {Text_ID.SelectCommand_2, "选择召唤区域"},
            {Text_ID.SelectCommand_3, "选择放置区域"},
            {Text_ID.GetAttackTarget, "当前可攻击对象id:{0}, name:{1}"},
            {Text_ID.DirectAttack, "直接攻击玩家"},
            {Text_ID.Attack_1, "player{0} {1} 攻击 player{2}的{3}"},
            {Text_ID.Attack_2, "{0} 攻击力: {1}, {2} 攻击力：{3}"},
            {Text_ID.Attack_3, "{0} 攻击力：{1}, {2} 防御力：{3}"},
            {Text_ID.Destroy, "player{0} 卡牌{1}被破坏"},
            {Text_ID.ActivateEffect, "发动{0}的效果，效果编号{1}"},
            {Text_ID.UI_Turn, "第{0}回合  {1}"},
            {Text_ID.UI_Operator, "回合玩家：玩家{0} 当前操作：玩家{1}"},
            {Text_ID.UI_PlayerInfo, "玩家{0}  LP {1}"},
            {Text_ID.UI_NoCard, "未选择卡牌"},
            {Text_ID.UI_HiddenCard, "未公开的卡牌"},
            {Text_ID.UI_MonsterType, "{0}  ★{1}  {2}/{3}"},
            {Text_ID.UI_MonsterStat, "攻击力 {0}  守备力 {1}"},
            {Text_ID.UI_EffectSpeed, "咒文速度 {0}"},
            {Text_ID.UI_CardPlace, "玩家{0} {1}"},
            {Text_ID.UI_SelectCard, "请点击卡牌"},
            {Text_ID.UI_ActionList, "可用动作"},
            {Text_ID.UI_NoAction, "当前无可用动作"},
            {Text_ID.UI_AskChain, "玩家{0}：是否连锁？"},
            {Text_ID.UI_SelectTarget, "请点击场地上高亮的目标"},
        };
        _enumTexts_ZH = new() {
            {CardType.Monster, "怪兽"},
            {CardType.Spell, "魔法"},
            {CardType.Trap, "陷阱"},
            {CardFace.FaceUp, "表侧"},
            {CardFace.FaceDown, "里侧"},
            {MonterPosition.Attack, "攻击表示"},
            {MonterPosition.Defense, "守备表示"},
            {ZoneType.Deck, "卡组"},
            {ZoneType.Hand, "手牌"},
            {ZoneType.SpellTrap, "魔陷区"},
            {ZoneType.Monster, "怪兽区"},
            {ZoneType.GY, "墓地"},
            {Phase.Draw, "抽牌阶段"},
            {Phase.Main1, "主要阶段"},
            {Phase.Battle, "战斗阶段"},
            {Phase.End, "结束阶段"},
            {MonsterAttribute.Light, "光"},
            {MonsterAttribute.Dark, "暗"},
            {MonsterType.Warrior, "战士"},
            {MonsterType.Dragon, "龙"},
            {MonsterType.Spellcaster, "魔法师"},
            {ActionType.NormalSummon, "通常召唤"},
            {ActionType.Set, "放置"},
            {ActionType.Attack, "攻击"},
            {ActionType.Activate, "发动"},
            {ActionType.NextPhase, "下一阶段"},
        };
    }
}

public partial class TextData
{
    static TextData _instance;
    public static TextData Instance
    {
        get
        {
            _instance ??= new();
            return _instance;
        }
    }

    string _language = "ZH";
    Dictionary<Text_ID, string> _texts_ZH;
    Dictionary<Text_ID, string> _texts_JP;
    Dictionary<Enum, string> _enumTexts_ZH;

    public string GetText(Text_ID id)
    {
        if (_language == "ZH")
        {
            return _texts_ZH[id];
        }
        else if (_language == "JP")
        {
            return _texts_JP[id];
        }
        return "";
    }

    // 枚举的显示名称
    public string GetEnumText(Enum value)
    {
        return _enumTexts_ZH[value];
    }

    public string GetFormatText(Text_ID id, params object[] args)
    {
        return string.Format(GetText(id), args);
    }
}