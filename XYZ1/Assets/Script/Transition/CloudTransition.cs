using MyThings.Extension;
using UnityEngine;

public class CloudTransition : MonoBehaviour
{
    [SerializeField] private RectTransform m_Left;
    [SerializeField] private RectTransform m_Right;
    [SerializeField] private Canvas m_Canvas;
    [SerializeField] private float m_t;
    [SerializeField] private bool m_Apply;

    private Vector2 m_leftPos;
    private Vector2 m_rightPos;

    private void Start()
    {
        m_leftPos = new Vector2(-m_Canvas.pixelRect.width, 0);
        m_rightPos = new Vector2(m_Canvas.pixelRect.width, 0);
    }

    private void Update()
    {
        if (!m_Apply)
            return;
        m_Left.anchoredPosition = Vector2.Lerp(m_leftPos, Vector2.zero, m_t);
        m_Right.anchoredPosition = Vector2.Lerp(m_rightPos, Vector2.zero, m_t);
    }
    private void OnValidate()
    {
        m_Left.anchoredPosition = Vector2.Lerp(new Vector2(-m_Canvas.pixelRect.width, 0), Vector2.zero, m_t);
        m_Right.anchoredPosition = Vector2.Lerp(new Vector2(m_Canvas.pixelRect.width, 0), Vector2.zero, m_t);
    }
}
