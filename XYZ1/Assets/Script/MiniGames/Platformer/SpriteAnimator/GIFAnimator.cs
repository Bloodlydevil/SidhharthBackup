using UnityEngine;
using UnityEngine.UI; // Required for UI Image handling

public class GIFAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [Tooltip("Drag your sequence of images here")]
    public Sprite[] frames;

    [Tooltip("Frames per second")]
    public float frameRate = 12f;

    [Tooltip("Should the animation loop?")]
    public bool loop = true;

    // Internal variables
    private SpriteRenderer spriteRenderer;
    private Image uiImage;
    private float timer;
    private int currentFrameIndex;

    void Awake()
    {
        // specific query to fetch diagram for unity component structure
        // 

        // Attempt to find a SpriteRenderer (for 2D world objects)
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Attempt to find a UI Image (for Canvas UI objects)
        uiImage = GetComponent<Image>();

        if (spriteRenderer == null && uiImage == null)
        {
            Debug.LogError("No SpriteRenderer or UI Image component found on this object!");
            enabled = false; // Disable script to prevent errors
        }
    }

    void Update()
    {
        // If we have no frames, do nothing
        if (frames == null || frames.Length == 0) return;

        // Add the time passed since last frame to our timer
        timer += Time.deltaTime;

        // Check if it's time to switch to the next frame
        if (timer >= 1f / frameRate)
        {
            // Reset timer (subtracting the interval keeps it precise)
            timer -= 1f / frameRate;

            // Advance to next frame
            currentFrameIndex++;

            // Handle Looping
            if (currentFrameIndex >= frames.Length)
            {
                if (loop)
                {
                    currentFrameIndex = 0; // Go back to start
                }
                else
                {
                    currentFrameIndex = frames.Length - 1; // Stay on last frame
                    enabled = false; // Stop updating
                }
            }

            // Update the visual component
            UpdateSprite();
        }
    }

    private void UpdateSprite()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = frames[currentFrameIndex];
        }
        else if (uiImage != null)
        {
            uiImage.sprite = frames[currentFrameIndex];
        }
    }

    // Public method to change animation from other scripts
    public void PlayAnimation(Sprite[] newFrames, float newFrameRate)
    {
        frames = newFrames;
        frameRate = newFrameRate;
        currentFrameIndex = 0;
        timer = 0;
        enabled = true;
    }
}