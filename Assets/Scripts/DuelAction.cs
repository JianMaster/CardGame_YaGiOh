using System.Collections.Generic;
using UnityEngine;

public class DuelAction
{
    public void Draw(Player player, int count)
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
            player.MoveCard(deck[^1], ZoneType.Hand);
        }
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.Draw), player.ID, count, hand.Count));
    }

    public void Destroy(Card card)
    {
        var player = card.Owner;
        player.MoveCard(card, ZoneType.GY);

        Debug.Log(TextData.Instance.GetFormatText(Text_ID.Destroy, player.ID, card.Name));
    }

    public void Damage(Player p1, Player p2, int v, DamageType type, Card c1, Card c2 = null)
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

    public void Heal(Player p1, Player p2, int v, Card c1)
    {
        p2.ChangeHp(v);
    }

    public void Set(Card card, Zone to)
    {
        Player player = card.Owner;
        player.MoveCard(card, to.type, to.slot);
        card.ChangeFace(CardFace.FaceDown);
        card.ChangePosition(MonterPosition.Defense);
    }

    public void Flip(Card card)
    {
        if (card.Face == CardFace.FaceDown)
            card.ChangeFace(CardFace.FaceUp);
    }

    public void ChangePosition(Card card, MonterPosition position)
    {
        card.ChangePosition(position);
    }

    public void NormalSummon(Card card, Zone to)
    {
        var player = card.Owner;
        player.MoveCard(card, to.type, to.slot);
        card.ChangeFace(CardFace.FaceUp);
        card.ChangePosition(MonterPosition.Attack);
    }

}
