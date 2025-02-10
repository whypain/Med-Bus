using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuAudio : MonoBehaviour
{
    [SerializeField] AudioClip _menuBGM;

    AudioSource _audioSource;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        PlayAudio();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "BusStop" || scene.name == "BusStop2")
        {
            Destroy(_audioSource);
            Destroy(this);
        }
    }

    void StopAudio()
    {
        _audioSource.Stop();
    }

    void PlayAudio()
    {
        _audioSource.clip = _menuBGM;
        _audioSource.Play();
    }

    void OnEnable()
    {
        CutScenePlayer.OnCutSceneEnd += PlayAudio;
        CutScenePlayer.OnCutSceneStart += StopAudio;
    }

    void OnDisable()
    {
        CutScenePlayer.OnCutSceneEnd -= PlayAudio;
        CutScenePlayer.OnCutSceneStart -= StopAudio;
    }
}
