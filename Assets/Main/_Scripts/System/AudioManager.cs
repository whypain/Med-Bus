using UnityEngine;
using UnityEngine.UI;

public class AudioManager : Singleton<AudioManager>
{
    private AudioSource _mainAudio;
    private AudioSource _ambientAudio;
    private AudioSource _oneShotAudio;

    [SerializeField] AudioClip _clickSound;
    [SerializeField] AudioClip _gameOverSound;
    [SerializeField] AudioClip _bgm;
    [SerializeField] AudioClip _ambient;
    [SerializeField] AudioClip _correctSFX;
    [SerializeField] AudioClip _wrongSFX;

    public AudioClip ClickSound => _clickSound;
    public AudioClip GameOverSound => _gameOverSound;
    public AudioClip Bgm => _bgm;
    public AudioClip Ambient => _ambient;
    public AudioClip CorrectSFX => _correctSFX;
    public AudioClip WrongSFX => _wrongSFX;

    public AudioSource MainAudio
    {
        get
        {
            if (_mainAudio == null)
            {
                _mainAudio = gameObject.AddComponent<AudioSource>();
            }
            return _mainAudio;
        }
    }

    public AudioSource AmbientAudio
    {
        get
        {
            if (_ambientAudio == null)
            {
                _ambientAudio = gameObject.AddComponent<AudioSource>();
            }
            return _ambientAudio;
        }
    }

    public AudioSource OneShotAudio
    {
        get
        {
            if (_oneShotAudio == null)
            {
                _oneShotAudio = gameObject.AddComponent<AudioSource>();
            }
            return _oneShotAudio;
        }
    }

    public void PlayMainAudio(AudioClip clip, bool loop = true, float volume = 0.2f)
    {
        MainAudio.clip = clip;
        MainAudio.loop = loop;
        MainAudio.volume = volume;
        MainAudio.Play();
    }

    public void PlayAmbientAudio(AudioClip clip, bool loop = true, float volume = 0.2f)
    {
        AmbientAudio.clip = clip;
        AmbientAudio.loop = loop;
        AmbientAudio.volume = volume;
        AmbientAudio.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 0.6f)
    {
        OneShotAudio.PlayOneShot(clip, volume);
    }

    public void PlayClickSFX()
    {
        PlaySFX(ClickSound, 0.3f);
    }

    public void OnGameStart()
    {
        PlayMainAudio(Bgm);
        PlayAmbientAudio(Ambient);
    }

    void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClickSFX);
        }
    }
}
