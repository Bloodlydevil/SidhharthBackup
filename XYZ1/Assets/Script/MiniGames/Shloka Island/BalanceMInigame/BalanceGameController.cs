using UnityEngine;
using UnityEngine.UI;
using IndieStudio.EnglishTracingBook.Game;

public class BalanceGameController : MonoBehaviour
{
    [Header("UI")]
    public RectTransform targetImage;
    public RectTransform safeZone;
    public Button successButton;
    public Button retryButton;

    [Header("Impulse Settings")]
    public float minImpulse = 150f;
    public float maxImpulse = 350f;
    public float damping = 2.5f;
    public float maxXOffset = 500f;

    public float safeMin = -25f;
    public float safeMax = 25;

    [Header("Game Settings")]
    public float gameDuration = 15f;

    private float velocityX;
    private float gameTimer;
    private bool gameRunning = true;
    private Vector2 startPosition;

    void Start()
    {
        startPosition = targetImage.anchoredPosition;
        retryButton.gameObject.SetActive(false);
        successButton.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!gameRunning)
            return;

        gameTimer += Time.deltaTime;

        ApplyVelocity();
        ApplyDamping();
        ClampPosition();

        if (gameTimer >= gameDuration)
        {
            EndGame();
        }
    }

    void ApplyVelocity()
    {
        targetImage.anchoredPosition += Vector2.right * velocityX * Time.deltaTime;
    }

    void ApplyDamping()
    {
        velocityX = Mathf.Lerp(velocityX, 0f, damping * Time.deltaTime);
    }

    void ClampPosition()
    {
        Vector2 pos = targetImage.anchoredPosition;
        pos.x = Mathf.Clamp(pos.x, -maxXOffset, maxXOffset);
        targetImage.anchoredPosition = pos;
    }

    // 🔘 IMPULSE INPUT (single tap)
    public void ImpulseLeft()
    {
        if (!gameRunning) return;

        float impulse = Random.Range(minImpulse, maxImpulse);
        velocityX -= impulse;
    }

    public void ImpulseRight()
    {
        if (!gameRunning) return;

        float impulse = Random.Range(minImpulse, maxImpulse);
        velocityX += impulse;
    }

    void EndGame()
    {
        gameRunning = false;
        velocityX = 0f;

        if (IsInsideSafeZone())
        {
            if (successButton != null)
                successButton.gameObject.SetActive(true);
           AudioSources.instance.PlayAudioClip( BalanceMinigameGameManager.Instance.Lesson.sucessAudio);
        }
        else
        {
            retryButton.gameObject.SetActive(true);
            AudioSources.instance.PlayAudioClip(BalanceMinigameGameManager.Instance.Lesson.failAudio);
        }
    }
    public void RestartGame()
    {
        retryButton.gameObject.SetActive(false);
        gameTimer = 0f;
        velocityX = 0f;
        gameRunning = true;

        targetImage.anchoredPosition = startPosition;

        if (successButton != null)
            successButton.gameObject.SetActive(false);
        AudioSources.instance.PlayAudioClip(BalanceMinigameGameManager.Instance.Lesson.lessonAudio);
    }


    bool IsInsideSafeZone()
    {
        float targetX = targetImage.anchoredPosition.x;
        

        return targetX >= safeMin && targetX <= safeMax;
    }
}
