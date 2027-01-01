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

    [SerializeField] private int startingGameMoney = 50;
    private int startingDayMoney;

    private int _oldMoney;
    private int _money;
    public int money
    {
        get => _money;
        set
        {
            _money = value;
            UIManager.instance.UpdateMoneyUI(_money);
        }
    }

    private void OnEnable()
    {
        GameManager.Instance.onRestartGame += ResetMoneyValues;
    }

    private void OnDisable()
    {
        GameManager.Instance.onRestartGame -= ResetMoneyValues;
    }

    private void Start()
    {
        _money = startingGameMoney;
        startingDayMoney = startingGameMoney;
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
    
    public bool CheckNewQuota()
    {
        Debug.Log(money);
        Debug.Log(startingDayMoney);
        float newQuota = (float)money/ startingDayMoney;
        Debug.Log(newQuota);
        if (newQuota >= currentQuota)
        {
            Debug.Log("journée bien");
            currentQuota = newQuota;
            startingDayMoney = money;
            UIManager.instance.UpdateQuotaUI((int)(currentQuota * money));
            return true;
        }

        return false;
    }

    private void ResetMoneyValues()
    {
        currentQuota = firstQuota;
        startingDayMoney = startingGameMoney;
        _money = startingGameMoney;
    }
}
