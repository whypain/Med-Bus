using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetName : MonoBehaviour
{
    [SerializeField] CanvasGroup _hudCanvasGroup;
    [SerializeField] CanvasGroup _thisCanvasGroup;
    [SerializeField] TMP_InputField _inputField;
    [SerializeField] Button _submitButton;

    public static string PlayerName;

    GraphicRaycaster _raycaster;

    private void Awake()
    {
        _raycaster = GetComponentInParent<GraphicRaycaster>();
    }

    void Start()
    {
        PlayerName = PlayerPrefs.GetString("PlayerName", "");
        Debug.Log($"PlayerName: {PlayerName}");
        if (!string.IsNullOrEmpty(PlayerName))
        {
            _inputField.text = PlayerName;
        }

        HideHUD();

        Sequence.Create()
            .Chain(Tween.Alpha(_thisCanvasGroup, startValue: 0, endValue: 1, 0.3f))
            .ChainCallback(() => _thisCanvasGroup.interactable = true);
    }

    void SubmitName()
    {
        string name = _inputField.text;

        if (string.IsNullOrEmpty(name))
        {
            Sequence.Create()
                .Chain(Tween.ShakeLocalPosition(_inputField.transform, Vector3.one * 3f, 0.2f))
                .ChainCallback(() => _inputField.text = "");
            return;
        }

        PlayerName = name.Trim();
        PlayerPrefs.SetString("PlayerName", PlayerName);
        ShowHUD();

        Sequence.Create()
            .Chain(Tween.Alpha(_thisCanvasGroup, startValue: 1, endValue: 0, 0.1f))
            .ChainCallback(() => gameObject.SetActive(false));

        Timer.Instance.StartTimer();
        _raycaster.enabled = false;
    }

    void ShowHUD()
    {
        Sequence.Create()
            .Chain(Tween.Alpha(_hudCanvasGroup, startValue: 0, endValue: 1, 0.3f))
            .ChainCallback(() => _hudCanvasGroup.interactable = true);
    }

    void HideHUD()
    {
        Sequence.Create()
            .Chain(Tween.Alpha(_hudCanvasGroup, startValue: 1, endValue: 0, 0.1f))
            .ChainCallback(() => _hudCanvasGroup.interactable = false);
    }

    private void OnEnable()
    {
        _submitButton.onClick.AddListener(SubmitName);
    }

    private void OnDisable()
    {
        _submitButton.onClick.RemoveListener(SubmitName);
    }
}
