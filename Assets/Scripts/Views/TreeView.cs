using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TreeView : MonoBehaviour, IPointerClickHandler
{
    public event Action Clicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Clicked?.Invoke();
    }
}
