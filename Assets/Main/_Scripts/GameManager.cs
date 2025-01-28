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
    
    public void OnBusCalled()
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

        // check if the game is over
        if (ScoreSystem.Instance.IsGameOver())
        {
            Debug.Log("Game Over");
            OnGameOver?.Invoke();
            return;
        }
    }

    [Button]
    public void GameOver()
    {
        OnGameOver?.Invoke();
    }
}
