using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DuelInfoPanel : MonoBehaviour
{
    [SerializeField] Text _turnText;
    [SerializeField] Text _operatorText;
    [SerializeField] Text _player1Text;
    [SerializeField] Text _player2Text;
    [SerializeField] Text _cardNameText;
    [SerializeField] Text _cardInfoText;
    [SerializeField] Text _promptText;
    [SerializeField] Transform _actionRoot;
    [SerializeField] ActionButton _actionButtonPrefab;
    [SerializeField] Button _nextPhaseButton;

    readonly List<ActionButton> _actionButtons = new();

    InteractionController _interaction;
    GameState _gameState;

    void Awake()
    {
        _nextPhaseButton.onClick.AddListener(OnNextPhaseClicked);
    }
    public void Init(InteractionController interaction, GameState gameState)
    {
        _interaction = interaction;
        _gameState = gameState;
    }

    public void Refresh()
    {
        var state = _gameState;
        var interaction = _interaction;
        var curFocus = interaction.CurFocus;
        ShowTurn(state.Turn, state.CurPhase, state.TurnOwner, state.CurOperator);
        ShowPlayers(state.Player1, state.Player2);
        ShowCard(interaction.QueryCard);
        if (curFocus.PlayerActions != null)
        {
            _actionRoot.gameObject.SetActive(true);
            ShowActions(curFocus.PlayerActions, curFocus.Target as IPlayerAction);
        }
        else
        {
            _actionRoot.gameObject.SetActive(false);
        }
        SetButtons(interaction.CanNextPhase);
    }

    public void ShowTurn(int turn, Phase phase, Player turnOwner, Player curOperator)
    {
        var text = TextData.Instance;
        _turnText.text = text.GetFormatText(Text_ID.UI_Turn, turn, text.GetEnumText(phase));
        _operatorText.text = text.GetFormatText(Text_ID.UI_Operator, turnOwner.ID, curOperator.ID);
    }

    public void ShowPlayers(Player player1, Player player2)
    {
        var text = TextData.Instance;
        _player1Text.text = text.GetFormatText(Text_ID.UI_PlayerInfo, player1.ID, player1.LifePoint);
        _player2Text.text = text.GetFormatText(Text_ID.UI_PlayerInfo, player2.ID, player2.LifePoint);
    }

    public void ShowCard(Card card)
    {
        if (card == null)
        {
            _cardNameText.text = TextData.Instance.GetText(Text_ID.UI_NoCard);
            _cardInfoText.text = "";
            return;
        }
        if (card.Face == CardFace.FaceDown && card.Owner == _gameState.CurOpponent)
        {
            _cardNameText.text = TextData.Instance.GetText(Text_ID.UI_HiddenCard);
            _cardInfoText.text = GetPlaceText(card);
            return;
        }
        var text = TextData.Instance;
        var monster = card.Monster;
        var lines = new List<string>();
        if (monster != null)
        {
            lines.Add(text.GetFormatText(Text_ID.UI_MonsterType,
                text.GetEnumText(card.CardType), monster.Level, text.GetEnumText(monster.Attribute), text.GetEnumText(monster.Type)));
            lines.Add(text.GetFormatText(Text_ID.UI_MonsterStat, monster.Atk, monster.Def));
        }
        else
        {
            lines.Add(text.GetEnumText(card.CardType));
        }
        if (card.HasEffect)
        {
            lines.Add(text.GetFormatText(Text_ID.UI_EffectSpeed, card.EffectSpeed));
        }

        string place = GetPlaceText(card);
        if (card.OnField)
        {
            place += " " + text.GetEnumText(card.Face);
            if (monster != null) place += text.GetEnumText(monster.Position);
        }
        lines.Add(place);

        _cardNameText.text = card.Name;
        _cardInfoText.text = string.Join("\n", lines);
    }

    string GetPlaceText(Card card)
    {
        var text = TextData.Instance;
        return text.GetFormatText(Text_ID.UI_CardPlace, card.Owner.ID, text.GetEnumText(card.Zone.type));
    }

    public void ShowActions(IReadOnlyList<IPlayerAction> actions, IPlayerAction focused)
    {
        while (_actionButtons.Count < actions.Count)
        {
            var button = Instantiate(_actionButtonPrefab, _actionRoot);
            button.Clicked += OnActionClicked;
            _actionButtons.Add(button);
        }
        for (int i = 0; i < _actionButtons.Count; ++i)
        {
            if (i < actions.Count)
            {
                _actionButtons[i].Show(actions[i], GetActionLabel(actions[i]), actions[i] == focused);
            }
            else
            {
                _actionButtons[i].Hide();
            }
        }
    }

    string GetActionLabel(IPlayerAction action)
    {
        string label = TextData.Instance.GetEnumText(action.Type);
        return action is Action_Activate activate ? $"{label}「{activate.ActiveCard.Name}」" : label;
    }

    public void SetButtons(bool canNextPhase)
    {
        _nextPhaseButton.interactable = canNextPhase;
    }

    void OnNextPhaseClicked()
    {
        _interaction.NextPhase();
    }

    void OnActionClicked(IPlayerAction aciton)
    {
        _interaction.SetSelectTarget(aciton);
    }
}
