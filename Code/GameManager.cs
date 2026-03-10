using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Health")]
    public int maxHealth = 100;
    int currentHealth;
    public Slider healthSlider;

    [Header("Audio")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip gameplayMusic;
    public AudioClip buttonSound;
    public AudioClip pauseSound;
    public AudioClip coinSound;
    public AudioClip damageSound;

    [Header("Coins")]
    int coins = 0;
    public TextMeshProUGUI coinText;

    [Header("Player")]
    public Transform player;
    public Transform startSpawn;

    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Settings UI")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public Toggle fullscreenToggle;

    [Header("Credits")]
    public GameObject creditPanel;
    public float creditDuration = 20f;

    bool isPaused = false;

    float tempVolume;
float tempSensitivity;
bool tempFullscreen;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

 void Start()
{

    currentHealth = maxHealth;

    Debug.Log("Audio Volume: " + AudioListener.volume);
 

    SetupHealth();
    LoadCheckpoint();
    LoadSettings();
    UpdateCoinUI();

    pausePanel.SetActive(false);

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;

    if (!Screen.fullScreen)
    {
        Screen.SetResolution(1280, 720, false);
    }

    Debug.Log("Game Resolution: " + Screen.width + " x " + Screen.height);
    Debug.Log("Monitor Resolution: " + Screen.currentResolution.width + " x " + Screen.currentResolution.height);
    Debug.Log("Fullscreen Mode: " + Screen.fullScreenMode);

    PlayBGM();
}
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    //================ HEALTH =================

    void SetupHealth()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        PlaySFX(damageSound);

        if (currentHealth <= 0)
            Die();

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;
    }

    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //================ COINS =================

    public void AddCoin(int amount)
    {
        coins += amount;
        PlaySFX(coinSound);
        UpdateCoinUI();
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }

    public bool HasEnoughCoins(int amount)
    {
        return coins >= amount;
    }

    public void SpendCoins(int amount)
    {
        coins -= amount;

        if (coins < 0)
            coins = 0;

        UpdateCoinUI();
    }

    //================ CHECKPOINT =================

    void LoadCheckpoint()
    {
        if (PlayerPrefs.HasKey("CPX"))
        {
            Vector3 pos = new Vector3(
                PlayerPrefs.GetFloat("CPX"),
                PlayerPrefs.GetFloat("CPY"),
                PlayerPrefs.GetFloat("CPZ")
            );

            player.position = pos;
        }
        else
        {
            player.position = startSpawn.position;
        }
    }

    public void SetCheckpoint(Vector3 pos)
    {
        PlayerPrefs.SetFloat("CPX", pos.x);
        PlayerPrefs.SetFloat("CPY", pos.y);
        PlayerPrefs.SetFloat("CPZ", pos.z);
    }

    //================ AUDIO =================

    void PlayBGM()
    {
        if (bgmSource && gameplayMusic)
        {
            bgmSource.clip = gameplayMusic;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    void PlaySFX(AudioClip clip)
    {
        if (clip && sfxSource)
            sfxSource.PlayOneShot(clip);
    }

    //================ PAUSE =================

    void TogglePause()
    {
        isPaused = !isPaused;

        PlaySFX(pauseSound);

        pausePanel.SetActive(isPaused);

        if (isPaused)
        {
            Time.timeScale = 0;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void BackGame()
    {
        PlaySFX(buttonSound);
        TogglePause();
    }

    public void BackToMenu()
    {
        PlaySFX(buttonSound);

        Time.timeScale = 1;

        SceneManager.LoadScene("MainMenu");
    }

    //================ SETTINGS =================

 void LoadSettings()
{
    float volume = PlayerPrefs.GetFloat("Volume", 1f);
    float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 2f);
    int fullscreen = PlayerPrefs.GetInt("Fullscreen", 1);

    tempVolume = volume;
    tempSensitivity = sensitivity;
    tempFullscreen = fullscreen == 1;

    volumeSlider.value = volume;
    sensitivitySlider.value = sensitivity;
    fullscreenToggle.isOn = tempFullscreen;

    AudioListener.volume = volume;

if (tempFullscreen)
{
    Screen.SetResolution(
        Screen.currentResolution.width,
        Screen.currentResolution.height,
        FullScreenMode.FullScreenWindow
    );
}
else
{
    Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
}
}

   public void SetVolume(float volume)
{
    tempVolume = volume;
}

public void SetSensitivity(float value)
{
    tempSensitivity = value;
}

public void SetFullscreen(bool value)
{
    tempFullscreen = value;
}

public void ApplySettings()
{
    // Apply volume
    AudioListener.volume = tempVolume;

    // Apply fullscreen
  if (tempFullscreen)
{
    Screen.SetResolution(
        Screen.currentResolution.width,
        Screen.currentResolution.height,
        FullScreenMode.FullScreenWindow
    );
}
else
{
    Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
}

    // Save settings
    PlayerPrefs.SetFloat("Volume", tempVolume);
    PlayerPrefs.SetFloat("Sensitivity", tempSensitivity);
    PlayerPrefs.SetInt("Fullscreen", tempFullscreen ? 1 : 0);

    PlayerPrefs.Save();

    Debug.Log("Settings Applied");
}

    //================ CREDITS =================

    public void StartCredits()
    {
        creditPanel.SetActive(true);

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Invoke(nameof(ReturnToMenu), creditDuration);
    }

    void ReturnToMenu()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene("MainMenu");
    }
}