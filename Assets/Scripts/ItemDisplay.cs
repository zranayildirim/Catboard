using UnityEngine;

public class ItemDisplay : MonoBehaviour
{
    [SerializeField] private SpriteRenderer itemSpriteRenderer;

    public void ShowItem(ItemData itemData)
    {
        if (itemData == null || itemData.icon == null)
        {
            itemSpriteRenderer.gameObject.SetActive(false);
            return;
        }

        itemSpriteRenderer.sprite = itemData.icon;
        itemSpriteRenderer.gameObject.SetActive(true);
    }

    public void HideItem()
    {
        itemSpriteRenderer.gameObject.SetActive(false);
    }
}