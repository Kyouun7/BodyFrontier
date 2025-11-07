using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyToSpawn;

    public float timeToSpawn;

    private float spawnCounter;


    private Transform playerTransform;

    public Transform minSpawnPoint;
    public Transform maxSpawnPoint;
    private float despawnDistance;

    public int checkEnemyPerFrame;
    private int enemyToCheck = 0;

    private List<GameObject> spawnedEnemies = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnCounter = timeToSpawn;
        playerTransform = PlayerHealth.instance.transform;
        despawnDistance = Vector3.Distance(transform.position, maxSpawnPoint.position) +  5f;
    }

    // Update is called once per frame
    void Update()
    {
        spawnCounter -= Time.deltaTime;
        if (spawnCounter <= 0)
        {
            spawnCounter = timeToSpawn;
            GameObject enemy = Instantiate(enemyToSpawn, SelectSpawnPoint(), transform.rotation);
            spawnedEnemies.Add(enemy);
        }
        transform.position = playerTransform.position;

        for (int i = 0; i < checkEnemyPerFrame; i++)
        {
            if (spawnedEnemies.Count <= enemyToCheck)
            {
                enemyToCheck = 0;
                break;
            }
            GameObject enemy = spawnedEnemies[enemyToCheck];
            if (enemy == null)
            {
                spawnedEnemies[enemyToCheck] = spawnedEnemies[spawnedEnemies.Count - 1];
                spawnedEnemies.RemoveAt(spawnedEnemies.Count - 1);
                continue;
            }

            if (Vector3.Distance(transform.position, enemy.transform.position) > despawnDistance)
            {
                Destroy(enemy);
                spawnedEnemies[enemyToCheck] = spawnedEnemies[spawnedEnemies.Count - 1];
                spawnedEnemies.RemoveAt(spawnedEnemies.Count - 1);
                continue;
            }
            enemyToCheck++;
        }

        
        Debug.Log(enemyToCheck);
    }
    
    public Vector3 SelectSpawnPoint()
    {
        Vector3 spawnPoint = Vector3.zero;
        bool randomSpawn = Random.Range(0f, 1f) > .5f;
        if (randomSpawn)
        {
            spawnPoint.y = Random.Range(minSpawnPoint.position.y, maxSpawnPoint.position.y);
            if (Random.Range(0f, 1f) > .5f)
            {
                spawnPoint.x = minSpawnPoint.position.x;
            }
            else
            {
                spawnPoint.x = maxSpawnPoint.position.x;
            }
        }
        else
        {
            spawnPoint.x = Random.Range(minSpawnPoint.position.x, maxSpawnPoint.position.x);
            if (Random.Range(0f, 1f) > .5f)
            {
                spawnPoint.y = minSpawnPoint.position.y;
            }
            else
            {
                spawnPoint.y = maxSpawnPoint.position.y;
            }
        }
        return spawnPoint;
    }
}
