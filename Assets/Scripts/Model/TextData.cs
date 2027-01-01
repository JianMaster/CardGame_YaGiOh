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

        _texts_JP = new() {
            {Text_ID.Draw, "player{0}、{1}枚ドロー、現在の手札{2}枚"},
            {Text_ID.DrawInfo, "カード情報{0}"},
            {Text_ID.NormalSummon, "player{0}、{1}をゾーン{2}に通常召喚"},
            {Text_ID.Battle_1, "バトル1"},
            {Text_ID.SelectCommand_1, "現在の選択対象: {0}"},
            {Text_ID.SelectCommand_2, "召喚するゾーンを選択"},
            {Text_ID.SelectCommand_3, "セットするゾーンを選択"},
            {Text_ID.GetAttackTarget, "攻撃可能な対象 id:{0}, name:{1}"},
            {Text_ID.DirectAttack, "プレイヤーに直接攻撃"},
            {Text_ID.Attack_1, "player{0}の{1}がplayer{2}の{3}を攻撃"},
            {Text_ID.Attack_2, "{0} 攻撃力: {1}, {2} 攻撃力: {3}"},
            {Text_ID.Attack_3, "{0} 攻撃力: {1}, {2} 守備力: {3}"},
            {Text_ID.Destroy, "player{0}のカード{1}が破壊された"},
            {Text_ID.ActivateEffect, "{0}の効果を発動、効果番号{1}"},
            {Text_ID.UI_Turn, "第{0}ターン  {1}"},
            {Text_ID.UI_Operator, "ターンプレイヤー：プレイヤー{0} 操作中：プレイヤー{1}"},
            {Text_ID.UI_PlayerInfo, "プレイヤー{0}  LP {1}"},
            {Text_ID.UI_NoCard, "カード未選択"},
            {Text_ID.UI_HiddenCard, "非公開のカード"},
            {Text_ID.UI_MonsterType, "{0}  ★{1}  {2}/{3}"},
            {Text_ID.UI_MonsterStat, "攻撃力 {0}  守備力 {1}"},
            {Text_ID.UI_EffectSpeed, "スペルスピード {0}"},
            {Text_ID.UI_CardPlace, "プレイヤー{0} {1}"},
            {Text_ID.UI_SelectCard, "カードをクリックしてください"},
            {Text_ID.UI_ActionList, "実行可能なアクション"},
            {Text_ID.UI_NoAction, "実行できるアクションはありません"},
            {Text_ID.UI_AskChain, "プレイヤー{0}：チェーンしますか？"},
            {Text_ID.UI_SelectTarget, "フィールド上のハイライトされた対象をクリックしてください"},
        };
        _enumTexts_JP = new() {
            {CardType.Monster, "モンスター"},
            {CardType.Spell, "魔法"},
            {CardType.Trap, "罠"},
            {CardFace.FaceUp, "表側"},
            {CardFace.FaceDown, "裏側"},
            {MonterPosition.Attack, "攻撃表示"},
            {MonterPosition.Defense, "守備表示"},
            {ZoneType.Deck, "デッキ"},
            {ZoneType.Hand, "手札"},
            {ZoneType.SpellTrap, "魔法・罠ゾーン"},
            {ZoneType.Monster, "モンスターゾーン"},
            {ZoneType.GY, "墓地"},
            {Phase.Draw, "ドローフェイズ"},
            {Phase.Main1, "メインフェイズ"},
            {Phase.Battle, "バトルフェイズ"},
            {Phase.End, "エンドフェイズ"},
            {MonsterAttribute.Light, "光"},
            {MonsterAttribute.Dark, "闇"},
            {MonsterType.Warrior, "戦士"},
            {MonsterType.Dragon, "ドラゴン"},
            {MonsterType.Spellcaster, "魔法使い"},
            {ActionType.NormalSummon, "通常召喚"},
            {ActionType.Set, "セット"},
            {ActionType.Attack, "攻撃"},
            {ActionType.Activate, "発動"},
            {ActionType.NextPhase, "次のフェイズへ"},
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

    string _language = "JP";
    Dictionary<Text_ID, string> _texts_ZH;
    Dictionary<Text_ID, string> _texts_JP;
    Dictionary<Enum, string> _enumTexts_ZH;
    Dictionary<Enum, string> _enumTexts_JP;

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
        if (_language == "ZH")
        {
            return _enumTexts_ZH[value];
        }
        else if (_language == "JP")
        {
            return _enumTexts_JP[value];
        }
        return "";
    }

    public string GetFormatText(Text_ID id, params object[] args)
    {
        return string.Format(GetText(id), args);
    }
}