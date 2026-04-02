using UnityEngine;
using System.Collections;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Life UI")]
    [SerializeField] private GameObject[] lifeIcons;

    [Header("References")]
    [SerializeField] private Player player;

    [Header("Countdown")]
    [SerializeField] private GameObject countdownText; // PARENT object
    [SerializeField] private TMPro.TextMeshProUGUI countdownTMP;

    [Header("Tap To Continue")]
    [SerializeField] private GameObject tapToContinuePanel;

    // 🔥 ADD THIS
    [SerializeField] private Transform tapTextTransform;

    private bool isPaused = false;
    private int currentLives = 3;

    private void Start()
    {
        Time.timeScale = 1f;
        ResetLives();
    }

    public void OnStartButton()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayButtonClick();

        // existing code...
        Time.timeScale = 1f;
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (startPanel != null) startPanel.SetActive(false);

        ResetLives();

        if (player != null)
        {
            player.ResetPlayer();
            player.StartGame();
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StartScore();

        StartCoroutine(StartCountdownRoutine());
    }

    public void LoseLife()
    {
        if (currentLives <= 0) return;

        currentLives--;

        if (currentLives >= 0 && currentLives < lifeIcons.Length)
            lifeIcons[currentLives].SetActive(false);

        if (currentLives <= 0)
            GameOver();
    }

    void ResetLives()
    {
        currentLives = 3;

        for (int i = 0; i < lifeIcons.Length; i++)
            lifeIcons[i].SetActive(true);
    }

    void GameOver()
    {
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StopScore();
    }

    public void ForceGameOver()
    {
        GameOver();
    }

    public void OnPauseButton()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayButtonClick();

        // existing code...
        if (isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void OnContinueButton()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayButtonClick();

        // existing code...
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void OnRestartButton()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayButtonClick();

        // existing code...
        Time.timeScale = 1f;
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (startPanel != null) startPanel.SetActive(true);

        if (player != null)
        {
            player.ResetPlayer();
            player.StartGame();
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StopScore();

        ResetLives();
    }

    public void OnResumeAfterGameOver()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayButtonClick();

        // existing code...
        // Hide game over panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // SHOW tap to continue panel
        if (tapToContinuePanel != null)
            tapToContinuePanel.SetActive(true);

        // Pause game until user taps
        Time.timeScale = 0f;

        // 🔥 ADD THIS (start animation)
        if (tapTextTransform != null)
        {
            tapTextTransform.localScale = Vector3.one;

            tapTextTransform
                .DOScale(1.2f, 0.5f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }
    }

    public void OnQuitGame()
    {
        Debug.Log("Game Closed");
        Application.Quit();
    }

    // 🔥🔥 COUNTDOWN WITH PERFECT POP EFFECT
    private IEnumerator StartCountdownRoutine()
    {
        Time.timeScale = 0f;

        countdownText.SetActive(true);

        int count = 3;

        while (count > 0)
        {
            countdownTMP.text = count.ToString();

            countdownText.transform.localScale = Vector3.one;
            countdownText.transform.DOKill();

            countdownText.transform.localScale = Vector3.one * 0.2f;

            countdownText.transform
                .DOScale(3f, 0.6f)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);

            yield return new WaitForSecondsRealtime(1f);

            count--;
        }

        countdownTMP.text = "GO!";

        countdownText.transform.localScale = Vector3.one * 0.2f;

        countdownText.transform
            .DOScale(4f, 0.6f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);

        yield return new WaitForSecondsRealtime(0.8f);

        countdownText.SetActive(false);

        Time.timeScale = 1f;
    }

    public void OnTapToContinue()
    {
        // 🔥 ADD THIS (stop animation)
        if (tapTextTransform != null)
        {
            tapTextTransform.DOKill();
            tapTextTransform.localScale = Vector3.one;
        }

        // Hide tap panel
        if (tapToContinuePanel != null)
            tapToContinuePanel.SetActive(false);

        // Resume time
        Time.timeScale = 1f;

        // Give 1 life
        currentLives = 1;

        for (int i = 0; i < lifeIcons.Length; i++)
            lifeIcons[i].SetActive(i == 0);

        // Resume player
        if (player != null)
            player.ResumeAfterGameOver();

        // Resume score
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResumeScore();
    }

}