using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PassengerFactory", menuName = "Passenger/Factory")]
public class PassengerFactory : ScriptableObject 
{
    // just spawn
    [SerializeField] GameObject _passengerPrefab;
    
    public Passenger CreatePassenger(PassengerInfo details)
    {
        var passenger = Instantiate(_passengerPrefab).GetComponent<Passenger>();

        var passengerAnimPair = details.GetRandomAnims();
        Debug.Log(passengerAnimPair.IdleAnim.name);

        var passengerAnim = passenger.GetComponent<Animator>();

        passenger.IdleAnim = passengerAnimPair.IdleAnim;
        passenger.HeldAnim = passengerAnimPair.Held;
        
        passengerAnim.Play(passenger.IdleAnim.name);

        passenger.Illness = details.Illness;
        passenger.Dialogue = details.GetRandomDialogue();

        passenger.name = $"Passenger_With_{details.Illness}";

        return passenger;
    }

}
