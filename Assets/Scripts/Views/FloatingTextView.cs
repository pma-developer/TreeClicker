using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FloatingTextView : MonoBehaviour
{
    private readonly Stack<TMP_Text> _available = new();
    private TMP_Text _template;

    private void Awake()
    {
        _template = GetComponentInChildren<TMP_Text>(true);
    }

    public TMP_Text Show(string text, Vector2 screenPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, screenPosition, null, out var position);

        var label = _available.Count > 0 ? _available.Pop() : Instantiate(_template, transform);
        label.rectTransform.anchoredPosition = position + Vector2.up * 26f;
        label.text = text;
        label.alpha = 1f;
        label.gameObject.SetActive(true);
        return label;
    }

    public void Release(TMP_Text label)
    {
        if (label == null)
            return;

        label.gameObject.SetActive(false);
        _available.Push(label);
    }
}
