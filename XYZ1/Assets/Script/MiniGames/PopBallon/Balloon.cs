using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Balloon : MonoBehaviour ,IPointerClickHandler
{
    [SerializeField] private BalloonColor m_balloonColor;
    [SerializeField] private float m_floatSpeed = 1f;
    [SerializeField] private Animator m_animator;
    [SerializeField] private Image m_TempImage;

    private ColorCatcherManager m_manager;
    private bool m_isPopped = false;


    public enum BalloonColor { Red, Blue, Green, Yellow, Pink }

    void Update()
    {
        if (!m_isPopped)
            transform.Translate(m_floatSpeed * Time.deltaTime * Vector3.up);
    }

    private void OnMouseDown()
    {
        if (m_isPopped || m_manager == null) return;

        m_isPopped = true;

        if (m_manager.IsCorrectColor(m_balloonColor))
        {
            m_manager.HandleCorrectPop(transform.position);
        }
        else
        {
            m_manager.HandleIncorrectPop(transform.position);
        }

        PopBalloon();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        OnMouseDown();
    }
    private Color GetColorFromEnum(BalloonColor color)
    {
        return color switch
        {
            BalloonColor.Red => Color.red,
            BalloonColor.Blue => Color.blue,
            BalloonColor.Green => Color.green,
            BalloonColor.Yellow => Color.yellow,
            BalloonColor.Pink => new Color(1f, 0.75f, 0.8f),// Custom pink
            _ => Color.white,// Fallback
        };
    }

    public void SetManager(ColorCatcherManager mgr)
    {
        m_manager = mgr;
    }

    public void PopBalloon()
    {
        if (m_animator != null)
        {
            m_animator.SetTrigger("Pop");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Animation event calls this at the end of pop
    public void DestroyAfterAnimation()
    {
        Destroy(gameObject);
    }

    public void SetColor(BalloonColor color)
    {
        m_balloonColor = color;
        m_TempImage.color = GetColorFromEnum(color);
        // Optional: update material or sprite here
    }

    public BalloonColor GetColor()
    {
        return m_balloonColor;
    }
}
