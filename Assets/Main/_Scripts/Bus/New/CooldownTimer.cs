using PrimeTween;
using TMPro;
using UnityEngine;

public class CooldownTimer : MonoBehaviour
{
    [SerializeField] CanvasGroup _canvasGroup;

    bool _cooldownRunning;
    float _time;
    TMP_Text _textBox;

    System.Action _onCooldownEnd;

    void Awake()
    {
        _textBox = GetComponent<TMP_Text>();

        _canvasGroup.alpha = 0;
    }

    public void StartCooldown(float seconds, System.Action onCooldownEnd = null)
    {
        _time = seconds;
        _cooldownRunning = true;
        _onCooldownEnd = onCooldownEnd ?? null;

        Sequence.Create()
            .Chain(Tween.Alpha(_canvasGroup, 1, 0.5f));
    }

    public void StopCooldown()
    {
        _cooldownRunning = false;
        _time = 0;

        Sequence.Create()
            .Chain(Tween.Alpha(_canvasGroup, 0, 0.5f))
            .ChainCallback(() => _onCooldownEnd?.Invoke());
    }

    void PauseTimer()
    {
        _cooldownRunning = false;
    }

    void ResumeTimer()
    {
        _cooldownRunning = true;
    }

    void Update()
    {
        if (!_cooldownRunning) return;

        _time -= Time.deltaTime;

        if (_time <= 0)
        {
            _cooldownRunning = false;
            StopCooldown();
        }

        _textBox.text = $"{_time:F1}";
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