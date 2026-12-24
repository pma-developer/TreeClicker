using Data;
using Utils;

public class InventoryData
{
    private const int Capacity = 12;

    public readonly ReactiveList<ItemId?> Items = new();
    public readonly ReactiveProperty<ItemId?> LatestDrop = new();

    public readonly ReactiveProperty<int?> SelectedSlot = new();

    public bool IsFull => !Items.IndexOf(null).HasValue;

    public InventoryData()
    {
        for (int i = 0; i < Capacity; i++)
            Items.Add(null);
    }

    public bool TryAddItem(ItemId id)
    {
        int? slot = Items.IndexOf(null);
        if (!slot.HasValue)
            return false;

        Items[slot.Value] = id;
        return true;
    }

    public void SelectSlot(int index)
    {
        SelectedSlot.Value = Items[index].HasValue ? index : null;
    }

    public void ClearSelection() => SelectedSlot.Value = null;

    public void Reset()
    {
        ClearSelection();
        for (int i = 0; i < Items.Count; i++)
            Items[i] = null;

        LatestDrop.Value = null;
    }
}
