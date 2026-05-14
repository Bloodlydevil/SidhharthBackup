using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform parentToReturnTo = null;
    public Transform placeholderParent = null;
    public int stepNumber=1;
    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        parentToReturnTo = this.transform.parent;

        // Find the root Canvas to avoid layout group interference
        this.transform.SetParent(this.transform.root);

        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        this.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        this.transform.SetParent(parentToReturnTo);

        // Reset position to zero relative to the NEW parent (the slot)
        this.GetComponent<RectTransform>().localPosition = Vector3.zero;

        canvasGroup.blocksRaycasts = true;
    }
}