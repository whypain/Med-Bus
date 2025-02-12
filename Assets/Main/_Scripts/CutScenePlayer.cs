using System.Threading.Tasks;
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
    }

    public async void PlayCutScene()
    {
        Debug.Log("Cutscene started");
        _videoPlayer.Play();

        await ToggleObjects(true);

        OnCutSceneStart.Invoke();
    }

    public void SkipCutScene()
    {
        _videoPlayer.time = _videoPlayer.length - 0.1f;
    }

    async void OnCutSceneEnded()
    {
        Debug.Log("Cutscene ended");

        _videoPlayer.Stop();
        _videoPlayer.time = 0f;

        await ToggleObjects(false);

        OnCutSceneEnd?.Invoke();
    }

    async Task ToggleObjects(bool starting)
    {
        Debug.Log("Toggling GameObjects");

        foreach (var obj in _objectsToDisable)
        {
            Debug.Log($"{!starting}ing {obj.name}");
            obj.SetActive(!starting);
        }

        foreach (var obj in _objectsToEnable)
        {
            Debug.Log($"{!starting}ing {obj.name}");
            obj.SetActive(starting);
        }

        await Task.Yield();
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

        StartTrigger.OnStartTriggered += PlayCutScene;
    }

    void OnDisable()
    {
        _videoPlayer.loopPointReached -= (vp) => OnCutSceneEnded();
        _videoPlayer.errorReceived -= (vp, error) => OnError();

        StartTrigger.OnStartTriggered -= PlayCutScene;
    }
}
