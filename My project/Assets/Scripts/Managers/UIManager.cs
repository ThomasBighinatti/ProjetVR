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
    [SerializeField] private GameObject commandTextWholeRef;

    [Header("Game UI placements")]
    [SerializeField] private Vector3 gameMoneyUIPlacements;
    [SerializeField] private Vector3 gameQuotaUIPlacements;
    
    [Header("End day UI placements")]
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
        GameManager.Instance.onRestartGame += MoveUIToEndDay;
    }

    private void OnDisable()
    {
        GameManager.Instance.onDayEnd -= MoveUIToEndDay;
        GameManager.Instance.onDayStart -= MoveUIToStartDay;
        GameManager.Instance.onRestartGame += MoveUIToEndDay;
    }

    public void SwitchActiveUi(bool value)
    {
        gameplayUI.SetActive(value);
        loseUI.SetActive(!value);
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
        commandTextWholeRef.SetActive(true);
        moneyText.rectTransform.anchoredPosition = gameMoneyUIPlacements;
        quotaText.rectTransform.anchoredPosition = gameQuotaUIPlacements;
        
        
        Debug.Log("Journée commencée " + name);
    }
    
    private void MoveUIToEndDay()
    {
        commandTextWholeRef.SetActive(false);
        moneyText.rectTransform.anchoredPosition = endDayMoneyUIPlacements;
        quotaText.rectTransform.anchoredPosition = endDayQuotaUIPlacements;
        
        
        Debug.Log("Journée terminée " + name);
    }
    
    
}
