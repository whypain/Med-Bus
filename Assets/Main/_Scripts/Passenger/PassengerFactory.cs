using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PassengerFactory", menuName = "Passenger/Factory")]
public class PassengerFactory : ScriptableObject 
{
    // just spawn
    [SerializeField] GameObject _passengerPrefab;
    [SerializeField] List<PassengerInfo> _passengerList;

    Queue<PassengerInfo> _passengerQueue;

    public bool HasPassenger() => _passengerQueue.Count > 0;
    public int AllPassengerCount => _passengerList.Count;
    public int CurrentPassengerCount => _passengerQueue.Count;

    void OnEnable()
    {
        InitializeQueue();
    }

    public void InitializeQueue()
    {
        _passengerQueue = new Queue<PassengerInfo>(_passengerList);
        _passengerQueue = _passengerQueue.Shuffle();
        Debug.LogFormat($"<color=green><b>Passenger Queue Count: {_passengerQueue.Count}</b></color>");
    }
    
    Passenger CreatePassenger(PassengerInfo details)
    {
        var passenger = Instantiate(_passengerPrefab).GetComponent<Passenger>();

        var passengerSpritesPair = details.GetRandomSprites();
        passenger.IdleSprite = passengerSpritesPair.Idle;
        passenger.HeldSprite = passengerSpritesPair.Held;

        var passengerSprite = passenger.GetComponent<SpriteRenderer>();
        passengerSprite.sprite = passenger.IdleSprite;

        passenger.Illness = details.Illness;
        passenger.Dialogue = details.GetRandomDialogue();

        ScoreSystem.Instance.AddPerfectScore(passenger.Dialogue.Score);

        passenger.name = $"Passenger_With_{details.Illness}";

        return passenger;
    }

    public Passenger CreateNewPassenger()
    {
        if (_passengerQueue.Count <= 0)
        {
            Debug.LogWarning("No passengers in queue");
            return null;
        }

        var details = _passengerQueue.Dequeue();
        return CreatePassenger(details);
    }

}
