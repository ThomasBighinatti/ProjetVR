using System;
using TMPro;
using UnityEngine;

public enum GameState
{
    Waiting,
    Playing,
    Lost
}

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
    public Action onRestartGame = () => { };

    public GameState State { get; private set; }

    
    private void Start()
    {
        _timer = _dayLength;
        State = GameState.Waiting;
    }

    private void Update()
    {
        DayTimer();
    }

    public void StartNewDay()
    {
        if (State == GameState.Waiting)

        {
            onDayStart?.Invoke();
            CommandManager.instance.CreateCommand();
            _timer = _dayLength;
            _currentDay += 1;
            State = GameState.Playing;
        }
        else if (State == GameState.Lost)
        {
            onRestartGame?.Invoke();
            UIManager.instance.SwitchActiveUi(false);
        }
    }

    private void EndDay()
    {
        State = GameState.Waiting;
        onDayEnd?.Invoke();
        CheckWinOrLose();
    }


    private void DayTimer()
    {
        if (State != GameState.Playing)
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
        State = GameState.Lost;
        UIManager.instance.SwitchActiveUi(false);
    }
}
