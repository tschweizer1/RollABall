using UnityEngine;

// Put this on a box with a Rigidbody2D (Dynamic) and a BoxCollider2D (not a trigger).
// The player pushes it by walking into it, and Button detects it by this component.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PushableObject : MonoBehaviour
{
    [Tooltip("Higher mass = harder for the player to push.")]
    [SerializeField] private float mass = 1f;

    [Tooltip("Friction against the ground. Higher = stops faster once you stop pushing.")]
    [SerializeField] private float boxFriction = 10f;

    private void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.mass = mass;
        // Stop the box from tipping over when pushed.
        rb.freezeRotation = true;

        // High-friction, no-bounce material built in code, so no asset is needed.
        PhysicsMaterial2D material = new PhysicsMaterial2D("BoxFriction");
        material.friction = boxFriction;
        material.bounciness = 0f;

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.sharedMaterial = material;
        }
    }
}