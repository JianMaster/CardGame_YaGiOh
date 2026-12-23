using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class Action_Activate : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Activate;
    public bool NeedSelect => _card.Zone.type == ZoneType.Hand && _card.CardType == CardType.Spell;
    Player _curPlayer;
    Player _oppPlayer;
    Card _card;
    Zone _activeZone;

    public void Init(ActionContext ctx)
    {
        _curPlayer = ctx.player;
        _oppPlayer = ctx.opponent;
        _card = ctx.selectedCard;
        _activeZone = _card.Zone;
    }

    public bool CheckRule(Card card, Player player, GameState state)
    {
        if (!card.HasEffect) return false;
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

    EffectContext _ctx;
    public async Task Activate()
    {
        var effect = _card.Effect;
        _ctx = new()
        {
            activater = _curPlayer,
            opponent = _oppPlayer,
            srcCard = _card,
            targetCards = null,
            activeZone = _activeZone,
        };
        if (effect.First.Cost != null)
        {
            await effect.First.Cost.PayCost(_ctx);
        }
        if (_activeZone != _card.Zone)
        {
            DuelAction.MoveCard(_curPlayer, _card, _activeZone.type, _activeZone.slot);
        }

        if (_card.Face == CardFace.FaceDown && _card.CardType != CardType.Monster)
        {
            DuelAction.Flip(_card);
        }

        if (effect.First.IsTarget)
        {
            try
            {
                _ctx.targetCards = await effect.First.CardSelector.Select(_ctx);
            }
            catch (OperationCanceledException)
            {
                // 失去对象，效果不处理
            }
        }
    }

    public Task Execute()
    {
        var effect = _card.Effect;
        // 不取对象的效果直接处理；取对象的效果在失去对象时不处理
        bool hasTarget = _ctx.targetCards != null && _ctx.targetCards.Count != 0;
        if (!effect.First.IsTarget || hasTarget)
        {
            effect.First.Excute(_ctx);
        }

        if (_card.CardType != CardType.Monster)
        {
            DuelAction.MoveCard(_curPlayer, _card, ZoneType.GY);
        }
        return Task.CompletedTask;
    }

    public async Task SelectTarget()
    {
        var targets = _curPlayer.GetAvailableZone(ZoneType.SpellTrap);
        _activeZone = await DuelAction.Select(targets, true);
    }
}
