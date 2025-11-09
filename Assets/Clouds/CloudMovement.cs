using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 2f;
    public float destroyX = -15f;
    
    void Update()
    {
        // Move the cloud to the left
        transform.position = transform.position + (Vector3.left * speed) * Time.deltaTime;
        
        // Destroy the cloud when it goes off screen
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}