using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PassengerFactory", menuName = "PassengerFactory")]
public class PassengerFactory : ScriptableObject 
{
    // just spawn
    [SerializeField] GameObject _passengerPrefab;
    [SerializeField] List<PassengerSO> _passengerList;

    Queue<PassengerSO> _passengerQueue;

    public bool HasPassenger() => _passengerQueue.Count > 0;
    public int AllPassengerCount => _passengerList.Count;
    public int CurrentPassengerCount => _passengerQueue.Count;

    void OnEnable()
    {
        InitializeQueue();
    }

    public void InitializeQueue()
    {
        _passengerQueue = new Queue<PassengerSO>(_passengerList);
        _passengerQueue = _passengerQueue.Shuffle();
        Debug.LogFormat($"<color=green><b>Passenger Queue Count: {_passengerQueue.Count}</b></color>");
    }
    
    Passenger CreatePassenger(PassengerSO details)
    {
        var passenger = Instantiate(_passengerPrefab).GetComponent<Passenger>();
        passenger.Details = details;

        var passengerSprite = passenger.GetComponent<SpriteRenderer>();
        passengerSprite.sprite = details.PassengerSprite;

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
