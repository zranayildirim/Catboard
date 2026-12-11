using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameUI : MonoBehaviour
{
    [SerializeField] private EconomyManager economyManager;

    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private GameObject customerInteractionPanel;

    [SerializeField] private Button optionButton1;
    [SerializeField] private Button optionButton2;
    [SerializeField] private Button optionButton3;

    [SerializeField] private TMP_Text optionButton1Text;
    [SerializeField] private TMP_Text optionButton2Text;
    [SerializeField] private TMP_Text optionButton3Text;

    private void Awake()
    {
        customerInteractionPanel.SetActive(false);
    }

    private void Start()
    {
        RefreshMoney();
    }

    public void RefreshMoney()
    {
        moneyText.text = "$" + economyManager.Money;
    }

    public void ShowCustomerDialogue(string dialogue)
    {
        dialogueText.text = dialogue;
        customerInteractionPanel.SetActive(true);
    }

    public void HideCustomerDialogue()
    {
        customerInteractionPanel.SetActive(false);
    }

    public void SetButtonTexts(string text1, string text2, string text3)
    {
        optionButton1Text.text = text1;
        optionButton2Text.text = text2;
        optionButton3Text.text = text3;
    }

    public void SetButtonActions(Action action1, Action action2, Action action3)
    {
        optionButton1.onClick.RemoveAllListeners();
        optionButton2.onClick.RemoveAllListeners();
        optionButton3.onClick.RemoveAllListeners();

        optionButton1.onClick.AddListener(() => action1());
        optionButton2.onClick.AddListener(() => action2());
        optionButton3.onClick.AddListener(() => action3());
    }

    public void SetButtonsInteractable(bool interactable)
    {
        optionButton1.interactable = interactable;
        optionButton2.interactable = interactable;
        optionButton3.interactable = interactable;
    }
}