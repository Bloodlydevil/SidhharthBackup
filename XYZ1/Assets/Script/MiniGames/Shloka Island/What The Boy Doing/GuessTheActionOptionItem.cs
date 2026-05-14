using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GuessTheActionOptionItem : MonoBehaviour, IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] Image optionImage;
    [SerializeField] TextMeshProUGUI optionText;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject wrong;

    GuessTheActionLessonItemSO.OptionData optionData;
    bool isEnabled = true;

    void Awake()
    {
        if (tick != null)
            tick.SetActive(false);

        if (wrong != null)
            wrong.SetActive(false);
    }

    // Called by Spawner to setup this option
    public void Init(GuessTheActionLessonItemSO.OptionData data)
    {
        optionData = data;
        isEnabled = true;

        optionImage.sprite = data.optionSprite;
        optionText.text = data.optionText;

        if (tick != null)
            tick.SetActive(false);

        if (wrong != null)
            wrong.SetActive(false);

        SetInteractable(true);
    }

    // Handles user tap
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isEnabled) return;

        GuessTheActionGameManager.Instance.OnOptionSelected(optionData, this);
    }

    // Shows correct tick and disables option
    public void ShowCorrect()
    {
        if (tick != null)
            tick.SetActive(true);

        SetInteractable(false);
    }

    // Shows wrong mark and disables option
    public void ShowWrong()
    {
        if (wrong != null)
            wrong.SetActive(true);

        SetInteractable(false);
    }

    // Enables or disables this option visually and logically
    void SetInteractable(bool value)
    {
        isEnabled = value;

        Color c = optionImage.color;
        c.a = value ? 1f : 0.6f;
        optionImage.color = c;
    }
}
