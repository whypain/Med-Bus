using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneUnloader : MonoBehaviour
{
    public void UnloadThisScene()
    {
        SceneManager.UnloadSceneAsync(gameObject.scene);
    }
}
