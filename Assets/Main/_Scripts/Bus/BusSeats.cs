using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class BusSeats : MonoBehaviour
{
    [SerializeField] Button[] _heads;
    [SerializeField, ReadOnly] List<Passenger> _passengers = new List<Passenger>();

    public List<Passenger> Passengers => _passengers;

    void Awake()
    {
        ResetButtons();
    }

    public Passenger AddPassenger(Passenger passenger)
    {
        if (passenger == null)
        {
            Debug.LogWarningFormat("<color=yellow><b>Passenger is null!</b></color>");
            return null;
        }

        if (_passengers.Count + 1 > _heads.Length)
        {
            Debug.LogWarningFormat("<color=red><b>Bus is full!</b></color>");
            return null;
        }

        _passengers.Add(passenger);
        _heads[_passengers.Count - 1].interactable = true;
        Debug.LogFormat($"<color=green><b>{passenger.name} added to bus</b></color>");
        
        // use score system to eval the score
        ScoreSystem.Instance.EvaluateScoreAndSubmission(passenger);
        return passenger;
    }

    void ResetButtons()
    {
        foreach (var head in _heads)
        {
            head.interactable = false;
        }
    }

    public void Clear()
    {
        _passengers.ForEach(p => Destroy(p));
        _passengers.Clear();
        ResetButtons();
    }
}
