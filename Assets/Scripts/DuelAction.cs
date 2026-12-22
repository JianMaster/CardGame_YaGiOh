using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class DuelAction
{
    public static ISelectRequest SelectRequest { get; private set; }
    async public static Task<T> SelectTarget<T>(IReadOnlyList<T> targets, bool canCancel)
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
    public static void Draw(Player player, int count)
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
            MoveCard(player, deck[^1], ZoneType.Hand);
        }
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.Draw), player.ID, count, hand.Count));
    }

    public static void MoveCard(Player player, Card card, ZoneType to, int toSlot = -1)
    {
        player.MoveCard(card, to, toSlot);
    }

    public static void Destroy(params Card[] cards)
    {
        foreach (var card in cards)
        {
            var player = card.Owner;
            MoveCard(player, card, ZoneType.GY);

            Debug.Log(TextData.Instance.GetFormatText(Text_ID.Destroy, player.ID, card.Name));
        }
    }

    public static void Damage(Player p1, Player p2, int v, DamageType type, Card c1, Card c2 = null)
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
        EventSystem.Trigger(info);
    }

    public static void Heal(Player p1, Player p2, int v, Card c1)
    {
        p2.ChangeHp(v);
    }

    public static void Set(Card card, Zone to)
    {
        Player player = card.Owner;
        MoveCard(player, card, to.type, to.slot);
        card.ChangeFace(CardFace.FaceDown);
        card.ChangePosition(MonterPosition.Defense);
    }

    public static void Flip(Card card)
    {
        if (card.Face == CardFace.FaceDown)
            card.ChangeFace(CardFace.FaceUp);
    }

    public static void ChangePosition(Card card, MonterPosition position)
    {
        card.ChangePosition(position);
    }

    public static void NormalSummon(Card card, Zone to)
    {
        var player = card.Owner;
        MoveCard(player, card, to.type, to.slot);
        card.ChangeFace(CardFace.FaceUp);
        card.ChangePosition(MonterPosition.Attack);
    }

}
