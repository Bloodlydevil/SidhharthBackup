using UnityEngine;
using UnityEngine.EventSystems;

public class CardSlot : MonoBehaviour, IDropHandler
{
    public int stepIndex;

    public void OnDrop(PointerEventData eventData)
    {
        DragableCard d = eventData.pointerDrag.GetComponent<DragableCard>();
        if (d != null )
        {
            if(d.stepNumber == stepIndex)
            {
                // This tells the card its new home is THIS slot
                d.parentToReturnTo = this.transform;
                ArrangeStepsGameManager.Instance.filledCards++;
                ArrangeStepsGameManager.Instance.PlaySuccessAudio();
            }
            else
            {
                ArrangeStepsGameManager.Instance.PlayFailAudio();
            }

        }
    }
}