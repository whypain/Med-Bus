using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class Passenger : MonoBehaviour, IDropEffect
{
    // just a passenger
    [HideInInspector] public PassengerManager.SpawnPoint WaitingSpot;

    public Sprite DialogueImage; //TODO: Update when we have different expressions
    public Sprite IdleSprite;
    public Sprite HeldSprite;

    public IllnessFlag Illness;
    public Dialogues Dialogue;

    [SerializeField] Draggable _draggable;

    bool _isMouseOn;
    SpriteRenderer _spriteRenderer;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (WaitingSpot == null || WaitingSpot.transform == null)
        {
            Debug.Log("Waiting spot is null, creating new one");
            WaitingSpot = new PassengerManager.SpawnPoint(transform);
        }
    }

    void Update()
    {
        if (_draggable.IsDragging)
        {
            _spriteRenderer.sprite = HeldSprite;
        }
        else if (transform.position == WaitingSpot.transform.position)
        {
            _spriteRenderer.sprite = IdleSprite;
        }

        _isMouseOn = InputReader.IsMouseOn(_spriteRenderer.gameObject);
    }

    void OnEnable()
    {
        InputReader.OnClick.AddListener(Talk);
    }

    void OnDisable()
    {
        InputReader.OnClick.RemoveListener(Talk);
    }

    void Talk(InputAction.CallbackContext context)
    {
        if (!_isMouseOn) return;

        AudioManager.Instance.PlayClickSFX();

        DialogueImage = IdleSprite; // TODO: Update when we have different expressions
        DialogueUI.Instance.Show(Dialogue.Text, DialogueImage);
    }

    public void OnDropEffect()
    {
        PassengerManager.Instance.RemoveWaitingPassenger(this);
        gameObject.SetActive(false);
    }

    public void ReturnToStartPosition()
    {
        WaitingSpot.isOccupied = true;
        _draggable.ReturnToStartPosition();
    }
}
