using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartTrigger : MonoBehaviour
{
    [SerializeField] int sceneToLoad;
    [SerializeField] InputAction triggerAction;

    public static event System.Action OnStartTriggered;

    bool isTriggered = false;

    void OnEnable()
    {
        Debug.Log("Enable");
        triggerAction.Enable();

        triggerAction.performed += _ => FadeOutElements();
        triggerAction.performed += _ => OnDisable();

        CutScenePlayer.OnCutSceneEnd += LoadScene;
    }

    void OnDisable()
    {
        triggerAction.Disable();

        triggerAction.performed -= _ => FadeOutElements();
        triggerAction.performed -= _ => OnDisable();

        CutScenePlayer.OnCutSceneEnd -= LoadScene;
    }

    public void FadeOutElements()
    {
        if (isTriggered) return;
        isTriggered = true;

        Debug.Log("PlayAnimation");
        GetComponent<AnimationScript>().PlayDefaultAnim(OnStartTriggered.Invoke);

    }

    public void LoadScene()
    {
        // Load Scene
        Debug.Log("Loading Scene: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }

    public void Disable() => OnDisable();
}
