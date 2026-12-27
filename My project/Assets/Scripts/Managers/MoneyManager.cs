using System;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    void Awake()
    {
        if (Instance != null)
            Destroy(this);
        Instance = this;
    }

    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text quotaText;
    [SerializeField] private float firstQuota;
    private float currentQuota;

    [SerializeField] private int startingDayMoney = 50;
    private int moneyGainPerDay;
    private int moneyLosePerDay;
    private int totalMoneyPerDay;

    private int _oldMoney;
    private int _money;
    public int money
    {
        get => _money;
        set
        {
            if (_money < value)
            {
                moneyGainPerDay += value - _money;
            }
            else
            {
                moneyLosePerDay += value - _money;
            }
            _money = value;
            UIManager.instance.UpdateMoneyUI(_money);
        }
    }

    private void Start()
    {
        _money = startingDayMoney;
        currentQuota = firstQuota;
        UIManager.instance.UpdateMoneyUI(_money);
        UIManager.instance.UpdateQuotaUI(currentQuota * _money);
    }

    public void AddMoney(int amount) => money += amount;
    public void RemoveMoney(int amount) => money -= amount;

    public bool IsMoneyAvailable(int amount)
    {
        return (amount <= _money);
    }
    
    public void ResetDailyMoney()
    {
        moneyLosePerDay = 0;
        moneyGainPerDay = 0;
        totalMoneyPerDay = 0;
    }

    public bool CheckNewQuota()
    {
        float newQuota = (float)money/ startingDayMoney;
        Debug.Log(newQuota);
        if (newQuota >= currentQuota)
        {
            Debug.Log("journée bien");
            currentQuota = (int)newQuota;
            UIManager.instance.UpdateQuotaUI(currentQuota * _money);
            return true;
        }

        return false;
    }
}
