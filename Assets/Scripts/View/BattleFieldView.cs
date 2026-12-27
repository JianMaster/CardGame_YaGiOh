using System.Collections.Generic;
using UnityEngine;

public class BattleFieldView : MonoBehaviour
{
    [SerializeField] CardView _cardPrefab;
    [SerializeField] PlayerFieldView _player1Field;
    [SerializeField] PlayerFieldView _player2Field;

    public PlayerFieldView Player1Field => _player1Field;
    public PlayerFieldView Player2Field => _player2Field;

    InteractionController _interaction;
    GameState _gameState;

    public void Init(InteractionController interaction, GameState gameState)
    {
        _interaction = interaction;
        _gameState = gameState;

        InitPlayerField(_gameState.Player1, _player1Field);
        InitPlayerField(_gameState.Player2, _player2Field);

        RegisterEvent();
    }
    void InitPlayerField(Player player, PlayerFieldView fieldView)
    {
        fieldView.Init(player);
        fieldView.SlotClicked += OnSlotClick;
        var cards = player.GetCards(ZoneType.Deck);
        foreach (var card in cards)
        {
            var cardView = CreateCard(card, fieldView.CardNode);
            cardView.Clicked += OnCardClick;
            cardView.PointerEnter += OnPointerEnter;
            cardView.PointerExit += OnPointerExit;
            fieldView.AddCard(card, cardView);
        }
    }

    public void Refresh()
    {
        _player1Field.Refresh();
        _player2Field.Refresh();
    }

    void ChangeOperator(object eventInfo)
    {
        _player1Field.SetIsShowHand(_gameState.CurOperator == _gameState.Player1);
        _player2Field.SetIsShowHand(_gameState.CurOperator == _gameState.Player2);
    }


    void MoveCard(object eventInfo)
    {
        var info = (MoveCardEvent)eventInfo;
        var fieldView = info.player == _gameState.Player1 ? _player1Field : _player2Field;
        var cardView = fieldView.GetCardView(info.card);
        var to = info.to;
        var trans = to.type switch
        {
            ZoneType.Deck => fieldView.Deck,
            ZoneType.Hand => fieldView.Hand,
            ZoneType.Monster => fieldView.MonsterSlots[to.slot].transform,
            ZoneType.SpellTrap => fieldView.SpellTrapSlots[to.slot].transform,
            ZoneType.GY => fieldView.GY,
            _ => fieldView.Deck,
        };

        cardView.PlaceCard(trans.position);
        if (info.player == _gameState.CurOperator || to.type != ZoneType.Hand)
        {
            cardView.ShowFront(info.card.IsFront);
            cardView.SetMonsterPosition(info.card.Monster);
        }
    }

    CardView CreateCard(Card card, Transform node)
    {
        var view = Instantiate(_cardPrefab, node);
        view.Init(card);
        return view;
    }

    CardView _cardView;
    void OnCardClick(Card card, CardView cardView)
    {
        if (!_interaction.IsSelectTarget)
        {
            _interaction.SelectCard(card.Zone);
        }
        else
        {

        }
    }

    void OnPointerEnter(CardView cardView)
    {
        if (!_interaction.IsSelectTarget)
        {
            if (_cardView != null)
                _cardView.SetHighlight(HighlightType.None);

            _cardView = cardView;
            cardView.SetHighlight(HighlightType.Selected);
        }
    }

    void OnPointerExit(CardView cardView)
    {
        if (!_interaction.IsSelectTarget)
        {
            cardView.SetHighlight(HighlightType.None);
        }
    }

    void OnSlotClick(Zone zone)
    {

    }

    void RegisterEvent()
    {
        EventSystem.RegisterEvent(EventDefine.MoveCard, MoveCard);
        EventSystem.RegisterEvent(EventDefine.ChangeOperator, ChangeOperator);
    }

    void OnDisable()
    {
        EventSystem.UnregisterEvent(EventDefine.MoveCard, MoveCard);
        EventSystem.UnregisterEvent(EventDefine.ChangeOperator, ChangeOperator);
    }

}
