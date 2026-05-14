using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ImageSelectionNewItem : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI imageDescription;
    [SerializeField] Button button;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject wrong;

    int index;

    void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (button == null)
            button = GetComponent<Button>();
    }

    public void Init(int itemIndex, string description)
    {
        index = itemIndex;

        if (imageDescription != null)
            imageDescription.text = description;

        button.onClick.AddListener(OnTap);
    }

    void OnTap()
    {
        ImageSelectionNewGameManager.Instance.OnItemTapped(index, this);
    }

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
            wrong.SetActive(false);

        button.interactable = true;

        Color c = image.color;
        c.a = 1f;
        image.color = c;
    }
}
