using Data;
using Utils;

namespace Controllers
{
    public class CollectionPopupController : IDisposable
    {
        private readonly SoundController _sounds;
        private readonly MainScreenView _mainScreen;
        private readonly CollectionPopupView _popup;

        public CollectionPopupController(MainScreenView mainScreen, CollectionPopupView popup, ItemsConfig itemsConfig,
            SoundController sounds)
        {
            _sounds = sounds;
            _mainScreen = mainScreen;
            _popup = popup;

            foreach (var item in itemsConfig.Items)
                _popup.AddItem(item);

            _mainScreen.CollectionClicked += _popup.Open;
            _mainScreen.CollectionClicked += PlayClick;
            _popup.Closed += PlayClick;
        }

        private void PlayClick() => _sounds.Play(SoundType.Click);

        public void Dispose()
        {
            _mainScreen.CollectionClicked -= _popup.Open;
            _mainScreen.CollectionClicked -= PlayClick;
            _popup.Closed -= PlayClick;
        }
    }
}
