using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;

    [Header("Scenes")]
    public string gameplayScene = "GamePlay";

    [Header("Audio")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip menuMusic;
    public AudioClip buttonSound;

    void Start()
    {
        Debug.Log("MainMenuManager Loaded");

        // Play BGM
        if (bgmSource != null && menuMusic != null)
        {
            bgmSource.clip = menuMusic;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // ================= START GAME =================

    public void StartGame()
    {
        PlayButton();

        PlayerPrefs.SetInt("FromStart", 1);

        PlayerPrefs.DeleteKey("CPX");
        PlayerPrefs.DeleteKey("CPY");
        PlayerPrefs.DeleteKey("CPZ");

        PlayerPrefs.Save();

        SceneManager.LoadScene(gameplayScene);
    }

    // ================= CONTINUE =================

    public void PlayAgain()
    {
        PlayButton();
        SceneManager.LoadScene(gameplayScene);
    }

    // ================= QUIT =================

    public void QuitGame()
    {
        PlayButton();

        PlayerPrefs.Save();
        Application.Quit();
    }

    void PlayButton()
    {
        if (sfxSource != null && buttonSound != null)
        {
            sfxSource.PlayOneShot(buttonSound);
        }
    }
}