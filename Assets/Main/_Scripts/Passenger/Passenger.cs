using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class Passenger : MonoBehaviour, IDroppable
{
    // just a passenger
    [HideInInspector] public PassengerManager.SpawnPoint WaitingSpot;
    public AnimationClip IdleAnim;
    public AnimationClip HeldAnim;

    public IllnessFlag Illness;
    public Dialogues Dialogue;

    [SerializeField] Draggable _draggable;

    bool _isMouseOn;
    Animator _animation;

    void Start()
    {
        _animation = GetComponent<Animator>();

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
            _animation.Play(HeldAnim.name);
        }
        else if (transform.position == WaitingSpot.transform.position)
        {
            _animation.Play(IdleAnim.name);
        }

        _isMouseOn = InputReader.IsMouseOn(gameObject);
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

        DialogueUI.Instance.Show(Dialogue.Text, IdleAnim);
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
