using DG.Tweening;
using TMPro;
using UnityEngine;
using Utils;

namespace Controllers
{
    public class FloatingTextController : IDisposable
    {
        private const float Duration = 0.95f;
        private const float Rise = 78f;

        private readonly FloatingTextView _view;
        private readonly TMP_Text _notification;
        private readonly TMP_Text _warning;

        public FloatingTextController(FloatingTextView view)
        {
            _view = view;
            _warning = view.CreateWarning();
            _notification = view.CreateNotification();
        }

        public void Show(string text, Vector2 screenPosition)
        {
            var label = _view.Show(text, screenPosition);
            var rect = label.rectTransform;
            DOTween.Sequence()
                .SetTarget(this)
                .SetAutoKill()
                .Append(rect.DOAnchorPosY(rect.anchoredPosition.y + Rise, Duration).SetEase(Ease.OutQuad))
                .Join(label.DOFade(0f, Duration).SetEase(Ease.InQuad))
                .OnKill(() => _view.Release(label));
        }

        public void ShowNotification(string text)
        {
            _notification.DOKill();
            _notification.text = text;
            _notification.alpha = 0f;
            _notification.gameObject.SetActive(true);
            DOTween.Sequence()
                .SetTarget(_notification)
                .Append(_notification.DOFade(1f, 0.15f))
                .AppendInterval(1.4f)
                .Append(_notification.DOFade(0f, 0.65f).SetEase(Ease.InQuad))
                .OnComplete(() => _notification.gameObject.SetActive(false));
        }

        public void SetWarning(string text)
        {
            _warning.DOKill();
            _warning.gameObject.SetActive(!string.IsNullOrEmpty(text));
            if (_warning.gameObject.activeSelf)
            {
                _warning.text = text;
                _warning.alpha = 0f;
                _warning.DOFade(1f, 0.2f);
            }
        }

        public void Clear()
        {
            DOTween.Kill(this);
            _notification.DOKill();
            _notification.gameObject.SetActive(false);
            SetWarning(null);
        }

        public void Dispose()
        {
            DOTween.Kill(this);
            _notification.DOKill();
            _warning.DOKill();
        }
    }
}
