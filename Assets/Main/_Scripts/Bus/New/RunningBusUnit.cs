using System.Collections.Generic;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Phase = BusManager.Phase;

public class RunningBusUnit : MonoBehaviour
{
    [SerializeField, Foldout("Sound")] AudioClip _busMove;
    [SerializeField, Foldout("Sound")] AudioClip _busStop;

    private bool _isMouseOn;
    private Phase _currentPhase;
    private BusType _type;
    private int _maxPassenger;
    private AudioSource _audioSource;
    private Transform _pickupCheckPoint;
    private Transform _hospitalCheckPoint;
    private Transform _outCheckPoint;
    private SpriteRenderer _spriteRenderer;
    private BusDropZone _dropZone;

    private int _initialSortingOrder;

    public Phase CurrentPhase => _currentPhase;
    public BusType Type => _type;
    public int MaxPassenger => _maxPassenger;
    public List<Passenger> OnBoardPassengers;
    public UnityEvent OnPassengerUpdated = new UnityEvent();
    public UnityEvent OnMove = new UnityEvent();

    bool _isMoving;

    public void Initialize(Transform pickupCheckPoint, Transform medicineCheckPoint, Transform outCheckPoint, BusType type, int maxPassenger)
    {
        _pickupCheckPoint = pickupCheckPoint;
        _hospitalCheckPoint = medicineCheckPoint;
        _maxPassenger = maxPassenger;
        _outCheckPoint = outCheckPoint;
        _type = type;
    }

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _dropZone = GetComponentInChildren<BusDropZone>();

        _currentPhase = Phase.PickupPassenger;
        _initialSortingOrder = _spriteRenderer.sortingOrder;
        _dropZone.Type = _type;
        _dropZone.RunBus = this;
    }

    private void MoveTo(Transform target, bool destroyOnArrive = false)
    {
        _isMoving = true;
        OnMove?.Invoke();

        _spriteRenderer.sortingOrder = 99;
        _dropZone.IsInteractable = false;

        _audioSource.PlayOneShot(_busMove);
        Sequence.Create()
            .Chain(Tween.PositionX(transform, target.position.x, 3))
            .ChainCallback(() => transform.position = target.position)
            .ChainCallback(() => _spriteRenderer.sortingOrder = _initialSortingOrder)
            .ChainCallback(() => _dropZone.IsInteractable = true)
            .ChainCallback(() => _audioSource.PlayOneShot(_busStop))
            .ChainCallback(() =>
            {
                _isMoving = false;
                if (destroyOnArrive)
                    Destroy(gameObject);
            });
    }

    private void OnClick(InputAction.CallbackContext ctx)
    {
        if (!_isMouseOn) return;
        if(_isMoving) return;

        switch (_currentPhase)
        {
            case Phase.PickupPassenger:
                if (BusManager.Instance.GetBusIn(Phase.GetMedicine) != null) 
                {
                    Notifier.Instance.Notify("มีรถบัสอยู่ข้างหน้า!");
                    return;
                }

                MoveTo(_hospitalCheckPoint);
                _currentPhase = Phase.GetMedicine;
                break;
            case Phase.GetMedicine:
                MoveTo(_outCheckPoint, true);
                _currentPhase = Phase.Out;
                break;
        }
    }

    public bool TryAddPassenger(Passenger passenger)
    {
        if (passenger == null)
        {
            Debug.LogWarningFormat("<color=yellow><b>Passenger is null!</b></color>");
            Notifier.Instance.Notify("Passenger is null!");
            return false;
        }

        if (OnBoardPassengers.Count + 1 > _maxPassenger)
        {
            Debug.LogWarningFormat("<color=red><b>Bus is full!</b></color>");
            Notifier.Instance.Notify("รถบัสเต็มแล้ว!");
            return false;
        }

        OnBoardPassengers.Add(passenger);
        OnPassengerUpdated?.Invoke();
        return true;
    }

    public bool TryUsePill(Pill pill)
    {
        if (pill == null)
        {
            Debug.LogWarningFormat("<color=yellow><b>Pill is null!</b></color>");
            Notifier.Instance.Notify("Pill is null!");
            return false;
        }

        if (OnBoardPassengers.Count == 0)
        {
            Debug.LogWarningFormat("<color=red><b>No passenger on board!</b></color>");
            Notifier.Instance.Notify("ไม่มีผู้โดยสารบนรถ!");
            return false;
        }

        var passenger = FindPassengerWithIllness(pill.Type.Illness);
        if (passenger == null)
        {
            Debug.LogWarningFormat("<color=red><b>No passenger with this illness!</b></color>");
            Notifier.Instance.Notify("ไม่มีผู้โดยสารที่ต้องการยานี้!");
            return false;
        }

        OnBoardPassengers.RemoveAt(0);
        OnPassengerUpdated?.Invoke();
        Destroy(passenger.gameObject);
        return true;
    }

    Passenger FindPassengerWithIllness(IllnessFlag illness)
    {
        foreach (var passenger in OnBoardPassengers)
        {
            if (passenger.Illness.Name == illness.Name)
            {
                return passenger;
            }
        }

        return null;
    }

    void OnEnable()
    {
        InputReader.OnClick.AddListener(OnClick);
    }

    void OnDisable()
    {
        InputReader.OnClick.RemoveListener(OnClick);
    }

    void Update()
    {
        _isMouseOn = InputReader.IsMouseOn(_spriteRenderer.gameObject);
    }
}
