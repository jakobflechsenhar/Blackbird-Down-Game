
using UnityEngine;

public class Plane262MissileLauncher : MonoBehaviour
{
    [Header("Missile Settings")]
    public GameObject missilePrefab;
    public float missileSpawnDelay = 0.5f;
    public Vector3 missileOffset = new Vector3(0, -0.5f, 0);
    
    private bool hasFiredMissile = false;
    private bool isFullyOnScreen = false;
    private float timeWhenFullyOnScreen;
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
        hasFiredMissile = false; // Ensure it's reset
        isFullyOnScreen = false;
    }
    
    void Update()
    {
        // Check if plane is fully on screen
        if (!isFullyOnScreen && IsFullyOnScreen())
        {
            isFullyOnScreen = true;
            timeWhenFullyOnScreen = Time.time;
            Debug.Log($"{gameObject.name} is fully on screen at {Time.time}");
        }
        
        // Fire missile after delay (using Update instead of Invoke)
        if (isFullyOnScreen && !hasFiredMissile)
        {
            if (Time.time >= timeWhenFullyOnScreen + missileSpawnDelay)
            {
                FireMissile();
            }
        }
    }
    
    bool IsFullyOnScreen()
    {
        if (mainCamera == null) return false;
        
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return false;
        
        // Check if the RIGHT edge is on screen
        Vector3 rightEdge = transform.position + new Vector3(sr.bounds.extents.x, 0, 0);
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(rightEdge);
        
        // Fully on screen when right edge is inside screen
        return viewportPos.x <= 0.95f && viewportPos.x > 0;
    }
    
    void FireMissile()
    {
        if (hasFiredMissile || missilePrefab == null) 
        {
            Debug.Log($"{gameObject.name} tried to fire but: hasFired={hasFiredMissile}, prefab null={missilePrefab == null}");
            return;
        }
        
        hasFiredMissile = true;
        
        Vector3 spawnPos = transform.position + missileOffset;
        GameObject missile = Instantiate(missilePrefab, spawnPos, Quaternion.identity);
        
        Debug.Log($"{gameObject.name} FIRED missile at position {spawnPos}");
    }
}



/*
using UnityEngine;

public class Plane262MissileLauncher : MonoBehaviour
{
    [Header("Missile Settings")]
    public GameObject missilePrefab; // Your missile prefab
    public float missileSpawnDelay = 0.5f; // Delay after entering screen
    public Vector3 missileOffset = new Vector3(0, -0.5f, 0); // Spawn below plane
    
    private bool hasFiredMissile = false;
    private bool isFullyOnScreen = false;
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
    }
    
    void Update()
    {
        // Check if plane is fully on screen
        if (!isFullyOnScreen && IsFullyOnScreen())
        {
            isFullyOnScreen = true;
            // Fire missile after delay
            Invoke("FireMissile", missileSpawnDelay);
        }
    }
    
    bool IsFullyOnScreen()
    {
        if (mainCamera == null) return false;
        
        // Get the bounds of the sprite
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return false;
        
        // Check if the RIGHT edge of the plane is on screen
        Vector3 rightEdge = transform.position + new Vector3(sr.bounds.extents.x, 0, 0);
        Vector3 viewportPos = mainCamera.WorldToViewportPoint(rightEdge);
        
        // Fully on screen when right edge passes the right side of screen
        return viewportPos.x <= 0.95f; // Slightly inside the screen edge
    }
    
    void FireMissile()
    {
        if (hasFiredMissile || missilePrefab == null) return;
        
        hasFiredMissile = true;
        
        // Spawn missile below the plane
        Vector3 spawnPos = transform.position + missileOffset;
        GameObject missile = Instantiate(missilePrefab, spawnPos, Quaternion.identity);
        
        // Optional: Add sound effect here
        // AudioSource.PlayClipAtPoint(missileSound, spawnPos);
    }
}

*/