using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public partial class BusFlag : MonoBehaviour
{
    [SerializeField] IllnessFlag[] _flags;
    [SerializeField] SpriteRenderer _flagRenderer;

    [SerializeField, Foldout("Animations")] float _showDuration = 3f;
    [SerializeField, Foldout("Animations")] float _animDuration = 0.3f;
    [SerializeField, Foldout("Animations")] float _moveDistance = 50f;
    [SerializeField, Foldout("Animations")] Ease _moveEase = Ease.OutBack;
    [SerializeField, Foldout("Animations")] Ease _fadeEase = Ease.OutBack;

    IllnessFlag _currentFlag;

    bool _isShowingFlag => _flagRenderer.enabled;

    void Awake()
    {
        _flagRenderer.enabled = false;
    }

    IllnessFlag GetRandomFlag()
    {
        return _flags[Random.Range(0, _flags.Length)];
    }

    [Button]
    public void HideFlag()
    {
        if (!_isShowingFlag) return;

        Sequence.Create()
            .Chain(Tween.Alpha(_flagRenderer, startValue: 1, endValue: 0, _animDuration, _fadeEase))
            .ChainCallback(() => _flagRenderer.enabled = false);
    }

    [Button]
    public void ShowFlag()
    {
        if (_isShowingFlag) return;

        _currentFlag = GetRandomFlag();
        _flagRenderer.sprite = _currentFlag.Sprite;
        _flagRenderer.enabled = true;

        Sequence.Create()
            .Group(Tween.LocalPositionY(_flagRenderer.transform, 
                startValue: -_moveDistance, endValue: 0, _animDuration, _moveEase))
            .Group(Tween.Alpha(_flagRenderer, startValue: 0, endValue: 1, _animDuration, _fadeEase));
        
        if (_showDuration > 0)
        {
            Sequence.Create()
                .ChainDelay(_showDuration)
                .OnComplete(HideFlag);
        }
    }

    public bool Is(IllnessFlag flag)
    {
        return _currentFlag == flag;
    }

    void OnEnable()
    {
        Bus.Instance.OnBusMove.AddListener(HideFlag);
    }

    void OnDisable()
    {
        Bus.Instance.OnBusMove.RemoveListener(HideFlag);
    }
}


