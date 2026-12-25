using UnityEngine;
using UnityEngine.UI;

public sealed class PixelButton : Button
{
    [SerializeField] private Sprite _pressedSprite;
    [SerializeField] private Sprite _disabledSprite;

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        if (image == null)
            return;

        image.overrideSprite = state switch
        {
            SelectionState.Pressed => _pressedSprite,
            SelectionState.Disabled => _disabledSprite,
            _ => null
        };
    }

    protected override void InstantClearState()
    {
        base.InstantClearState();
        if (image != null)
            image.overrideSprite = null;
    }
}
