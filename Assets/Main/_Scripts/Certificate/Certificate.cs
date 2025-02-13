using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Certificate : MonoBehaviour
{
    [SerializeField] TMP_Text _nameTextBox;
    [SerializeField] int _scoreToUnlock = 200;

    CanvasGroup _canvasGroup;
    GraphicRaycaster _raycaster;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _raycaster = GetComponentInParent<GraphicRaycaster>();

        _canvasGroup.alpha = 0;
    }

    void OnEnable()
    {
        GameManager.Instance.OnGameOver.AddListener(CheckScore);
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameOver.RemoveListener(CheckScore);
    }

    void CheckScore()
    {
        if (ScoreSystem.Instance.Score >= _scoreToUnlock /* && ScoreSystem.Instance.IncorrectPillSubmit < 10*/) 
        {
            _nameTextBox.text = GetName.PlayerName;
            _raycaster.enabled = true;

            Sequence.Create()
                .Chain(Tween.Delay(3f))
                .Chain(Tween.Alpha(_canvasGroup, startValue: 0, endValue: 1, 0.5f));
        }
    }
}
