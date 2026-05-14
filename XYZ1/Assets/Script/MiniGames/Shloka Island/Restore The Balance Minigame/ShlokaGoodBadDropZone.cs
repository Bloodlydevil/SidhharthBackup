using UnityEngine;
using UnityEngine.EventSystems;

public class ShlokaGoodBadDropZone : MonoBehaviour, IDropHandler
{
    public enum ZoneType
    {
        Good,
        Bad
    }

    [SerializeField] ZoneType zoneType;
    public ZoneType Zone => zoneType;

    // Called automatically by Unity when a draggable object is released over this UI element
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        // Try to get the ShlokaGoodBadItem script from the dragged object
        ShlokaGoodBadItem card = eventData.pointerDrag.GetComponent<ShlokaGoodBadItem>();
        if (card == null) return;

        // Check if the cards type matches this zones type
        bool isCorrect = 
            (card.CardType == ShlokaGoodBadLessonItemSO.CardType.Good && zoneType == ZoneType.Good) ||
            (card.CardType == ShlokaGoodBadLessonItemSO.CardType.Bad && zoneType == ZoneType.Bad);

        if (isCorrect)
        {
            card.LockCard();
            
            ShlokaGoodBadGameManager.Instance.OnCorrectCardPlaced();
        }
        else
        {
            ShlokaGoodBadGameManager.Instance.OnWrongDrop();
            card.SnapBack();
        }
    }
}