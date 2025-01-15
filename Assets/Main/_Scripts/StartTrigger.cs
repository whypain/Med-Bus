using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using PrimeTween;

public class StartTrigger : MonoBehaviour
{
    [SerializeField] SceneAsset sceneToLoad;
    [SerializeField] InputAction triggerAction;

    bool isTriggered = false;

    void OnEnable()
    {
        Debug.Log("Enable");
        triggerAction.Enable();

        triggerAction.performed += _ => BeginLoadScene();
        triggerAction.performed += _ => OnDisable();
    }

    void OnDisable()
    {
        triggerAction.Disable();

        triggerAction.performed -= _ => BeginLoadScene();
        triggerAction.performed -= _ => OnDisable();
    }

    public void BeginLoadScene()
    {
        if (isTriggered) return;
        isTriggered = true;

        Debug.Log("PlayAnimation");
        GetComponent<IAnimation>().PlayAnimation(callback: LoadScene);

        void LoadScene()
        {
            // Load Scene
            if (sceneToLoad != null)
            {
                Debug.Log("Loading Scene: " + sceneToLoad.name);
                SceneManager.LoadScene(sceneToLoad.name);
            }
        }
    }
    public void Disable() => OnDisable();
}
