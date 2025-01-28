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

    void Start()
    {
        _score = 0;
        _totalSubmit = 0;

        _scoreTextBox.text = $"{_score}/{PassengerManager.Instance.AllPassengerCount}";
        _totalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        _endScoreTextBox.text = $"{_score}/{PassengerManager.Instance.AllPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";
    }

    public void EvaluateScoreAndSubmission(List<Passenger> passengersInBus, BusFlag busFlag)
    {
        foreach (var passenger in passengersInBus)
        {
            _score += busFlag.Is(passenger.Details.Illness) ? 1 : 0;
        }

        _totalSubmit += passengersInBus.Count;

        _scoreTextBox.text = $"{_score}/{PassengerManager.Instance.AllPassengerCount}";
        _totalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        _endScoreTextBox.text = $"{_score}/{PassengerManager.Instance.AllPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{PassengerManager.Instance.AllPassengerCount}";

        foreach (var passenger in passengersInBus)
        {
            Destroy(passenger.gameObject);
        }
    }

    public bool IsGameOver()
    {
        return _totalSubmit >= PassengerManager.Instance.AllPassengerCount;
    }
}
