using UnityEngine;
using UnityEngine.UI;

public class CollectionPopupView : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _backdropButton;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private CollectionItemView _itemPrefab;

    public event System.Action Closed;

    public void AddItem(ItemConfig item)
    {
        Instantiate(_itemPrefab, _scrollRect.content).SetItem(item);
    }

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(Close);
        _backdropButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(Close);
        _backdropButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        _scrollRect.StopMovement();
        _scrollRect.content.anchoredPosition = Vector2.zero;
    }

    private void Close()
    {
        Closed?.Invoke();
        gameObject.SetActive(false);
    }
}
