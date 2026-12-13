using System;
using System.Collections.Generic;

public class Card_Monster : CardBase
{
    public MonsterAttribute Attribute { get; protected set; }
    public MonsterType Type { get; protected set; }
    public MonterPosition Position { get; protected set; }
    public int Level { get; protected set; }
    public int Atk { get; protected set; }
    public int Def { get; protected set; }

    public int AttackCount { get; private set; }
    public int ChangePositionCount { get; private set; }

    public Card_Monster(CardData data, Player player) : base(data, player)
    {
        Attribute = data.attribute;
        Type = data.type;
        Level = data.level;
        Atk = data.atk;
        Def = data.def;
        TurnStart();
    }

    public void OnNormalSummon()
    {
        Face = CardFace.FaceUp;
        Position = MonterPosition.Attack;
    }

    public void AttackFlip()
    {
        Face = CardFace.FaceUp;
    }

    public void ChangePosition(MonterPosition position)
    {
        ChangePositionCount++;
        Position = position;
    }

    public void BeforeAttack(bool isAttacker) { }

    public void AfterAttack(bool isAttacker)
    {
        if (isAttacker)
        {
            AttackCount++;
        }
    }

    public override void TurnStart()
    {
        SetTurn = false;
        AttackCount = 0;
        ChangePositionCount = 0;
    }

    public override string ShowInfo()
    {
        string info = $"名称：{Name}, 攻击力：{Atk}, 防御力：{Def}";
        return info;
    }

    public override bool CheckRule(ActionType actionType, GameState state)
    {
        return actionType switch
        {
            ActionType.NormalSummon => CanNormalSummon(state),
            ActionType.Attack => CanAttack(state),
            ActionType.Activate => CanActivate(state),
            ActionType.Set => CanSet(state),
            _ => false,
        };
    }

    bool CanSet(GameState state)
    {
        return Owner.GetAvailableZone(ZoneType.Monster).Count > 0;
    }

    bool CanNormalSummon(GameState state)
    {
        return true;
    }

    bool CanAttack(GameState state)
    {
        return true;
    }

    bool CanActivate(GameState state)
    {
        // 先只考虑场上的怪兽主动效果
        // まずフェルト上のモンスター効果しか考えないでおく
        return HasEffect && state.CurPhase == Phase.Main1 && Zone.type == ZoneType.Monster;
    }
}