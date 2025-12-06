using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Game Over")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private AudioClip gameOverSound;
    
    [Header("Win Screen")]
    [SerializeField] private GameObject winScreen;
    [SerializeField] private AudioClip winSound;
    
    [Header("Pause")]
    [SerializeField] private GameObject pauseScreen;
    
    [Header("Audio")]
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 1f;
    [SerializeField] private AudioSource musicSource;
    
    private AudioSource soundSource;
    
    private void Awake()
    {
        gameOverScreen.SetActive(false);
        pauseScreen.SetActive(false);
        
        if (winScreen != null)
            winScreen.SetActive(false);
        
        soundSource = GetComponent<AudioSource>();
        if (soundSource == null)
            soundSource = gameObject.AddComponent<AudioSource>();
    }
    
    private void Start()
    {
        soundSource.volume = soundVolume;
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            PauseGame(!pauseScreen.activeInHierarchy);
    }
    
    #region Game Over
    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
        if (gameOverSound != null)
            soundSource.PlayOneShot(gameOverSound, soundVolume);
    }
    
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    
    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    #endregion
    
    #region
    public void Win()
    {
        Debug.Log(" YOU WIN!");
        
        if (winScreen != null)
            winScreen.SetActive(true);
        
        Time.timeScale = 0f;
        
        if (winSound != null)
            soundSource.PlayOneShot(winSound, soundVolume);
    }
    #endregion
    
    #region Pause
    public void PauseGame(bool status)
    {
        pauseScreen.SetActive(status);
        Time.timeScale = status ? 0f : 1f;
    }
    #endregion
    
    #region Volume Controls
    public void SoundVolume()
    {
        soundVolume -= 0.2f;
        if (soundVolume > 1f)
            soundVolume = 0f;
        
        if (soundSource != null)
            soundSource.volume = soundVolume;
    }
    
    public void MusicVolume()
    {
        if (musicSource == null)
            return;
        
        if (musicSource.volume > 0f)
            musicSource.volume = 0f;
        else
            musicSource.volume = 1f;
    }
    #endregion
}