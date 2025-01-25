using UnityEngine;

public class ToggleOnGameOver : MonoBehaviour
{
    [SerializeField] bool _isEnableOnGameOver;
    [SerializeField] AnimationScript _animationScript;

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
        if (_isEnableOnGameOver)
        {
            gameObject.SetActive(true);
            _animationScript.PlayDefaultAnim();
        }
        else
        {
            _animationScript.PlayDefaultAnim(callback: () => gameObject.SetActive(false));
        }
    }
}
