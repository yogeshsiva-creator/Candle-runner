using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Gameplay UI")]
    public TextMeshProUGUI scoreText; // during play

    [Header("Game Over UI")]
    public TextMeshProUGUI finalScoreText; // after game over

    public TextMeshProUGUI highScoreText;

    private float score;
    private float highScore;

    private bool isScoring = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        highScore = PlayerPrefs.GetFloat("HighScore", 0);
        UpdateUI();
    }

    private void Update()
    {
        if (!isScoring) return;

        score += Time.deltaTime * 5f;
        UpdateUI();
    }

    void UpdateUI()
    {
        // 🟢 Gameplay score
        if (scoreText != null)
            scoreText.text = "Score: " + Mathf.FloorToInt(score);

        // 🔴 Final score (Game Over UI)
        if (finalScoreText != null)
            finalScoreText.text = "Score: " + Mathf.FloorToInt(score);

        // 🏆 High score
        if (highScoreText != null)
            highScoreText.text = "HighScore: " + Mathf.FloorToInt(highScore);
    }

    // ▶️ START SCORING
    public void StartScore()
    {
        score = 0;
        isScoring = true;
        UpdateUI();
    }


    public void ResumeScore()
    {
        isScoring = true;
    }


    // ⛔ STOP SCORING (Game Over)
    public void StopScore()
    {
        isScoring = false;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
        }

        UpdateUI();
    }

    // 🔄 RESTART GAME
    public void RestartGame()
    {
        score = 0;
        isScoring = true;
        UpdateUI();
    }

    // 🏠 RESET EVERYTHING
    public void ResetAll()
    {
        score = 0;
        highScore = 0;
        isScoring = false;

        PlayerPrefs.DeleteKey("HighScore");

        UpdateUI();
    }

}