using Utils;

namespace Controllers
{
    public class GameController : IDisposable
    {
        private readonly TreeView _treeView;
        private readonly MainScreenView _mainScreenView;
        private readonly PlayerResourcesData _resources;

        public GameController(TreeView treeView, MainScreenView mainScreenView, PlayerResourcesData resources)
        {
            _treeView = treeView;
            _mainScreenView = mainScreenView;
            _resources = resources;

            _treeView.Clicked += ChopTree;
            _mainScreenView.PlayAgainClicked += PlayAgain;
        }

        private void ChopTree()
        {
            if (!_resources.GoalReached)
                _resources.Logs.Value++;
        }

        private void PlayAgain()
        {
            _resources.Logs.Value = 0;
        }

        public void Dispose()
        {
            _treeView.Clicked -= ChopTree;
            _mainScreenView.PlayAgainClicked -= PlayAgain;
        }
    }
}
