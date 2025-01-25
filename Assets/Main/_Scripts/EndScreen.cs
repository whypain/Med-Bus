using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] Canvas _endScreen;
    
    void OnEnable()
    {
        GameManager.Instance.OnGameOver.AddListener(OnGameOver);
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameOver.RemoveListener(OnGameOver);
    }

    void OnGameOver()
    {
        _endScreen.enabled = true;
    }
}
