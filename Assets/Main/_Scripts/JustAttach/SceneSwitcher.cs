using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] int sceneToLoad;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    public void ExitButton()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
            Application.Quit();

        else
            SceneManager.LoadScene(0);
    }
}
