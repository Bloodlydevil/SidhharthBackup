using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DressUpItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Data")]
    DressUpLessonItemSO.DressItemType itemType;

    [Header("Visual Juice Settings")]
    [SerializeField] float dragScaleMultiplier = 1.2f; // How big it gets
    [SerializeField] float tiltIntensity = 15f;        // How much it wobbles
    [SerializeField] float smoothness = 20f;           // How fast it smooths out

    // Visual State
    private Vector3 targetScale;
    private Quaternion targetRotation;
    private Vector3 originalScale;
    private bool isDragging = false;
    
    // Drag Logic
    RectTransform rect;
    Canvas canvas;
    CanvasGroup group;
    Vector3 dragOffset;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        group = GetComponent<CanvasGroup>();
        
        originalScale = transform.localScale;
        targetScale = originalScale;
        targetRotation = Quaternion.identity;
    }

    // Runtime injection ONLY
    public void Init( DressUpLessonItemSO.DressItemType type, Sprite icon)
    {
        itemType = type;
        GetComponent<Image>().sprite = icon;
    }

    void Update()
    {
        // Smooth Scale
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * smoothness);

        // Smooth Rotation
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * smoothness);

        // Calculate Wobble only while dragging
        if (isDragging)
        {
            // Creates a gentle wave between -1 and 1
            float wobble = Mathf.Sin(Time.time * 10f) * tiltIntensity;
            targetRotation = Quaternion.Euler(0, 0, wobble);
        }
        else
        {
            // Reset to straight when not dragging
            targetRotation = Quaternion.identity;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        
        // Set target scale to be bigger
        targetScale = originalScale * dragScaleMultiplier;

        // Allow clicks to pass through
        group.blocksRaycasts = false;

        // Move to root canvas to draw OVER everything
        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();

        // Calculate Offset so item doesn't snap to center
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            rect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 worldPoint
        );
        dragOffset = transform.position - worldPoint;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Smoothly follow mouse with the offset
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 worldPos))
        {
            transform.position = worldPos + dragOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        group.blocksRaycasts = true;

        // Tell Manager to apply the item
        DressUpGameManager.Instance.OnItemDropped(itemType);

        // Destroy immediately as requested
        Destroy(gameObject);
    }
}
