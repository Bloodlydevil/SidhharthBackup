using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShlokaImageSelectionItem : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI imageDescription;
    [SerializeField] Button button;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject wrong;

    int index;

    // Ensures Image and Button references are assigned
    void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (imageDescription == null)
            imageDescription = GetComponent<TextMeshProUGUI>();

        if (button == null)
            button = GetComponent<Button>();
    }

    // Stores the index of image and register the click
    public void Init(int itemIndex, string description)
    {
        index = itemIndex;
        if(imageDescription != null) imageDescription.text = description;
        button.onClick.AddListener(OnTap);
    }

    // Called when the image is tapped and returns the index to game manager
    void OnTap()
    {
        ShlokaImageSelectionGameManager.Instance.OnItemTapped(index, this);
    }

    // Disables button interaction
    public void DisableItem()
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

        DisableItem();
    }

    public void ShowWrong()
    {
        if (wrong != null)
            wrong.SetActive(true);

        DisableItem();
    }
    public void ResetFeedback()
    {
        if (tick != null)
            tick.SetActive(false);

        if (wrong != null)
            wrong.SetActive(true);

        button.interactable = true;

        Color c = image.color;
        c.a = 1f;
        image.color = c;
    }
}
