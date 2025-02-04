using System.Collections.Generic;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager>
{
    public UnityEvent OnGameStart = new UnityEvent();
    public UnityEvent OnGameOver = new UnityEvent();

    // Control game logic
    void Awake()
    {
        PrimeTweenConfig.warnEndValueEqualsCurrent = false;
        PrimeTweenConfig.warnTweenOnDisabledTarget = false;
    }

    void Start()
    {
        Debug.Log("Game Started");
        OnGameStart?.Invoke();

        PassengerManager.Instance.SpawnNewPassengersToFill();
    }
    
    public void OnBusCalled()
    {
        List<Passenger> passengers = Bus.Instance.BusSeats.Passengers ?? new List<Passenger>();
        if (passengers.Count == 0)
        {
            Debug.LogWarning("No passengers in the bus");
            return;
        }

        Bus.Instance.BusSeats.Clear();
    }

    [Button]
    public void GameOver()
    {
        Debug.Log("Game Over");
        AudioManager.Instance.PlaySFX(AudioManager.Instance.GameOverSound);
        OnGameOver?.Invoke();
    }
}
