using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShlokaCorrectOrderItem : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform spawnParent;
    Transform answerParent;
    ShlokaCorrectOrderSpawner spawner;
    RectTransform rect;
    Canvas canvas;
    bool isDragging;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    // Called by spawner at creation time
    public void Init(int sentenceIndex, Transform spawn, Transform answer, ShlokaCorrectOrderSpawner spawnerRef)
    {
        SentenceIndex = sentenceIndex;
        spawnParent = spawn;
        answerParent = answer;
        spawner = spawnerRef;
    }

    // Click to toggle
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDragging) return;

        if (transform.parent == answerParent)
            ResetToSpawn();
        else
            MoveToAnswer();
    }

    // When starting to drag
    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        transform.SetParent(canvas.transform, true);
    }

    // When getting dragged
    public void OnDrag(PointerEventData eventData)
    {
        rect.position = eventData.position;
    }

    // When dropped
    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        // Dropped on answer container
        if (RectTransformUtility.RectangleContainsScreenPoint(
            answerParent as RectTransform,
            eventData.position,
            eventData.pressEventCamera))
        {
            MoveToAnswer();
        }
        else
        {
            ResetToSpawn();
        }
    }

    // Moves the button to Answer point from spawn point
    void MoveToAnswer()
    {
        transform.SetParent(answerParent, false);
        rect.localPosition = Vector3.zero;

        spawner.OnItemDropped(this);
    }

    // Called by spawner on wrong order, or when the button is clicked on when inside the answer bar
    public void ResetToSpawn()
    {
        transform.SetParent(spawnParent, false);
        rect.localPosition = Vector3.zero;

        LayoutRebuilder.ForceRebuildLayoutImmediate(spawnParent as RectTransform);
    }

    
    public int SentenceIndex { get; private set; }
}
