using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RightChoiceItem : MonoBehaviour, IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] Image choiceImage;

    RightChoiceLessonItem.ImageChoicesData data;
    RightChoiceLessonItem lesson;
    bool isClicked;

    void Awake()
    {
        // Automatically find the Image component if not assigned
        if (choiceImage == null)
            choiceImage = GetComponent<Image>();
    }

    // Called by Spawner to setup this specific arrow
    public void Init(RightChoiceLessonItem.ImageChoicesData pathData, RightChoiceLessonItem Lesson)
    {
        data = pathData;
        lesson = Lesson;
        // Set the sprite from the ScriptableObject
        if (choiceImage != null)
            choiceImage.sprite = data.optionSprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Prevent double clicking if already processing a correct answer
        if (isClicked) return;

        if (data.isCorrect)
        {
            isClicked = true;
            Image tick = choiceImage.GetComponentsInChildren<Image>()[1];
            tick.sprite = lesson.rightIcon;
        }
        else
        {
            Image tick = choiceImage.GetComponentsInChildren<Image>()[1];
            tick.sprite = lesson.wrongIcon;
        }


        // Tell the Manager which path was clicked to trigger feedback/teleport
        RightChoiceGameManager.Instance.OnChoiceClicked(data);
    }
}