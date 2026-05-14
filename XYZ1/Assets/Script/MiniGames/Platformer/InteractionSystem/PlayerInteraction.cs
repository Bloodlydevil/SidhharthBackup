using UnityEngine;
using UnityEngine.UI; // Needed for UI references

public class PlayerInteraction : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private Transform detectionPoint;
    [SerializeField] private float detectionRadius = 1.5f;
    [SerializeField] private LayerMask detectionLayer;
    [SerializeField] InteractionButton interactionButton;
    [SerializeField] MascotController playerController;
    // We store the object currently in range here
    private IInteractable currentInteractable;
    bool isPressed = false;

    private void FixedUpdate()
    {
        // Constantly check if something is in range to show/hide the button
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Vector2 center = detectionPoint != null ? detectionPoint.position : transform.position;

        Collider2D hit = Physics2D.OverlapCircle(center, detectionRadius, detectionLayer);
        IInteractable foundInteractable = hit != null ? hit.GetComponent<IInteractable>() : null;

        if (foundInteractable != currentInteractable)
        {
            currentInteractable = foundInteractable;
            isPressed = false; // Reset lock, disable the button so user cant spam press it

            if (currentInteractable != null && !currentInteractable.HasInteracted)
            {
                // Locks Control when the interactable is in range and hasnt being interacted yet
                playerController.LockControls(true);

                interactionButton.ShowButton();
                return; // Exit early to ensure the button doesn't flash
            }
        }

        // Update the state
        bool shouldShowButton = currentInteractable != null && !isPressed;

        if (shouldShowButton)
            interactionButton.ShowButton();
        else
            interactionButton.HideButton();
    }

    public void OnInteractPressed()
    {
        if (currentInteractable != null && !isPressed)
        {
            isPressed = true;
            interactionButton.HideButton();
            currentInteractable.Interact();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectionPoint == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(detectionPoint.position, detectionRadius);
    }
}