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
}
