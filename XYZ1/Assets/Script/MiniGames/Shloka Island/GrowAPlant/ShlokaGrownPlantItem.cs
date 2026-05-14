using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShlokaGrowPlantItem : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Tool")]
    [SerializeField] ShlokaGrowPlantLessonItemSO.GrowToolType toolType;
    [SerializeField] Image glowImage;

    [Header("Visual Juice Settings")]
    [SerializeField] float dragScaleMultiplier = 1.2f;
    [SerializeField] float tiltIntensity = 20f;       // Max tilt in degrees
    [SerializeField] float smoothness = 10f;
    [SerializeField] float fixedTargetTilt = 25f;

    [Header("Glow Settings")]
    [SerializeField] float blinkSpeed = 4f;
    [SerializeField] Color glowColor = new Color(1f, 0.8f, 0f, 1f);

    [Header("Particle")]
    [SerializeField] RectTransform leftParticleParent;
    [SerializeField] RectTransform bottomParticleParent;
    // Visual Internal
    private Vector3 targetScale;
    private Quaternion targetRotation;
    private Vector3 originalScale;
    private ParticleSystem activeParticles;

    Image image;
    RectTransform rect;
    Canvas canvas;
    Vector2 startPos;

    private Vector3 dragOffset;
    private bool isOverlapping;
    RectTransform middleParent;
    bool isEnabled = true;
    bool wasOverlapping;
    bool isDragging = false;

    CanvasGroup canvasGroup;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        
        image = GetComponent<Image>();
        originalScale = transform.localScale;
        targetScale = originalScale;
        targetRotation = Quaternion.identity;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (glowImage != null) 
        {
            glowImage.color = glowColor;
            glowImage.raycastTarget = false; // Ensure it doesn't block clicks
        }
    }

    void Update()
    {
        // Smoothly interpolate Scale using Lerp
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * smoothness);

        // Smoothly interpolate Rotation using Slerp
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * smoothness);

        // Apply wobble only while dragging
        if (isDragging)
        {
            if (isOverlapping)
            {
                // Simple fixed tilt when in area
                targetRotation = Quaternion.Euler(0, 0, fixedTargetTilt);
            }
            else
            {
                // Standard wobble while carrying
                float wobble = Mathf.Sin(Time.time * smoothness) * tiltIntensity;
                targetRotation = Quaternion.Euler(0, 0, wobble);
            }
        }

        if (glowImage != null)
        {
            // Only blink if Enabled AND NOT Dragging
            if (isEnabled && !isDragging)
            {
                glowImage.gameObject.SetActive(true);
                
                // PingPong creates a value that bounces between 0 and 1
                float t = Mathf.PingPong(Time.time * blinkSpeed, 1f);
                
                // Lerp alpha between 0 and 6
                float alpha = Mathf.Lerp(0f, 0.6f, t);
                
                Color c = glowImage.color;
                c.a = alpha;
                glowImage.color = c;
            }
            else
            {
                // Stop completely when dragging or disabled
                glowImage.gameObject.SetActive(false);
            }
        }
    }

    // Called by Spawner
    public void Init(RectTransform middle)
    {
        middleParent = middle;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isEnabled) return;

        isDragging = true;
        targetScale = originalScale * dragScaleMultiplier;
        SpawnParticles();

        // Calculate the offset from the center of the tool to where you actually clicked
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            rect, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector3 worldPoint
        );
        
        dragOffset = transform.position - worldPoint;

        startPos = rect.anchoredPosition;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isEnabled) return;

        Camera cam = eventData.pressEventCamera;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.transform as RectTransform, 
            eventData.position, 
            cam, 
            out Vector3 worldPos))
        {
            transform.position = worldPos + dragOffset;
        }
        
        CheckOverlap();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isEnabled) return;

        isDragging = false;
        targetScale = originalScale;
        targetRotation = Quaternion.identity;

        if (activeParticles != null) activeParticles.Stop();

        rect.anchoredPosition = startPos;

        ShlokaGrowPlantGameManager.Instance.GetComponentInChildren<ShlokaGrowPlantSpawner>().ResetGrid();

        if (wasOverlapping)
            ShlokaGrowPlantGameManager.Instance.OnCorrectToolExit();

        wasOverlapping = false;
    }

    // Spawns the particles after getting the rectTransform from Parcticle parent
    private void SpawnParticles()
    {
        var step = ShlokaGrowPlantGameManager.Instance.CurrentStep;
        if (step.particlePrefab == null) return;

        if (activeParticles == null)
        {
            RectTransform parent = GetParticleParent();
            activeParticles = Instantiate(step.particlePrefab, parent);
        }

        activeParticles.Play();
    }

    // Checks overlap and validates tool for current step
    void CheckOverlap()
    {
        // Convert the object's 3D World position to a 2D Screen point
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rect.position);

        isOverlapping = RectTransformUtility.RectangleContainsScreenPoint(
            middleParent, 
            screenPoint, 
            canvas.worldCamera // Pass the camera so it knows how to calculate depth
        );
        
        if (isOverlapping && !wasOverlapping)
        {
            var step = ShlokaGrowPlantGameManager.Instance.CurrentStep;
            if (step.requiredTool == toolType)
                ShlokaGrowPlantGameManager.Instance.OnCorrectToolEnter();
        }

        if (!isOverlapping && wasOverlapping)
        {
            ShlokaGrowPlantGameManager.Instance.OnCorrectToolExit();
        }

        wasOverlapping = isOverlapping;
    }

    // Enables or disables this tool
    public void SetEnabled(bool value)
    {
        isEnabled = value;
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = value;
            canvasGroup.alpha = value ? 1f : 0.5f; 
        }
    }

    // Sets the tool type and images
    public void SetTool(ShlokaGrowPlantLessonItemSO.GrowToolType type, Sprite sprite, Sprite glowSprite)
    {
        toolType = type;
        image.sprite = sprite;

        if (glowImage != null && glowSprite != null)
        {
            glowImage.sprite = glowSprite;
        }
    }

    // Chooses one of the parents to spawn particles according to the tool used
    RectTransform GetParticleParent()
    {
        switch (toolType)
        {
            case ShlokaGrowPlantLessonItemSO.GrowToolType.Water:
                return leftParticleParent;
            
            case ShlokaGrowPlantLessonItemSO.GrowToolType.Milk:
                return bottomParticleParent;

            case ShlokaGrowPlantLessonItemSO.GrowToolType.Fertilizer:
                return bottomParticleParent;

            case ShlokaGrowPlantLessonItemSO.GrowToolType.Fire:
                return bottomParticleParent;
                
            default:
                return leftParticleParent;
        }
    }
    public ShlokaGrowPlantLessonItemSO.GrowToolType ToolType => toolType;
}