using UnityEngine;

public class MountainMover : MonoBehaviour
{
    public float speed = 1f;
    
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}