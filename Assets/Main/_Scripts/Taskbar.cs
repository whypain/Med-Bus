using UnityEngine;

public class Taskbar : MonoBehaviour
{
    public static int count = 0;

    [SerializeField] GameObject _content;

    void OnEnable()
    {
        count++;
        if (count > 1)
        {
            Destroy(gameObject);
        }

        CutScenePlayer.OnCutSceneStart += HideContent;
        CutScenePlayer.OnCutSceneEnd += ShowContent;
    }

    void OnDisable()
    {
        count--;

        CutScenePlayer.OnCutSceneStart -= HideContent;
        CutScenePlayer.OnCutSceneEnd -= ShowContent;
    }

    void HideContent()
    {
        if (_content) _content.SetActive(false);
    }

    void ShowContent()
    {
        if (_content) _content.SetActive(true);
    }
}
