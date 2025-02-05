using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager>
{
    public UnityEvent OnGameStart = new UnityEvent();
    public UnityEvent OnGameOver = new UnityEvent();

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
        ScoreSystem.Instance.Initialize(PassengerManager.Instance.AllPassengerCount);
    }

    [Button]
    public void GameOver()
    {
        Debug.Log("Game Over");
        AudioManager.Instance.PlaySFX(AudioManager.Instance.GameOverSound);
        OnGameOver?.Invoke();
    }
}
