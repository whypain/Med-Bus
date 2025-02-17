using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public static UnityEvent<InputAction.CallbackContext> OnStartDrag = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnEndDrag = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnClick = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnPressDown = new UnityEvent<InputAction.CallbackContext>();
    public static Vector2 CurrPos;

    [SerializeField] InputActionReference _screenPos;
    [SerializeField] InputActionReference _clickAction;
    [SerializeField] InputActionReference _pressDownAction;
    [SerializeField] float _dragThreshold = 0.1f;

    private Vector2 _startPosition;
    private bool _isPressing;
    private bool _isDragging;

    private void OnEnable()
    {
        _screenPos.action.Enable();
        _screenPos.action.performed += _ => CurrPos = _screenPos.action.ReadValue<Vector2>();
        _screenPos.action.performed += OnPointerMoved;

        _clickAction.action.Enable();

        _pressDownAction.action.Enable();
        _pressDownAction.action.started += OnPressStarted;
        _pressDownAction.action.performed += OnPressDown.Invoke;
        _pressDownAction.action.canceled += OnPressReleased;

        GameManager.Instance.OnGameOver.AddListener(() => gameObject.SetActive(false));
    }

    private void OnDisable()
    {
        _screenPos.action.Disable();
        _screenPos.action.performed -= _ => CurrPos = _screenPos.action.ReadValue<Vector2>();

        _clickAction.action.Disable();
        _clickAction.action.performed -= OnClick.Invoke;

        _pressDownAction.action.Disable();
        _pressDownAction.action.started -= OnPressStarted;
        _pressDownAction.action.performed -= OnPressDown.Invoke;
        _pressDownAction.action.canceled -= OnPressReleased;

        GameManager.Instance.OnGameOver.RemoveListener(() => gameObject.SetActive(false));
    }

    private void OnPressStarted(InputAction.CallbackContext _)
    {
        _startPosition = CurrPos;
        _isPressing = true;
        _isDragging = false;
    }

    private void OnPointerMoved(InputAction.CallbackContext context)
    {
        if (_isPressing)
        {
            Vector2 currentPosition = context.ReadValue<Vector2>();
            float distance = Vector2.Distance(_startPosition, currentPosition);

            if (distance > _dragThreshold && !_isDragging) 
            {
                _isDragging = true;
                Debug.Log("Drag detected!");
                OnStartDrag.Invoke(context);
            }
        }
    }

    private void OnPressReleased(InputAction.CallbackContext context)
    {
        if (_isDragging)
        {
            Debug.Log("Released");
            OnEndDrag.Invoke(context);
        }
        else
        {
            Debug.Log("Click detected!");
            OnClick.Invoke(context);
        }

        _isPressing = false;
        _isDragging = false;
    }

    public static string GetMouseHoveredObject()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(CurrPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        return hit ? hit.collider.gameObject.name : null;
    }

    public static bool IsMouseOn(GameObject gameObject)
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(CurrPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        return hit && hit.collider.gameObject == gameObject && !EventSystem.current.IsPointerOverGameObject();
    }
}
