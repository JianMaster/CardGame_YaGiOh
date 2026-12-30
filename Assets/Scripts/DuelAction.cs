using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

internal static class DuelAction
{
    internal static ISelectRequest SelectRequest { get; private set; }
    async internal static Task<T> Select<T>(IReadOnlyList<T> targets, bool canCancel)
    {
        try
        {
            var tcs = new TaskCompletionSource<T>();
            SelectRequest = new SelectRequest<T>(targets, canCancel, tcs);

            return await tcs.Task;
        }
        finally
        {
            SelectRequest = null;
        }
    }
    async internal static Task<Action_Activate> TryAskChain(int spellSpeed, Player chainPlayer, GameState gameState)
    {
        Action_Activate action = null;
        List<IPlayerAction> actions = new();
        var allCards = chainPlayer.GetCards(ZoneType.Hand, ZoneType.Monster, ZoneType.SpellTrap, ZoneType.GY);
        foreach (var card in allCards)
        {
            // 至少速度2才能连锁
            if (!card.HasEffect || card.Effect.SpellSpeed < Math.Max(2, spellSpeed)) continue;

            if (ActionQuery.TryGetAction(ActionType.Activate, out var outAction, card, chainPlayer, gameState))
            {
                actions.Add(outAction);
            }
        }
        if (actions.Count == 0)
        {
            return null;
        }
        try
        {
            do
            {
                action = (Action_Activate)await DuelAction.Select(actions, true);
                try
                {
                    if (action.NeedSelect)
                    {
                        await action.SelectTarget();
                    }
                }
                catch (OperationCanceledException)
                {
                    action = null;
                }
            } while (action == null);

            return action;
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }
    internal static void Draw(Player player, int count)
    {
        var deck = player.GetZone(ZoneType.Deck);
        var hand = player.GetZone(ZoneType.Hand);
        for (int i = 0; i < count; ++i)
        {
            if (deck.Count == 0)
            {
                Debug.LogError("No Deck!!");
                break;
            }

            Debug.Log(TextData.Instance.GetFormatText(Text_ID.DrawInfo, deck[^1].ShowInfo()));
            deck[^1].ChangeFace(CardFace.FaceUp);
            MoveCard(player, deck[^1], ZoneType.Hand);
        }
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.Draw), player.ID, count, hand.Count));
    }

    internal static void MoveCard(Player player, Card card, ZoneType to, int toSlot = -1)
    {
        var from = card.Zone;
        player.MoveCard(card, to, toSlot);
        EventSystem.Trigger(EventDefine.MoveCard, new MoveCardEvent()
        {
            player = player,
            card = card,
            from = from,
            to = card.Zone
        });
    }

    internal static void Destroy(params Card[] cards)
    {
        foreach (var card in cards)
        {
            var player = card.Owner;
            card.ChangeFace(CardFace.FaceUp);
            card.ChangePosition(MonterPosition.Attack);
            MoveCard(player, card, ZoneType.GY);

            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Destroy, player.ID, card.Name));
        }
    }

    internal static void Damage(Player p1, Player p2, int v, DamageType type, Card c1, Card c2 = null)
    {
        p2.ChangeHp(-v);
        var info = new DamageEvent()
        {
            type = type,
            source = p1,
            target = p2,
            sourceCard = c1,
            damage = v
        };
        EventSystem.Trigger(EventDefine.Damage, info);
    }

    internal static void Heal(Player p1, Player p2, int v, Card c1)
    {
        p2.ChangeHp(v);
    }

    internal static void Set(Card card, Zone to)
    {
        Player player = card.Owner;
        card.ChangeFace(CardFace.FaceDown);
        card.ChangePosition(MonterPosition.Defense);
        MoveCard(player, card, to.type, to.slot);
    }

    internal static void Flip(Card card)
    {
        if (card.Face == CardFace.FaceDown)
            card.ChangeFace(CardFace.FaceUp);
    }

    internal static void ChangePosition(Card card, MonterPosition position)
    {
        card.ChangePosition(position);
    }

    internal static void NormalSummon(Card card, Zone to)
    {
        var player = card.Owner;
        card.ChangeFace(CardFace.FaceUp);
        card.ChangePosition(MonterPosition.Attack);
        MoveCard(player, card, to.type, to.slot);
    }

}
