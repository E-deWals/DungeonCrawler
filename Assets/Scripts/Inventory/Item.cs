using UnityEngine;

public class Item
{
    public string itemName = "New Item";
    public Sprite icon = null;

    public Item(ItemData itemData)
    {
        this.itemName = itemData.itemName;
        this.icon = itemData.icon;
    }
    
}
