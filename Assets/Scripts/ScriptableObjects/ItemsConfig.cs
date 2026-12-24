using System;
using UnityEditor;
using UnityEngine;

public class ItemsConfig : ScriptableObject
{
    public ItemConfig[] items;
}

[Serializable]
public class ItemConfig
{
    public int id;
    public string displayName;
    public Rarity rarity;
    public Sprite icon;
    public int logsPerClickBonus;
    public int dropChanceBonus;
    public int sellPrice;
}