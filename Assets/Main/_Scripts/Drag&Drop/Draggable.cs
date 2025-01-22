using UnityEngine;
using UnityEngine.InputSystem;

public class Draggable : MonoBehaviour
{
    private DropZone _dropZone;
    private Vector2 _currPos => DragInputReader.CurrPos;
    private Vector3 _offset;

    private bool _isDragging;
    private bool _isMouseOn
    {
        get
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(_currPos);
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
            return hit && hit.collider.gameObject == gameObject;
        }
    }

    #region DraggingFunctions

    private void StartDrag(InputAction.CallbackContext context)
    {
        if (!_isMouseOn) return;

        _offset = Camera.main.ScreenToWorldPoint(_currPos) - transform.position;
        _offset.z = 0f;

        _isDragging = true;
        Debug.Log($"Start dragging {gameObject.name}");
    }

    private void EndDrag(InputAction.CallbackContext _)
    {
        if (!_isDragging) return;

        _isDragging = false;
        _dropZone?.OnDrop(this);
        Debug.Log($"End dragging {gameObject.name}");
    }

    private void Update()
    {
        if (!_isDragging) return;
        

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(_currPos);
        transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z) - _offset;
    }

    private void OnEnable()
    {
        DragInputReader.OnStartDrag.AddListener(StartDrag);
        DragInputReader.OnEndDrag.AddListener(EndDrag);
    }

    private void OnDisable()
    {
        DragInputReader.OnStartDrag.RemoveListener(StartDrag);
        DragInputReader.OnEndDrag.RemoveListener(EndDrag);
    }

    #endregion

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
