using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DragInputReader : MonoBehaviour
{
    public static UnityEvent<InputAction.CallbackContext> OnStartDrag = new UnityEvent<InputAction.CallbackContext>();
    public static UnityEvent<InputAction.CallbackContext> OnEndDrag = new UnityEvent<InputAction.CallbackContext>();
    public static Vector2 CurrPos;

    [SerializeField] InputActionReference _startDragAction;
    [SerializeField] InputActionReference _screenPos;

    private void OnEnable()
    {
        _startDragAction.action.Enable();
        _startDragAction.action.performed += OnStartDrag.Invoke;
        _startDragAction.action.canceled += OnEndDrag.Invoke;

        _screenPos.action.Enable();
        _screenPos.action.performed += _ => CurrPos = _screenPos.action.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        _startDragAction.action.Disable();
        _startDragAction.action.performed -= OnStartDrag.Invoke;
        _startDragAction.action.canceled -= OnEndDrag.Invoke;

        _screenPos.action.Disable();
        _screenPos.action.performed -= _ => CurrPos = _screenPos.action.ReadValue<Vector2>();
    }
}
