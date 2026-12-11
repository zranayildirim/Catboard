using System.Collections.Generic;
using UnityEngine;

public class CounterDisplay : MonoBehaviour
{
    [SerializeField] private Transform[] displaySlots;

    private readonly List<GameObject> spawnedDisplays = new();

    public void RefreshDisplay(List<ItemData> inventoryItems)
    {
        ClearDisplay();

        int startIndex = Mathf.Max(0, inventoryItems.Count - displaySlots.Length);
        int slotIndex = 0;

        for (int i = startIndex; i < inventoryItems.Count; i++)
        {
            ItemData item = inventoryItems[i];

            GameObject newDisplay = new GameObject(item.itemName);
            SpriteRenderer sr = newDisplay.AddComponent<SpriteRenderer>();

            sr.sprite = item.icon;
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 1;

            newDisplay.transform.position = displaySlots[slotIndex].position;
            newDisplay.transform.localScale = displaySlots[slotIndex].localScale;

            spawnedDisplays.Add(newDisplay);
            slotIndex++;
        }
    }

    private void ClearDisplay()
    {
        foreach (GameObject obj in spawnedDisplays)
        {
            Destroy(obj);
        }

        spawnedDisplays.Clear();
    }
}