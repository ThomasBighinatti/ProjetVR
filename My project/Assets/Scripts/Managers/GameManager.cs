using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }
    private int _currentDay;
    private int _dailyMoneyWon;
    private int _dailyMoneyLost;
    private int _dayTotalMoney;
    [SerializeField] private float _dayLength = 180f;
    private float _timer;

    private bool _isPlaying;
    
    private void Start()
    {
        _timer = 0f;
        _isPlaying = false;
    }

    private void Update()
    {
        DayTimer();
    }

    private void StartNewDay()
    {
        _dailyMoneyWon = 0;
        _dailyMoneyLost = 0;
        _dayTotalMoney = 0;
        _timer = 0f;
        _currentDay += 1;
        _isPlaying = true;
    }
    
    private void EndDay() => _isPlaying = false;


    private void DayTimer()
    {
        if (!_isPlaying)
            return;
        
        _timer += Time.deltaTime;

        if (_timer > _dayLength)
        {
            Debug.Log("Time out!");
            EndDay();
        }
    }
    
}
