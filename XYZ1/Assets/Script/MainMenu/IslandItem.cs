using MyThings.Vibration;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IslandItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private const float _Threshold = 10f;


    [SerializeField] private Button m_Island;


    private Vector2 m_startDragPosition;
    private Vector2 m_lastDragPosition;
    private bool m_draggedFarEnough = false;

    private IslandScroller m_manager;

    public void SetUp(IslandScroller scroller)
    {
        m_manager = scroller;
        m_Island.onClick.RemoveAllListeners();
        m_Island.onClick.AddListener(OnIslandClicked);
    }

    private void OnIslandClicked()
    {
        // Only trigger the capital letter open if not dragged too far
        if (!m_draggedFarEnough)
        {
            Vibrator.Instance.Vibrate(50);

            if(transform.TryGetComponent(out IIsland component))
            {
                component.Perform();
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {

        m_startDragPosition = eventData.position;
        m_lastDragPosition = m_startDragPosition;
        m_draggedFarEnough = false;
        m_manager.StartDrag();
    }

    public void OnDrag(PointerEventData eventData)
    {
        float deltaX = eventData.position.x - m_lastDragPosition.x;
        m_lastDragPosition = eventData.position;

        if (Mathf.Abs(eventData.position.x - m_startDragPosition.x) > _Threshold)
        {
            m_draggedFarEnough = true;
        }

        m_manager.OnDrag(deltaX);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float totalDrag = eventData.position.x - m_startDragPosition.x;
        m_manager.EndDrag(totalDrag);
        m_draggedFarEnough = false;
    }
}
