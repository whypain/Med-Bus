using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public static UnityEvent<InputAction.CallbackContext> OnStartDrag = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnEndDrag = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnClick = new UnityEvent<InputAction.CallbackContext>();
    public static Vector2 CurrPos;

    [SerializeField] InputActionReference _startDragAction;
    [SerializeField] InputActionReference _screenPos;
    [SerializeField] InputActionReference _clickAction;

    private void OnEnable()
    {
        _startDragAction.action.Enable();
        _startDragAction.action.performed += OnStartDrag.Invoke;
        _startDragAction.action.canceled += OnEndDrag.Invoke;

        _screenPos.action.Enable();
        _screenPos.action.performed += _ => CurrPos = _screenPos.action.ReadValue<Vector2>();

        _clickAction.action.Enable();
        _clickAction.action.performed += OnClick.Invoke;

        GameManager.Instance.OnGameOver.AddListener(() => gameObject.SetActive(false));
    }

    private void OnDisable()
    {
        _startDragAction.action.Disable();
        _startDragAction.action.performed -= OnStartDrag.Invoke;
        _startDragAction.action.canceled -= OnEndDrag.Invoke;

        _screenPos.action.Disable();
        _screenPos.action.performed -= _ => CurrPos = _screenPos.action.ReadValue<Vector2>();

        _clickAction.action.Disable();
        _clickAction.action.performed -= OnClick.Invoke;

        GameManager.Instance.OnGameOver.RemoveListener(() => gameObject.SetActive(false));
    }

    public static bool IsMouseOn(GameObject gameObject)
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(CurrPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        return hit && hit.collider.gameObject == gameObject;
    }
}
