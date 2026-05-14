using UnityEngine;
using UnityEngine.UI;

public class ShlokaPronunciationItem : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image image;

    AudioClip wordClip;
    int myIndex;
    Color originalColor;

    void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (image == null) image = GetComponent<Image>();
        originalColor = image.color;
    }

    // Called by GameManager after spawning
    public void Init(AudioClip clip, int index)
    {
        wordClip = clip;
        myIndex = index;
        button.onClick.AddListener(OnTap);
    }

    void OnTap()
    {
        if (!ShlokaPronunciationGameManager.Instance.CanPlay(myIndex))
            return;

        ShlokaPronunciationGameManager.Instance.PlayWord(wordClip);
        ShlokaPronunciationGameManager.Instance.OnWordPlayed(myIndex);
    }

    // Is called by game manager to lock button
    public void SetInteractable(bool value)
    {
        button.interactable = value;
    }

    // Changes the colour, a bit dark to make it look not interactable
    public void MarkUsed()
    {
        button.interactable = false;
        image.color = originalColor * 0.6f; // slightly dark
    }

    public void ResetColor()
    {
        image.color = originalColor;
    }
}
