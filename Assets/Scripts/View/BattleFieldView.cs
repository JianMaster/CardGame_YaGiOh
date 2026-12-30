using System.Collections.Generic;
using UnityEngine;

public class BattleFieldView : MonoBehaviour
{
    [SerializeField] CardView _cardPrefab;
    [SerializeField] PlayerFieldView _player1Field;
    [SerializeField] PlayerFieldView _player2Field;
    [SerializeField] Transform _node_cards;

    public PlayerFieldView Player1Field => _player1Field;
    public PlayerFieldView Player2Field => _player2Field;

    InteractionController _interaction;
    GameState _gameState;
    Dictionary<Card, CardView> _cardDic = new();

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
            var cardView = CreateCard(card, _node_cards);
            cardView.Clicked += OnCardClicked;
            cardView.PointerEnter += OnPointerEnter;
            cardView.PointerExit += OnPointerExit;
            _cardDic.Add(card, cardView);
            fieldView.AddCard(card, cardView);
        }
    }

    public void Refresh()
    {
        _player1Field.Refresh();
        _player2Field.Refresh();
        ShowHighLightCard();
        ShowHighLightSlot(_player1Field);
        ShowHighLightSlot(_player2Field);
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
        var cardView = _cardDic[info.card];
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

    void ShowHighLightCard()
    {
        var focus = _interaction.CurFocus;
        foreach (var kv in _cardDic)
        {
            if (_interaction.OperationState == OperationState.Free)
            {
                var select = focus.Select;
                kv.Value.SetHighlight(select != null && kv.Key == select ? HighlightType.Selected : HighlightType.None);
            }
            else
            {
                kv.Value.SetHighlight(_interaction.IsTarget(kv.Key) ? HighlightType.Target : kv.Value.HighlightType);
            }
        }
    }
    void ShowHighLightSlot(PlayerFieldView fieldView)
    {
        foreach (var slot in fieldView.MonsterSlots)
        {
            slot.SetHighlight(_interaction.IsTarget(slot.Zone) ? HighlightType.Target : HighlightType.None);
        }
        foreach (var slot in fieldView.SpellTrapSlots)
        {
            slot.SetHighlight(_interaction.IsTarget(slot.Zone) ? HighlightType.Target : HighlightType.None);
        }
    }

    CardView CreateCard(Card card, Transform node)
    {
        var view = Instantiate(_cardPrefab, node);
        view.Init(card);
        return view;
    }

    void OnCardClicked(CardView view)
    {
        if (_interaction.OperationState == OperationState.Free)
        {
            _interaction.SelectAction(view.Card);
        }
        else
        {
            if (_interaction.IsTarget(view.Card))
            {
                _interaction.SetSelectTarget(view.Card);
            }
        }
    }

    void OnPointerEnter(CardView view)
    {
        if (_interaction.OperationState == OperationState.Free)
        {
            _interaction.Select_mouse(view.Card);
        }
    }

    void OnPointerExit(CardView view)
    {
        if (_interaction.OperationState == OperationState.Free)
        {
            _interaction.Select_mouse(null);
        }
    }

    void OnSlotClick(Zone zone)
    {
        if (_interaction.IsTarget(zone))
        {
            _interaction.SetSelectTarget(zone);
        }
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
