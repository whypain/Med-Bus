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
        if (scene.name == "Tutorial" || scene.name == "DiseaseInfo") return;
        
        if (scene.name == "BusStop" || scene.name == "BusStop2")
        {
            _audioSource.Stop();
        }
        else 
        {
            if (!_audioSource.isPlaying)
            {
                PlayAudio();
            }
        }
    }

    void StopAudio()
    {
        _audioSource.Stop();

        Debug.Log("Stopping Audio");
    }

    void PlayAudio()
    {
        _audioSource.clip = _menuBGM;
        _audioSource.Play();

        Debug.Log("Playing Audio");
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
