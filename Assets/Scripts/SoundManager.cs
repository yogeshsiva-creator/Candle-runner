using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip gameMusic;
    public Slider musicSlider;

    [Header("SFX")]
    public AudioSource sfxSource;
    public AudioClip powerUpSound;
    public AudioClip hitSound;
    public Slider sfxSlider;
    public AudioClip buttonClickSound;
    public AudioClip coinSound;
    public AudioClip degradationSound;
    

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Play background music
        PlayMusic();

        // Set slider ranges
        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;

        sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 1f;

        // Sync slider with current volume
        musicSlider.value = musicSource.volume;
        sfxSlider.value = sfxSource.volume;

        // Add listeners (automatic slider control)
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    public void PlayMusic()
    {
        if (musicSource.clip != gameMusic)
        {
            musicSource.clip = gameMusic;
        }

        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlayPowerUp()
    {
        sfxSource.PlayOneShot(powerUpSound);
    }

    public void PlayHit()
    {
        sfxSource.PlayOneShot(hitSound);
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = Mathf.Clamp01(volume);
    }
    public void PlayButtonClick()
    {
        sfxSource.PlayOneShot(buttonClickSound);
    }

    public void PlayCoin()
    {
        sfxSource.PlayOneShot(coinSound);
    }

    public void PlayDegradation()
    {
        sfxSource.PlayOneShot(degradationSound);
    }

    
}