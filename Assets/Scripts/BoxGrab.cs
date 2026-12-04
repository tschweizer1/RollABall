using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BoxGrab : MonoBehaviour
{
    [SerializeField] private float grabDistance = 0.15f;  // Max gap to start a grab
    [SerializeField] private float breakDistance = 0.5f;  // Let go if the box lags or drops this far
    [SerializeField] private float followStrength = 10f;  // How firmly the box keeps its spacing
    [SerializeField] public float radius = 1.5f;
    private Rigidbody2D rb;
    private Collider2D col;
    private PlayerDash dash;
    private PushableBox box;
    private Rigidbody2D boxRb;
    private Vector2 offset; // Box position relative to player when grabbed

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        dash = GetComponent<PlayerDash>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
            TryGrab();

        if (box != null && !Keyboard.current.eKey.isPressed)
            Release();
    }

    private void FixedUpdate()
    {
        if (box == null) return;

        Vector2 error = rb.position + offset - boxRb.position;

        if ((dash != null && dash.IsDashing) ||
            Mathf.Abs(error.x) > breakDistance || Mathf.Abs(error.y) > breakDistance)
        {
            Release();
            return;
        }

        // Match the player's speed, correcting any drift in spacing
        float x = rb.linearVelocity.x + error.x * followStrength;
        boxRb.linearVelocity = new Vector2(x, boxRb.linearVelocity.y);
    }

    private void TryGrab()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(col.bounds.center, radius))
        {
            if (!hit.TryGetComponent(out PushableBox found)) continue;
            if (col.Distance(hit).distance > grabDistance) continue;

            // Only grab from the side, not while standing on top
            if (col.bounds.min.y >= hit.bounds.max.y - 0.05f) continue;

            box = found;
            boxRb = hit.attachedRigidbody;
            offset = boxRb.position - rb.position;
            box.IsGrabbed = true;
            return;
        }
    }

    private void Release()
    {
        if (box != null)
        {
            box.IsGrabbed = false;
            boxRb.linearVelocity = new Vector2(0f, boxRb.linearVelocity.y);
        }

        box = null;
        boxRb = null;
    }

    private void OnDisable()
    {
        Release();
    }
}