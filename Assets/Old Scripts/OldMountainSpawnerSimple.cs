using UnityEngine;

public class MountainSpawnerSimple : MonoBehaviour
{
    public GameObject[] mountainPrefabs;
    public float mountainScale = 5f;
    public float spawnDelay = 4f; // Time between spawn batches
    
    private float nextAvailableX = 28f;  // Track where next mountain can spawn
    
    void Start()
    {
        InvokeRepeating("SpawnMultipleMountains", 0.1f, spawnDelay);
    }
    
    void SpawnMultipleMountains()
    {
        // Spawn 2-3 mountains at once for overlapping
        int spawnCount = Random.Range(1, 3);
        
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnMountain();
        }
    }
    
    void SpawnMountain()
    {
        if (mountainPrefabs.Length == 0) return;
        
        int randomIndex = Random.Range(0, mountainPrefabs.Length);
        GameObject mountainToSpawn = mountainPrefabs[randomIndex];
        
        float yPosition;
        if (randomIndex == 3 || randomIndex == 4 | randomIndex == 0)
        {
            yPosition = -4.85f;
        }
        else
        {
            yPosition = Random.Range(-4.4f, -5.5f);
        }
        
        // No overlap: either immediate follow or gap
        float xPosition = nextAvailableX + Random.Range(0f, 5f);  // 0 = immediate, 5 = gap
        
        // Reset if too far off screen
        if (xPosition > 30f)
        {
            xPosition = 16f;
        }
        
        nextAvailableX = xPosition + (10f * mountainScale);  // Reserve space for this mountain's width
        
        Vector3 position = new Vector3(xPosition, yPosition, 0);
        
        GameObject newMountain = Instantiate(mountainToSpawn, position, Quaternion.identity);
        newMountain.transform.localScale = Vector3.one * mountainScale;
        
        MountainMover mover = newMountain.AddComponent<MountainMover>();
        mover.speed = 2f;
    }
}

/*
using UnityEngine;

public class MountainSpawnerSimple : MonoBehaviour
{
    public GameObject[] mountainPrefabs;
    public float mountainScale = 5f;
    public float spawnDelay = 2f;  // Time between spawn batches
    
    void Start()
    {
        InvokeRepeating("SpawnMultipleMountains", 0.1f, spawnDelay);
    }
    
    void SpawnMultipleMountains()
    {
        // Spawn 2-3 mountains at once for overlapping
        int spawnCount = Random.Range(1, 3);
        
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnMountain();
        }
    }
    
    void SpawnMountain()
    {
        if (mountainPrefabs.Length == 0) return;
        
        int randomIndex = Random.Range(0, mountainPrefabs.Length);
        GameObject mountainToSpawn = mountainPrefabs[randomIndex];
        
        float yPosition;
        if (randomIndex == 3 || randomIndex == 4 | randomIndex == 0)
        {
            yPosition = -4.85f;
        }
        else
        {
            yPosition = Random.Range(-4.4f, -5.5f);
        }
        
        // Vary X position slightly for overlapping
        float xPosition = 16f;
        
        Vector3 position = new Vector3(xPosition, yPosition, 0);
        
        GameObject newMountain = Instantiate(mountainToSpawn, position, Quaternion.identity);
        newMountain.transform.localScale = Vector3.one * mountainScale;
        
        MountainMover mover = newMountain.AddComponent<MountainMover>();
        mover.speed = 2f;
    }
}
*/

/*
using UnityEngine;

public class MountainSpawnerSimple : MonoBehaviour
{
    public GameObject[] mountainPrefabs;
    public float spawnTimer = 0.000001f;
    public float mountainScale = 10f;
    
    void Start()
    {
        InvokeRepeating("SpawnMountain", 2f, spawnTimer);
    }
    
    void SpawnMountain()
    {
        if (mountainPrefabs.Length == 0) return;
        
        int randomIndex = Random.Range(0, mountainPrefabs.Length);
        GameObject mountainToSpawn = mountainPrefabs[randomIndex];
        
        // Different Y position based on which element
        float yPosition;
        if (randomIndex == 3 || randomIndex == 4)
        {
            yPosition = -4.85f;  // Fixed position for elements 3 and 4
        }
        else
        {
            yPosition = Random.Range(-4.45f, -5.5f);  // Random range for all others
        }
        
        Vector3 position = new Vector3(12f, yPosition, 0);
        
        GameObject newMountain = Instantiate(mountainToSpawn, position, Quaternion.identity);
        newMountain.transform.localScale = Vector3.one * mountainScale;
        
        MountainMover mover = newMountain.AddComponent<MountainMover>();
        mover.speed = 2f;
    }
}
*/



/*
using UnityEngine;

public class MountainSpawnerSimple : MonoBehaviour
{
    public GameObject[] mountainPrefabs;
    public float spawnTimer = 0.0001f;
    public float mountainScale = 5f;

    void Start()
    {
        InvokeRepeating("SpawnMountain", 2f, spawnTimer);
    }

    void SpawnMountain()
    {
        if (mountainPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, mountainPrefabs.Length);
        GameObject mountainToSpawn = mountainPrefabs[randomIndex];

        float randomY = Random.Range(-4.4f, -5.5f);
        Vector3 position = new Vector3(12f, randomY, 0);

        GameObject newMountain = Instantiate(mountainToSpawn, position, Quaternion.identity);

        MountainMover mover = newMountain.AddComponent<MountainMover>();
        mover.speed = 2f;
    }
}
*/