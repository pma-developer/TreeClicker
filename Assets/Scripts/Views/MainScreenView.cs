using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainScreenView : MonoBehaviour
{
    [SerializeField] private TMP_Text _logsText;
    [SerializeField] private TMP_Text _latestDropText;
    [SerializeField] private Button _playAgainButton;
    [SerializeField] private Button _inventoryButton;

    public event Action PlayAgainClicked;
    public event Action InventoryClicked;

    private void OnEnable()
    {
        _playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        _inventoryButton.onClick.AddListener(OnInventoryClicked);
    }

    private void OnDisable()
    {
        _playAgainButton.onClick.RemoveListener(OnPlayAgainClicked);
        _inventoryButton.onClick.RemoveListener(OnInventoryClicked);
    }

    private void OnPlayAgainClicked()
    {
        PlayAgainClicked?.Invoke();
    }

    private void OnInventoryClicked()
    {
        InventoryClicked?.Invoke();
    }

    public void SetLatestDrop(ItemConfig item)
    {
        _latestDropText.text = item == null ? string.Empty : $"{item.Rarity} {item.DisplayName} found!";
    }

    public void SetProgress(int logs, int goal, bool goalReached)
    {
        _playAgainButton.gameObject.SetActive(goalReached);
        _logsText.text = $"{logs} / {goal} <sprite=\"logs\" index=0>";
    }
}
