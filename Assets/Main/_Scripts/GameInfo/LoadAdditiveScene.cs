using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadAdditiveScene : MonoBehaviour
{
    public static System.Action OnSceneLoaded;

    public void LoadAdditiveSceneByName(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            if (!SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
                OnSceneLoaded?.Invoke();
            }
        }
    }
}
