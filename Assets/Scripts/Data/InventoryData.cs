using Data;
using Utils;

public class InventoryData
{
    private const int Capacity = 12;

    public readonly ReactiveList<ItemId?> Items = new();
    public readonly ReactiveProperty<ItemId?> LatestDrop = new();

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

    public void Reset()
    {
        for (int i = 0; i < Items.Count; i++)
            Items[i] = null;

        LatestDrop.Value = null;
    }
}
