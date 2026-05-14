using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class KindChoiceOptionItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Image optionImage;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject wrong;

    KindChoiceLessonItemSO.OptionData optionData;
    bool isLocked;

    void Awake()
    {
        ResetVisuals();
    }

    // Called by Spawner
    public void Init(KindChoiceLessonItemSO.OptionData data)
    {
        optionData = data;
        isLocked = false;

        optionImage.sprite = data.displaySprite;
        ResetVisuals();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked) return;

        KindChoiceGameManager.Instance.OnOptionSelected(optionData, this);
    }

    public void ShowCorrect()
    {
        if (tick != null) tick.SetActive(true);
        Lock();
    }

    public void ShowWrong()
    {
        if (wrong != null) wrong.SetActive(true);
        Lock();
    }

    void Lock()
    {
        isLocked = true;

        Color c = optionImage.color;
        c.a = 0.6f;
        optionImage.color = c;
    }

    void ResetVisuals()
    {
        if (tick != null) tick.SetActive(false);
        if (wrong != null) wrong.SetActive(false);

        Color c = optionImage.color;
        c.a = 1f;
        optionImage.color = c;
    }
}
