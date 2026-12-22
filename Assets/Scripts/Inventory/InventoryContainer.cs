using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

namespace Inventory
{
    public class InventoryContainer : MonoBehaviour
    {
        [SerializeField] private List<ItemData> startingItems;

        private List<Item> items;

        //public ESortType sortType;
        public event Action<Item[]> onItemsChanged;
        public Item[] Items => items.ToArray();

        private void Start()
        {
            GenerateInventory();
        }

        private void GenerateInventory()
        {
            items = new List<Item>();
            foreach (ItemData itemData in startingItems)
            {
                items.Add(itemData.CreateItem());
            }
            onItemsChanged?.Invoke(Items);
        }

        public void AddItem(Item item)
        {
            items.Add(item);
            onItemsChanged?.Invoke(Items);
        }

        public void RemoveItem(Item item)
        {
            items.Remove(item);
            onItemsChanged?.Invoke(Items);
        }
    }
}
