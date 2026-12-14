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
    public Action onDayStart = () =>{} ;
    public Action onDayEnd = () => { };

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

    public void StartNewDay()
    {
        if (!_isPlaying)
        {
            onDayStart?.Invoke();
            CommandManager.instance.CreateCommand();
            MoneyManager.Instance.ResetDailyMoney();
            _timer = _dayLength;
            _currentDay += 1;
            _isPlaying = true;
        }
    }

    private void EndDay()
    {
        _isPlaying = false;
        onDayEnd?.Invoke();
        CheckWinOrLose();
    }


    private void DayTimer()
    {
        if (!_isPlaying)
            return;
        
        _timer -= Time.deltaTime;
        _timerText.text = "Fin du service dans : " + _timer.ToString("F0") ;
        if (_timer < 0f)
        {
            Debug.Log("Time out!");
            EndDay();
        }
    }

    private void CheckWinOrLose()
    {
        if (!MoneyManager.Instance.CheckNewQuota())
        {
            Lose();
        }
    }

    private void Lose()
    {
        
    }
}
