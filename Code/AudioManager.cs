using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    public AudioClip buttonClick;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            sfxSource = gameObject.AddComponent<AudioSource>();

            musicSource.loop = true;
            musicSource.spatialBlend = 0f;

            sfxSource.spatialBlend = 0f;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            PlayMusic(menuMusic);
        }

        if (scene.name == "GamePlay")
        {
            PlayMusic(gameplayMusic);
        }
    }

 public void PlayMusic(AudioClip clip)
{
    if (musicSource.clip == clip) return;

    musicSource.Stop();
    musicSource.clip = clip;
    musicSource.loop = true;
    musicSource.Play();
}

    public void PlayButton()
    {
        if (buttonClick != null)
            sfxSource.PlayOneShot(buttonClick);
    }
}