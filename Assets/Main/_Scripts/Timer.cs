using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] float _time = 180f; // 3 minutes 
    [SerializeField] TMP_Text _timerTextBox;
    [SerializeField] TMP_Text _endTimerTextBox;

    float _elapsedTime;
    float _timeRemaining => _time - _elapsedTime;

    bool _timeEnded;

    void OnEnable()
    {
        GameManager.Instance.OnGameOver.AddListener(StopTimer);
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameOver.RemoveListener(StopTimer);
    }

    public string FormatTime()
    {
        int minutes = Mathf.FloorToInt(_timeRemaining / 60);
        int seconds = Mathf.FloorToInt(_timeRemaining % 60);
        return $"{minutes}:{seconds:00}";
    }

    // Start the timer in Start
    void Start()
    {
        _timeEnded = false;
        StartTimer();
    }

    void StartTimer()
    {
        _elapsedTime = 0;
    }

    void OnTimerEnd()
    {
        GameManager.Instance.OnGameOver?.Invoke();
    }

    void StopTimer()
    {
        _timeEnded = true;
    }

    void Update()
    {
        if (_timeEnded) return;

        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _time)
        {
            // Timer is done
            OnTimerEnd();
            _timeEnded = true;
            return;
        }

        _timerTextBox.text = $"TIME {FormatTime()}";
        _endTimerTextBox?.SetText($"TIME LEFT {FormatTime()}");
    }
}
