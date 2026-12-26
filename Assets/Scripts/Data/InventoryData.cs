using System;
using Data;
using Utils;

public class InventoryData
{
    public readonly ReactiveList<ItemId?> Items = new();
    public readonly ReactiveList<ItemId?> Equipment = new();
    public readonly ReactiveProperty<(int Index, bool Equipped)?> SelectedSlot = new();

    public event Action<ItemId> ItemDropped;

    public bool IsFull => !Items.IndexOf(null).HasValue;
    public bool IsEquipped => SelectedSlot.Value?.Equipped == true;

    public ItemId? SelectedItem
    {
        get
        {
            if (SelectedSlot.Value is not { } slot)
                return null;

            return slot.Equipped ? Equipment[slot.Index] : Items[slot.Index];
        }
    }

    public bool CanMove => SelectedItem.HasValue &&
        (IsEquipped ? !IsFull : Equipment.IndexOf(null).HasValue);

    public InventoryData()
    {
        for (int i = 0; i < GameConstants.InventorySlotCount; i++)
            Items.Add(null);
        for (int i = 0; i < GameConstants.EquipmentSlotCount; i++)
            Equipment.Add(null);
    }

    public void AddDrop(ItemId id)
    {
        if (TryAdd(Items, id))
            ItemDropped?.Invoke(id);
    }

    private static bool TryAdd(ReactiveList<ItemId?> slots, ItemId id)
    {
        int? slot = slots.IndexOf(null);
        if (!slot.HasValue)
            return false;

        slots[slot.Value] = id;
        return true;
    }

    public void SelectSlot(int index, bool equipped)
    {
        var slots = equipped ? Equipment : Items;
        SelectedSlot.Value = slots[index].HasValue ? (index, equipped) : null;
    }

    public void ClearSelection() => SelectedSlot.Value = null;

    public void MoveSelected()
    {
        if (SelectedItem is not ItemId id)
            return;

        bool moved = IsEquipped ? TryAdd(Items, id) : TryAdd(Equipment, id);
        if (moved)
            RemoveSelected();
    }

    public void RemoveSelected()
    {
        if (SelectedSlot.Value is not var (index, equipped))
            return;
        ClearSelection();
        
        if (equipped)
            Equipment[index] = null;
        else
            Items[index] = null;
    }

    public void ClearItems()
    {
        if (!IsEquipped)
            ClearSelection();

        for (int i = 0; i < Items.Count; i++)
            Items[i] = null;
    }

    public void Reset()
    {
        ClearSelection();
        ClearItems();
        for (int i = 0; i < Equipment.Count; i++)
            Equipment[i] = null;
    }
}
