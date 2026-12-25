using Controllers;
using ScriptableObjects;
using UnityEngine;
using Utils;

public class AppStarter : MonoBehaviour
{
    [SerializeField] private GameConfig _gameConfig;
    [SerializeField] private MainScreenView _mainScreenView;
    [SerializeField] private InventoryPopupView _inventoryPopupView;
    [SerializeField] private CollectionPopupView _collectionPopupView;
    [SerializeField] private TreeView _treeView;

    private readonly CompositeDisposable _controllers = new();

    private void Awake()
    {
        var resources = new PlayerResourcesData(_gameConfig.LogGoal);
        var inventory = new InventoryData();
        new GameController(_treeView, _mainScreenView, resources, inventory, _gameConfig).AddTo(_controllers);
        var floatingText = GetComponentInChildren<FloatingTextView>();
        new FloatingTextController(floatingText, _treeView, resources).AddTo(_controllers);
        new InventoryPopupController(_mainScreenView, _inventoryPopupView, inventory, _gameConfig.Items, resources).AddTo(_controllers);
        new CollectionPopupController(_mainScreenView, _collectionPopupView, _gameConfig.Items).AddTo(_controllers);
        new MainScreenController(_mainScreenView, resources, inventory, _gameConfig.Items).AddTo(_controllers);
    }

    private void OnDestroy()
    {
        _controllers.Dispose();
    }
}
