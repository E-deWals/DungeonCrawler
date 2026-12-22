using UnityEngine;
using System.Collections.Generic;

namespace Inventory
{
    public class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject slotPrefab;
        [SerializeField] private int slotCount;
        [SerializeField] private ItemPresenter itemPrefab;
        [SerializeField] private InputHandler inputHandler;

        private void Start()
        {
            SingletonPlayerInventory.Instance.inventory.onItemsChanged += UpdateInventory;
            inputHandler.onI += ToggleInventoryUI;
        }

        private void OnDisable()
        {
            SingletonPlayerInventory.Instance.inventory.onItemsChanged -= UpdateInventory;
            inputHandler.onI -= ToggleInventoryUI;
        }
        private void UpdateInventory(Item[] items)
        {
            //destroys all panels so no more pannels get created when adding item
            for (int i = 0; i < inventoryPanel.transform.childCount; i++)
            {
                Destroy(inventoryPanel.transform.GetChild(i).gameObject);
            }

            for (int i = 0; i < slotCount; i++)
            {
                GameObject slot = Instantiate(slotPrefab, inventoryPanel.transform);
                if (i < items.Length && items.Length > 0)
                {
                    ItemPresenter item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    item.PresentItem(items[i]);
                }
            }
        }

        public void ToggleInventoryUI()
        {
            inventoryPanel.gameObject.SetActive(!inventoryPanel.activeSelf);
        }


    }
}