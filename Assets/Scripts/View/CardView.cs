using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class CardView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    const float DEFALUT_ORDER = -0.1f;
    [SerializeField] GameObject _front;
    [SerializeField] GameObject _back;
    [SerializeField] SpriteRenderer _frame;
    [SerializeField] HighlightFrame _highlight;
    [SerializeField] SortingGroup _sortingGroup;
    [SerializeField] TextMesh _nameText;
    [SerializeField] TextMesh _typeText;
    [SerializeField] TextMesh _levelText;
    [SerializeField] TextMesh _statText;
    [SerializeField] Color _monsterColor;
    [SerializeField] Color _spellColor;
    [SerializeField] Color _trapColor;

    Card _card;
    public Card Card => _card;
    public HighlightType HighlightType => _highlight.Type;
    public event Action<CardView> Clicked;
    public event Action<CardView> PointerEnter;
    public event Action<CardView> PointerExit;

    public void Init(Card card)
    {
        _card = card;
        name = $"Player{card.Owner.ID}_Card_{card.ID}";

        var text = TextData.Instance;
        var monster = card.Monster;
        _nameText.text = card.Name;
        _frame.color = card.CardType switch
        {
            CardType.Monster => _monsterColor,
            CardType.Spell => _spellColor,
            _ => _trapColor,
        };
        _typeText.text = card.IsMonster ?
        $"{text.GetEnumText(monster.Attribute)}/{text.GetEnumText(monster.Type)}" :
        text.GetEnumText(card.CardType);
        _levelText.text = card.IsMonster ? $"★{monster.Level}" : "";
        _statText.text = card.IsMonster ? $"{monster.Atk}/{monster.Def}" : "";
        ShowFront(card.IsFront);
    }

    public void SetMonsterPosition(Card_Monster monster)
    {
        if (_card.IsMonster)
            transform.rotation = Quaternion.Euler(0, 0, monster.Position == MonterPosition.Attack ? 0 : 90);
    }

    public void ShowFront(bool isFront)
    {
        _front.SetActive(isFront);
        _back.SetActive(!isFront);
    }

    public void PlaceCard(Vector3 postion)
    {
        transform.position = new Vector3(postion.x, postion.y, DEFALUT_ORDER);
    }

    public void SetHighlight(HighlightType type)
    {
        _highlight.Show(type);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || _card.Zone.type == ZoneType.Deck) return;
        Clicked?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PointerEnter?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PointerExit?.Invoke(this);
    }
}
