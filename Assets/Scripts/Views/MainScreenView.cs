using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

public class MainScreenView : MonoBehaviour
{
    [SerializeField] private TMP_Text _logsText;
    [SerializeField] private TMP_Text _statsText;
    [SerializeField] private Button _playAgainButton;
    [SerializeField] private Button _inventoryButton;
    [SerializeField] private Button _collectionButton;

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
        _statsText.text = $"{logsPerClick} {TextUtils.LogSprite} per click     Drop chance {dropChance}%";
    }

    public void SetProgress(int logs, int goal, bool goalReached)
    {
        _playAgainButton.gameObject.SetActive(goalReached);
        _logsText.text = $"{logs} / {goal} {TextUtils.LogSprite}";
    }
}
