
using UnityEngine;

public class SR71Script : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public ParticleSystem afterburnerEffect; // ADD THIS LINE
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Optional: Auto-assign if not set
        if (myRigidbody == null)
            myRigidbody = GetComponent<Rigidbody2D>();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
            
            // ADD THESE LINES - Play the particle effect
            if (afterburnerEffect != null)
            {
                afterburnerEffect.Stop();  // Stop any existing particles
                afterburnerEffect.Play();  // Play new burst
            }
        }
    }
}



/*
using UnityEngine;

public class SR71Script : MonoBehaviour
{

    public Rigidbody2D myRigidbody;
    public float flapStrength;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) == true)
                {
                myRigidbody.linearVelocity = Vector2.up * flapStrength;
                }

    }
}
*/