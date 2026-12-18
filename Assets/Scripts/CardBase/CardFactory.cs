using UnityEngine;
using UnityEngine.Assertions;

public static class CardFactory
{
    public static Card CreateInstance(string cardId, Player player)
    {
        CardData cardData = Resources.Load<CardData>($"Data/Card/{cardId}");
        Card card = new(cardData, player);

        Assert.IsNotNull(card);
        card.InitEffect(CardScripts.GetEffect(cardId));
        return card;
    }
}