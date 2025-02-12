using NaughtyAttributes;
using PrimeTween;
using UnityEngine;

public class SelectModeAnim : MonoBehaviour
{
    [SerializeField] RectTransform _doctor;
    [SerializeField] CanvasGroup _bubble;

    [Header("Configurations")]
    [SerializeField] float _moveDuration = 0.3f;
    [SerializeField] float _fadeDuration = 0.3f;
    [SerializeField] float _moveDistance = 200f;

    Vector3 _initialPosition;
    Vector3 _hidingPosition;

    void Awake()
    {
        _doctor.gameObject.SetActive(true);
        _bubble.alpha = 0;

        _initialPosition = _doctor.anchoredPosition;
        _hidingPosition = _initialPosition + Vector3.up * _moveDistance;
    }

    [Button("Reset")]
    void ResetMoveDistance()
    {
        _hidingPosition = _initialPosition + Vector3.up * _moveDistance;
    }

    [Button("Play")]
    void Start()
    {
        _bubble.alpha = 0;

        Sequence.Create()
            .Chain(Tween.UIAnchoredPositionY(_doctor, startValue: _hidingPosition.y, endValue: _initialPosition.y, _moveDuration, Ease.OutBack))
            .Chain(Tween.Alpha(_bubble, startValue: 0, endValue: 1, _fadeDuration));
    }
}
