using System.Collections.Generic;
using UnityEngine;

public class InventoryPopupUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private GameObject inventorySlotPrefab;

    public void RefreshInventory()
    {
        foreach (Transform child in inventoryGrid)
        {
            Destroy(child.gameObject);
        }

        Dictionary<ItemData, int> itemCounts = new();

        foreach (ItemData item in inventory.items)
        {
            if (itemCounts.ContainsKey(item))
                itemCounts[item]++;
            else
                itemCounts[item] = 1;
        }

        foreach (KeyValuePair<ItemData, int> entry in itemCounts)
        {
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryGrid);

            InventorySlotUI slotUI = slot.GetComponent<InventorySlotUI>();
            slotUI.Setup(entry.Key, entry.Value);
        }
    }
}