using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class FestivalMatchCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static bool IsLocked = false;

    [Header("UI")]
    [SerializeField] Image cardImage;
    [SerializeField] GameObject tick;
    [SerializeField] GameObject cross;

    private CanvasGroup canvasGroup;
    private Transform originalParent;
    FestivalCardData data;
    Vector3 startPosition;
    Canvas canvas;
    bool canDrag = true;

    // Property used by GameManager to validate correctness
    public bool IsCorrect => data.isCorrect;
    public bool CanInteract => canDrag;
    
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        if (FestivalMatchGameManager.Instance != null)
        {
            FestivalMatchGameManager.Instance.RegisterCard(this);
        }
    }

    // Called by Spawner immediately after instantiation assigns card data and visuals
    public void Setup(FestivalCardData cardData)
    {
        data = cardData;
        cardImage.sprite = data.cardSprite;

        tick.SetActive(false);
        cross.SetActive(false);

        startPosition = transform.position;
        canvas = GetComponentInParent<Canvas>();
    }

    // Called when dragging starts
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (IsLocked) return;

        if (!canDrag) return;

        originalParent = transform.parent;

        transform.SetParent(transform.root); 
        transform.SetAsLastSibling();

        // Stop blocking raycasts so the DropZone can see the mouse
        canvasGroup.blocksRaycasts = false;
    }

    // Called while dragging, moves card with pointer
    public void OnDrag(PointerEventData eventData)
    {
        if (IsLocked || !canDrag) return;

        transform.position += (Vector3)eventData.delta / canvas.scaleFactor;
    }

    // Called when drag ends, DropZone will decide what happens next
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!canDrag && !IsLocked) return;

        // Reset raycasts so we can click the card again later
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
    }

    // Disables card interaction
    public void DisableInput()
    {
        canDrag = false;
        cardImage.color = cardImage.color * 0.8f;
    }

    // Enables card interaction
    public void EnableInput()
    {
        canDrag = true;
    }

    // Shows correct feedback
    public void ShowTick()
    {
        tick.SetActive(true);
        cross.SetActive(false);
    }

    // Shows wrong feedback
    public void ShowCross()
    {
        cross.SetActive(true);
        tick.SetActive(false);
    }

    // Unregister the card from the list
    void OnDestroy()
    {
        if (FestivalMatchGameManager.Instance != null)
        {
            FestivalMatchGameManager.Instance.UnregisterCard(this);
        }
    }

    public void SnapTo(Vector3 targetPosition, System.Action onComplete)
    {
        DisableInput();

        transform.position = targetPosition;
        transform.rotation = Quaternion.identity;

        onComplete?.Invoke();
    }
}
