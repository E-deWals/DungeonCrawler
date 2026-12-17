using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace CMGTSA.Inventory
{
    /// <summary>
    /// This is a dummy strategy class, it just convert the item list to an array
    /// and return it without any sorting.
    /// </summary>
    public class DefenseHighLowSortingStrategy : ItemSortingStrategy
    {
        public override Item[] GetSortedItems(List<Item> items)
        {
            return items.OrderByDescending(items=>items.Defense).ToArray();
        }
    }
}
