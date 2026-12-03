using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerJump : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [Tooltip("Upward speed is multiplied by this when space is released mid-jump. Lower = shorter tap hops.")]
    [Range(0f, 1f)]
    [SerializeField] private float jumpCutMultiplier = 0.4f;

    [Header("Coyote Time")]
    [Tooltip("How long (seconds) after walking off a ledge the player can still jump.")]
    [SerializeField] private float coyoteTime = 0.1f;

    [Header("Jump Buffering")]
    [Tooltip("How long (seconds) a jump press is remembered if the player isn't able to jump yet.")]
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private InputAction jumpAction;
    private bool jumpRequested;
    private bool jumpReleased;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnEnable()
    {
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        jumpAction.Disable();
    }

    private void Update()
    {
        if (jumpAction.WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        if (jumpAction.WasReleasedThisFrame())
        {
            jumpReleased = true;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Refill the coyote timer while on the ground (not while still rising from a jump),
        // and count it down once the player has left the ground.
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.fixedDeltaTime;
        }

        // Remember a jump press for a short window.
        if (jumpRequested)
        {
            jumpBufferCounter = jumpBufferTime;
        }

        // Jump if there's a remembered press and the player is (or just was) on the ground.
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // Use up both timers so one press can't trigger more than one jump.
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;

            // If space was already released while the press was buffered,
            // treat it as a tap so the jump is cut short right away.
            if (!jumpAction.IsPressed())
            {
                jumpReleased = true;
            }
        }

        // Released space while still rising: cut the upward speed for a shorter jump.
        // Handled after the jump so a quick tap still gives a short hop.
        if (jumpReleased && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }

        jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.fixedDeltaTime);

        jumpRequested = false;
        jumpReleased = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}