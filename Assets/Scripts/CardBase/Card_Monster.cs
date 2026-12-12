using System.Collections.Generic;

public class Card_Monster : CardBase {
    public MonsterAttribute Attribute { get; protected set; }
    public MonsterType Type { get; protected set; }
    public MonterPosition Position { get; protected set; }
    public int Level { get; protected set; }
    public int Atk { get; protected set; }
    public int Def { get; protected set; }

    public int AttackCount { get; private set; }
    public int ChangePositionCount { get; private set; }

    public Card_Monster(CardData data, Player player) : base(data, player) {
        Attribute = data.attribute;
        Type = data.type;
        Level = data.level;
        Atk = data.atk;
        Def = data.def;
        TurnStart();
    }

    public void OnNormalSummon() {
        Face = CardFace.FaceUp;
        Position = MonterPosition.Attack;
    }

    public void AttackFlip() {
        Face = CardFace.FaceUp;
    }

    public void ChangePosition() {
        ChangePositionCount++;
        Position = Position == MonterPosition.Attack ? MonterPosition.Defense : MonterPosition.Attack;
    }

    public void BeforeAttack(bool isAttacker) { }

    public void AfterAttack(bool isAttacker) {
        if (isAttacker) {
            AttackCount++;
        }
    }

    public override void TurnStart() {
        AttackCount = 0;
        ChangePositionCount = 0;
    }

    public override string ShowInfo() {
        string info = $"名称：{Name}, 攻击力：{Atk}, 防御力：{Def}";
        return info;
    }

    public override void Set() {
        Face = CardFace.FaceDown;
        SetTurn = true;
    }

    public override void Flip() {
        Face = CardFace.FaceUp;
        Position = MonterPosition.Attack;
    }

    public override bool CheckRule(ActionType actionType, GameState state) {
        if(Owner != state.CurOperator) {
            return false;
        }

        return actionType switch {
            ActionType.NormalSummon => CanNormalSummon(state),
            ActionType.Attack => CanAttack(state),
            ActionType.Activate => CanActivate(state),
            _ => false,
        };
    }

    bool CanNormalSummon(GameState state) {
        return Zone.type == ZoneType.Hand;
    }

    bool CanAttack(GameState state) {
        return Zone.type == ZoneType.Monster && Position == MonterPosition.Attack && AttackCount < GameDefines.TURN_ATTACK_COUNT;
    }

    bool CanActivate(GameState state) {
        return state.CurPhase == Phase.Main1 && Zone.type == ZoneType.Monster && HasEffect;
    }
}