using System.Collections;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ShopBusUnit : MonoBehaviour
{
    [SerializeField] BusType _product;
    [SerializeField] GameObject _productPrefab;
    [SerializeField] int _maxPassenger;

    [Header("Cooldown")]
    [SerializeField] int _cooldownSeconds;
    [SerializeField] CooldownTimer _cooldownTimer;

    [SerializeField, Foldout("Animation")]
    private float _duration = 3f;

    [SerializeField, Foldout("Animation")]
    private float _delay = 2f;

    [SerializeField, Foldout("Animation")]
    private float _travelDistance = 20f;

    [Foldout("Animation")]
    private SpriteRenderer _spriteRenderer;

    public static UnityEvent<BusType, int, GameObject> OnBusUnitBought = new UnityEvent<BusType, int, GameObject>();

    private bool _isAvailable;
    private bool _isMouseOn;
    private Vector3 _initialPosition;
    private int _initialSortingOrder;

    public bool IsAvailable
    {
        get => _isAvailable;
        private set
        {
            _isAvailable = value;
            AvailabilityChanged(value);
        }
    }


    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        IsAvailable = true;
        _initialPosition = transform.position;
        _initialSortingOrder = _spriteRenderer.sortingOrder;
    }

    private void OnClick(InputAction.CallbackContext _)
    {
        if (!IsAvailable) return;

        if (!_isMouseOn) return;

        // check if there is a bus in the pickup phase
        if (BusManager.Instance.GetBusIn(BusManager.Phase.PickupPassenger) != null) 
        {
            Notifier.Instance.Notify("มีรถบัสอยู่ข้างหน้า!");
            return;
        }

        IsAvailable = false;
        _cooldownTimer.StartCooldown(_cooldownSeconds, FadeBackAnim);

        OnBusUnitBought?.Invoke(_product, _maxPassenger, _productPrefab);

        // animation
        TheAnimation();
    }

    [Button]
    private void TheAnimation()
    {
        _spriteRenderer.sortingOrder = 99;

        Sequence.Create()
            .Chain(Tween.PunchScale(transform, Vector3.one * -0.1f, 0.1f))
            .Group(Tween.PositionX(transform, transform.position.x + _travelDistance, _duration))
            .Group(Tween.Delay(_delay))
            .Group(Tween.Alpha(_spriteRenderer, endValue: 0f, duration: 1f))
            .ChainCallback(() => transform.position = _initialPosition);
    }

    private void FadeBackAnim()
    {
        Sequence.Create()
            .Chain(Tween.Alpha(_spriteRenderer, endValue: 1f, duration: 1f))
            .ChainCallback(() => IsAvailable = true);
        
        _spriteRenderer.sortingOrder = _initialSortingOrder;
    }

    private void AvailabilityChanged(bool isAvailable)
    {
        // change sprite color
    }

    private void OnEnable()
    {
        InputReader.OnClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        InputReader.OnClick.RemoveListener(OnClick);
    }

    void Update()
    {
        _isMouseOn = InputReader.IsMouseOn(gameObject);
    }
}
