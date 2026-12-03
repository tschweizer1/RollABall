using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// NPC interaction: when the player is close, a small "Press E" prompt fades in
/// above the NPC. Pressing the interact key (default E) swaps the prompt for the
/// NPC's text bubble. The bubble fades out when the player walks away, presses
/// the key again (optional), or a timer runs out (optional).
/// Both the prompt and the bubble are positioned in WORLD space above the NPC,
/// so they never follow the camera or the player.
///
/// Setup:
///  1. Put this script on the NPC.
///  2. Bubble: a GameObject with a SpriteRenderer (your bubble sprite) and, under
///     it, a TextMeshPro - Text (the 3D one, NOT the UI / Canvas one).
///  3. Prompt (optional): a GameObject with a SpriteRenderer (e.g. a key icon)
///     and/or a TextMeshPro - Text. Either one alone is fine.
///  4. Assign the references below. Tag your player "Player" (or drag the
///     player Transform into the Player field).
/// </summary>
public class NPCTextBubble : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Bubble")]
    [Tooltip("The parent object of the bubble (the object holding the SpriteRenderer). This is what gets placed above the NPC.")]
    [SerializeField] private Transform bubbleRoot;
    [Tooltip("The sprite that forms the bubble background.")]
    [SerializeField] private SpriteRenderer bubbleSprite;
    [Tooltip("The text shown on the bubble (TextMeshPro 3D text component).")]
    [SerializeField] private TMP_Text bubbleText;
    [Tooltip("Where the bubble sits relative to the NPC, in world units.")]
    [SerializeField] private Vector2 bubbleOffset = new Vector2(0f, 1.5f);
    [TextArea(2, 5)]
    [SerializeField] private string message = "Hello there!";

    [Header("Interact Prompt (\"Press E\")")]
    [Tooltip("Parent object of the prompt. Leave empty to disable the prompt.")]
    [SerializeField] private Transform promptRoot;
    [Tooltip("Optional sprite for the prompt, such as a key icon.")]
    [SerializeField] private SpriteRenderer promptSprite;
    [Tooltip("Optional text for the prompt (TextMeshPro 3D text component).")]
    [SerializeField] private TMP_Text promptText;
    [Tooltip("Use {key} to insert the interact key's name.")]
    [SerializeField] private string promptMessage = "Press {key}";
    [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.5f);

    [Header("Interaction")]
    [SerializeField] private Key interactKey = Key.E;
    [Tooltip("Player must be within this distance to see the prompt and open the bubble.")]
    [SerializeField] private float interactDistance = 2.5f;
    [Tooltip("Bubble fades out when the player gets farther than this. Keep it >= Interact Distance.")]
    [SerializeField] private float hideDistance = 3.5f;
    [Tooltip("Pressing the key again while the bubble is open closes it.")]
    [SerializeField] private bool toggleWithKey = true;
    [Tooltip("Close the bubble automatically after this many seconds. 0 = stay open until the player leaves.")]
    [SerializeField] private float autoHideSeconds = 0f;

    [Header("Fade")]
    [SerializeField] private float fadeInTime = 0.3f;
    [SerializeField] private float fadeOutTime = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float maxAlpha = 1f;

    private float bubbleAlpha;
    private float promptAlpha;
    private bool bubbleOpen;
    private float openTimer;
    private Vector3 bubbleStartScale;
    private Vector3 promptStartScale;

    private void Awake()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (bubbleRoot == null && bubbleSprite != null) bubbleRoot = bubbleSprite.transform;
        if (promptRoot == null && promptSprite != null) promptRoot = promptSprite.transform;
        if (promptRoot == null && promptText != null) promptRoot = promptText.transform;

        if (bubbleRoot != null) bubbleStartScale = bubbleRoot.localScale;
        if (promptRoot != null) promptStartScale = promptRoot.localScale;

        if (bubbleText != null)
        {
            bubbleText.text = message;
            SortTextAboveSprite(bubbleText, bubbleSprite);
        }

        if (promptText != null)
        {
            promptText.text = promptMessage.Replace("{key}", interactKey.ToString());
            SortTextAboveSprite(promptText, promptSprite);
        }

        ApplyAlpha(bubbleSprite, bubbleText, 0f);
        ApplyAlpha(promptSprite, promptText, 0f);
        PlaceAll();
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

        // Prompt shows when the player is close and the bubble isn't open.
        bool showPrompt = !bubbleOpen && distance <= interactDistance;

        bubbleAlpha = FadeToward(bubbleAlpha, bubbleOpen, bubbleSprite, bubbleText);
        promptAlpha = FadeToward(promptAlpha, showPrompt, promptSprite, promptText);
    }

    // LateUpdate so the bubble and prompt follow the NPC after it has moved this frame.
    private void LateUpdate()
    {
        PlaceAll();
    }

    /// <summary>Change the message at runtime (e.g. from dialogue or quest scripts).</summary>
    public void SetMessage(string newMessage)
    {
        message = newMessage;
        if (bubbleText != null) bubbleText.text = message;
    }

    private float FadeToward(float current, bool visible, SpriteRenderer sprite, TMP_Text text)
    {
        float target = visible ? maxAlpha : 0f;
        if (Mathf.Approximately(current, target)) return current;

        float time = visible ? fadeInTime : fadeOutTime;
        float step = time > 0f ? maxAlpha * Time.deltaTime / time : maxAlpha;
        current = Mathf.MoveTowards(current, target, step);
        ApplyAlpha(sprite, text, current);
        return current;
    }

    private void PlaceAll()
    {
        PlaceAbove(bubbleRoot, bubbleOffset, bubbleStartScale);
        PlaceAbove(promptRoot, promptOffset, promptStartScale);
    }

    private void PlaceAbove(Transform root, Vector2 offset, Vector3 startScale)
    {
        if (root == null) return;

        // World-space position above the NPC (keeps the object's own Z).
        Vector3 pos = transform.position + (Vector3)offset;
        pos.z = root.position.z;
        root.position = pos;

        // Keep it upright and un-mirrored even if the NPC rotates or flips.
        root.rotation = Quaternion.identity;
        if (root.parent != null)
        {
            float parentSign = Mathf.Sign(root.parent.lossyScale.x);
            root.localScale = new Vector3(Mathf.Abs(startScale.x) * parentSign, startScale.y, startScale.z);
        }
    }

    private static void SortTextAboveSprite(TMP_Text text, SpriteRenderer sprite)
    {
        Renderer textRenderer = text.GetComponent<Renderer>();
        if (textRenderer != null && sprite != null)
        {
            textRenderer.sortingLayerID = sprite.sortingLayerID;
            textRenderer.sortingOrder = sprite.sortingOrder + 1;
        }
    }

    private static void ApplyAlpha(SpriteRenderer sprite, TMP_Text text, float a)
    {
        if (sprite != null)
        {
            Color c = sprite.color;
            c.a = a;
            sprite.color = c;
        }

        if (text != null)
        {
            Color c = text.color;
            c.a = a;
            text.color = c;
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
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + (Vector3)promptOffset, 0.15f);
    }
}