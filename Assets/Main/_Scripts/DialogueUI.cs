using UnityEngine;
using PrimeTween;
using TMPro;
using NaughtyAttributes;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueUI : Singleton<DialogueUI>
{
    [SerializeField, Foldout("Animations")] float _moveDistance = 100f;
    [SerializeField, Foldout("Animations")] float _duration = 0.3f;
    [SerializeField, Foldout("Animations")] Ease _ease = Ease.OutBack;

    [Header("References")]
    [SerializeField] TMP_Text _textBox;
    [SerializeField] Image _personRenderer;
    [SerializeField] RectTransform _grouper;

    bool _isShowing => _personRenderer.enabled;
    CanvasGroup _grouperCanvasGroup;

    void Awake()
    {
        _grouperCanvasGroup = _grouper.GetComponent<CanvasGroup>();

        Hide();
    }

    void OnEnable()
    {
        InputReader.OnClick.AddListener(Hide);
    }

    void OnDisable()
    {
        InputReader.OnClick.RemoveListener(Hide);
    }

    [Button("Show")]
    void ShowDebug() => Show("Hello, World!", default);

    public void Show(string text, Sprite personSprite)
    {
        if (_isShowing)
            return;

        _grouper.anchoredPosition = _grouper.anchoredPosition.With(y: _grouper.anchoredPosition.y - _moveDistance);

        // show the dialogue ui
        _personRenderer.enabled = false;
        _textBox.transform.parent.gameObject.SetActive(false);

        // set the text and person sprite
        _textBox.transform.parent.gameObject.SetActive(true);
        _textBox.text = text; //TODO: Add text animation
        _personRenderer.sprite = personSprite ?? _personRenderer.sprite;
        _personRenderer.enabled = true;

        // animation stuff
        Sequence.Create()
            .Group(Tween.UIAnchoredPositionY(_grouper,
                startValue: _grouper.anchoredPosition.y, endValue: _grouper.anchoredPosition.y + _moveDistance, duration: _duration, ease: _ease))
            .Group(Tween.Alpha(_grouperCanvasGroup, 0, 1, _duration, _ease));
    }

    [Button("Hide")]
    void HideDebug() => Hide();

    void Hide(InputAction.CallbackContext _ = default)
    {
        if (!_isShowing)
            return;

        // animation stuff
        Sequence.Create()
            .Group(Tween.UIAnchoredPositionY(_grouper,
                startValue: _grouper.anchoredPosition.y, endValue: _grouper.anchoredPosition.y - _moveDistance, duration: _duration, ease: _ease))
            .Group(Tween.Alpha(_grouperCanvasGroup, 1, 0, _duration, _ease))
            .OnComplete(() =>
            {
                _personRenderer.enabled = false;
                _textBox.transform.parent.gameObject.SetActive(false);
                _grouper.anchoredPosition = _grouper.anchoredPosition.With(y: _grouper.anchoredPosition.y + _moveDistance);
            });

        
    }
}
