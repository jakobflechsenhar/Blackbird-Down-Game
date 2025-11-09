





using UnityEngine;

public class MountainSpawnerBottomAligned : MonoBehaviour
{
    [Header("Mountain Prefabs")]
    public GameObject[] mountainPrefabs;
    
    [Header("Spawn Settings")]
    public float minSpawnTime = 3f;
    public float maxSpawnTime = 10f;
    
    [Header("Cluster Settings")]
    public int minMountainsPerCluster = 2;
    public int maxMountainsPerCluster = 5;
    public float mountainWidth = 10f; // Approximate width of mountains for overlap calculation
    
    [Header("Position Settings")]
    public float spawnX = 22f;
    public float bottomEdgeMaxY = -5.05f; // The highest point the BOTTOM of mountains can be
    public float lowerRange = 0.15f; // How much lower the bottom can go
    
    [Header("Mountain Settings")]
    public float minSpeed = 1.85f;
    public float maxSpeed = 2f;
    public float destroyX = -25f;
    
    [Header("Visual Settings")]
    public float minScale = 1f;
    public float maxScale = 2f;
    public int minSortOrder = 0;
    public int maxSortOrder = 1;
    
    private float nextSpawnTime;
    private int spawnCount = 0;
    private int lastMountainIndex = -1; // Track the last spawned mountain type
    
    void Start()
    {
        if (mountainPrefabs.Length == 0)
        {
            Debug.LogError("NO MOUNTAIN PREFABS ASSIGNED!");
            return;
        }
        
        SpawnMountainCluster();
        ScheduleNextSpawn();
    }
    
    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnMountainCluster();
            ScheduleNextSpawn();
        }
    }
    
    void SpawnMountainCluster()
    {
        // Determine how many mountains in this cluster
        int clusterSize = Random.Range(minMountainsPerCluster, maxMountainsPerCluster + 1);
        
        // Pick a consistent speed for the whole cluster so they move together
        float clusterSpeed = Random.Range(minSpeed, maxSpeed);
        
        float currentX = spawnX;
        
        for (int i = 0; i < clusterSize; i++)
        {
            SpawnMountain(currentX, clusterSpeed);
            
            // Calculate offset for next mountain in cluster
            if (i < clusterSize - 1) // Don't calculate offset for last mountain
            {
                // Next mountain spawns when this one is 70-90% through
                float overlapAmount = mountainWidth * Random.Range(0.6f, 0.99f);
                currentX += overlapAmount;
            }
        }
    }
    
    void SpawnMountain(float xPosition, float speed)
    {
        if (mountainPrefabs.Length == 0) return;
        
        spawnCount++;
        
        // Pick random mountain that's different from the last one
        int mountainIndex;
        if (mountainPrefabs.Length == 1)
        {
            // Only one prefab available, can't avoid duplicates
            mountainIndex = 0;
        }
        else
        {
            // Keep picking until we get a different one
            do
            {
                mountainIndex = Random.Range(0, mountainPrefabs.Length);
            } while (mountainIndex == lastMountainIndex);
        }
        
        lastMountainIndex = mountainIndex; // Remember this for next time
        GameObject mountainPrefab = mountainPrefabs[mountainIndex];
        
        float scale = Random.Range(minScale, maxScale);
        
        // Create temporary instance to measure bounds
        GameObject tempMountain = Instantiate(mountainPrefab, Vector3.zero, Quaternion.identity);
        tempMountain.transform.localScale = new Vector3(scale, scale, 1);
        
        // Get the sprite bounds
        SpriteRenderer sr = tempMountain.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = tempMountain.GetComponentInChildren<SpriteRenderer>();
        
        float halfHeight = 0;
        if (sr != null && sr.sprite != null)
        {
            // Calculate actual half-height after scaling
            halfHeight = sr.sprite.bounds.extents.y * scale;
        }
        
        // Destroy temp object
        DestroyImmediate(tempMountain);
        
        // Calculate Y position so BOTTOM EDGE is at or below bottomEdgeMaxY
        float bottomY = bottomEdgeMaxY - Random.Range(0, lowerRange);
        float centerY = bottomY + halfHeight; // Center = bottom + half height
        
        Vector3 spawnPos = new Vector3(xPosition, centerY, 0);
        
        // Create the actual mountain
        GameObject mountain = Instantiate(mountainPrefab, spawnPos, Quaternion.identity);
        mountain.name = $"Mountain_{spawnCount}";
        mountain.transform.localScale = new Vector3(scale, scale, 1);
        
        Debug.Log($"Mountain #{spawnCount}: scale={scale:F2}, bottom at Y={bottomY:F2}, center at Y={centerY:F2}");
        
        // Add movement with cluster speed
        MountainMovement movement = mountain.GetComponent<MountainMovement>();
        if (movement == null)
        {
            movement = mountain.AddComponent<MountainMovement>();
        }
        movement.speed = speed; // Use the cluster's consistent speed
        movement.destroyX = destroyX;
        
        // Visual settings
        sr = mountain.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = mountain.GetComponentInChildren<SpriteRenderer>();
            
        if (sr != null)
        {
            sr.sortingOrder = Random.Range(minSortOrder, maxSortOrder);
            Color c = sr.color;
            c.a = Random.Range(0.9f, 1f);
            sr.color = c;
        }
    }
    
    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnTime, maxSpawnTime);
    }
    
    [ContextMenu("Force Spawn Mountain Now")]
    void ForceSpawn()
    {
        SpawnMountainCluster();
    }
}



