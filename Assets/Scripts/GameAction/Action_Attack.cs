using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_Attack : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Attack;

    public bool CheckRule(CardBase card, Player player, GameState state)
    {
        if (!card.IsType(CardType.Monster))
        {
            return false;
        }
        Card_Monster monster = card.Monster;

        return state.CurPhase == Phase.Battle &&
        card.Zone.type == ZoneType.Monster &&
        monster.Position == MonterPosition.Attack &&
        monster.AttackCount < GameDefines.TURN_ATTACK_COUNT;
    }

    public void Execute(ActionContext ctx, DuelAction duelAction)
    {
        var attacker = ctx.player;
        var defender = ctx.opponent;
        var attackMonster = ctx.selectedCard.Monster;
        var targetMonster = ctx.targetCard.Monster;

        BeforeAttack(ctx);
        if (ctx.isDirectAttack)
        {
            Debug.Log(TextData.Instance.GetText(Text_ID.DirectAttack));
            duelAction.Damage(attacker, defender, attackMonster.Atk, DamageType.Battle, attackMonster);
        }
        else
        {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_1, attacker.ID, attackMonster.Name, defender.ID, targetMonster.Name));
            if (targetMonster.Position == MonterPosition.Attack)
            {
                int atk1 = attackMonster.Atk, atk2 = targetMonster.Atk;
                int damage = Math.Abs(atk1 - atk2);
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_2, attackMonster.Name, atk1, targetMonster.Name, atk2));
                if (atk1 > atk2)
                {
                    duelAction.Damage(attacker, defender, damage, DamageType.Battle, attackMonster, targetMonster);
                    duelAction.Destroy(targetMonster);
                }
                else if (atk2 > atk1)
                {
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetMonster, attackMonster);
                    duelAction.Destroy(attackMonster);
                }
                else
                {
                    duelAction.Destroy(attackMonster);
                    duelAction.Destroy(targetMonster);
                }
            }
            else
            {
                int atk = attackMonster.Atk, def = targetMonster.Def;
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_3, attackMonster.Name, atk, targetMonster.Name, def));
                if (atk > def)
                {
                    duelAction.Destroy(targetMonster);
                }
                else if (def > atk)
                {
                    int damage = def - atk;
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetMonster, attackMonster);
                }
            }
        }

        AfterAttack(ctx);
    }

    void BeforeAttack(ActionContext ctx)
    {
        ctx.selectedCard.Monster.BeforeAttack(true);
        ctx.targetCard.Monster.BeforeAttack(false);
    }
    void AfterAttack(ActionContext ctx)
    {
        ctx.selectedCard.Monster.AfterAttack(true);
        ctx.targetCard.Monster.AfterAttack(false);
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx)
    {
        return ctx.opponent.GetAttackTarget();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx)
    {
        return new List<Zone>();
    }

    public ActionStep GetNextStep(ActionContext ctx)
    {
        return ActionStep.Target;
    }
}
