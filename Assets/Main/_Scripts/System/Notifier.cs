using NaughtyAttributes;
using PrimeTween;
using TMPro;
using UnityEngine;

public class Notifier : Singleton<Notifier>
{
    [SerializeField] TMP_Text _textBox;
    [SerializeField] float _animDuration = 0.3f;
    [SerializeField] float _stayDuration = 0.5f;
    [SerializeField] float _animDistance = 100f;
    [SerializeField] Ease _ease = Ease.OutBack;

    Vector3 _initialPosition;
    RectTransform _rectTransform;
    CanvasGroup _canvasGroup;

    float _timer;

    bool _isAnimating;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();

        _initialPosition = _textBox.transform.position;
        _canvasGroup.alpha = 0;
        transform.position = _initialPosition.With(y: _initialPosition.y - _animDistance);
    }

    public void Notify(string message)
    {
        if (_isAnimating)
        {   
            _timer = _stayDuration;
            _textBox.text = message;

            Sequence.Create()
                .Chain(Tween.ShakeLocalPosition(_rectTransform, Vector3.one * 3f, 1));

            return;
        }

        _canvasGroup.alpha = 1;

        _isAnimating = true;
        _textBox.text = message;

        _timer = _stayDuration;

        Sequence.Create()
            .Chain(Tween.UIAnchoredPositionY(
                _rectTransform, startValue: _initialPosition.y - _animDistance, endValue: _initialPosition.y, _animDuration, _ease));
            
    }

    void HideNotifier()
    {
        Sequence.Create()
            .Chain(Tween.UIAnchoredPositionY(
                    _rectTransform, startValue: _initialPosition.y, endValue: _initialPosition.y - _animDistance, _animDuration, _ease))
                .ChainCallback(() => _isAnimating = false);

        _canvasGroup.alpha = 0;
    }

    void Update()
    {
        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0)
            {
                HideNotifier();
            }
        }
    }

    [Button("Test")]
    void Test()
    {
        Notify("Hello World!");
    }
}
