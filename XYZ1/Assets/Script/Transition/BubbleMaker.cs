using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class BubbleMaker : MonoBehaviour
{
    [Header("Bubble Settings")]
    public GameObject bubbleTemplate; // Assign a UI GameObject (e.g., Image)
    public int bubbleCount = 10;

    [Header("Spawn Area (RectTransform)")]
    public RectTransform spawnArea; //  Use this instead of Vector2 min/max

    [Header("Scale Range")]
    public float minScale = 0.3f;
    public float maxScale = 1.2f;

    [Header("Color Settings")]
    bool useRandomColors;   
    [SerializeField] Gradient bubbleColors;

    private void Awake()
    {
        ClearBubbles();
        SpawnBubbles();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode && bubbleTemplate != null)
        {
            EditorApplication.delayCall += () =>
            {
                if (this == null) return;
                ClearBubbles();
                SpawnBubbles();
            };
        }
    }
#endif
    private void ClearBubbles()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Bubble_"))
            {
                if (Application.isPlaying)
                    Destroy(child.gameObject);
                else
                    DestroyImmediate(child.gameObject);
            }
        }
    }

    private void SpawnBubbles()
    {
        if (spawnArea == null) return;

        Rect rect = spawnArea.rect;

        for (int i = 0; i < bubbleCount; i++)
        {
            Vector2 pos = new Vector2(
                Random.Range(rect.xMin, rect.xMax),
                Random.Range(rect.yMin, rect.yMax)
            );

            float baseScale = Random.Range(minScale, maxScale);
            Vector2 finalScale;

            // 40% chance to squish the bubble
            //if (Random.value < 0.4f)
            //{
            //    float xScale = baseScale * Random.Range(0.6f, 1.2f);
            //    float yScale = baseScale * Random.Range(0.6f, 1.2f);
            //    finalScale = new Vector2(xScale, yScale);
            //}
            //else
            //{
                finalScale = Vector2.one * baseScale;
            //}

            GameObject bubble = Instantiate(bubbleTemplate, transform);
            RectTransform rt = bubble.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.localScale = finalScale;
            bubble.name = $"Bubble_{i}";

            Image img = bubble.GetComponentInChildren<Image>();
            if (img != null)
            {
                if (useRandomColors)
                {
                    // Pulls a random color from the Gradient you set in Inspector
                    img.color = bubbleColors.Evaluate(Random.value);
                }
                else
                {
                    img.color = Color.white; // Default back to original
                }
            }
        }
    }

    public void SetRainbowMode(bool active, Gradient customGradient = null)
    {
        useRandomColors = active;
        
        // For specific gradient 
        if (customGradient != null)
        {
            bubbleColors = customGradient;
        }

        
        ClearBubbles();
        SpawnBubbles();
    }
}
