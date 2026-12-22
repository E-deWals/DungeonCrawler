using EventBus;
using System;
using UnityEngine;

namespace Inventory
{
    public class ItemGiver : MonoBehaviour
    {
        [SerializeField] private ItemData itemData;
        [NonSerialized] public System.Random random;

        public void GiveItem()
        {
            SingletonPlayerInventory.Instance.inventory.AddItem(itemData.CreateItem());
        }
    }
}