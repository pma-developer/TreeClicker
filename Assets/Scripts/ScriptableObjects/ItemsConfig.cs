using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using UnityEngine;

[CreateAssetMenu(menuName = "Tree Clicker/Items Config")]
public class ItemsConfig : ScriptableObject
{
    [SerializeField] private ItemConfig[] items;

    public IReadOnlyList<ItemConfig> Items => Array.AsReadOnly(items);

    public ItemConfig GetItem(ItemId id) => items.Single(item => item.Id.Equals(id));

    public ItemId GetRandomItemId(Rarity rarity)
    {
        var candidates = Array.FindAll(items, item => item.Rarity == rarity);
        return candidates[UnityEngine.Random.Range(0, candidates.Length)].Id;
    }
}

[Serializable]
public class ItemConfig
{
    [SerializeField] private int id;
    [SerializeField] private string displayName;
    [SerializeField] private Rarity rarity;
    [SerializeField] private Sprite icon;
    [SerializeField] private int logsPerClickBonus;
    [SerializeField] private int dropChanceBonus;
    [SerializeField] private int sellPrice;

    public ItemId Id => new(id);
    public string DisplayName => displayName;
    public Rarity Rarity => rarity;
    public Sprite Icon => icon;
    public int LogsPerClickBonus => logsPerClickBonus;
    public int DropChanceBonus => dropChanceBonus;
    public int SellPrice => sellPrice;
}
