using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

public class SunDrag : MonoBehaviour, IDragHandler
{
    [Header("Glow Settings")]
    [SerializeField] Image glowImage;
    [SerializeField] float blinkSpeed = 4f;
    [SerializeField] Color glowColor = new Color(1f, 0.8f, 0f, 1f); // Gold
    RectTransform[] points;
    Action<float> onProgress;

    float totalLength;
    float progress;
    bool isDragging = false;

    void Awake()
    {
        if (glowImage != null)
        {
            glowImage.color = glowColor;
            glowImage.raycastTarget = false; // Ensure it doesn't block the drag
        }
    }

    void Update()
    {
        if (glowImage != null)
        {
            // Only blink if NOT dragging
            if (!isDragging)
            {
                glowImage.gameObject.SetActive(true);

                // PingPong creates a value that bounces between 0 and 1
                float t = Mathf.PingPong(Time.time * blinkSpeed, 1f);

                // Lerp alpha between 0 (invisible) and 0.6 (visible)
                float alpha = Mathf.Lerp(0f, 0.6f, t);

                Color c = glowImage.color;
                c.a = alpha;
                glowImage.color = c;
            }
            else
            {
                // Stop blinking and hide glow immediately when dragging
                glowImage.gameObject.SetActive(false);
            }
        }
    }

    public void Init(RectTransform[] pathPoints, Action<float> progressCallback)
    {
        points = pathPoints;
        onProgress = progressCallback;

        totalLength = 0f;
        for (int i = 0; i < points.Length - 1; i++)
            totalLength += Vector2.Distance(
                points[i].anchoredPosition,
                points[i + 1].anchoredPosition
            );
    }

    // Called once when the user starts clicking/touching
    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        progress = Mathf.Clamp01(progress + eventData.delta.magnitude * 0.001f);
        MoveAlongPath(progress);
        onProgress?.Invoke(progress);
    }

    void MoveAlongPath(float p)
    {
        float target = p * totalLength;
        float travelled = 0f;

        for (int i = 0; i < points.Length - 1; i++)
        {
            float segment = Vector2.Distance(
                points[i].anchoredPosition,
                points[i + 1].anchoredPosition
            );

            if (travelled + segment >= target)
            {
                float t = (target - travelled) / segment;
                GetComponent<RectTransform>().anchoredPosition =
                    Vector2.Lerp(
                        points[i].anchoredPosition,
                        points[i + 1].anchoredPosition,
                        t
                    );
                return;
            }

            travelled += segment;
        }
    }
}
