using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MeaningMatchItem : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum MatchSide { Left, Right }

    [Header("UI Components")]
    [SerializeField] Image icon;
    [SerializeField] GameObject tick; // The correct checkmark
    [SerializeField] GameObject selectionBorder;
    [SerializeField] CanvasGroup canvasGroup;

    // Private state
    int matchId;
    bool isDisabled;
    MatchSide side;

    // Public Properties
    public int MatchId => matchId;
    public bool IsDisabled => isDisabled;
    public MatchSide Side => side;

    public void SetData(int id, Sprite sprite, MatchSide side)
    {
        this.matchId = id;
        this.icon.sprite = sprite;
        this.side = side;
        
        // Reset visuals on spawn
        if (selectionBorder) selectionBorder.SetActive(false);
        if (tick) tick.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isDisabled) return;
        MeaningMatchGameManager.Instance.OnItemSelected(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isDisabled) return;
        MeaningMatchGameManager.Instance.BeginArrow(this, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDisabled) return;
        MeaningMatchGameManager.Instance.UpdateArrow(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isDisabled) return;
        MeaningMatchGameManager.Instance.EndArrow(eventData);
    }

    public void Select()
    {
        if (selectionBorder) selectionBorder.SetActive(true);
        // Optional: slight scale up for juice
        transform.localScale = Vector3.one * 1.1f; 
    }

    public void Deselect()
    {
        if (selectionBorder) selectionBorder.SetActive(false);
        transform.localScale = Vector3.one;
    }

    public void SetCorrect()
    {
        isDisabled = true;
        Deselect(); // Remove selection border
        if (tick) tick.SetActive(true);
        canvasGroup.alpha = 0.5f; // Fade out slightly
    }

    public void SetWrong()
    {
        Deselect();
    }

    public void ResetState()
    {
        if (isDisabled) return;
        Deselect();
        canvasGroup.alpha = 1f;
    }
}