using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] SceneAsset sceneToLoad;

    public void LoadScene()
    {
        if (sceneToLoad != null)
            SceneManager.LoadScene(sceneToLoad.name);
    }

    public void ExitButton()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
            Application.Quit();

        else
            SceneManager.LoadScene(0);
    }
}
