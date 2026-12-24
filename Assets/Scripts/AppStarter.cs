using Controllers;
using UnityEngine;

public class AppStarter : MonoBehaviour
{
    [SerializeField] private MainScreenView _mainScreenView;

    private MainScreenController _mainScreenController;

    private void Awake()
    {
        _mainScreenController = new MainScreenController(_mainScreenView, new PlayerResourcesData());
    }

    private void OnDestroy()
    {
        _mainScreenController?.Dispose();
    }
}
