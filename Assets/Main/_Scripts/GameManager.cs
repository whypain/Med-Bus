using System.Collections.Generic;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager>
{
    public UnityEvent OnGameOver = new UnityEvent();

    // Control game logic
    void Awake()
    {
        PrimeTweenConfig.warnEndValueEqualsCurrent = false;
        PrimeTweenConfig.warnTweenOnDisabledTarget = false;
    }
    
    void OnBusCalled()
    {
        List<Passenger> passengers = Bus.Instance.BusSeats.Passengers ?? new List<Passenger>();
        if (passengers.Count == 0)
        {
            Debug.LogWarning("No passengers in the bus");
            return;
        }
        // use score system to eval the score
        ScoreSystem.Instance.EvaluateScoreAndSubmission(passengers, Bus.Instance.Flag);

        Bus.Instance.BusSeats.Clear();

        // kill passengers that are in the bus
        foreach (var passenger in passengers)
        {
            Destroy(passenger.gameObject);
        }

        // check if the game is over
        if (ScoreSystem.Instance.IsGameOver())
        {
            Debug.Log("Game Over");
            OnGameOver?.Invoke();
            return;
        }

        // spawn new passenger
        PassengerManager.Instance.SpawnNewPassengersToFill();
    }

    void OnEnable()
    {
        Bus.Instance.OnBusCalled.AddListener(OnBusCalled);
    }

    void OnDisable()
    {
        Bus.Instance.OnBusCalled.RemoveListener(OnBusCalled);
    }

    [Button]
    public void GameOver()
    {
        OnGameOver?.Invoke();
    }
}
