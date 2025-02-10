using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Passenger : MonoBehaviour, IDroppable
{
    // just a passenger
    [HideInInspector] public PassengerManager.SpawnPoint WaitingSpot;
    public AnimationClip IdleAnim;
    public AnimationClip HeldAnim;

    public IllnessFlag Illness;
    public Dialogues Dialogue;

    [SerializeField] GameObject _illnessBubble;
    [SerializeField] TMP_Text _illnessTextBox;
    [SerializeField] Draggable _draggable;

    bool _isMouseOn;
    Animator _animation;

    void Start()
    {
        _animation = GetComponent<Animator>();

        _illnessBubble.SetActive(SceneManager.GetActiveScene().name == "BusStop2");
        _illnessTextBox.text = Illness.Symptoms[Random.Range(0, Illness.Symptoms.Length)];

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
            if (_animation.GetCurrentAnimatorStateInfo(0).IsName(IdleAnim.name))
                _animation.Play(HeldAnim.name);
        }
        else if (transform.position == WaitingSpot.transform.position)
        {
            if (_animation.GetCurrentAnimatorStateInfo(0).IsName(HeldAnim.name))
                _animation.Play(IdleAnim.name);
        }

        _isMouseOn = InputReader.IsMouseOn(gameObject);
    }

    void OnEnable()
    {
        if (gameObject.scene.name != "BusStop") return;

        InputReader.OnClick.AddListener(Talk);
    }

    void OnDisable()
    {
        if (gameObject.scene.name != "BusStop") return;

        InputReader.OnClick.RemoveListener(Talk);
    }

    void Talk(InputAction.CallbackContext context)
    {
        if (!_isMouseOn) return;

        AudioManager.Instance.PlayClickSFX();

        DialogueUI.Instance?.Show(Dialogue.Text, IdleAnim);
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
