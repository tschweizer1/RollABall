using UnityEngine;
 
/// <summary>
/// Put this on a button object with a Collider2D set to "Is Trigger".
/// When the player or a PushableBox is on it, the target tile lowers.
/// Optionally it rises back up when everything leaves.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Button : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform tile;            // the tile to lower
    [SerializeField] private float lowerDistance = 2f;  // how far it drops (world units)
    [SerializeField] private float lowerSpeed = 3f;     // units per second
 
    [Header("Behavior")]
    [SerializeField] private bool returnWhenReleased = false; // tile rises again when everything steps off
    [SerializeField] private string playerTag = "Player";
 
    [Header("Button visual (optional)")]
    [SerializeField] private Transform buttonVisual;    // child sprite that sinks when pressed
    [SerializeField] private float pressDepth = 0.1f;
 
    private Vector3 tileStartPos;
    private Vector3 tileLoweredPos;
    private Vector3 buttonStartPos;
    private bool isPressed;
    private int activatorsOnButton;
 
    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
 
        if (tile != null)
        {
            tileStartPos = tile.position;
            tileLoweredPos = tileStartPos + Vector3.down * lowerDistance;
        }
 
        if (buttonVisual != null)
            buttonStartPos = buttonVisual.localPosition;
    }
 
    private void Update()
    {
        if (tile == null) return;
 
        Vector3 target = isPressed ? tileLoweredPos : tileStartPos;
        tile.position = Vector3.MoveTowards(tile.position, target, lowerSpeed * Time.deltaTime);
    }
 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsActivator(other)) return;
 
        activatorsOnButton++;
        SetPressed(true);
    }
 
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsActivator(other)) return;
 
        activatorsOnButton = Mathf.Max(0, activatorsOnButton - 1);
 
        // Only release if configured to, and nothing is still on it
        if (returnWhenReleased && activatorsOnButton == 0)
            SetPressed(false);
    }
 
    // The player (by tag) or any PushableBox can press the button.
    private bool IsActivator(Collider2D other)
    {
        return other.CompareTag(playerTag)
            || other.GetComponentInParent<PushableObject>() != null;
    }
 
    private void SetPressed(bool pressed)
    {
        isPressed = pressed;
 
        if (buttonVisual != null)
        {
            buttonVisual.localPosition = buttonStartPos + (pressed ? Vector3.down * pressDepth : Vector3.zero);
        }
    }
}