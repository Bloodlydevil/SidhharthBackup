using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class BurnFeelingItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static bool IsLocked = false;

    [Header("UI")]
    [SerializeField] Image bubbleImage;
    [SerializeField] GameObject cross;

    CanvasGroup canvasGroup;
    Transform originalParent;
    Vector3 startPosition;
    Canvas canvas;

    BurnFeelingLessonItemSO.FeelingData data;
    bool canDrag = true;

    public bool IsCorrect => data.isCorrect;
    public bool CanInteract => canDrag;
    public AudioClip FeedbackAudio => data.feedbackAudio;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        if (BurnFeelingGameManager.Instance != null)
            BurnFeelingGameManager.Instance.RegisterItem(this);
    }

    // Assigned by spawner
    public void Setup(BurnFeelingLessonItemSO.FeelingData feelingData)
    {
        data = feelingData;
        bubbleImage.sprite = data.bubbleSprite;

        cross.SetActive(false);

        startPosition = transform.position;
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (IsLocked || !canDrag) return;

        originalParent = transform.parent;

        transform.SetParent(transform.root);
        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsLocked || !canDrag) return;

        transform.position += (Vector3)eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (!IsLocked)
            ReturnToStartPosition();
    }

    public void DisableInput()
    {
        canDrag = false;
        bubbleImage.color *= 0.8f;
    }

    public void ShowCross()
    {
        cross.SetActive(true);
    }

    public void ReturnToStartPosition()
    {
        transform.position = startPosition;
        transform.SetParent(originalParent);
    }

    void OnDestroy()
    {
        if (BurnFeelingGameManager.Instance != null)
            BurnFeelingGameManager.Instance.UnregisterItem(this);
    }
}
