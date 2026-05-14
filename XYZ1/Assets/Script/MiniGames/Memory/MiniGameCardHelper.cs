using UnityEngine;
using UnityEngine.EventSystems;

public class MiniGameCardHelper : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MiniGameCard m_Card;

    public void OnPointerClick(PointerEventData eventData)
    {
        m_Card.Clicked();
    }
}
