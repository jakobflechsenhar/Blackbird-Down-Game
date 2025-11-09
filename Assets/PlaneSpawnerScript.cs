
using UnityEngine;

public class PlaneSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] planePrefabs; // Array for BOTH 787 and 262
    public float spawnInterval = 3f; // Time between spawns
    public float firstSpawnDelay = 2f; // Wait before first spawn
    
    [Header("Spawn Position")]
    public float spawnDistance = 15f; // How far ahead to spawn
    public float minHeight = -3f; // Minimum Y position
    public float maxHeight = 3f; // Maximum Y position
    
    [Header("Movement")]
    public float planeSpeed = 5f; // Speed of planes moving toward player
    
    private float nextSpawnTime;
    private Transform playerTransform; // Reference to SR71
    
    void Start()
    {
        // Find the SR71 player plane
        GameObject player = GameObject.Find("SR71"); // Replace with your SR71's name
        if (player != null)
        {
            playerTransform = player.transform;
        }
        
        // Set first spawn time
        nextSpawnTime = Time.time + firstSpawnDelay;
    }
    
    void Update()
    {
        // Check if it's time to spawn
        if (Time.time >= nextSpawnTime)
        {
            SpawnPlane();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }
    
    void SpawnPlane()
    {
        if (planePrefabs == null || planePrefabs.Length == 0) return;
        
        // RANDOMLY CHOOSE which plane type to spawn
        int randomIndex = Random.Range(0, planePrefabs.Length);
        GameObject planeToSpawn = planePrefabs[randomIndex];
        
        if (planeToSpawn == null) return;
        
        // Calculate spawn position
        float randomY = Random.Range(minHeight, maxHeight);
        Vector3 spawnPosition;
        
        if (playerTransform != null)
        {
            // Spawn relative to player position
            spawnPosition = playerTransform.position + new Vector3(spawnDistance, randomY, 0);
        }
        else
        {
            // Fallback if no player found
            spawnPosition = new Vector3(spawnDistance, randomY, 0);
        }
        
        // Create the plane
        GameObject newPlane = Instantiate(planeToSpawn, spawnPosition, Quaternion.identity);
        
        // The movement script should already be on the prefab
        // But if you need to add it dynamically, check which type it is:
        if (newPlane.name.Contains("787"))
        {
            // It should already have Plane787Movement
        }
        else if (newPlane.name.Contains("262"))
        {
            // It should already have Plane262Movement
        }
    }
}





/*
using UnityEngine;

public class PlaneSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject plane787Prefab; // Your 787 prefab
    public float spawnInterval = 3f; // Time between spawns
    public float firstSpawnDelay = 2f; // Wait before first spawn
    
    [Header("Spawn Position")]
    public float spawnDistance = 15f; // How far ahead to spawn
    public float minHeight = -3f; // Minimum Y position
    public float maxHeight = 3f; // Maximum Y position
    
    [Header("Movement")]
    public float planeSpeed = 5f; // Speed of 787s moving toward player
    
    private float nextSpawnTime;
    private Transform playerTransform; // Reference to SR71
    
    void Start()
    {
        // Find the SR71 player plane
        GameObject player = GameObject.Find("SR71"); // Replace with your SR71's name
        if (player != null)
        {
            playerTransform = player.transform;
        }
        
        // Set first spawn time
        nextSpawnTime = Time.time + firstSpawnDelay;
    }
    
    void Update()
    {
        // Check if it's time to spawn
        if (Time.time >= nextSpawnTime)
        {
            SpawnPlane();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }
    
    void SpawnPlane()
    {
        if (plane787Prefab == null) return;
        
        // Calculate spawn position
        float randomY = Random.Range(minHeight, maxHeight);
        Vector3 spawnPosition;
        
        if (playerTransform != null)
        {
            // Spawn relative to player position
            spawnPosition = playerTransform.position + new Vector3(spawnDistance, randomY, 0);
        }
        else
        {
            // Fallback if no player found
            spawnPosition = new Vector3(spawnDistance, randomY, 0);
        }
        
        // Create the 787
        GameObject new787 = Instantiate(plane787Prefab, spawnPosition, Quaternion.identity);
        
        // Add movement to the 787
        Plane787Movement movement = new787.AddComponent<Plane787Movement>();
        movement.speed = planeSpeed;
    }
}

// Simple movement script for the 787s
public class Plane787Movement : MonoBehaviour
{
    public float speed = 5f;
    
    void Update()
    {
        // Move left (toward the player)
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        // Destroy if too far behind the player (off screen)
        if (transform.position.x < -20f)
        {
            Destroy(gameObject);
        }
    }
}
*/