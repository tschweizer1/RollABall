using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class PortalToScene : MonoBehaviour
{
    [SerializeField] private string sceneName;          // Scene to load
    [SerializeField] private string playerTag = "Player";

    private bool playerInPortal;

    private void Update()
    {
        if (!playerInPortal || Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            playerInPortal = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            playerInPortal = false;
    }
}