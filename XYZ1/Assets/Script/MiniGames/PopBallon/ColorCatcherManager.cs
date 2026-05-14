using UnityEngine;
using TMPro;

public class ColorCatcherManager : MonoBehaviour
{
    [SerializeField] private Balloon.BalloonColor targetColor;
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private int goalCorrectPops = 5;
    private int currentCorrectPops = 0;

    [SerializeField] private AudioClip correctSFX, wrongSFX;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private ParticleSystem correctEffect, incorrectEffect;

    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        SetNewTargetColor();
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public bool IsCorrectColor(Balloon.BalloonColor color)
    {
        return color == targetColor;
    }

    public void HandleCorrectPop(Vector3 pos)
    {
        currentCorrectPops++;
        if (correctSFX) audioSource.PlayOneShot(correctSFX);
        if (correctEffect) Instantiate(correctEffect, pos, Quaternion.identity);

        if (currentCorrectPops >= goalCorrectPops)
        {
            EndGame();
        }
    }

    public void HandleIncorrectPop(Vector3 pos)
    {
        if (wrongSFX) audioSource.PlayOneShot(wrongSFX);
        if (incorrectEffect) Instantiate(incorrectEffect, pos, Quaternion.identity);
    }

    private void EndGame()
    {
        Time.timeScale = 0; // Pause game
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void SetNewTargetColor()
    {
        int count = System.Enum.GetValues(typeof(Balloon.BalloonColor)).Length;
        targetColor = (Balloon.BalloonColor)Random.Range(0, count);
        if (targetText)
        {
            targetText.text = $"Pop only: <color={targetColor.ToString().ToLower()}>{targetColor}</color>";
        }
    }

    public Balloon.BalloonColor GetTargetColor()
    {
        return targetColor;
    }
}
