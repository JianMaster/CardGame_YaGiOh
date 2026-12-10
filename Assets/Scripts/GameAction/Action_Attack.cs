using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_Attack : IPlayerAction {
    public ActionType Type { get; } = ActionType.Attack;

    public bool CanUse(CardBase card, Player player, GameState state) {
        Phase phase = state.CurPhase;
        Card_Monster monster = card as Card_Monster;
        if (phase == Phase.Battle &&
            monster.Zone.type == ZoneType.Monster &&
            monster.Position == MonterPosition.Attack &&
            monster.AttackCount < GameDefines.TURN_ATTACK_COUNT) {
            return true;
        }
        return false;
    }

    public void Execute(ActionContext ctx, DuelAction duelAction) {
        var attacker = ctx.player;
        var defender = ctx.opponent;
        var attackMonster = ctx.selectedCard as Card_Monster;
        var targetMonster = ctx.targetCard as Card_Monster;
        ctx.damageType = DamageType.Battle;

        BeforeAttack(ctx);
        if (ctx.isDirectAttack) {
            Debug.Log(TextData.Instance.GetText(Text_ID.DirectAttack));
            ctx.damage = attackMonster.Atk;
            ctx.damageSource = attacker;
            ctx.damageTarget = defender;
            duelAction.Damage(attacker, defender, attackMonster.Atk, DamageType.Battle, attackMonster);
        }
        else {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_1, attacker.ID, attackMonster.Name, defender.ID, targetMonster.Name));
            if (targetMonster.Position == MonterPosition.Attack) {
                int atk1 = attackMonster.Atk, atk2 = targetMonster.Atk;
                int damage = Math.Abs(atk1 - atk2);
                ctx.damage = damage;
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_2, attackMonster.Name, atk1, targetMonster.Name, atk2));
                if (atk1 > atk2) {
                    ctx.damageSource = attacker;
                    ctx.damageTarget = defender;
                    duelAction.Damage(attacker, defender, damage, DamageType.Battle, attackMonster, targetMonster);
                    duelAction.Destroy(targetMonster);
                }
                else if (atk2 > atk1) {
                    ctx.damageSource = defender;
                    ctx.damageTarget = attacker;
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetMonster, attackMonster);
                    duelAction.Destroy(attackMonster);
                }
                else {
                    duelAction.Destroy(attackMonster);
                    duelAction.Destroy(targetMonster);
                }
            }
            else {
                int atk = attackMonster.Atk, def = targetMonster.Def;
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_3, attackMonster.Name, atk, targetMonster.Name, def));
                if (atk > def) {
                    duelAction.Destroy(targetMonster);
                }
                else if (def > atk) {
                    int damage = def - atk;
                    ctx.damage = damage;
                    ctx.damageSource = defender;
                    ctx.damageTarget = attacker;
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetMonster, attackMonster);
                }
            }
        }

        AfterAttack(ctx);
    }

    void BeforeAttack(ActionContext ctx) {
        (ctx.selectedCard as Card_Monster).BeforeAttack(true);
        (ctx.targetCard as Card_Monster)?.BeforeAttack(false);
    }
    void AfterAttack(ActionContext ctx) {
        (ctx.selectedCard as Card_Monster).AfterAttack(true);
        (ctx.targetCard as Card_Monster)?.AfterAttack(false);
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx) {
        return ctx.opponent.GetAttackTarget();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx) {
        return new List<Zone>();
    }

    public ActionStep GetNextStep(ActionContext ctx) {
        return ActionStep.Target;
    }
}
