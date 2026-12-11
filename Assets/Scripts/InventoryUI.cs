using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPopup;
    [SerializeField] private InventoryPopupUI inventoryPopupUI;

    private void Awake()
    {
        inventoryPopup.SetActive(false);
    }

    public void OpenInventory()
    {
        inventoryPopup.SetActive(true);
        inventoryPopupUI.RefreshInventory();
    }

    public void CloseInventory()
    {
        inventoryPopup.SetActive(false);
    }
}