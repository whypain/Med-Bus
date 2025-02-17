using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

public class Draggable : MonoBehaviour
{
    [SerializeField] bool _pinStartPosition = true;
    [SerializeField] float _moveDuration = 0.3f;
    [SerializeField] Ease _ease = Ease.OutBack;

    private DropZone _dropZone;
    private Vector2 _currPos => InputReader.CurrPos;
    private Vector3 _offset;

    private Vector3 _startPosition;
    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private Canvas _canvas;
    private int _initialSortingOrder;
    private int _initialCanvasOrder;

    public bool IsDragging;
    private bool _isMouseOn;

    #region DraggingFunctions

    public void SetStartPosition(Vector3 position)
    {
        if (!_pinStartPosition) return;
        _startPosition = position;
    }

    public void ReturnToStartPosition()
    {
        if (!_pinStartPosition) return;
        Sequence.Create()
                .Chain(Tween.RigidbodyMovePosition(_rigidbody, endValue: _startPosition, _moveDuration, _ease));

        _spriteRenderer.sortingOrder = _initialSortingOrder;
        if (_canvas) _canvas.sortingOrder = _initialCanvasOrder;
    }

    private void StartDrag(InputAction.CallbackContext context)
    {
        if (!_isMouseOn) return;

        _spriteRenderer.sortingOrder = 100;
        if (_canvas) _canvas.sortingOrder = 100;

        AudioManager.Instance.PlayClickSFX();

        _offset = Camera.main.ScreenToWorldPoint(_currPos) - transform.position;
        _offset.z = 0f;

        IsDragging = true;
        Debug.Log($"Start dragging {gameObject.name}");
    }

    private void EndDrag(InputAction.CallbackContext _)
    {
        if (!IsDragging) return;

        IsDragging = false;

        if (_dropZone && _dropZone.IsInteractable)
        {
            _dropZone.OnDrop(this);
            Debug.Log($"End dragging {gameObject.name}");
            return;
        }

        if (_pinStartPosition)
        {
            ReturnToStartPosition();
        }

        _spriteRenderer.sortingOrder = _initialSortingOrder;
        if (_canvas) _canvas.sortingOrder = _initialCanvasOrder;

        Debug.Log($"End dragging {gameObject.name}");
    }

    private void Update()
    {
        _isMouseOn = InputReader.IsMouseOn(gameObject);

        if (!IsDragging) return;

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(_currPos);
        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z) - _offset;
    }

    private void OnEnable()
    {
        InputReader.OnStartDrag.AddListener(StartDrag);
        InputReader.OnEndDrag.AddListener(EndDrag);
    }

    private void OnDisable()
    {
        InputReader.OnStartDrag.RemoveListener(StartDrag);
        InputReader.OnEndDrag.RemoveListener(EndDrag);
    }

    #endregion

    private void Awake()
    {
        if (_pinStartPosition)
        {
            _startPosition = transform.position;
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _canvas = GetComponentInChildren<Canvas>();

        _initialSortingOrder = _spriteRenderer.sortingOrder;
        if (_canvas) _initialCanvasOrder = _canvas.sortingOrder;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out DropZone dropZone))
        {
            dropZone.OnHover(this);
            _dropZone = dropZone;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out DropZone dropZone))
        {
            dropZone.OnExitHover(this);
            _dropZone = null;
        }
    }

}
