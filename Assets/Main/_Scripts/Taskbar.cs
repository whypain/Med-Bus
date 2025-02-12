using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Taskbar : MonoBehaviour
{
    public static int count = 0;

    [SerializeField] GameObject _content;
    [SerializeField] Button _exitButton;

    void Awake()
    {
        _exitButton.onClick.RemoveAllListeners();
    }

    void OnEnable()
    {
        count++;
        if (count > 1)
        {
            Destroy(gameObject);
        }

        CutScenePlayer.OnCutSceneStart += HideContent;
        CutScenePlayer.OnCutSceneEnd += ShowContent;

        SceneManager.sceneLoaded += (scene, mode) => OnSceneSwitched();
    }

    void OnDisable()
    {
        count--;

        CutScenePlayer.OnCutSceneStart -= HideContent;
        CutScenePlayer.OnCutSceneEnd -= ShowContent;

        SceneManager.sceneLoaded -= (scene, mode) => OnSceneSwitched();
    }

    void HideContent()
    {
        if (_content) _content.SetActive(false);
    }

    void ShowContent()
    {
        if (_content) _content.SetActive(true);
    }

    void OnSceneSwitched()
    {
        string scene = SceneManager.GetActiveScene().name;

        Debug.Log($"Scene switched to {scene}");
        
        if (scene == "BusStop" || scene == "BusStop2")
        {
            _exitButton.onClick.RemoveAllListeners();
            _exitButton.onClick.AddListener(() => SceneManager.LoadScene("SelectMode"));
        }
        else
        {
            _exitButton.onClick.RemoveAllListeners();
            _exitButton.onClick.AddListener(() => SceneManager.LoadScene("StartMenu"));
        }
    }
}
