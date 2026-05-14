using UnityEngine;
using UnityEngine.UI;

public class ShlokaListeningItem : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Button button;
    [SerializeField] GameObject tick;

    int index;

    // Ensures Image and Button references are assigned
    void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (button == null)
            button = GetComponent<Button>();

        if (tick != null)
            tick.SetActive(false);
    }

    // Stores the index of this word and register the click
    public void Init(int itemIndex)
    {
        index = itemIndex;
        button.onClick.AddListener(OnTap);
    }

    // Called when the word is tapped and returns the index to game manager
    void OnTap()
    {
        ShlokaListeningGameManager.Instance.OnWordTapped(index, this);
    }

    // Disables button interaction
    public void DisableWord()
    {
        button.interactable = false;

        Color c = image.color;
        c.a = 0.6f;
        image.color = c;
    }

    public void ShowCorrect()
    {
        if (tick != null)
            tick.SetActive(true);

        DisableWord();
    }
    public void ResetFeedback()
    {
        if (tick != null)
            tick.SetActive(false);

        button.interactable = true;

        Color c = image.color;
        c.a = 1f;
        image.color = c;
    }
}
