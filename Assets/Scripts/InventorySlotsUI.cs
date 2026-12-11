using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;

    public void Setup(ItemData item, int count)
    {
        itemIcon.sprite = item.icon;
        itemIcon.preserveAspect = true;

        itemNameText.text = item.itemName + " x" + count;
    }
}