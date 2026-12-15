using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject loseUI;


    [SerializeField] private TMP_Text commandText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text quotaText;

    public static UIManager instance;
    
    private void Awake()
    {
        if (instance !=null)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }

    public void switchActiveUI()
    {
        loseUI.SetActive(!loseUI.activeSelf);
        gameplayUI.SetActive(!gameplayUI.activeSelf);
    }

    public void UpdateCommandUI(List<string> newCommand)
    {
        commandText.text = newCommand[0] + "\n";
        for (int i = 1; i < newCommand.Count; i++)
        {
            commandText.text += newCommand[i] + "\n";
        }
    }
    
    public void UpdateMoneyUI(int newMoney)
    {
        moneyText.text = "Argent : " + newMoney;
    }
    
    public void UpdateQuotaUI(float newQuota)
    {
        quotaText.text = "Quota a remplir : " + newQuota;
    }
    
    
}
