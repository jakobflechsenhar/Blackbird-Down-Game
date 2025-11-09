using UnityEngine;

public class Cumu2MoveScript : MonoBehaviour
{

    public float moveSpeed = 3; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

       transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;

    }
}
