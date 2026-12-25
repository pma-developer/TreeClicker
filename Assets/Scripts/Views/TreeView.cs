using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class TreeView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private SpriteRenderer _artwork;

    private const float RecoilDistance = 0.14f;
    private Vector3 _restPosition;
    private Sequence _shake;

    public event Action<Vector2> Clicked;

    private void Awake() => _restPosition = _artwork.transform.localPosition;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        float direction = eventData.pointerPressRaycast.worldPosition.x < transform.position.x ? 1f : -1f;
        Shake(direction);
        Clicked?.Invoke(eventData.position);
    }

    private void Shake(float direction)
    {
        _shake?.Kill();
        var artwork = _artwork.transform;
        float offset = direction * RecoilDistance;
        _shake = DOTween.Sequence()
            .Append(artwork.DOLocalMoveX(_restPosition.x + offset, 0.045f).SetEase(Ease.OutQuad))
            .Append(artwork.DOLocalMoveX(_restPosition.x - offset * 0.4f, 0.085f).SetEase(Ease.InOutSine))
            .Append(artwork.DOLocalMoveX(_restPosition.x, 0.09f).SetEase(Ease.InOutSine))
            .OnKill(() => _shake = null);
    }

    private void OnDisable()
    {
        _shake?.Kill();
        _artwork.transform.localPosition = _restPosition;
    }
}
