using Controllers;
using ScriptableObjects;
using UnityEngine;
using Utils;

public class AppStarter : MonoBehaviour
{
    [SerializeField] private GameConfig _gameConfig;
    [SerializeField] private MainScreenView _mainScreenView;
    [SerializeField] private TreeView _treeView;

    private readonly CompositeDisposable _controllers = new();

    private void Awake()
    {
        var resources = new PlayerResourcesData(_gameConfig.LogGoal);
        new GameController(_treeView, _mainScreenView, resources).AddTo(_controllers);
        new MainScreenController(_mainScreenView, resources).AddTo(_controllers);
    }

    private void OnDestroy()
    {
        _controllers.Dispose();
    }
}
