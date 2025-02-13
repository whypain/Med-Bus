using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneUnloader : MonoBehaviour
{
    public static System.Action OnSceneUnloaded;

    public void UnloadThisScene()
    {
        SceneManager.UnloadSceneAsync(gameObject.scene);
        OnSceneUnloaded?.Invoke();
    }
}
