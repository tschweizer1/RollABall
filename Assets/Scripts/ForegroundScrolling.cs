using UnityEngine;

public class ForegroundScrolling : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    // Use negative values (e.g., -0.2f to -0.5f) to move faster than the player
    [SerializeField] private float parallaxMultiplier = -0.3f; 
    
    private Vector3 lastCameraPosition;

    private void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
            
        lastCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxMultiplier, deltaMovement.y * 0.1f, 0);
        lastCameraPosition = cameraTransform.position;
    }
}