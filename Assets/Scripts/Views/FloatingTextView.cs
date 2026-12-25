using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FloatingTextView : MonoBehaviour
{
    [SerializeField] private TMP_Text _textPrefab;
    [SerializeField] private RectTransform _warningSpawn;
    [SerializeField] private RectTransform _notificationSpawn;
    [SerializeField] private float _notificationFontSize = 19f;

    private readonly Stack<TMP_Text> _available = new();

    public TMP_Text CreateWarning() => CreateLabel(_warningSpawn);
    public TMP_Text CreateNotification() => CreateLabel(_notificationSpawn);

    private TMP_Text CreateLabel(RectTransform spawn)
    {
        var label = Instantiate(_textPrefab, spawn);
        label.rectTransform.sizeDelta = spawn.rect.size;
        label.fontSize = _notificationFontSize;
        return label;
    }

    public TMP_Text Show(string text, Vector2 screenPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform, screenPosition, null, out var position);

        var label = _available.Count > 0 ? _available.Pop() : Instantiate(_textPrefab, transform);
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
