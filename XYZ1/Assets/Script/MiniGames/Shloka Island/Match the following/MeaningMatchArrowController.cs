using UnityEngine;
using UnityEngine.UI;

public class MeaningMatchArrowController : MonoBehaviour
{
    [SerializeField] RectTransform arrowPrefab;
    [SerializeField] RectTransform arrowContainer;

    RectTransform activeArrow;
    RectTransform startRect;

    public void Begin(RectTransform startItemRect)
    {
        startRect = startItemRect;

        activeArrow = Instantiate(arrowPrefab, arrowContainer);
        activeArrow.gameObject.SetActive(true);

        activeArrow.sizeDelta = new Vector2(0, activeArrow.sizeDelta.y);
        activeArrow.localRotation = Quaternion.identity;
    }

    public void UpdateArrow(Vector2 screenPointerPosition)
    {
        if (activeArrow == null || startRect == null) return;

        Vector2 localStart;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            arrowContainer,
            RectTransformUtility.WorldToScreenPoint(null, startRect.position),
            null,
            out localStart
        );

        Vector2 localEnd;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            arrowContainer,
            screenPointerPosition,
            null,
            out localEnd
        );

        Vector2 dir = localEnd - localStart;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        activeArrow.anchoredPosition = localStart;
        activeArrow.localRotation = Quaternion.Euler(0, 0, angle);
        activeArrow.sizeDelta = new Vector2(dir.magnitude, activeArrow.sizeDelta.y);
    }

    public void Clear()
    {
        if (activeArrow != null)
            Destroy(activeArrow.gameObject);

        activeArrow = null;
        startRect = null;
    }
}
