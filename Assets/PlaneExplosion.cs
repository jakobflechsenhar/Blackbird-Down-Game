







using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects
    
    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs
    
    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;
    
    private bool hasExploded = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the object AND its parent for "787" OR "262"
        GameObject hitObject = collision.gameObject;
        
        bool is787 = hitObject.name.Contains("787") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("787"));
        
        bool is262 = hitObject.name.Contains("262") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("262"));
        
        // NEW: Check for missiles
        bool isMissile = hitObject.name.Contains("Missile") || 
                        hitObject.GetComponent<Missile>() != null;
        
        if ((is787 || is262 || isMissile) && !hasExploded)
        {
            hasExploded = true;
            
            // Get the root object for proper cleanup
            GameObject rootPlane = hitObject.transform.root.gameObject;
            TriggerExplosion(rootPlane);
        }
    }

    void TriggerExplosion(GameObject otherPlane)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;
        
        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }
        
        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);
        
        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;
        
        // 5. Hide the other plane (787 or 262)
        if (otherPlane.GetComponent<SpriteRenderer>() != null)
            otherPlane.GetComponent<SpriteRenderer>().enabled = false;
        if (otherPlane.GetComponent<PolygonCollider2D>() != null)
            otherPlane.GetComponent<PolygonCollider2D>().enabled = false;
        
        // 6. Disable movement on both planes
        DisableMovement();
        if (otherPlane.GetComponent<Rigidbody2D>() != null)
        {
            otherPlane.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            otherPlane.GetComponent<Rigidbody2D>().isKinematic = true;
        }
        
        // 7. Destroy both planes after a short delay
        Destroy(otherPlane, 0.5f);
        Destroy(gameObject, 0.5f);
        
        // 8. Trigger Game Over (delay is handled in GameManager)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
    
    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                
                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }
                
                // Configure physics
                rb.gravityScale = debrisGravityScale;
                
                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;
                
                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();
                
                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);
                
                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);
                
                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }
    
    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }
        
        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}












/*
THIS WORKED WELL ONLY THE GAME OVER SCREEN CAME TOO QUICKLY AFTER EXPLOSION

using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects
    
    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs
    
    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;
    
    private bool hasExploded = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the object AND its parent for "787" OR "262"
        GameObject hitObject = collision.gameObject;
        
        bool is787 = hitObject.name.Contains("787") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("787"));
        
        bool is262 = hitObject.name.Contains("262") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("262"));
        
        // NEW: Check for missiles
        bool isMissile = hitObject.name.Contains("Missile") || 
                        hitObject.GetComponent<Missile>() != null;
        
        if ((is787 || is262 || isMissile) && !hasExploded)
        {
            hasExploded = true;
            
            // Get the root object for proper cleanup
            GameObject rootPlane = hitObject.transform.root.gameObject;
            TriggerExplosion(rootPlane);
        }
    }

    void TriggerExplosion(GameObject otherPlane)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;
        
        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }
        
        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);
        
        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;
        
        // 5. Hide the other plane (787 or 262)
        if (otherPlane.GetComponent<SpriteRenderer>() != null)
            otherPlane.GetComponent<SpriteRenderer>().enabled = false;
        if (otherPlane.GetComponent<PolygonCollider2D>() != null)
            otherPlane.GetComponent<PolygonCollider2D>().enabled = false;
        
        // 6. Disable movement on both planes
        DisableMovement();
        if (otherPlane.GetComponent<Rigidbody2D>() != null)
        {
            otherPlane.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            otherPlane.GetComponent<Rigidbody2D>().isKinematic = true;
        }
        
        // 7. Destroy both planes after a short delay
        Destroy(otherPlane, 0.5f);
        Destroy(gameObject, 0.5f);
        
        // 8. Trigger Game Over
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
    
    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                
                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }
                
                // Configure physics
                rb.gravityScale = debrisGravityScale;
                
                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;
                
                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();
                
                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);
                
                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);
                
                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }
    
    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }
        
        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}




/*
using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects
    
    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs
    
    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;
    
    private bool hasExploded = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the object AND its parent for "787" OR "262"
        GameObject hitObject = collision.gameObject;
        
        bool is787 = hitObject.name.Contains("787") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("787"));
        
        bool is262 = hitObject.name.Contains("262") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("262"));
        
        // NEW: Check for missiles
        bool isMissile = hitObject.name.Contains("Missile") || 
                        hitObject.GetComponent<Missile>() != null;
        
        if ((is787 || is262 || isMissile) && !hasExploded)
        {
            hasExploded = true;
            
            // Get the root object for proper cleanup
            GameObject rootPlane = hitObject.transform.root.gameObject;
            TriggerExplosion(rootPlane);
        }
    }

    void TriggerExplosion(GameObject otherPlane)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;
        
        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }
        
        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);
        
        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;
        
        // 5. Hide the other plane (787 or 262)
        if (otherPlane.GetComponent<SpriteRenderer>() != null)
            otherPlane.GetComponent<SpriteRenderer>().enabled = false;
        if (otherPlane.GetComponent<PolygonCollider2D>() != null)
            otherPlane.GetComponent<PolygonCollider2D>().enabled = false;
        
        // 6. Disable movement on both planes
        DisableMovement();
        if (otherPlane.GetComponent<Rigidbody2D>() != null)
        {
            otherPlane.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            otherPlane.GetComponent<Rigidbody2D>().isKinematic = true;
        }
        
        // 7. Destroy both planes after a short delay
        Destroy(otherPlane, 0.5f);
        Destroy(gameObject, 0.5f);
    }
    
    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                
                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }
                
                // Configure physics
                rb.gravityScale = debrisGravityScale;
                
                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;
                
                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();
                
                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);
                
                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);
                
                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }
    
    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }
        
        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}

*/


/*
using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects
    
    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs
    
    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;
    
    private bool hasExploded = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the object AND its parent for "787" OR "262"
        GameObject hitObject = collision.gameObject;
        
        bool is787 = hitObject.name.Contains("787") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("787"));
        
        bool is262 = hitObject.name.Contains("262") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("262"));
        
        if ((is787 || is262) && !hasExploded)
        {
            hasExploded = true;
            
            // Get the root object for proper cleanup
            GameObject rootPlane = hitObject.transform.root.gameObject;
            TriggerExplosion(rootPlane);
        }
    }

    void TriggerExplosion(GameObject otherPlane)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;
        
        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }
        
        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);
        
        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;
        
        // 5. Hide the other plane (787 or 262)
        if (otherPlane.GetComponent<SpriteRenderer>() != null)
            otherPlane.GetComponent<SpriteRenderer>().enabled = false;
        if (otherPlane.GetComponent<PolygonCollider2D>() != null)
            otherPlane.GetComponent<PolygonCollider2D>().enabled = false;
        
        // 6. Disable movement on both planes
        DisableMovement();
        if (otherPlane.GetComponent<Rigidbody2D>() != null)
        {
            otherPlane.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            otherPlane.GetComponent<Rigidbody2D>().isKinematic = true;
        }
        
        // 7. Destroy both planes after a short delay
        Destroy(otherPlane, 0.5f);
        Destroy(gameObject, 0.5f);
    }
    
    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                
                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }
                
                // Configure physics
                rb.gravityScale = debrisGravityScale;
                
                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;
                
                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();
                
                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);
                
                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);
                
                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }
    
    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }
        
        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}
*/




/*
using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects
    
    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs
    
    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;
    
    private bool hasExploded = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check the object AND its parent for "787"
        GameObject hitObject = collision.gameObject;
        
        bool is787 = hitObject.name.Contains("787") || 
                     (hitObject.transform.parent != null && 
                      hitObject.transform.parent.name.Contains("787"));
        
        if (is787 && !hasExploded)
        {
            hasExploded = true;
            
            // Get the root 787 object for proper cleanup
            GameObject root787 = hitObject.transform.root.gameObject;
            TriggerExplosion(root787);
        }
    }



    void TriggerExplosion(GameObject other787)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;
        
        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }
        
        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);
        
        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;
        
        // 5. Hide the 787
        if (other787.GetComponent<SpriteRenderer>() != null)
            other787.GetComponent<SpriteRenderer>().enabled = false;
        if (other787.GetComponent<PolygonCollider2D>() != null)
            other787.GetComponent<PolygonCollider2D>().enabled = false;
        
        // 6. Disable movement on both planes
        DisableMovement();
        if (other787.GetComponent<Rigidbody2D>() != null)
        {
            other787.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            other787.GetComponent<Rigidbody2D>().isKinematic = true;
        }
        
        // 7. Destroy both planes after a short delay
        Destroy(other787, 0.5f);
        Destroy(gameObject, 0.5f);
    }
    
    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);
                
                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));
                
                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }
                
                // Configure physics
                rb.gravityScale = debrisGravityScale;
                
                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;
                
                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();
                
                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);
                
                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);
                
                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }
    
    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }
        
        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}

/*
using UnityEngine;
using System.Collections;

public class PlaneExplosion : MonoBehaviour
{
    [Header("Explosion Effect")]
    public GameObject explosionEffectPrefab; // Your complete explosion with 3 effects

    [Header("Plane Debris Pieces")]
    public GameObject[] debrisPrefabs; // Your plane part prefabs

    [Header("Physics Settings")]
    public float debrisExplosionForce = 5f;
    public float debrisUpwardForce = 2f;
    public float debrisRotationForce = 50f;
    public float debrisGravityScale = 1.5f;

    private bool hasExploded = false;

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we hit the 787
        if (collision.gameObject.name.Contains("787") && !hasExploded)
        {
            hasExploded = true;
            TriggerExplosion(collision.gameObject);
        }
    }

    void TriggerExplosion(GameObject other787)
    {
        // 1. Get explosion position (between the two planes)
        Vector3 explosionPos = transform.position;

        // 2. Spawn the explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(explosionEffectPrefab, explosionPos, Quaternion.identity);
            // Destroy explosion effect after 5 seconds
            Destroy(explosion, 5f);
        }

        // 3. Spawn all debris pieces
        SpawnDebris(explosionPos);

        // 4. Hide the SR71 (this plane)
        if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;
        if (GetComponent<PolygonCollider2D>() != null)
            GetComponent<PolygonCollider2D>().enabled = false;

        // 5. Hide the 787
        if (other787.GetComponent<SpriteRenderer>() != null)
            other787.GetComponent<SpriteRenderer>().enabled = false;
        if (other787.GetComponent<PolygonCollider2D>() != null)
            other787.GetComponent<PolygonCollider2D>().enabled = false;

        // 6. Disable movement on both planes
        DisableMovement();
        if (other787.GetComponent<Rigidbody2D>() != null)
        {
            other787.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            other787.GetComponent<Rigidbody2D>().isKinematic = true;
        }

        // 7. Destroy both planes after a short delay
        Destroy(other787, 0.5f);
        Destroy(gameObject, 0.5f);
    }

    void SpawnDebris(Vector3 explosionCenter)
    {
        // Spawn each debris piece
        for (int i = 0; i < debrisPrefabs.Length; i++)
        {
            if (debrisPrefabs[i] != null)
            {
                // Calculate spawn position (slightly randomized around explosion center)
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = explosionCenter + new Vector3(randomOffset.x, randomOffset.y, 0);

                // Create the debris piece with random rotation
                GameObject debris = Instantiate(debrisPrefabs[i], spawnPos, Quaternion.Euler(0, 0, Random.Range(0, 360)));

                // Make sure it has a Rigidbody2D
                Rigidbody2D rb = debris.GetComponent<Rigidbody2D>();
                if (rb == null)
                {
                    rb = debris.AddComponent<Rigidbody2D>();
                }

                // Configure physics
                rb.gravityScale = debrisGravityScale;

                // Calculate explosion force direction (outward from center)
                Vector2 explosionDir = (debris.transform.position - explosionCenter).normalized;

                // Add randomness to the direction
                explosionDir += Random.insideUnitCircle * 0.5f;
                explosionDir.Normalize();

                // Apply forces
                Vector2 force = explosionDir * debrisExplosionForce;
                force.y += debrisUpwardForce; // Add upward force
                rb.AddForce(force, ForceMode2D.Impulse);

                // Add random rotation
                rb.AddTorque(Random.Range(-debrisRotationForce, debrisRotationForce), ForceMode2D.Impulse);

                // Optional: Destroy debris after 10 seconds to clean up scene
                Destroy(debris, 10f);
            }
        }
    }

    void DisableMovement()
    {
        // Disable any movement scripts on the SR71
        // Replace "YourMovementScriptName" with your actual script name
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            // Disable movement-related scripts but keep PlaneExplosion active
            if (script.GetType().Name != "PlaneExplosion")
            {
                script.enabled = false;
            }
        }

        // Stop physics movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
    }
}
*/