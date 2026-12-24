using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Action_Attack : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Attack;
    public bool NeedSelect => true;
    Player _attacker;
    Player _defender;
    Card _attackCard;
    Card _targetCard;
    bool _isDirectAttack;
    public Action_Attack(GameState gameState, Card attackCard)
    {
        _attacker = gameState.CurOperator;
        _defender = gameState.CurOpponent;
        _attackCard = attackCard;
    }


    public bool CheckRule(Card card, Player player, GameState state)
    {
        if (!card.IsType(CardType.Monster))
        {
            return false;
        }
        Card_Monster monster = card.Monster;

        return state.CurPhase == Phase.Battle &&
        card.OnField &&
        monster.Position == MonterPosition.Attack &&
        monster.AttackCount < GameDefines.TURN_ATTACK_COUNT;
    }

    public Task Execute()
    {
        BeforeAttack();
        if (_isDirectAttack)
        {
            Debug.Log(TextData.Instance.GetText(Text_ID.DirectAttack));
            DuelAction.Damage(_attacker, _defender, _attackCard.Monster.Atk, DamageType.Battle, _attackCard);
        }
        else
        {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_1, _attacker.ID, _attackCard.Name, _defender.ID, _targetCard.Name));
            if (_targetCard.Monster.Position == MonterPosition.Attack)
            {
                int atk1 = _attackCard.Monster.Atk, atk2 = _targetCard.Monster.Atk;
                int damage = Math.Abs(atk1 - atk2);
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_2, _attackCard.Name, atk1, _targetCard.Name, atk2));
                if (atk1 > atk2)
                {
                    DuelAction.Damage(_attacker, _defender, damage, DamageType.Battle, _attackCard, _targetCard);
                    DuelAction.Destroy(_targetCard);
                }
                else if (atk2 > atk1)
                {
                    DuelAction.Damage(_defender, _attacker, damage, DamageType.Battle, _targetCard, _attackCard);
                    DuelAction.Destroy(_attackCard);
                }
                else
                {
                    DuelAction.Destroy(_attackCard);
                    DuelAction.Destroy(_targetCard);
                }
            }
            else
            {
                int atk = _attackCard.Monster.Atk, def = _targetCard.Monster.Def;
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_3, _attackCard.Name, atk, _targetCard.Name, def));
                if (atk > def)
                {
                    DuelAction.Destroy(_targetCard);
                }
                else if (def > atk)
                {
                    int damage = def - atk;
                    DuelAction.Damage(_defender, _attacker, damage, DamageType.Battle, _targetCard, _attackCard);
                }
            }
        }

        AfterAttack();
        return Task.CompletedTask;
    }

    void BeforeAttack()
    {
        _attackCard.Monster.BeforeAttack(true);
        _targetCard?.Monster.BeforeAttack(false); // 直接攻击时没有目标卡
    }
    void AfterAttack()
    {
        _attackCard.Monster.AfterAttack(true);
        _targetCard?.Monster.AfterAttack(false);
    }

    public async Task SelectTarget()
    {
        var targets = _defender.GetAttackTarget();
        if (targets.Count == 0)
        {
            // 对方场上没有怪兽：直接攻击，不需要选择
            _isDirectAttack = true;
            return;
        }
        _targetCard = await DuelAction.Select(targets, true);
    }
}
