using UnityEngine;

public class Plane262Movement : MonoBehaviour
{
    public float speed = 5f;
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
    }
    
    void Update()
    {
        // Move left (toward the player)
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        // Check if plane is off screen and destroy it
        if (IsOffScreen())
        {
            Destroy(gameObject);
        }
    }
    
    bool IsOffScreen()
    {
        if (mainCamera == null) return false;
        
        // Convert plane position to viewport coordinates
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
        
        // Destroy when fully off the left side of screen
        return viewportPos.x < -0.1f;
    }
}