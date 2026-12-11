using System.Collections;
using UnityEngine;

public class CustomerSessionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameUI gameUI;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemDisplay itemDisplay;
    [SerializeField] private CounterDisplay counterDisplay;
    [SerializeField] private SpriteRenderer customerSpriteRenderer;

    [Header("Data")]
    [SerializeField] private CustomerData[] possibleCustomers;
    [SerializeField] private ItemData[] possibleItems;

    private CustomerData currentCustomer;
    private ItemData currentItem;

    private int currentPrice;
    private bool customerActive;
    private bool customerBuyingFromPlayer;
    private bool choiceLocked;

    private void Start()
    {
        if (customerSpriteRenderer != null)
            customerSpriteRenderer.gameObject.SetActive(false);

        StartCoroutine(CustomerLoop());
    }

    private IEnumerator CustomerLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(2f, 5f));

            SpawnCustomer();

            yield return new WaitUntil(() => customerActive == false);
        }
    }

    private void SpawnCustomer()
    {
        customerActive = true;
        choiceLocked = false;

        currentCustomer = possibleCustomers[Random.Range(0, possibleCustomers.Length)];

        if (customerSpriteRenderer != null)
        {
            customerSpriteRenderer.sprite = currentCustomer.portrait;
            customerSpriteRenderer.gameObject.SetActive(true);
        }

        customerBuyingFromPlayer = Random.value > 0.5f && inventory.items.Count > 0;

        if (customerBuyingFromPlayer)
            StartBuyRequest();
        else
            StartSellOffer();
    }

    private void StartSellOffer()
    {
        currentItem = GetRandomItemByRarity(possibleItems);
        itemDisplay.ShowItem(currentItem);

        currentPrice = Random.Range(currentItem.minBuyPrice, currentItem.maxBuyPrice + 1);

        string dialogue = currentCustomer.possibleDialogues[
            Random.Range(0, currentCustomer.possibleDialogues.Length)
        ];

        gameUI.ShowCustomerDialogue(
            dialogue +
            "\n\nItem: " + currentItem.itemName +
            "\nPrice: $" + currentPrice
        );

        gameUI.SetButtonTexts("Buy", "Refuse", "Negotiate");
        gameUI.SetButtonActions(BuyItem, RefuseDeal, Negotiate);
    }

    private void StartBuyRequest()
    {
        currentItem = inventory.items[Random.Range(0, inventory.items.Count)];
        itemDisplay.ShowItem(currentItem);

        currentPrice = Random.Range(currentItem.minSellPrice, currentItem.maxSellPrice + 1);

        gameUI.ShowCustomerDialogue(
            "I'll buy this from you.\n\nItem: " +
            currentItem.itemName +
            "\nOffer: $" + currentPrice
        );

        gameUI.SetButtonTexts("Sell", "Refuse", "Negotiate");
        gameUI.SetButtonActions(SellItem, RefuseDeal, Negotiate);
    }

    private ItemData GetRandomItemByRarity(ItemData[] items)
    {
        float totalWeight = 0f;

        foreach (ItemData item in items)
        {
            totalWeight += 1f - item.rarity;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        foreach (ItemData item in items)
        {
            currentWeight += 1f - item.rarity;

            if (randomValue <= currentWeight)
                return item;
        }

        return items[items.Length - 1];
    }

    private void BuyItem()
    {
        if (choiceLocked)
            return;

        if (!economyManager.TrySpendMoney(currentPrice))
        {
            gameUI.ShowCustomerDialogue("Not enough money.");
            return;
        }

        choiceLocked = true;
        gameUI.SetButtonsInteractable(false);

        inventory.AddItem(currentItem);
        counterDisplay.RefreshDisplay(inventory.items);

        gameUI.RefreshMoney();
        EndCustomerSession();
    }

    private void SellItem()
    {
        if (choiceLocked)
            return;

        choiceLocked = true;
        gameUI.SetButtonsInteractable(false);

        inventory.RemoveItem(currentItem);
        economyManager.AddMoney(currentPrice);

        counterDisplay.RefreshDisplay(inventory.items);
        gameUI.RefreshMoney();

        EndCustomerSession();
    }

    private void RefuseDeal()
    {
        if (choiceLocked)
            return;

        choiceLocked = true;
        gameUI.SetButtonsInteractable(false);

        EndCustomerSession();
    }

    private void Negotiate()
    {
        if (choiceLocked)
            return;

        int change = Random.Range(1, 4);

        if (customerBuyingFromPlayer)
        {
            currentPrice += change;

            gameUI.ShowCustomerDialogue(
                "Fine.\n\nItem: " + currentItem.itemName +
                "\nOffer: $" + currentPrice
            );
        }
        else
        {
            currentPrice -= change;

            if (currentPrice < 1)
                currentPrice = 1;

            gameUI.ShowCustomerDialogue(
                "Fine.\n\nItem: " + currentItem.itemName +
                "\nPrice: $" + currentPrice
            );
        }
    }

    private void EndCustomerSession()
    {
        customerActive = false;

        itemDisplay.HideItem();

        if (customerSpriteRenderer != null)
            customerSpriteRenderer.gameObject.SetActive(false);

        gameUI.HideCustomerDialogue();
        gameUI.SetButtonsInteractable(true);
    }
}