using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MiniGameMatcher : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image m_Image;
    [SerializeField] private Image m_Correct;
    [SerializeField] private Color m_CorrectColor;
    [SerializeField] private RectTransform m_Arrow;

    private PairImage m_PairImage;
    private RectTransform m_RectTransform;

    private Vector2 m_OriginalPosition;

    public void Init(PairImage match)
    {
        m_PairImage = match;
        m_Image.sprite = match.LeftImage;

        m_RectTransform = GetComponent<RectTransform>();

        m_OriginalPosition = m_RectTransform.anchoredPosition;
        m_Correct.gameObject.SetActive(false);
        m_Arrow.gameObject.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Save where we started
        m_OriginalPosition = m_RectTransform.anchoredPosition;

        // Reset arrow at start of drag
        m_Arrow.gameObject.SetActive(true);
        m_Arrow.sizeDelta = new Vector2(0, m_Arrow.sizeDelta.y); // width = 0
        m_Arrow.anchoredPosition = Vector2.zero;
        m_Arrow.localEulerAngles = Vector3.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Move THIS transform directly
        m_RectTransform.anchoredPosition += eventData.delta;
        m_Image.rectTransform.anchoredPosition -= eventData.delta;

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            m_RectTransform, eventData.position, eventData.pressEventCamera, out localPos);

        // Vector from start to current pointer
        Vector2 dir = m_Image.rectTransform.anchoredPosition- localPos;

        // Distance = arrow width
        float distance = dir.magnitude;

        // Rotation = angle of direction
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Update arrow
        m_Arrow.sizeDelta = new Vector2(distance, m_Arrow.sizeDelta.y);
        m_Arrow.localEulerAngles = new Vector3(0, 0, angle);
        m_Arrow.anchoredPosition = Vector2.zero; // keep origin at left item

        m_Arrow.anchoredPosition += m_Image.rectTransform.anchoredPosition/2;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Did we drop on something?
        if (eventData.pointerEnter != null)
        {
            var option = eventData.pointerEnter.GetComponent<MiniGameMatchOption>();
            if (option != null)
            {
                // Check with the manager
                bool correct = MiniGameMatchManager.Instance.Check(m_PairImage, option.PairImage);
                if (correct)
                {
                    m_Correct.gameObject.SetActive(true);
                    m_Image.color = m_CorrectColor;
                    option.Selected();
                }
            }
        }
        m_Arrow.gameObject.SetActive(false);
        m_RectTransform.anchoredPosition = m_OriginalPosition;
        m_Image.rectTransform.anchoredPosition = Vector2.zero;
    }
}
