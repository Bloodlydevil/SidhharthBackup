using UnityEngine;
using UnityEngine.EventSystems;

public class FestivalMatchDropZone : MonoBehaviour, IDropHandler
{
    // Called automatically by Unity when a draggable object is dropped on this UI element
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        FestivalMatchCard card = eventData.pointerDrag.GetComponent<FestivalMatchCard>();
        if (card == null) return;
        if (!card.CanInteract) return;

        // Snap the card to this drop zone position
        card.SnapTo(transform.position, () =>
        {
            // After snapping is complete, inform the GameManager
            FestivalMatchGameManager.Instance.OnCardDropped(card);
        });
    }
}
