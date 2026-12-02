using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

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
}