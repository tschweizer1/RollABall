using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash")]
    [Tooltip("Total distance covered by one dash, in world units.")]
    [SerializeField] private float dashDistance = 4f;
    [Tooltip("How long the dash takes, in seconds.")]
    [SerializeField] private float dashDuration = 0.15f;
    [Tooltip("Time after a dash ends before another can start.")]
    [SerializeField] private float dashCooldown = 0.5f;

    public bool IsDashing { get; private set; }

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private InputAction dashAction;

    private bool dashRequested;
    private float dashDirection;
    private float remainingDistance;
    private float nextDashTime;
    private float originalGravityScale;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();

        dashAction = new InputAction("Dash", InputActionType.Button, "<Keyboard>/leftShift");
    }

    private void OnEnable()
    {
        dashAction.Enable();
    }

    private void OnDisable()
    {
        dashAction.Disable();

        if (IsDashing)
        {
            EndDash();
        }
    }

    private void Update()
    {
        if (dashAction.WasPressedThisFrame())
        {
            dashRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (!IsDashing && dashRequested && Time.time >= nextDashTime)
        {
            StartDash();
        }

        // Presses made while dashing or on cooldown are dropped, not buffered.
        dashRequested = false;

        if (IsDashing)
        {
            float speed = dashDistance / dashDuration;

            // Move at dash speed, but never more than the distance left,
            // so the dash covers exactly dashDistance.
            float step = Mathf.Min(speed * Time.fixedDeltaTime, remainingDistance);
            rb.linearVelocity = new Vector2(dashDirection * step / Time.fixedDeltaTime, 0f);
            remainingDistance -= step;

            if (remainingDistance <= 0.0001f)
            {
                EndDash();
            }
        }
    }

    private void StartDash()
    {
        IsDashing = true;
        dashDirection = movement.FacingDirection;
        remainingDistance = dashDistance;

        // Turn gravity off so the dash travels in a straight horizontal line.
        originalGravityScale = rb.gravityScale;
        rb.gravityScale = 0f;
    }

    private void EndDash()
    {
        IsDashing = false;
        rb.gravityScale = originalGravityScale;
        nextDashTime = Time.time + dashCooldown;
    }
}