using UnityEngine;
using PrimeTween;
using TMPro;
using NaughtyAttributes;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using UnityEditor.Animations;

public class DialogueUI : Singleton<DialogueUI>
{
    [SerializeField, Foldout("Animations")] float _moveDistance = 100f;
    [SerializeField, Foldout("Animations")] float _duration = 0.3f;
    [SerializeField, Foldout("Animations")] Ease _ease = Ease.OutBack;

    [Header("References")]
    [SerializeField] TMP_Text _textBox;
    [SerializeField] RectTransform _container;
    [SerializeField] Image _image;
    [SerializeField] Animator _animator;

    public bool WasShowing;
    bool _isShowing;
    bool _onCooldown;
    CanvasGroup _containerCanvasGroup;
    Vector3 _originalPosition;

    void Awake()
    {
        _containerCanvasGroup = _container.GetComponent<CanvasGroup>();
        _originalPosition = _container.anchoredPosition;

        Hide();
    }

    void OnEnable()
    {
        InputReader.OnPressDown.AddListener(Hide);
    }

    void OnDisable()
    {
        InputReader.OnPressDown.RemoveListener(Hide);
    }

    IEnumerator InteractCooldown()
    {
        _onCooldown = true;
        yield return new WaitForSeconds(0.3f);
        _onCooldown = false;
    }

    [Button("Show")]
    void ShowDebug() => Show("Hello, World!", default);

    public void Show(string text, AnimationClip personAnim)
    {
        if (_isShowing || _onCooldown)
            return;
        
        _isShowing = true;
        WasShowing = true;
        StartCoroutine(InteractCooldown());

        _container.anchoredPosition = _container.anchoredPosition.With(y: _container.anchoredPosition.y - _moveDistance);

        // show the dialogue ui
        _textBox.transform.parent.gameObject.SetActive(false);

        // set the text and person sprite
        _image.enabled = true;
        _animator.enabled = true;
        _animator.Play(personAnim.name);
        _textBox.transform.parent.gameObject.SetActive(true);
        _textBox.text = text;

        

        // animation stuff
        Sequence.Create()
            .Group(Tween.UIAnchoredPositionY(_container,
                startValue: _container.anchoredPosition.y, endValue: _originalPosition.y, duration: _duration, ease: _ease))
            .Group(Tween.Alpha(_containerCanvasGroup, 0, 1, _duration, _ease));
    }

    [Button("Hide")]
    public void HideDebug() => Hide();

    void Hide(InputAction.CallbackContext _ = default)
    {
        if (!_isShowing || _onCooldown)
            return;

        _isShowing = false;
        StartCoroutine(InteractCooldown());

        // animation stuff
        Sequence.Create()
            .Group(Tween.UIAnchoredPositionY(_container,
                startValue: _originalPosition.y, endValue: _container.anchoredPosition.y - _moveDistance, duration: _duration, ease: _ease))
            .Group(Tween.Alpha(_containerCanvasGroup, 1, 0, _duration, _ease))
            .OnComplete(() =>
            {
                _image.enabled = false;
                _animator.enabled = false;
                _textBox.transform.parent.gameObject.SetActive(false);
                _container.anchoredPosition = _container.anchoredPosition.With(y: _container.anchoredPosition.y + _moveDistance);

                WasShowing = false;
            });

    }
}
