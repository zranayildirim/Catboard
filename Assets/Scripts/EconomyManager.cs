using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public int Money { get; private set; } = 100;

    public bool CanAfford(int amount)
    {
        return Money >= amount;
    }

    public void AddMoney(int amount)
    {
        Money += amount;
    }

    public bool TrySpendMoney(int amount)
    {
        if (Money < amount)
            return false;

        Money -= amount;
        return true;
    }
}
