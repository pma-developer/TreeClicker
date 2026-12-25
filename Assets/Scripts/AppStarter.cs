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
    [SerializeField] private FloatingTextView _floatingTextView;
    [SerializeField] private SoundConfig _soundConfig;
    [SerializeField] private AudioSource _audioSource;

    private readonly CompositeDisposable _controllers = new();

    private void Awake()
    {
        var resources = new PlayerResourcesData(_gameConfig.LogGoal);
        var inventory = new InventoryData();
        var sounds = new SoundController(_audioSource, _soundConfig);
        sounds.AddTo(_controllers);
        var floatingText = new FloatingTextController(_floatingTextView);
        floatingText.AddTo(_controllers);
        var game = new GameController(_treeView, _mainScreenView, resources, inventory, _gameConfig);
        game.AddTo(_controllers);
        new InventoryPopupController(_mainScreenView, _inventoryPopupView, inventory, _gameConfig.Items, resources, game, sounds)
            .AddTo(_controllers);
        new CollectionPopupController(_mainScreenView, _collectionPopupView, _gameConfig.Items, sounds)
            .AddTo(_controllers);
        new MainScreenController(_mainScreenView, _treeView, resources, inventory, _gameConfig.Items, floatingText, game, sounds)
            .AddTo(_controllers);
    }

    private void OnDestroy()
    {
        _controllers.Dispose();
    }
}
