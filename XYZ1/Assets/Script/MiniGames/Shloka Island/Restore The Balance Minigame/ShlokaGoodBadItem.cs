using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ShlokaGoodBadItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] Image cardImage;

    private CanvasGroup canvasGroup;
    private Canvas canvas;
    private Vector3 startPosition;
    private Transform originalParent;
    
    private bool isLocked = false;
    public ShlokaGoodBadLessonItemSO.CardType CardType { get; private set; }

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void SetCard(ShlokaGoodBadLessonItemSO.CardType type, Sprite sprite)
    {
        CardType = type;
        cardImage.sprite = sprite;
        
        startPosition = transform.position;
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        // Save starting info
        originalParent = transform.parent;
        startPosition = transform.position; 

        // Bring card to the front of the UI so it doesnt drag behind other elements
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();

        // Turn off raycasts so the pointer can see the drop zone underneath
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        // Move the card with the mouse/finger
        transform.position += (Vector3)eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        // Turn raycasts back on so the card can be grabbed again
        canvasGroup.blocksRaycasts = true;

        if (!isLocked)
        {
            SnapBack();
        }
    }

    public void LockCard()
    {
        isLocked = true;
        // Disable raycasts permanently
        canvasGroup.blocksRaycasts = false; 
    }

    public void SnapBack()
    {
        // Return to the original position and parent
        transform.position = startPosition;
        transform.SetParent(originalParent);
    }
}