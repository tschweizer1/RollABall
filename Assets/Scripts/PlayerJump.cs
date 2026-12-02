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
 
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
 
    private Rigidbody2D rb;
    private InputAction jumpAction;
    private bool jumpRequested;
    private bool jumpReleased;
    private bool isGrounded;
 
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
        // Poll the action each frame instead of using callbacks.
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

        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
 
        // Released space while still rising: cut the upward speed for a shorter jump.
        // Handled after the jump so a quick tap still gives a short hop.
        if (jumpReleased && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
 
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
 