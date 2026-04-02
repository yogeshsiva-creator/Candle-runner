using DG.Tweening;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 startPosition;

    [SerializeField] private Joystick joystick;

    [Header("Movement Settings")]
    [SerializeField] private float forwardSpeed = 2f;
    [SerializeField] private float leftRightSpeed = 5f;
    [SerializeField] private Vector2 minMaxX = new Vector2(-2.5f, 2.5f);

    [Header("Candle Settings")]
    [SerializeField] private float meltDuration = 8f;
    [SerializeField] private Transform flameModel;

    public Transform candleModel;

    [Header("Power Up Settings")]
    [SerializeField] private float boostSpeed = 4f;
    [SerializeField] private float powerUpDuration = 5f;

    [Header("Degradation Settings")]
    [SerializeField] private float degradationMeltDuration = 2f;

    private bool isInvincible = false;
    private float originalSpeed;

    private bool isHit = false;
    private bool isGameOver = false;
    public bool isGameRunning = false;

    private UIManager uiManager;

    private Coroutine hitCoroutine;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        uiManager = FindObjectOfType<UIManager>();
    }

    private void Start()
    {
        startPosition = transform.position;
        originalSpeed = forwardSpeed;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (!isGameRunning || isGameOver) return;

        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        float xMove = 0f;
        if (joystick != null)
            xMove = joystick.Horizontal * leftRightSpeed * Time.deltaTime;

        Vector3 newPosition = transform.position + new Vector3(xMove, 0, 0);
        newPosition.x = Mathf.Clamp(newPosition.x, minMaxX.x, minMaxX.y);
        transform.position = newPosition;

        // 🔥 Candle melted → Game Over
        if (isGameRunning && candleModel.localScale.y <= 0.05f)
        {
            TriggerGameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isGameRunning || isGameOver) return;

        if (other.CompareTag("SmallCandle"))
        {
            if (SoundManager.instance != null)
                SoundManager.instance.PlayCoin();
            Destroy(other.gameObject);
            DOTween.Kill(transform);
            transform.DOScaleY(1.2f, 0.5f).OnComplete(StartMelting);
        }

        if (other.CompareTag("Obstacle"))
        {
            if (!isInvincible)
            {
                TakeDamage();
            }
            return;
        }



        if (other.CompareTag("PowerUp"))
        {
            CollectPowerUp();
            isInvincible = true;
            Destroy(other.gameObject);
            return;
        }
        if (other.CompareTag("Degradation"))
        {
            if (SoundManager.instance != null)
                SoundManager.instance.PlayDegradation();
            StartCoroutine(FastMelt());
            Destroy(other.gameObject);
        }
    }

   

    public void TakeDamage()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayHit();
        if (isHit || isGameOver || isInvincible) return;

        Debug.Log("Player Took Damage");

        if (uiManager != null)
            uiManager.LoseLife();

        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        hitCoroutine = StartCoroutine(HitEffect());
    }

    

    private void StartMelting()
    {
        DOTween.Kill(transform);

        transform.DOScaleY(0, meltDuration)
            .SetEase(Ease.Linear);
    }

    private void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        isGameRunning = false;

        Debug.Log("GAME OVER");

        // Stop score
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StopScore();

        // 🔥 Show Game Over UI
        if (uiManager != null)
            uiManager.ForceGameOver();
    }

    public void StartGame()
    {
        isGameOver = false;
        isGameRunning = true;

        StartMelting();
    }

    public void ResetPlayer()
    {
        isGameRunning = false;
        isGameOver = false;

        // STOP blinking coroutine
        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
            hitCoroutine = null;
        }

        // RESET flags
        isHit = false;
        isInvincible = false;

        // 🔥 STOP all tweens
        DOTween.Kill(transform);

        // 🔥 RESET SCALE (VERY IMPORTANT)
        transform.localScale = Vector3.one;

        if (candleModel != null)
        {
            candleModel.localScale = new Vector3(
                candleModel.localScale.x,
                1f, // FULL HEIGHT RESET
                candleModel.localScale.z
            );
        }

        // ENSURE visible
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = true;
        }

        transform.position = startPosition;
    }

    public void ActivateSpeedBoost()
    {
        StopCoroutine("PowerUpRoutine");
        StartCoroutine(PowerUpRoutine());
    }

    public void CollectPowerUp()
    {
        ActivateSpeedBoost();

        float newHeight = candleModel.localScale.y + 0.3f;

        candleModel.localScale = new Vector3(
            candleModel.localScale.x,
            Mathf.Clamp(newHeight, 0.5f, 1.5f),
            candleModel.localScale.z
        );
    }

    private IEnumerator PowerUpRoutine()
    {
        isInvincible = true;
        forwardSpeed = boostSpeed;

        yield return new WaitForSeconds(powerUpDuration);

        forwardSpeed = originalSpeed;
        isInvincible = false;
    }

    private IEnumerator FastMelt()
    {
        // 🔥 stop current melting
        DOTween.Kill(transform);

        // 🔥 use public value instead of hardcoded 2f
        transform.DOScaleY(0, degradationMeltDuration).SetEase(Ease.Linear);

        yield return new WaitForSeconds(degradationMeltDuration);

        // 🔥 resume normal melting
        StartMelting();
    }
    private IEnumerator HitEffect()
    {
        isHit = true;
        isInvincible = true;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        float duration = 2f;
        float blinkInterval = 0.15f;
        float timer = 0f;

        while (timer < duration)
        {
            foreach (Renderer r in renderers)
            {
                r.enabled = !r.enabled;
            }

            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        // 🔥 VERY IMPORTANT: Ensure visible
        foreach (Renderer r in renderers)
        {
            r.enabled = true;
        }

        isInvincible = false;
        isHit = false;
        hitCoroutine = null;
    }
    public void ResumeAfterGameOver()
    {
        isGameOver = false;
        isGameRunning = true;

        // 🔥 FIX: If candle is fully melted → restore some height
        if (candleModel.localScale.y <= 0.05f)
        {
            candleModel.localScale = new Vector3(
                candleModel.localScale.x,
                0.5f, // 🔥 give back life (you can tweak this)
                candleModel.localScale.z
            );
        }

        // Restart melting from current height
        DOTween.Kill(transform);
        StartMelting();
    }
}