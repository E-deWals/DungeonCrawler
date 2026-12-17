using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// Todo: finish this class, then replace this header with your own class description.
    /// </summary>
    public class IconViewItemPresenter : ItemPresenter
    {
        public Image icon;
        private Item currentItem;
        public override void PresentItem(Item item)
        {
            //todo: implement this method to present the item as an icon
            //in the grid
            icon.sprite = item.itemIcon;
            currentItem = item;
        }

        public void DisplayItemInfo()
        {
            //todo: display the item info by modifying ItemInfoDisplayer.itemInfo
            ItemInfoDisplayer.itemInfo = currentItem.ItemName + "\n" + "Attack: " + currentItem.Attack + "\n" + "Defense: " + currentItem.Defense;

        }

        public void ClearItemInfo()
        {
            ItemInfoDisplayer.itemInfo = "";
        }
    }
}
