using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_Activate : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Activate;

    public bool CheckRule(CardBase card, Player player, GameState state)
    {
        if (!card.HasEffect) return false;
        // 虽然原游戏中卡牌不止在场上可以发动，但目前的数据中没有那样的卡，所有先不做
        // 做的话需要把条件判断改到效果condition中
        // 原作でのカード効果はフェルトで発動するとは限らないが、今はそんなカードを配置してないから、飛ばしておく
        //　もし追加すれば、以下の判定をEffectのconditionに入れる

        if (card.Zone.type == ZoneType.Hand)
        {
            if (card.CardType != CardType.Spell)
                return false;
            if (player.GetAvailableZoneCount(card.FieldZone) == 0)
                return false;
            if (card.EffectSpeed == 1 && state.CurPhase != Phase.Main1)
                return false;

            return true;
        }
        else if (card.OnField)
        {
            if (card.EffectSpeed == 1 && state.CurPhase != Phase.Main1)
                return false;
            if (card.EffectSpeed > 1 && card.CardType != CardType.Monster && card.IsSetTurn)
                return false;
            if (card.CardType == CardType.Monster && card.Face == CardFace.FaceDown)
                return false;

            return true;
        }

        return false;
    }

    public void Execute(ActionContext ctx, DuelAction duelAction)
    {
        var player = ctx.player;
        var card = ctx.selectedCard;
        var fromZone = card.Zone;
        var toZone = ctx.toZone;
        var effect = card.Effect;

        EffectContext context = new(ctx, duelAction);
        if (toZone.HasValue)
        {
            player.MoveCard(card, toZone.Value.type, toZone.Value.slot);
        }

        if (card.Face == CardFace.FaceDown && card.CardType != CardType.Monster)
        {
            duelAction.Flip(card);
        }

        effect.First.Excute(context);

        if (card.CardType != CardType.Monster)
        {
            player.MoveCard(card, ZoneType.GY);
        }
    }

    public IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx)
    {
        return new List<CardBase>();
    }

    public IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx)
    {
        return ctx.player.GetAvailableZone(ctx.selectedCard.FieldZone);
    }

    public ActionStep GetNextStep(ActionContext ctx)
    {
        if (ctx.selectedCard.Zone.type == ZoneType.Hand)
        {
            return ActionStep.Zone;
        }
        else
        {
            return ActionStep.Execute;
        }
    }
}
