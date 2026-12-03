using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Shows a text bubble above this NPC when the player presses the interact key
/// (default E) while close enough. The bubble fades in, then fades out when the
/// player walks away, presses the key again (optional), or a timer runs out (optional).
/// The bubble is positioned in WORLD space above the NPC, so it never follows
/// the camera or the player.
///
/// Setup:
///  1. Put this script on the NPC.
///  2. Make a GameObject "Bubble" with a SpriteRenderer (your bubble sprite).
///     It can be a child of the NPC or anywhere in the scene.
///  3. Under Bubble, add a TextMeshPro - Text component (the 3D one, NOT the
///     UI / Canvas one) for the words, and position it over the bubble.
///  4. Assign Bubble Root, Bubble Sprite and Bubble Text below. Tag your player
///     "Player" (or drag the player Transform into the Player field).
/// </summary>
public class NPCTextBubble : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [Tooltip("The parent object of the bubble (the object holding the SpriteRenderer). This is what gets placed above the NPC.")]
    [SerializeField] private Transform bubbleRoot;
    [Tooltip("The sprite that forms the bubble background.")]
    [SerializeField] private SpriteRenderer bubbleSprite;
    [Tooltip("The text shown on the bubble (TextMeshPro 3D text component).")]
    [SerializeField] private TMP_Text bubbleText;

    [Header("Interaction")]
    [SerializeField] private Key interactKey = Key.E;
    [Tooltip("Player must be within this distance for the key to open the bubble.")]
    [SerializeField] private float interactDistance = 2.5f;
    [Tooltip("Bubble fades out when the player gets farther than this. Keep it >= Interact Distance.")]
    [SerializeField] private float hideDistance = 3.5f;
    [Tooltip("Pressing the key again while the bubble is open closes it.")]
    [SerializeField] private bool toggleWithKey = true;
    [Tooltip("Close the bubble automatically after this many seconds. 0 = stay open until the player leaves.")]
    [SerializeField] private float autoHideSeconds = 0f;

    [Header("Position")]
    [Tooltip("Where the bubble sits relative to the NPC, in world units.")]
    [SerializeField] private Vector2 bubbleOffset = new Vector2(0f, 1.5f);

    [Header("Text")]
    [TextArea(2, 5)]
    [SerializeField] private string message = "Hello there!";

    [Header("Fade")]
    [SerializeField] private float fadeInTime = 0.3f;
    [SerializeField] private float fadeOutTime = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float maxAlpha = 1f;

    private float alpha;
    private bool bubbleOpen;
    private float openTimer;
    private Vector3 bubbleStartScale;

    private void Awake()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (bubbleRoot == null && bubbleSprite != null)
        {
            bubbleRoot = bubbleSprite.transform;
        }

        if (bubbleRoot != null)
        {
            bubbleStartScale = bubbleRoot.localScale;
        }

        if (bubbleText != null)
        {
            bubbleText.text = message;

            // Make sure the text renders in front of the bubble sprite.
            Renderer textRenderer = bubbleText.GetComponent<Renderer>();
            if (textRenderer != null && bubbleSprite != null)
            {
                textRenderer.sortingLayerID = bubbleSprite.sortingLayerID;
                textRenderer.sortingOrder = bubbleSprite.sortingOrder + 1;
            }
        }

        ApplyAlpha(0f);
        PlaceBubble();
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool keyPressed = Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame;

        if (!bubbleOpen)
        {
            if (keyPressed && distance <= interactDistance)
            {
                bubbleOpen = true;
                openTimer = 0f;
            }
        }
        else
        {
            openTimer += Time.deltaTime;

            if (distance >= hideDistance) bubbleOpen = false;
            else if (toggleWithKey && keyPressed) bubbleOpen = false;
            else if (autoHideSeconds > 0f && openTimer >= autoHideSeconds) bubbleOpen = false;
        }

        float target = bubbleOpen ? maxAlpha : 0f;
        float time = bubbleOpen ? fadeInTime : fadeOutTime;
        float step = time > 0f ? maxAlpha * Time.deltaTime / time : maxAlpha;

        if (!Mathf.Approximately(alpha, target))
        {
            alpha = Mathf.MoveTowards(alpha, target, step);
            ApplyAlpha(alpha);
        }
    }

    // LateUpdate so the bubble follows the NPC after it has moved this frame.
    private void LateUpdate()
    {
        PlaceBubble();
    }

    /// <summary>Change the message at runtime (e.g. from dialogue or quest scripts).</summary>
    public void SetMessage(string newMessage)
    {
        message = newMessage;
        if (bubbleText != null) bubbleText.text = message;
    }

    private void PlaceBubble()
    {
        if (bubbleRoot == null) return;

        // World-space position above the NPC (keeps the bubble's own Z).
        Vector3 pos = transform.position + (Vector3)bubbleOffset;
        pos.z = bubbleRoot.position.z;
        bubbleRoot.position = pos;

        // Keep the bubble upright and un-mirrored even if the NPC rotates or flips.
        bubbleRoot.rotation = Quaternion.identity;
        if (bubbleRoot.parent != null)
        {
            float parentSign = Mathf.Sign(bubbleRoot.parent.lossyScale.x);
            bubbleRoot.localScale = new Vector3(
                Mathf.Abs(bubbleStartScale.x) * parentSign,
                bubbleStartScale.y,
                bubbleStartScale.z);
        }
    }

    private void ApplyAlpha(float a)
    {
        if (bubbleSprite != null)
        {
            Color c = bubbleSprite.color;
            c.a = a;
            bubbleSprite.color = c;
        }

        if (bubbleText != null)
        {
            Color c = bubbleText.color;
            c.a = a;
            bubbleText.color = c;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hideDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + (Vector3)bubbleOffset, 0.15f);
    }
}