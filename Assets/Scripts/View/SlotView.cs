using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SlotView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] HighlightFrame _highlight;

    public Zone Zone { get; private set; }
    public event Action<Zone> Clicked;

    public void Init(Zone zone)
    {
        Zone = zone;
    }

    public void SetHighlight(HighlightType type)
    {
        _highlight.Show(type);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Clicked?.Invoke(Zone);
    }
}
