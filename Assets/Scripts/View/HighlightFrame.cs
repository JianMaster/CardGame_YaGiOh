using DG.Tweening;
using UnityEngine;
public enum HighlightType
{
    None,
    Target,
    Selected,
}
public class HighlightFrame : MonoBehaviour
{
    [SerializeField] SpriteRenderer _renderer;
    [SerializeField] Color _targetColor = new(0.3f, 0.9f, 0.45f);
    [SerializeField] Color _selectedColor = new(1f, 0.8f, 0.1f);

    HighlightType _type;
    public HighlightType Type => _type;
    Vector3 _defaultScale;
    Tween _tween;

    void Start()
    {
        _defaultScale = transform.localScale;
    }

    public void Show(HighlightType type)
    {
        _type = type;
        _renderer.enabled = type != HighlightType.None;
        _renderer.color = type == HighlightType.Selected ? _selectedColor : _targetColor;
        if (type == HighlightType.None && _tween != null)
        {
            _tween.Kill();
            _tween = null;
        }
    }

    void Update()
    {
        if (_tween == null && _type == HighlightType.Target)
        {
            _tween = transform.DOScale(_defaultScale * 1.1f, 0.5f).OnComplete(
                () => transform.DOScale(_defaultScale, 0.5f).OnComplete(
                    () => _tween = null));
        }
    }
}
