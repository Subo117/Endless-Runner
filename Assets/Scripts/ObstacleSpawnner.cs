using System.Collections;
using UnityEngine;

public class ObstacleSpawnner : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefab;
    [SerializeField] float spawnTime = 1.5f;
    [SerializeField] Transform obstacleParent;
    [SerializeField] float spawnRange = 4f;
    private void Start()
    {
        StartCoroutine(SpawnObstacle());
    }

    IEnumerator SpawnObstacle()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnTime);
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRange, spawnRange), transform.position.y, transform.position.z);
            Instantiate(obstaclePrefab[Random.Range(0, obstaclePrefab.Length)], spawnPos, Random.rotation, obstacleParent);
        }
    }




}
