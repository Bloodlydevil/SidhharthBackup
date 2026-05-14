using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShlokaWhatComesNextItem : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI")]
    [SerializeField] Image cardImage;
    [SerializeField] TextMeshProUGUI cardText;

    RectTransform rect;
    Canvas canvas;
    Vector2 startPos;
    Transform startParent;

    ShlokaWhatComesNextLessonItemSO.SequenceStepData data;
    bool isAnswerItem;
    RectTransform slotRect;

    bool isDragging = false;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    // Called by spawner
    public void Init(
        ShlokaWhatComesNextLessonItemSO.SequenceStepData stepData,
        bool isAnswer,
        Transform slot
    )
    {
        data = stepData;
        isAnswerItem = isAnswer;

        cardImage.sprite = data.cardSprite;
        cardText.text = data.cardName;

        cardText.gameObject.SetActive(!isAnswerItem);

        startPos = rect.anchoredPosition;
        startParent = transform.parent;

        slotRect = slot != null ? slot.GetComponent<RectTransform>() : null;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isAnswerItem) return;

        isDragging = false;

        startPos = rect.anchoredPosition;
        startParent = transform.parent;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isAnswerItem) return;

        isDragging = true;
        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isAnswerItem) return;

        if (!isDragging)
        {
            if (slotRect != null)
            {
                ShlokaWhatComesNextGameManager.Instance.OnCardPlaced(data, this);
            }    
        }
        else
        {
            if (slotRect != null && RectTransformUtility.RectangleContainsScreenPoint(slotRect, eventData.position, canvas.worldCamera))
            {
                // The Manager will handle Destroying this object if correct
                ShlokaWhatComesNextGameManager.Instance.OnCardPlaced(data, this);
            }
            else
            {
                ResetPosition();
            }
        }
    }
    public void SnapToSlot(Transform slot)
    {
        transform.SetParent(slot);
        rect.anchoredPosition = Vector2.zero;
        cardText.gameObject.SetActive(true);
    }

    public void ResetPosition()
    {
        transform.SetParent(startParent);
        rect.anchoredPosition = startPos;
    }
}
