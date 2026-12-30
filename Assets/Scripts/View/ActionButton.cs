using System;
using UnityEngine;
using UnityEngine.UI;

public class ActionButton : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] Text _label;
    [SerializeField] Color _normalColor;
    [SerializeField] Color _focusedColor;

    IPlayerAction _action;
    public event Action<IPlayerAction> Clicked;

    void Awake()
    {
        _button.onClick.AddListener(() => Clicked?.Invoke(_action));
    }

    public void Show(IPlayerAction action, string label, bool focused)
    {
        _action = action;
        _label.text = label;
        _button.image.color = focused ? _focusedColor : _normalColor;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
