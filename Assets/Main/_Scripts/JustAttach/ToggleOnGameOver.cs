using UnityEngine;

public class ToggleOnGameOver : MonoBehaviour
{
    [SerializeField] bool _isEnableOnGameOver;
    [SerializeField] GameObject _gameObject;
    [SerializeField] AnimationScript _animationScript;

    public void OnGameOver()
    {
        Debug.Log(typeof(ToggleOnGameOver) + " On " + gameObject.name);

        if (_isEnableOnGameOver)
        {
            _gameObject.SetActive(true);
            _animationScript?.PlayOnDiffTarget(_gameObject.transform);
        }
        else
        {
            Debug.Log($"Playing {nameof(_animationScript)} on {gameObject.name}");
            _animationScript?.PlayDefaultAnim(callback: () => gameObject.SetActive(false));
        }
    }
}
