using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TreeView : MonoBehaviour, IPointerClickHandler
{
    public event Action<Vector2> Clicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Clicked?.Invoke(eventData.position);
    }
}
