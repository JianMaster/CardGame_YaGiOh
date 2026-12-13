using System.Collections.Generic;
using UnityEngine;

public class DuelAction {
    public void Draw(Player player, int count) {
        var deck = player.GetZone(ZoneType.Deck);
        var hand = player.GetZone(ZoneType.Hand);
        for (int i = 0; i < count; ++i) {
            if (deck.Count == 0) {
                Debug.LogError("No Deck!!");
                break;
            }

            Debug.Log(TextData.Instance.GetFormatText(Text_ID.DrawInfo, deck[^1].ShowInfo()));
            player.MoveCard(deck[^1], ZoneType.Hand);
        }
        Debug.Log(string.Format(TextData.Instance.GetText(Text_ID.Draw), player.ID, count, hand.Count));
    }

    public void Destroy(CardBase card) {
        var player = card.Owner;
        player.MoveCard(card, ZoneType.GY);

        Debug.Log(TextData.Instance.GetFormatText(Text_ID.Destroy, player.ID, card.Name));
    }

    public void Damage(Player p1, Player p2, int v, DamageType type, CardBase c1, CardBase c2 = null) {
        p2.ChangeHp(-v);
        var info = new DamageEvent() {
            type = type,
            source = p1,
            target = p2,
            sourceCard = c1,
            damage = v
        };
        EventSystem.Trigger(info);
    }

    public void Heal(Player p1, Player p2, int v, CardBase c1) {
        p2.ChangeHp(v);
    }

    public void Set(CardBase card, Zone to) {
        Player p = card.Owner;
        p.MoveCard(card, to.type, to.slot);
        card.ChangeFace(CardFace.FaceDown);
        if (card is Card_Monster monster) {
            monster.ChangePosition(MonterPosition.Defense);
        }
    }

    public void Flip(CardBase card, MonterPosition? position = null) {
        if (card.Face == CardFace.FaceUp) return;

        card.ChangeFace(CardFace.FaceUp);
        if (card is Card_Monster monster && position.HasValue) {
            monster.ChangePosition(position.Value);
        }
    }

}
