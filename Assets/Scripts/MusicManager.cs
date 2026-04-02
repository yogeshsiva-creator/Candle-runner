using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalSceneManager : MonoBehaviour
{
    public static GlobalSceneManager Instance;

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioClip gameMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Make sure music doesn't auto play
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
    }

    public void LoadStart()
    {
        StopMusic();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
        PlayMusic();
    }

    public void LoadGameOver()
    {
        StopMusic();
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    public void Restart()
    {
        StopMusic();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        PlayMusic();
    }

    void PlayMusic()
    {
        if (musicSource != null && gameMusic != null)
        {
            musicSource.clip = gameMusic;
            musicSource.Play();
        }
    }

    void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
}