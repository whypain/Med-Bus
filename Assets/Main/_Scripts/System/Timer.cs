using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Timer : Singleton<Timer>
{
    [SerializeField] UnityEvent _onTimerEnd = new UnityEvent();

    [SerializeField] float _time = 180f; // 3 minutes 
    [SerializeField] TMP_Text _timerTextBox;
    [SerializeField] TMP_Text _endTimerTextBox;

    float _elapsedTime;
    float _timeRemaining => _time - _elapsedTime;

    bool _timeEnded;
    bool _timerPaused;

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
    }

    public void StartTimer()
    {
        _elapsedTime = 0;
    }

    void OnTimerEnd()
    {
        _onTimerEnd.Invoke();
    }

    public void PauseTimer()
    {
        _timerPaused = true;
    }

    public void ResumeTimer()
    {
        _timerPaused = false;
    }

    public void StopTimer()
    {
        _timeEnded = true;
    }

    void Update()
    {
        if (_timeEnded || _timerPaused) return;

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

    void OnEnable()
    {
        LoadAdditiveScene.OnSceneLoaded += PauseTimer;
        SceneUnloader.OnSceneUnloaded += ResumeTimer;
    }

    void OnDisable()
    {
        LoadAdditiveScene.OnSceneLoaded -= PauseTimer;
        SceneUnloader.OnSceneUnloaded -= ResumeTimer;
    }
}
