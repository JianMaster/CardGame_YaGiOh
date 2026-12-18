using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_Attack : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Attack;

    public bool CheckRule(Card card, Player player, GameState state)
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
        var attackCard = ctx.selectedCard;
        var targetCard = ctx.targetCard;

        BeforeAttack(ctx);
        if (ctx.isDirectAttack)
        {
            Debug.Log(TextData.Instance.GetText(Text_ID.DirectAttack));
            duelAction.Damage(attacker, defender, attackCard.Monster.Atk, DamageType.Battle, attackCard);
        }
        else
        {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_1, attacker.ID, attackCard.Name, defender.ID, targetCard.Name));
            if (targetCard.Monster.Position == MonterPosition.Attack)
            {
                int atk1 = attackCard.Monster.Atk, atk2 = targetCard.Monster.Atk;
                int damage = Math.Abs(atk1 - atk2);
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_2, attackCard.Name, atk1, targetCard.Name, atk2));
                if (atk1 > atk2)
                {
                    duelAction.Damage(attacker, defender, damage, DamageType.Battle, attackCard, targetCard);
                    duelAction.Destroy(targetCard);
                }
                else if (atk2 > atk1)
                {
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetCard, attackCard);
                    duelAction.Destroy(attackCard);
                }
                else
                {
                    duelAction.Destroy(attackCard);
                    duelAction.Destroy(targetCard);
                }
            }
            else
            {
                int atk = attackCard.Monster.Atk, def = targetCard.Monster.Def;
                Debug.Log(TextData.Instance.GetFormatText(Text_ID.Attack_3, attackCard.Name, atk, targetCard.Name, def));
                if (atk > def)
                {
                    duelAction.Destroy(targetCard);
                }
                else if (def > atk)
                {
                    int damage = def - atk;
                    duelAction.Damage(defender, attacker, damage, DamageType.Battle, targetCard, attackCard);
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

    public IReadOnlyList<Card> GetTargetOptions(ActionContext ctx)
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
