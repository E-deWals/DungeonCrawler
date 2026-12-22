using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class ItemIconPresenter : ItemPresenter
    {
        [SerializeField] private Image image;
        public override void PresentItem(Item item)
        {
            image.sprite = item.icon;
        }
    }
}