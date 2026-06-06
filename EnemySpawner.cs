using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnTime = 3f;

    void Start()
    {
        InvokeRepeating(
            nameof(SpawnEnemy),
            1f,
            spawnTime
        );
    }

    void SpawnEnemy()
    {
        Instantiate(
            enemyPrefab,
            transform.position,
            Quaternion.identity
        );
    }
}