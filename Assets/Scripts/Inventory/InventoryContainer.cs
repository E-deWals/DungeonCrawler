using UnityEngine;
using System.Collections.Generic;
using System;

namespace Inventory
{
    public class InventoryContainer : MonoBehaviour
    {
        [SerializeField] private List<ItemData> startingItems;

        private List<Item> items;

        //public ESortType sortType;
        public event Action<List<Item>> onItemsChanged;
        public Item[] Items => items.ToArray();

        private void Awake()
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
            onItemsChanged?.Invoke(items);
        }

        public void AddItem(Item item)
        {
            items.Add(item);
            onItemsChanged?.Invoke(items);
        }

        public void RemoveItem(Item item)
        {
            items.Remove(item);
            onItemsChanged?.Invoke(items);
        }
    }
}
