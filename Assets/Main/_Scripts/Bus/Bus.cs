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

    [SerializeField] SpriteRenderer _sprite;
    [SerializeField] AudioClip _busCome;
    [SerializeField] AudioClip _busGo;

    int _sortingOrder;
    bool _isMouseOn => InputReader.IsMouseOn(_sprite.gameObject);
    bool _isInteractable;
    
    public bool IsInteractable
    {
        get => _isInteractable;
        private set
        {
            _isInteractable = value;
            Debug.LogFormat($"<color=cyan><b>Bus is interactable: {value}</b></color>");
        }
    }

    [SerializeField, Foldout("References")] BusSeats _busSeats;
    [SerializeField, Foldout("References")] BusBehaviour _busBehaviour;

    public BusSeats BusSeats => _busSeats;
    public BusBehaviour Behaviour => _busBehaviour;
    public BusState State { get; private set; }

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

        IsInteractable = State == BusState.Called;
        _sprite.sortingOrder = _sortingOrder + 20;

        AudioManager.Instance.PlaySFX(State == BusState.Called ? _busCome : _busGo);

        Sequence.Create()
            .Chain(Tween.LocalPositionX(_busTransform,
                startValue: startPos, endValue: endPos, ease: _ease, duration: _duration))
            .ChainCallback(() =>
            {
                IsInteractable = true;
                _sprite.sortingOrder = _sortingOrder;

                if (startPos == _startTrans.localPosition.x)
                {
                    OnBusArrive?.Invoke();
                    State = BusState.Arrived;
                }

                callback?.Invoke();
            });
    }

    [Button("Call Bus")]
    public void CallBus()
    {
        OnBusCalled?.Invoke();
        State = BusState.Called;
        MoveBus(_startTrans.localPosition.x, _standbyPos.x);
    }

    [Button("Bus Go")]
    public void BusGo()
    {
        OnBusDeparted?.Invoke();
        State = BusState.Departed;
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
        if (_isMouseOn && State == BusState.Arrived && !DialogueUI.Instance.WasShowing)
            BusGo();
    }

    [Button] void DebugBusCalled() => OnBusCalled?.Invoke();
    [Button] void DebugBusArrive() => OnBusArrive?.Invoke();
    [Button] void DebugBusDeparted() => OnBusDeparted?.Invoke();
    [Button] void DebugBusMove() => OnBusMove?.Invoke();
}
