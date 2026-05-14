using UnityEngine;
using UnityEngine.EventSystems;

public class BurnFeelingFireplace : MonoBehaviour, IDropHandler
{
    // Called automatically when a draggable item is dropped on this object
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        BurnFeelingItem item = eventData.pointerDrag.GetComponent<BurnFeelingItem>();
        if (item == null) return;
        if (!item.CanInteract) return;

        // Notify GameManager for validation
        BurnFeelingGameManager.Instance.OnFeelingDropped(item);
    }
}
