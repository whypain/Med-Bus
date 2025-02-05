using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class ScoreSystem : Singleton<ScoreSystem>
{
    [SerializeField, BoxGroup("HUD")] TMP_Text _correctionTextBox;
    [SerializeField, BoxGroup("HUD")] TMP_Text _totalSubmitTextBox;
    // [SerializeField, BoxGroup("HUD")] TMP_Text _scoreTextBox;
    [SerializeField, BoxGroup("End Screen")] TMP_Text _endCorrectionTextBox;
    [SerializeField, BoxGroup("End Screen")] TMP_Text _endTotalSubmitTextBox;
    [SerializeField, BoxGroup("End Screen")] TMP_Text _endScoreTextBox;

    int _score = 0;
    int _correctSubmit = 0;
    int _totalSubmit = 0;
    int _allPassengerCount;

    void Start()
    {
        _score = 0;
        _correctSubmit = 0;
        _totalSubmit = 0;

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endCorrectionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        // _scoreTextBox.text = $"{_score}";
    }

    public void Initialize(int allPassengerCount)
    {
        _allPassengerCount = allPassengerCount;

        _totalSubmitTextBox.text = $"{_totalSubmit}/{_allPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{_allPassengerCount}";
    }

    public void AddScoreAndSubmission(int score)
    {
        _score += score;
        _correctSubmit++;

        // _scoreTextBox.text = $"{_score}";
        _endScoreTextBox.text = $"{_score}";

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";

        AddSubmission();
    }

    public void AddSubmission()
    {
        _totalSubmit++;

        _totalSubmitTextBox.text = $"{_totalSubmit}/{_allPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{_allPassengerCount}";

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endCorrectionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";

        if (IsGameOver())
        {
            GameManager.Instance.GameOver();
        }
    }

    public bool IsGameOver()
    {
        return _totalSubmit >= _allPassengerCount;
    }
}
