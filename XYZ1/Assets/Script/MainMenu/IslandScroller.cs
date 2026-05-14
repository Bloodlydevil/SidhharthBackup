using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class IslandScroller : MonoBehaviour
{
    [SerializeField] private RectTransform[] m_islands;             // Assigned in inspector
    [SerializeField] private Vector2 m_Offset;                      // Starting position of the first island
    [SerializeField] private float m_spacingX = 800f;               // Distance between islands
    [SerializeField] private float m_spacingY = 200f;               // Vertical random offset range
    [SerializeField] private int m_currentIndex = 0;
    
    [Header("Endless Scrolling")]
    [SerializeField] private bool m_isLoopingEnabled = false;

    [Header("Oval Settings")]
    [SerializeField] private Vector2 m_orbitRadius = new Vector2(800f, 200f);

    [Header("Visual Effects")]
    [SerializeField] private bool m_iszoomingEnabled = false;
    [SerializeField] private float m_selectedScale = 1.2f;          // Scale of the Island thats in Front
    [SerializeField] private float m_normalScale = 0.8f;            // Scale of the rest of the islands
    [SerializeField] private float m_scaleSpeed = 10f;              // Scaling Mulitplier 

    [Header("Smooth Settings")]
    public float m_smoothTime = 0.25f; 
    public float m_flickThreshold = 1000f;

    private float m_targetPositionX;
    private float m_currentVelocity; 
    private bool isDragging = false;
    private float m_dragStartX;
    private float m_dragStartTime;

    private void Start()
    {
        OnValidate();
        m_targetPositionX = transform.localPosition.x;
        
        if (m_isLoopingEnabled)
        {
            CheckAndWrap();
        }
    }

    private void OnValidate()
    {
        m_islands = new RectTransform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).TryGetComponent(out IslandItem item))
            {
                item.SetUp(this);
                m_islands[i] = (RectTransform)item.transform;
            }
        }
        LayoutIslands();
    }

    private void Update()
    {
        if (m_iszoomingEnabled) 
        {
            UpdateSimpleScale();
        }

        if (!isDragging)
        {
            float newX = Mathf.SmoothDamp(
                transform.localPosition.x,
                m_targetPositionX,
                ref m_currentVelocity,
                m_smoothTime
            );

            transform.localPosition = new Vector3(newX, transform.localPosition.y, transform.localPosition.z);
        }

        
        if (m_isLoopingEnabled)
        {
            CheckAndWrap();
        }
    }

    public void StartDrag()
    {
        isDragging = true;
        m_dragStartX = transform.localPosition.x;
        m_dragStartTime = Time.time;
        m_currentVelocity = 0; 
    }

    public void OnDrag(float dragDeltaX)
    {
        transform.localPosition += new Vector3(dragDeltaX, 0, 0);

        if (!m_isLoopingEnabled)
            ClampDrag();
    }

    public void EndDrag(float dragDeltaX)
    {
        isDragging = false;

        float timeSpent = Time.time - m_dragStartTime;
        float totalDist = transform.localPosition.x - m_dragStartX;
        float flickVelocity = totalDist / Mathf.Max(timeSpent, 0.01f);

        float nearestGridX = Mathf.Round(transform.localPosition.x / m_spacingX) * m_spacingX;

        if (flickVelocity < -m_flickThreshold)
        {
            m_targetPositionX = nearestGridX - m_spacingX;
        }
        else if (flickVelocity > m_flickThreshold)
        {
             m_targetPositionX = nearestGridX + m_spacingX;
        }
        else
        {
            m_targetPositionX = nearestGridX;
        }

        if (!m_isLoopingEnabled)
        {
            float leftLimit = -m_islands[0].localPosition.x; 
            float rightLimit = -m_islands[m_islands.Length - 1].localPosition.x;
            m_targetPositionX = Mathf.Clamp(m_targetPositionX, rightLimit, leftLimit);
        }
    }

    private void ClampDrag()
    {
        if (m_islands.Length < 2) return;
        float leftLimit = -m_islands[0].localPosition.x; 
        float rightLimit = -m_islands[m_islands.Length - 1].localPosition.x;
        
        float clampedX = Mathf.Clamp(transform.localPosition.x, rightLimit, leftLimit);
        transform.localPosition = new Vector3(clampedX, transform.localPosition.y, transform.localPosition.z);
    }

    private void CheckAndWrap()
    {
        if (m_islands == null || m_islands.Length == 0) return;

        float totalWidth = m_spacingX * m_islands.Length;
        float currentScrollX = -transform.localPosition.x; 

        for (int i = 0; i < m_islands.Length; i++)
        {
            float linearX = (i * m_spacingX) + currentScrollX;
            float normalizedProgress = ((linearX % totalWidth) + totalWidth) % totalWidth / totalWidth;
            float angle = normalizedProgress * Mathf.PI * 2f;

            float x = Mathf.Sin(angle) * m_orbitRadius.x;
            float y = Mathf.Cos(angle) * m_orbitRadius.y;
            
            float perspectiveShift = (y > 0) ? y * 0.2f : 0;

            m_islands[i].anchoredPosition = new Vector2(x - transform.localPosition.x, y + perspectiveShift) + m_Offset;

            // Sort Depth
            if (y < 0) m_islands[i].SetAsLastSibling();
            else m_islands[i].SetAsFirstSibling();
        }
    }

    private void LayoutIslands()
    {
        for (int i = 0; i < m_islands.Length; i++)
        {
            m_islands[i].anchoredPosition = new Vector2((i - m_currentIndex) * m_spacingX, i % 2 == 1 ? m_spacingY : 0) + m_Offset;
        }
    }

    private void UpdateSimpleScale()
    {
        float viewCenter = -transform.localPosition.x;
        float minDst = float.MaxValue;
        int closestIndex = -1;

        for (int i = 0; i < m_islands.Length; i++)
        {
            float dist = Mathf.Abs(m_islands[i].localPosition.x - viewCenter);

            
            if (m_isLoopingEnabled && m_islands[i].anchoredPosition.y > m_Offset.y)
            {
                dist += 10000f; 
            }

            if (dist < minDst)
            {
                minDst = dist;
                closestIndex = i;
            }
        }

        m_currentIndex = closestIndex;

        for (int i = 0; i < m_islands.Length; i++)
        {
            float targetScale = (i == closestIndex) ? m_selectedScale : m_normalScale;
            m_islands[i].localScale = Vector3.Lerp(m_islands[i].localScale, Vector3.one * targetScale, Time.deltaTime * m_scaleSpeed);
        }
    }

    public IEnumerable<(RectTransform, RectTransform)> GetAdjusentPairWise()
    {
        for (int i = 0; i < m_islands.Length - 1; i++)
        {
            yield return (m_islands[i], m_islands[i + 1]);
        }
    }

    public bool CheckLoopingInternal => m_isLoopingEnabled;
}