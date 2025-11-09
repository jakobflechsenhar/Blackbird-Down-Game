using UnityEngine;

public class Missile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    
    [Header("Effects")]
    public GameObject exhaustEffectPrefab;
    public Vector3 exhaustOffset = new Vector3(0.5f, 0, 0); // Adjust based on missile direction
    
    private GameObject exhaustEffect;
    
    void Start()
    {
        // Create exhaust effect
        if (exhaustEffectPrefab != null)
        {
            // Spawn at missile position with offset
            Vector3 exhaustPos = transform.position + exhaustOffset;
            exhaustEffect = Instantiate(exhaustEffectPrefab, exhaustPos, Quaternion.identity);
            
            // Make it follow the missile (parent it)
            exhaustEffect.transform.SetParent(transform);
            
            Debug.Log("Exhaust effect created");
        }
        else
        {
            Debug.LogWarning("No exhaust effect prefab assigned to missile!");
        }
    }
    
    void Update()
    {
        // Move left
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        // Destroy if off screen
        if (IsOffScreen())
        {
            DestroyMissile();
        }
    }
    
    bool IsOffScreen()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return false;
        
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
        return viewportPos.x < -0.1f;
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        DestroyMissile();
    }
    
    void DestroyMissile()
    {
        // Unparent the exhaust effect before destroying
        if (exhaustEffect != null)
        {
            exhaustEffect.transform.SetParent(null);
            // Let the particle system fade out naturally
            ParticleSystem ps = exhaustEffect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Stop();
                Destroy(exhaustEffect, ps.main.startLifetime.constantMax);
            }
            else
            {
                Destroy(exhaustEffect);
            }
        }
        
        Destroy(gameObject);
    }
}



/*
using UnityEngine;

public class Missile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f; // Faster than planes
    
    [Header("Effects")]
    public GameObject exhaustEffectPrefab; // Your particle effect
    private GameObject exhaustEffect;
    
    void Start()
    {
        // Create exhaust effect attached to missile
        if (exhaustEffectPrefab != null)
        {
            exhaustEffect = Instantiate(exhaustEffectPrefab, transform);
            // Position it at the back of the missile
            exhaustEffect.transform.localPosition = new Vector3(0.5f, 0, 0); // Adjust X based on your missile
        }
    }
    
    void Update()
    {
        // Move left in a straight line
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        // Destroy if off screen
        if (IsOffScreen())
        {
            if (exhaustEffect != null)
                Destroy(exhaustEffect);
            Destroy(gameObject);
        }
    }
    
    bool IsOffScreen()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return false;
        
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
        return viewportPos.x < -0.1f; // Off the left side
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Destroy missile if it hits anything (it will trigger explosion via SR71's script)
        if (exhaustEffect != null)
            Destroy(exhaustEffect);
        Destroy(gameObject);
    }
}

*/