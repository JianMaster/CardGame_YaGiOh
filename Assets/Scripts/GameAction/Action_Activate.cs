using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class Action_Activate : IPlayerAction
{
    public ActionType Type { get; } = ActionType.Activate;
    public bool NeedSelect => _activeCard.Zone.type == ZoneType.Hand && _activeCard.CardType == CardType.Spell;
    public Player Activator { get; }
    public Player OppPlayer { get; }
    Card _activeCard;
    public Card ActiveCard => _activeCard;
    public Effect ActivateEffect => _activeCard.Effect;
    Zone _activeZone;

    public Action_Activate(GameState gameState, Card activeCard)
    {
        Activator = gameState.CurOperator;
        OppPlayer = gameState.CurOpponent;
        _activeCard = activeCard;
        _activeZone = _activeCard.Zone;
    }

    public static bool StaticCheckRule(Card card, Player player, GameState state)
    {
        if (!card.HasEffect) return false;
        // 原作でのカード効果はフェルトで発動するとは限らないが、今はそんなカードを配置してないから、飛ばしておく
        //　もし追加すれば、以下の判定をEffectのconditionに入れる

        if (card.Zone.type == ZoneType.Hand)
        {
            if (player != state.TurnOwner)
                return false;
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

    public bool CheckRule(Card card, Player player, GameState state)
    {
        return StaticCheckRule(card, player, state);
    }

    EffectContext _ctx;
    public async Task Activate()
    {
        var effect = _activeCard.Effect;
        effect.SetActivated(true);
        _ctx = new()
        {
            activator = Activator,
            opponent = OppPlayer,
            srcCard = _activeCard,
            targetCards = null,
            activeZone = _activeZone,
        };
        if (effect.Cost != null)
        {
            await effect.Cost.PayCost(_ctx);
        }
        if (_activeZone != _activeCard.Zone)
        {
            DuelAction.MoveCard(Activator, _activeCard, _activeZone.type, _activeZone.slot);
        }

        if (_activeCard.Face == CardFace.FaceDown && _activeCard.CardType != CardType.Monster)
        {
            DuelAction.Flip(_activeCard);
        }

        if (effect.IsTarget)
        {
            try
            {
                _ctx.targetCards = await effect.CardSelector.Select(_ctx);
            }
            catch (OperationCanceledException)
            {
                // 失去对象，效果不处理
            }
        }
    }

    public Task Execute()
    {
        var effect = _activeCard.Effect;
        // 不取对象的效果直接处理；取对象的效果在失去对象时整个效果都不处理
        bool hasTarget = _ctx.targetCards != null && _ctx.targetCards.Count != 0;
        if (!effect.IsTarget || hasTarget)
        {
            foreach (var action in effect.EffectActions)
            {
                action.Excute(_ctx);
            }
        }

        if (_activeCard.CardType != CardType.Monster)
        {
            DuelAction.MoveCard(Activator, _activeCard, ZoneType.GY);
        }
        return Task.CompletedTask;
    }

    public async Task SelectTarget()
    {
        var targets = Activator.GetAvailableZone(ZoneType.SpellTrap);
        _activeZone = await DuelAction.Select(targets, true);
    }
}
