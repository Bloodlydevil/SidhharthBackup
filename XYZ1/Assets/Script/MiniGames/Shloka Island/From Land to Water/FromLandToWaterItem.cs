using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FromLandToWaterItem : MonoBehaviour, IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] Image arrowImage;

    FromLandToWaterLessonItemSO.PathData data;
    FromLandToWaterLessonItemSO lesson;
    bool isClicked;

    void Awake()
    {
        // Automatically find the Image component if not assigned
        if (arrowImage == null)
            arrowImage = GetComponent<Image>();
    }

    // Called by Spawner to setup this specific arrow
    public void Init(FromLandToWaterLessonItemSO.PathData pathData, FromLandToWaterLessonItemSO Lesson)
    {
        data = pathData;
        lesson = Lesson;
        // Set the sprite from the ScriptableObject
        if (arrowImage != null)
            arrowImage.sprite = lesson.arrowSprite;

        // Apply the rotation/tilt to point toward the specific path in the background
        transform.localEulerAngles = new Vector3(0, 0, data.arrowRotationZ);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Prevent double clicking if already processing a correct answer
        if (isClicked) return;

        if (data.isCorrect) 
            isClicked = true;

        // Tell the Manager which path was clicked to trigger feedback/teleport
        FromLandToWaterGameManager.Instance.OnPathClicked(data);
    }
}