using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rolling")]
    [Tooltip("The object that spins. Best set to a child holding just the sprite, so the collider and ground check stay upright. Leave empty to spin this object.")]
    [SerializeField] private Transform rollTarget;
    [Tooltip("Radius of the rolling shape in world units. Matches the spin to the ground speed so it rolls without slipping.")]
    [SerializeField] private float rollRadius = 0.5f;

    // Last horizontal direction the player pressed: -1 (left) or 1 (right).
    // PlayerDash uses this to decide which way to dash.
    public float FacingDirection { get; private set; } = 1f;

    private Rigidbody2D rb;
    private PlayerDash dash;
    private InputAction moveAction;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        dash = GetComponent<PlayerDash>();

        if (rollTarget == null)
        {
            rollTarget = transform;
        }

        // 1D axis action: A = -1 (left), D = +1 (right)
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<float>();

        if (moveInput != 0f)
        {
            FacingDirection = Mathf.Sign(moveInput);
        }

        Roll();
    }

    private void FixedUpdate()
    {
        // Let the dash control velocity while it's active.
        if (dash != null && dash.IsDashing)
        {
            return;
        }

        // Constant speed: input is only -1, 0, or 1.
        // Keep the current vertical velocity so gravity still works.
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Roll()
    {
        // Spin to match the actual horizontal speed, like a wheel rolling on the ground.
        // Moving right spins clockwise (negative Z). Using the real velocity means the
        // player stops spinning when blocked by a wall and spins faster during a dash.
        float angularSpeed = -(rb.linearVelocity.x / rollRadius) * Mathf.Rad2Deg;
        rollTarget.Rotate(0f, 0f, angularSpeed * Time.deltaTime);
    }
}