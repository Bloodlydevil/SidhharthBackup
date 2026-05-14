using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MyThings.Timer; // Assuming this is where your TimerManager lives!

public class SequentialImageSelectionItem : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI imageDescription;
    [SerializeField] Button button;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject wrong;

    public int Index { get; private set; }

    void Awake()
    {
        if (image == null) image = GetComponent<Image>();
        if (imageDescription == null) imageDescription = GetComponent<TextMeshProUGUI>();
        if (button == null) button = GetComponent<Button>();
    }

    // Stores the index of image and registers the click
    public void Init(int itemIndex, string description)
    {
        Index = itemIndex;
        if (imageDescription != null) imageDescription.text = description;
        button.onClick.AddListener(OnTap);
    }

    // Called when the image is tapped and returns the index to game manager
    void OnTap()
    {
        SequentialImageSelectionGameManager.Instance.OnItemTapped(Index, this);
    }

    // Disables button interaction and fades it slightly
    public void DisableItem()
    {
        button.interactable = false;

        Color c = image.color;
        c.a = 0.6f;
        image.color = c;
    }

    public void ShowCorrect()
    {
        if (tick != null) tick.SetActive(true);
        DisableItem();
    }

    public void ShowWrong()
    {
        if (wrong != null) wrong.SetActive(true);
        DisableItem();
    }

    // Temporarily shows the wrong state, then re-enables the button 
    public void ShowWrongTemporary(float delay)
    {
        if (wrong != null) wrong.SetActive(true);
        button.interactable = false;

        TimerManager.Create(delay, () =>
        {
            if (wrong != null) wrong.SetActive(false);
            button.interactable = true;
        }).Start();
    }

    public void ResetFeedback()
    {
        if (tick != null) tick.SetActive(false);
        if (wrong != null) wrong.SetActive(false);

        button.interactable = true;

        Color c = image.color;
        c.a = 1f;
        image.color = c;
    }
}