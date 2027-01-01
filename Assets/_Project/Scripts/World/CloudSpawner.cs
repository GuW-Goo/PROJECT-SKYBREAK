using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private VFXPoolManager vfxPoolManager;
    [SerializeField] private GameObject cloudPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawnInterval = 2f;
    [SerializeField] private float maxSpawnInterval = 5f;
    [SerializeField] private float spawnRangeX = 10f;

    private float timer;
    private float nextSpawnTime;

    private void Start()
    {
        SpawnCloud();
        SetNextSpawnTime();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= nextSpawnTime)
        {
            SpawnCloud();

            timer = 0;
            SetNextSpawnTime();
        }
    }

    private void SpawnCloud()
    {
        Vector3 spawnPosition = transform.position;

        spawnPosition.x += Random.Range(-spawnRangeX, spawnRangeX);

        GameObject cloud = vfxPoolManager.GetVFX(cloudPrefab);

        cloud.transform.position = spawnPosition;
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Vector3 left = transform.position + Vector3.left * spawnRangeX;
        Vector3 right = transform.position + Vector3.right * spawnRangeX;

        Gizmos.DrawLine(left, right);
        Gizmos.DrawSphere(left, 0.2f);
        Gizmos.DrawSphere(right, 0.2f);
    }
}
