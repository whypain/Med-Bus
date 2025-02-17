using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class ScoreSystem : Singleton<ScoreSystem>
{
    [SerializeField, BoxGroup("HUD")] TMP_Text _correctionTextBox;
    [SerializeField, BoxGroup("HUD")] TMP_Text _correctionPillTextBox;

    [SerializeField, BoxGroup("HUD")] TMP_Text _totalSubmitTextBox;
    [SerializeField, BoxGroup("HUD")] TMP_Text _totalPillSubmitTextBox;

    [SerializeField, BoxGroup("End Screen")] TMP_Text _endCorrectionTextBox;
    [SerializeField, BoxGroup("End Screen")] TMP_Text _endCorrectionPillTextBox;

    [SerializeField, BoxGroup("End Screen")] TMP_Text _endTotalSubmitTextBox;
    [SerializeField, BoxGroup("End Screen")] TMP_Text _endTotalPillSubmitTextBox;

    [SerializeField, BoxGroup("End Screen")] TMP_Text _endScoreTextBox;

    public int Score = 0;
    public int IncorrectPillSubmit => _totalPillSubmit - _correctPillSubmit;

    int _correctSubmit = 0;
    int _correctPillSubmit = 0;

    int _totalSubmit = 0;
    int _totalPillSubmit = 0;

    public int AllPassengerCount;

    void Start()
    {
        Score = 0;
        _correctSubmit = 0;
        _totalSubmit = 0;

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endCorrectionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endScoreTextBox.text = $"{Score}";
    }

    public void Initialize(int allPassengerCount)
    {
        AllPassengerCount = allPassengerCount;

        _totalSubmitTextBox.text = $"{_totalSubmit}/{AllPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{AllPassengerCount}";

        _totalPillSubmitTextBox.text = $"{_totalPillSubmit}/{AllPassengerCount}";
        _endTotalPillSubmitTextBox.text = $"{_totalPillSubmit}/{AllPassengerCount}";

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endCorrectionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";

        _correctionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";
        _endCorrectionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";
    }

    public void AddScoreAndSubmission(int score)
    {
        Score += score;
        _correctSubmit++;

        _endScoreTextBox.text = $"{Score}";
        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";

        AddSubmission();
    }

    public void AddScore(int score)
    {
        Score += score;

        _endScoreTextBox.text = $"{Score}";
    }

    public void AddCorrectPillSubmission()
    {
        _correctPillSubmit++;
        
        _correctionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";
        _endCorrectionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";

        AddPillSubmission();

        if (IsGameOver())
        {
            GameManager.Instance.GameOver();
        }
    }

    public void AddPillSubmission()
    {
        _totalPillSubmit++;

        _totalPillSubmitTextBox.text = $"{_totalPillSubmit}/{AllPassengerCount}";
        _endTotalPillSubmitTextBox.text = $"{_totalPillSubmit}/{AllPassengerCount}";

        _correctionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";
        _endCorrectionPillTextBox.text = $"{_correctPillSubmit}/{_totalPillSubmit}";

        if (IsGameOver())
        {
            GameManager.Instance.GameOver();
        }
    }

    public void AddSubmission()
    {
        _totalSubmit++;

        _totalSubmitTextBox.text = $"{_totalSubmit}/{AllPassengerCount}";
        _endTotalSubmitTextBox.text = $"{_totalSubmit}/{AllPassengerCount}";

        _correctionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";
        _endCorrectionTextBox.text = $"{_correctSubmit}/{_totalSubmit}";

        if (IsGameOver())
        {
            GameManager.Instance.GameOver();
        }
    }

    public bool IsGameOver()
    {
        return _totalSubmit >= AllPassengerCount;
    }
}
