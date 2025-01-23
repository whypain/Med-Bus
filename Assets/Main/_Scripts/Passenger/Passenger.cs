using NaughtyAttributes;
using UnityEngine;

public class Passenger : MonoBehaviour
{
    // just a passenger
    public PassengerSO Details;
    [ShowNativeProperty] public string Illness => Details?.Illness; 
}
