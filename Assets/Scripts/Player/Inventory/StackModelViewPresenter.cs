using UnityEngine;
using System.Collections.Generic;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// This class presents items of an inventory as 3D models defined in the item data.
    /// </summary>
    public class StackModelViewInventoryPresenter : InventoryPresenter
    {
        [SerializeField]
        private ItemPresenter itemPresenterPrefab;
        [SerializeField]
        private float horizontalDistance = 1f;
        [SerializeField]
        private float verticalDistance = 1f;
        [SerializeField]
        private int horizontalCount = 5;
        [SerializeField]
        private int verticalCount = 2;

        private Dictionary<string, ItemPresenter> objectIDs = new();

        private void Start()
        {
            PresentInventory();
        }

        public override void PresentInventory()
        {
            Item[] items = inventory.GetSortedItems();
            for (int i = 0; i < items.Length; i++)
            {
                if (!objectIDs.ContainsKey(items[i].ItemName))
                {   
                    ItemPresenter itemPresenter = Instantiate<ItemPresenter>(itemPresenterPrefab);
                    objectIDs.Add(items[i].ItemName, itemPresenter);
                    itemPresenter.transform.SetParent(transform);
                    itemPresenter.transform.localPosition = new Vector3(i % horizontalCount * horizontalDistance, Mathf.Floor(i / horizontalCount) * verticalDistance, 0f);
                    itemPresenter.PresentItem(items[i]);
                }
                else
                {
                    objectIDs[items[i].ItemName].PresentItem(items[i]);
                }
            }
            for(int i = 0; i < verticalCount; i++)
            {
                for(int j = 0; j < horizontalCount; j++)
                {
                    
                }
            }
        }
    }
}
