using System;
using TMPro;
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
    [SerializeField] private float _dayLength = 180f;
    [SerializeField] private TMP_Text _timerText;
    private float _timer;

    public bool _isPlaying;
    
    private void Start()
    {
        _timer = _dayLength;
        _isPlaying = false;
    }

    private void Update()
    {
        DayTimer();
    }

    private void StartNewDay()
    {
        MoneyManager.Instance.ResetDailyMoney();
        _timer = _dayLength;
        _currentDay += 1;
        _isPlaying = true;
    }
    
    private void EndDay() => _isPlaying = false;


    private void DayTimer()
    {
        if (!_isPlaying)
            return;
        
        _timer -= Time.deltaTime;
        _timerText.text = _timer.ToString("F0") + " Secondes restantes";
        if (_timer < 0f)
        {
            Debug.Log("Time out!");
            EndDay();
        }
    }
    
    
    
}
