using UnityEngine;
using UnityEngine.InputSystem;

public class MascotController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 4f;
    [SerializeField] float jumpVerticalForce = 6f;
    [SerializeField] float jumpHorizontalForce = 4f;
    [SerializeField] float airControlMultiplier = 0.5f;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckDistance = 0.15f;
    [SerializeField] LayerMask groundLayer;

    [Header("Ledge Check")]
    [SerializeField] Transform ledgeCheck;
    [SerializeField] float ledgeCheckDistance = 0.4f;
    [SerializeField] GameObject ledgeUIButton;

    [Header("Player Sprite")]
    [SerializeField] SpriteRenderer playerSprite;

    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private Animator m_anim;

    float moveInput;
    float jumpHorizontalVelocity;

    bool isGrounded;
    bool controlsLocked;
    bool isFacingRight = true;
    bool justJumped;

    private Vector2 m_DefaultLocation;
     void Start()
    {
        m_DefaultLocation = transform.position;
    }

    void Update()
    {
        isGrounded = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        if (isGrounded)
            CheckGroundAhead();
        else
            ledgeUIButton.SetActive(false);

        m_anim.SetBool("isGrounded", isGrounded);
        m_anim.SetFloat("yVelocity", m_rb.linearVelocity.y);

        if (transform.position.y < -20f)
        {
            Respawn();
        }
    }

    void FixedUpdate()
    {
        if (controlsLocked)
        {
            m_rb.linearVelocity = new Vector2(0f, m_rb.linearVelocity.y);
            return;
        }

        float targetX;

        if (isGrounded && !justJumped)
        {
            jumpHorizontalVelocity = 0f;
            targetX = moveInput * moveSpeed;
        }
        else
        {
            float airInput = moveInput * moveSpeed * airControlMultiplier;
            targetX = jumpHorizontalVelocity + airInput;
        }

        m_rb.linearVelocity = new Vector2(targetX, m_rb.linearVelocity.y);

        // Once we actually leave the ground, clear the flag
        if (!isGrounded)
            justJumped = false;

        AnimatePlayer();
        HandleFlip();
    }


    private void OnDrawGizmos()
    {
        if (!ledgeCheck) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            ledgeCheck.position,
            ledgeCheck.position + Vector3.down * ledgeCheckDistance
        );
    }
    // -------- INPUT ACTIONS --------

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (controlsLocked) return;
        if (!isGrounded) return;

        PerformJump();
    }
    public void ButtonJump()
    {
        if (controlsLocked) return;
        if (!isGrounded) return;
        PerformJump();
    }

    // -------- JUMP --------

    void PerformJump()
    {
        float direction = isFacingRight ? 1f : -1f;

        jumpHorizontalVelocity = direction * jumpHorizontalForce;
        justJumped = true;

        m_rb.linearVelocity = new Vector2(m_rb.linearVelocity.x, jumpVerticalForce);
        m_anim.SetBool("isJumping", true);
    }


    // -------- BUTTON INPUT --------  Used in UI Button OnClick events for mobile controls

    public void MoveLeft()
    {
        if (controlsLocked) return;
        moveInput = -1f;
    }

    public void MoveRight()
    {
        if (controlsLocked) return;
        moveInput = 1f;
    }

    public void StopMove()
    {
        moveInput = 0f;
    }

    // -------- CONTROL --------

    public void LockControls(bool value)
    {
        controlsLocked = value;

        if (controlsLocked)
        {
            // Kill input
            moveInput = 0f;
            
            // Kill Physics Momentum
            if(m_rb != null) m_rb.linearVelocity = new Vector2(0f, 0f); 

            // KILL ANIMATION
            if(m_anim != null)
            {
                m_anim.SetBool("isWalking", false);
                m_anim.SetBool("isJumping", false);
            }
        }
    }

    // -------- ANIMATION --------

    private void AnimatePlayer()
    {
        m_anim.SetBool("isWalking", isGrounded && moveInput != 0);
        m_anim.SetBool("isJumping", !isGrounded && m_rb.linearVelocity.y > 0);
    }
    private void CheckGroundAhead()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            ledgeCheck.position,
            Vector2.down,
            ledgeCheckDistance,
            groundLayer
        );

        bool hasGroundAhead = hit.collider != null;

        ledgeUIButton.SetActive(!hasGroundAhead);
    }

    // -------- FLIP --------
    private void HandleFlip()
    {
        if (moveInput > 0 && !isFacingRight)
            FlipPlayer();
        else if (moveInput < 0 && isFacingRight)
            FlipPlayer();
    }

    private void FlipPlayer()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // -------- RESPAWN --------
    private void Respawn()
    {
        // Check if we have a saved point
        if (LevelSessionMemory.RespawnPoint != Vector3.zero)
        {
            transform.position = LevelSessionMemory.RespawnPoint;
        }
        else
        {
            transform.position = m_DefaultLocation; 
        }
    }

}
