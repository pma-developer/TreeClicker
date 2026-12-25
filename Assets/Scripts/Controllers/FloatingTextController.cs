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
        private readonly TreeView _tree;
        private readonly PlayerResourcesData _resources;
        private readonly IDisposable _logsSubscription;

        public FloatingTextController(FloatingTextView view, TreeView tree, PlayerResourcesData resources)
        {
            _view = view;
            _tree = tree;
            _resources = resources;
            _tree.Clicked += ShowLogs;
            _logsSubscription = resources.Logs.Subscribe(ClearOnRestart);
        }

        private void ShowLogs(Vector2 screenPosition)
        {
            if (!_resources.GoalReached)
                Show($"+{_resources.Stats.Value.LogsPerClick}", screenPosition);
        }

        public void Show(string text, Vector2 screenPosition)
        {
            TMP_Text label = _view.Show(text, screenPosition);
            var rect = label.rectTransform;
            DOTween.Sequence()
                .SetTarget(this)
                .SetAutoKill()
                .Append(rect.DOAnchorPosY(rect.anchoredPosition.y + Rise, Duration).SetEase(Ease.OutQuad))
                .Join(label.DOFade(0f, Duration).SetEase(Ease.InQuad))
                .OnKill(() => _view.Release(label));
        }

        private void ClearOnRestart(int logs)
        {
            if (logs == 0)
                DOTween.Kill(this);
        }

        public void Dispose()
        {
            _tree.Clicked -= ShowLogs;
            _logsSubscription.Dispose();
            DOTween.Kill(this);
        }
    }
}
