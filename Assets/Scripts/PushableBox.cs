using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PushableBox : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkDistance = 0.05f;
    [SerializeField] private float stopSpeed = 30f;   // Higher = less sliding
    [SerializeField] private float gravityScale = 3f; // Higher = faster fall

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private bool touchingPlayer;

    public bool IsGrabbed { get; set; } // Set by PlayerGrab

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();

        rb.freezeRotation = true;
        rb.gravityScale = gravityScale;
        rb.linearDamping = 0f; // Damping causes the floaty fall (rb.drag before Unity 6)
    }

    private void FixedUpdate()
    {
        if (IsGrabbed) return; // PlayerGrab controls the box while held

        // Slightly narrower than the box so walls don't count as ground
        Bounds bounds = col.bounds;
        Vector2 size = new Vector2(bounds.size.x * 0.9f, bounds.size.y);

        bool grounded = Physics2D.BoxCast(
            bounds.center, size, 0f, Vector2.down, checkDistance, groundLayer);

        // rb.velocity instead of rb.linearVelocity before Unity 6
        Vector2 velocity = rb.linearVelocity;

        if (grounded)
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, stopSpeed * Time.fixedDeltaTime);
        else if (!touchingPlayer)
            velocity.x = 0f; // Free fall: drop straight down
        // Airborne but touching the player: velocity is left alone

        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            touchingPlayer = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            touchingPlayer = false;
    }
}