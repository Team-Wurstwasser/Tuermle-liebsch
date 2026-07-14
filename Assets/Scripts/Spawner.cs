using UnityEngine;

public class Spawner : MonoBehaviour
{
    private float spawnTimer;
    [SerializeField] private float spawnInterval;

    [SerializeField] private ObjectPooler pool;

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            spawnTimer = spawnInterval;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        GameObject spawnedObject = pool.GetPooledObject();
        spawnedObject.transform.position = transform.position;
        spawnedObject.SetActive(true);
    }
}
