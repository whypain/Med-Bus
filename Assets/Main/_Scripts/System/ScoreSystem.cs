using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreSystem : Singleton<ScoreSystem>
{
    [SerializeField] TMP_Text _scoreTextBox;
    [SerializeField] TMP_Text _endScoreTextBox;
    [SerializeField] TMP_Text _totalSubmitTextBox;
    [SerializeField] TMP_Text _endTotalSubmitTextBox;

    int _score = 0;
    int _totalSubmit = 0;

    public int PerfectScore { get; private set; }

    void Start()
    {
        _score = 0;
        _totalSubmit = 0;

        _scoreTextBox.text = $"{_score}/{PerfectScore}";
        _totalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        _endScoreTextBox.text = $"{_score}/{PerfectScore}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";
    }

    public void EvaluateScoreAndSubmission(Passenger passenger)
    {
        _score += Bus.Instance.Behaviour.Is(passenger.Illness) ? passenger.Dialogue.Score : 0;

        _totalSubmit++;

        _scoreTextBox.text = $"{_score}/{PerfectScore}";
        _totalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        _endScoreTextBox.text = $"{_score}/{PerfectScore}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        if (IsGameOver())
        {
            GameManager.Instance.GameOver();
        }
    }

    public bool IsGameOver()
    {
        return _totalSubmit >= PassengerManager.Instance.AllPassengerCount;
    }

    public void AddPerfectScore(int score)
    {
        PerfectScore += score;
    }
}
