using UnityEngine;

public class BoundaryCheck : MonoBehaviour
{
    [Header("Boundary Settings")]
    public float topBoundary = 10f;
    public float bottomBoundary = -10f;
    
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
    }
    
    void Update()
    {
        CheckBoundaries();
    }
    
    void CheckBoundaries()
    {
        // Option 1: Use world position
        if (transform.position.y > topBoundary || transform.position.y < bottomBoundary)
        {
            Debug.Log("Out of bounds!");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
        }
        
        // Option 2: Use viewport (0-1 range)
        /*
        if (mainCamera != null)
        {
            Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
            if (viewportPos.y > 1.1f || viewportPos.y < -0.1f)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
        */
    }
    
    // Visual helper in Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(-20, topBoundary, 0), new Vector3(20, topBoundary, 0));
        Gizmos.DrawLine(new Vector3(-20, bottomBoundary, 0), new Vector3(20, bottomBoundary, 0));
    }
}