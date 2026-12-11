using UnityEngine;

[CreateAssetMenu(menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;

    [TextArea]
    public string description;

    public Sprite icon;

    public int minBuyPrice;
    public int maxBuyPrice;

    public int minSellPrice;
    public int maxSellPrice;

    [Range(0f, 1f)]
    public float rarity;

    [Range(0f, 1f)]
    public float suspicion;
}