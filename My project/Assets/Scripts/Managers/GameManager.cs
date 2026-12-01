using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }
    private int _currentDay;
    private int _dailyMoneyWon;
    private int _dailyMoneyLost;
    private int _dayTotalMoney;
    [SerializeField] private float _dayLength = 180f;
    private float _timer;

    public bool _isPlaying;
    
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
