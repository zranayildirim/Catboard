using UnityEngine;

[CreateAssetMenu(menuName = "Game/Customer")]
public class CustomerData : ScriptableObject
{
    public string customerName;

    [TextArea]
    public string[] possibleDialogues;

    [Range(0f, 1f)]
    public float copChanceModifier;

    [Range(0f, 1f)]
    public float aggressiveness;

    public Sprite portrait;
}