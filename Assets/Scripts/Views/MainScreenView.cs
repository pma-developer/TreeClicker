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
    [SerializeField] private Button _collectionButton;

    private string _stats;
    private string _latestDrop;
    private bool _inventoryFull;

    public event Action PlayAgainClicked;
    public event Action InventoryClicked;
    public event Action CollectionClicked;

    private void OnEnable()
    {
        _playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        _inventoryButton.onClick.AddListener(OnInventoryClicked);
        _collectionButton.onClick.AddListener(OnCollectionClicked);
    }

    private void OnDisable()
    {
        _playAgainButton.onClick.RemoveListener(OnPlayAgainClicked);
        _inventoryButton.onClick.RemoveListener(OnInventoryClicked);
        _collectionButton.onClick.RemoveListener(OnCollectionClicked);
    }

    private void OnPlayAgainClicked()
    {
        PlayAgainClicked?.Invoke();
    }

    private void OnInventoryClicked()
    {
        InventoryClicked?.Invoke();
    }

    private void OnCollectionClicked()
    {
        CollectionClicked?.Invoke();
    }

    public void SetStats(int logsPerClick, int dropChance)
    {
        _stats = $"Logs per click {logsPerClick}     Drop chance {dropChance}%";
        UpdateStatus();
    }

    public void SetInventoryFull(bool full)
    {
        _inventoryFull = full;
        UpdateStatus();
    }

    public void SetLatestDrop(ItemConfig item)
    {
        _latestDrop = item == null ? string.Empty : $"{item.Rarity} {item.DisplayName} found!";
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        string warning = _inventoryFull ? "Inventory full — free a slot to resume drops." : string.Empty;
        _latestDropText.text = $"{warning}\n{_stats}\n{_latestDrop}";
    }

    public void SetProgress(int logs, int goal, bool goalReached)
    {
        _playAgainButton.gameObject.SetActive(goalReached);
        _logsText.text = $"{logs} / {goal} <sprite=\"logs\" index=0>";
    }
}
