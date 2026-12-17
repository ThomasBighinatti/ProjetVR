using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Refs")]
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject loseUI;
    [SerializeField] private TMP_Text commandText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text quotaText;

    [Header("Game UI placements")]
    [SerializeField] private Vector3 gameCommandUIPlacements;
    [SerializeField] private Vector3 gameMoneyUIPlacements;
    [SerializeField] private Vector3 gameQuotaUIPlacements;
    
    [Header("End day UI placements")]
    [SerializeField] private Vector3 endDayCommandUIPlacements;
    [SerializeField] private Vector3 endDayMoneyUIPlacements;
    [SerializeField] private Vector3 endDayQuotaUIPlacements;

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

    private void OnEnable()
    {
        GameManager.Instance.onDayEnd += MoveUIToEndDay;
        GameManager.Instance.onDayStart += MoveUIToStartDay;
    }

    private void OnDisable()
    {
        GameManager.Instance.onDayEnd -= MoveUIToEndDay;
        GameManager.Instance.onDayStart -= MoveUIToStartDay;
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

    private void MoveUIToStartDay()
    {
        commandText.rectTransform.anchoredPosition = gameCommandUIPlacements;
        moneyText.rectTransform.anchoredPosition = gameMoneyUIPlacements;
        quotaText.rectTransform.anchoredPosition = gameQuotaUIPlacements;
        
        
        Debug.Log("Journée commencée " + name);
    }
    
    private void MoveUIToEndDay()
    {
        commandText.rectTransform.anchoredPosition = endDayCommandUIPlacements;
        moneyText.rectTransform.anchoredPosition = endDayMoneyUIPlacements;
        quotaText.rectTransform.anchoredPosition = endDayQuotaUIPlacements;
        
        
        Debug.Log("Journée terminée " + name);
    }
    
    
}
