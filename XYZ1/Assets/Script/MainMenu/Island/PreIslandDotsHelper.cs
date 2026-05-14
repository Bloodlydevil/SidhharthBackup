using System.Collections;
using UnityEngine;

public class PreIslandDotsHelper : MonoBehaviour
{
    [SerializeField] private IslandScroller m_IslandScroller;
    [SerializeField] private RectTransform m_DotsParent;
    [SerializeField] private GameObject m_DotPrefab;
    [SerializeField] private float m_DotSpacing = 100f;

    private void Start()
    {
        if (m_IslandScroller.CheckLoopingInternal) 
        {
            gameObject.SetActive(false);
            return;
        }

        StartCoroutine(GenerateDotsAfterFlow());
    }

    private IEnumerator GenerateDotsAfterFlow()
    {
        yield return new WaitForSeconds(0.15f);

        foreach ((RectTransform left, RectTransform right) in m_IslandScroller.GetAdjusentPairWise())
        {
            if (!left.gameObject.activeInHierarchy || !right.gameObject.activeInHierarchy)
            {
                continue; // Continue to draw if both left and right object are enabled
            }

            // Distance between islands
            float distance = Vector2.Distance(left.anchoredPosition, right.anchoredPosition);

            // How many dots can fit between them
            int dotCount = Mathf.FloorToInt(distance / m_DotSpacing);

            // Place evenly spaced dots (ignoring the island ends)
            for (int i = 1; i <= dotCount; i++)
            {
                float t = i / (float)(dotCount + 1); // Normalized interpolation
                Vector2 pos = Vector2.Lerp(left.anchoredPosition, right.anchoredPosition, t);

                GameObject dot = Instantiate(m_DotPrefab, m_DotsParent);
                dot.GetComponent<RectTransform>().anchoredPosition = pos;
            }
        }
    }
}
