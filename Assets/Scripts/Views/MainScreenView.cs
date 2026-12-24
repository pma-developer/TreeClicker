using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainScreenView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TMP_Text _logsText;

    public event Action TreeClicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            TreeClicked?.Invoke();
    }

    public void SetLogs(int logs)
    {
        _logsText.text = $"{logs} / 500 <sprite=\"logs\" index=0>";
    }
}
