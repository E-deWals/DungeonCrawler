using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")] // makes it easy to create and store in the asset file
public class ItemData : ScriptableObject
{
    public string itemName = "New Item";
    public Sprite icon = null;

    public Item CreateItem()
    {
        return new Item(this);
    }
}
