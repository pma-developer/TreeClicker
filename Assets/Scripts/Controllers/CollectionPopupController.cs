using Utils;

namespace Controllers
{
    public class CollectionPopupController : IDisposable
    {
        private readonly MainScreenView _mainScreen;
        private readonly CollectionPopupView _popup;

        public CollectionPopupController(MainScreenView mainScreen, CollectionPopupView popup, ItemsConfig itemsConfig)
        {
            _mainScreen = mainScreen;
            _popup = popup;

            foreach (var item in itemsConfig.Items)
                _popup.AddItem(item);

            _mainScreen.CollectionClicked += _popup.Open;
        }

        public void Dispose()
        {
            _mainScreen.CollectionClicked -= _popup.Open;
        }
    }
}
