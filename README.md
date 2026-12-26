# TreeClicker

Click the tree to gather logs and reach the goal. Each click can also drop an item.

Open the project in Unity 6000.6.4f1, load `Assets/Scenes/SampleScene.unity`, and press **Play**.

| Gather logs and find items | Equip or sell items |
| --- | --- |
| ![A rare axe drops while gathering logs](Screenshots/gameplay.png) | ![An epic axe and its bonuses in the inventory](Screenshots/inventory.png) |

## Architecture

Data classes hold game state. Controllers handle gameplay and update views. ScriptableObjects define game settings and items.

## Add an item

In `Assets/Configs/ItemsConfig.asset`, add an entry to **Items**. Set a unique ID, display name, rarity, icon, bonuses, and sell price. The item automatically joins the drop pool and collection.
