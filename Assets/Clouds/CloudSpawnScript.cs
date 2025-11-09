

using UnityEngine;

public class CloudSpawnScript : MonoBehaviour
{
    [Header("Cloud Prefabs")]
    public GameObject[] cloudPrefabs; // This creates the array slot in Inspector
    
    [Header("Spawn Settings")]
    public float minSpawnTime = 0.1f;
    public float maxSpawnTime = 8f;
    
    [Header("Position Settings")]
    public float spawnX = 22f; // Off-screen right
    public float minY = 1f; // Minimum height (your threshold)
    public float maxY = 4.5f; // Maximum height
    
    [Header("Cloud Settings")]
    public float minSpeed = 1.6f; // Clouds move slowly
    public float maxSpeed = 2f;
    public float destroyX = -15f;
    
    private float nextSpawnTime;
    private int lastCloudIndex = -1; // Track the last spawned cloud type
    
    void Start()
    {
        ScheduleNextSpawn();
    }
    
    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnCloud();
            ScheduleNextSpawn();
        }
    }
    
    void SpawnCloud()
    {
        // Pick random cloud type that's different from the last one
        int cloudIndex;
        
        if (cloudPrefabs.Length == 1)
        {
            // Only one cloud type available, can't avoid duplicates
            cloudIndex = 0;
        }
        else
        {
            // Keep picking until we get a different cloud
            do
            {
                cloudIndex = Random.Range(0, cloudPrefabs.Length);
            } while (cloudIndex == lastCloudIndex);
        }
        
        lastCloudIndex = cloudIndex; // Remember this for next spawn
        GameObject cloudPrefab = cloudPrefabs[cloudIndex];
        
        // Determine Y position based on which cloud it is
        float yPosition;
        if (cloudIndex == 2) // Element 2 is Cumulonimbus 3
        {
            yPosition = 4.85f; // Fixed height for Cumulonimbus 3
        }
        else if (cloudIndex == 3) // Element 3 is Cumulonimbus 4
        {
            yPosition = 4.85f; // Fixed height for Cumulonimbus 4 (adjust if different)
        }
        else
        {
            yPosition = Random.Range(minY, maxY); // Random for all others
        }
        
        Vector3 spawnPos = new Vector3(spawnX, yPosition, 0);
        
        // Spawn the cloud
        GameObject cloud = Instantiate(cloudPrefab, spawnPos, cloudPrefab.transform.rotation);
        
        // Add movement
        CloudMovement movement = cloud.AddComponent<CloudMovement>();
        movement.speed = Random.Range(minSpeed, maxSpeed);
        movement.destroyX = destroyX;
        
        // Random size for variety
        float scale = Random.Range(0.4f, 1f);
        
        // Special handling for index 3 - flip horizontally
        if (cloudIndex == 3)
        {
            cloud.transform.localScale = new Vector3(-scale, scale, scale);
        }
        else
        {
            cloud.transform.localScale = Vector3.one * scale;
        }
        
        // Random transparency (optional)
        SpriteRenderer sr = cloud.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Random.Range(0.5f, 0.9f);
            sr.color = c;
        }
    }
    
    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnTime, maxSpawnTime);
    }
}

