using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 5f;
    public Vector2 spawnAreaMin;
    public Vector2 spawnAreaMax;

    private float spawnTimer;
    
    public int quantidadeInimigos = 1;

    public void AumentarQuantidadeDeInimigos()
    {
        quantidadeInimigos += 1;
    }


    void Start()
    {
        spawnTimer = spawnInterval; 
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemies(); 
            spawnTimer = spawnInterval; 
        }
    }

    void SpawnEnemies()
    {
        if (enemyPrefabs.Length == 0) return;

        for (int i = 0; i < quantidadeInimigos; i++)
        {
            int index = Random.Range(0, enemyPrefabs.Length);
            GameObject enemyToSpawn = enemyPrefabs[index];

            Vector2 spawnPos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );

            Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);
        }
    }

}