using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System;

// come and go of the bus
public class Bus : Singleton<Bus>
{
    public UnityEvent OnBusCalled = new UnityEvent();
    public UnityEvent OnBusArrive = new UnityEvent();
    public UnityEvent OnBusDeparted = new UnityEvent();
    public UnityEvent OnBusMove = new UnityEvent();

    SpriteRenderer _sprite;

    int _sortingOrder;
    bool _isMouseOn => InputReader.IsMouseOn(_sprite.gameObject);
    bool _isInteractable;
    [ShowNativeProperty] public bool IsInteractable 
    { 
        get => _isInteractable;
        private set 
        {
            _isInteractable = value;
            Debug.LogFormat($"<color=cyan><b>Bus is interactable: {value}</b></color>");
        }
    }

    [SerializeField, Foldout("References")] BusSeats _busSeats;
    [SerializeField, Foldout("References")] BusFlag _busFlag;

    public BusSeats BusSeats => _busSeats;
    public BusFlag Flag => _busFlag;

    #region Animation Variables
    [SerializeField, Foldout("Animations")]
    Transform _busTransform;

    [SerializeField, Foldout("Animations")]
    Transform _startTrans;

    [SerializeField, Foldout("Animations"), Tooltip("initialize on awake"), ReadOnly]
    Vector3 _standbyPos;

    [SerializeField, Foldout("Animations")]
    Transform _endTrans;

    [SerializeField, Foldout("Animations")]
    Ease _ease;

    [SerializeField, Foldout("Animations")]
    int _duration;
    #endregion

    #region Animation Functions
    void MoveBus(float startPos, float endPos, Action callback = null)
    {
        if (ScoreSystem.Instance.IsGameOver()) return;

        OnBusMove?.Invoke();

        IsInteractable = false;
        _sprite.sortingOrder = _sortingOrder + 20;

        Tween.LocalPositionX(_busTransform,
            startValue: startPos, endValue: endPos, ease: _ease, duration: _duration)
            .OnComplete(() =>
            {
                IsInteractable = true;
                _sprite.sortingOrder = _sortingOrder;

                if (endPos == _standbyPos.x) OnBusArrive?.Invoke();

                callback?.Invoke();
            });
    }

    [Button("Call Bus")]
    public void CallBus()
    {        
        OnBusCalled?.Invoke();
        MoveBus(_startTrans.localPosition.x, _standbyPos.x);
    }

    [Button("Bus Go")]
    public void BusGo()
    {
        OnBusDeparted?.Invoke();
        MoveBus(_standbyPos.x, _endTrans.localPosition.x, () => CallBus());
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_startTrans.localPosition, 0.3f);
        Gizmos.DrawSphere(_endTrans.localPosition, 0.3f);
    }
    #endregion

    void Awake()
    {
        _sprite = _busTransform.GetComponent<SpriteRenderer>();

        _standbyPos = _busTransform.localPosition;
        _sortingOrder = _sprite.sortingOrder;

        CallBus();
    }

    void OnEnable()
    {
        InputReader.OnClick.AddListener(OnClick);

        OnBusCalled.AddListener(() => Debug.Log("Bus called"));
        OnBusArrive.AddListener(() => Debug.Log("Bus arrived"));
        OnBusDeparted.AddListener(() => Debug.Log("Bus departed"));
    }
    void OnDisable()
    {
        InputReader.OnClick.RemoveListener(OnClick);

        OnBusCalled.RemoveAllListeners();
        OnBusArrive.RemoveAllListeners();
        OnBusDeparted.RemoveAllListeners();
    }

    void OnClick(InputAction.CallbackContext context)
    {
        if (_isMouseOn && IsInteractable && !DialogueUI.Instance.WasShowing) 
            BusGo();
    }

}
