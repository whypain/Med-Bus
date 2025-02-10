using UnityEngine;
using UnityEngine.Video;

public class CutScenePlayer : MonoBehaviour
{
    public static event System.Action OnCutSceneStart;
    public static event System.Action OnCutSceneEnd;

    [SerializeField] string _cutSceneName;
    [SerializeField] GameObject[] _objectsToDisable;
    [SerializeField] GameObject[] _objectsToEnable;

    VideoPlayer _videoPlayer;

    void Awake()
    {
        _videoPlayer = GetComponent<VideoPlayer>();

        string path = System.IO.Path.Combine(Application.streamingAssetsPath, _cutSceneName + ".mp4");
        Debug.Log(path);
        _videoPlayer.url = path;

        _videoPlayer.Prepare();
        _videoPlayer.prepareCompleted += (vp) => PlayCutScene();
    }

    void PlayCutScene()
    {
        Debug.Log("Cutscene started");
        _videoPlayer.Play();

        OnCutSceneStart.Invoke();

        foreach (var obj in _objectsToDisable)
        {
            obj.SetActive(false);
        }

        foreach (var obj in _objectsToEnable)
        {
            obj.SetActive(true);
        }
    }

    void OnCutSceneEnded()
    {
        OnCutSceneEnd.Invoke();
        Debug.Log("Cutscene ended");

        foreach (var obj in _objectsToDisable)
        {
            obj.SetActive(true);
        }

        foreach (var obj in _objectsToEnable)
        {
            obj.SetActive(false);
        }

        _videoPlayer.Stop();
        _videoPlayer.time = 0f;
    }

    public void SkipCutScene()
    {
        _videoPlayer.time = _videoPlayer.length - 0.1f;
    }

    void OnError()
    {
        OnCutSceneEnd();
        Debug.LogError("Error playing cutscene");
    }

    void OnEnable()
    {
        _videoPlayer.loopPointReached += (vp) => OnCutSceneEnded();
        _videoPlayer.errorReceived += (vp, error) => OnError();
    }

    void OnDisable()
    {
        _videoPlayer.loopPointReached -= (vp) => OnCutSceneEnded();
        _videoPlayer.errorReceived -= (vp, error) => OnError();
    }
}
