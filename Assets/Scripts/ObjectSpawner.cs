
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject objectPrefab;
    public int amountToSpawn = 20;
    public float areaWidth = 50f;
    public float areaLength = 50f;
    public float buriedDepth = -1f;

    [Header("Ground Settings")]
    public LayerMask groundLayer;

    [Header("Spawn Area Visual")]
    public float outlineHeight = 20f;

    private Transform spawnedObjects;

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        // Verwijder oude objecten
        if (spawnedObjects != null)
        {
            Destroy(spawnedObjects.gameObject);
        }

        GameObject container = new GameObject("SpawnedObjects");
        spawnedObjects = container.transform;

        int spawned = 0;
        int attempts = 0;

        while (spawned < amountToSpawn &&
               attempts < amountToSpawn * 10)
        {
            attempts++;

            float randomX = Random.Range(
                -areaWidth / 2,
                areaWidth / 2
            );

            float randomZ = Random.Range(
                -areaLength / 2,
                areaLength / 2
            );

            Vector3 rayStart = transform.position +
                new Vector3(randomX, 1000f, randomZ);

            if (Physics.Raycast(
                rayStart,
                Vector3.down,
                out RaycastHit hit,
                2000f,
                groundLayer))
            {
                Vector3 spawnPosition =
                    hit.point - Vector3.up * buriedDepth;

                GameObject newObject = Instantiate(
                    objectPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                newObject.transform.SetParent(spawnedObjects);

                spawned++;
            }
        }

        Debug.Log("Aantal gespawnde cubes: " + spawned);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Vector3 size = new Vector3(
            areaWidth,
            outlineHeight,
            areaLength
        );

        Gizmos.DrawWireCube(transform.position, size);
    }
}
