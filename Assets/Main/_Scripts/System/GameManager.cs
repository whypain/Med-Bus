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

    void Start()
    {
        AudioManager.Instance.PlayMainAudio(AudioManager.Instance.Bgm, true);
        AudioManager.Instance.PlayAmbientAudio(AudioManager.Instance.Ambient, true);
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
        ScoreSystem.Instance.EvaluateScoreAndSubmission(passengers, Bus.Instance.Behaviour);

        Bus.Instance.BusSeats.Clear();

        // check if the game is over
        if (ScoreSystem.Instance.IsGameOver())
        {
            GameOver();
            return;
        }
    }

    [Button]
    public void GameOver()
    {
        Debug.Log("Game Over");
        AudioManager.Instance.PlaySFX(AudioManager.Instance.GameOverSound);
        OnGameOver?.Invoke();
    }
}
