using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UIElements;

public class ChunkGenerator : MonoBehaviour
{
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] ScoreManager scoreManager;

    [SerializeField] int chunkCount = 12;
    [SerializeField] Transform parentChunk;
    [SerializeField] int chunkSpeed = 10;
    [SerializeField] int minChunkSpeed = 2;


    List<GameObject> chunks = new List<GameObject>();

    Vector3 spawnChunkPosition;

    int chunkLength = 10;

    
    void Start()
    {
        SpawnChunk();
        scoreManager = FindFirstObjectByType<ScoreManager>();

    }

    void Update()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(Vector3.back * chunkSpeed * Time.deltaTime);
            DestroyChunk(chunk);
        }
    }

    public void ChangeMoveSpeed(int speedToChange)
    {
        chunkSpeed += speedToChange;

        if (chunkSpeed < minChunkSpeed)
        {
            chunkSpeed = minChunkSpeed;
        }
    }

    void SpawnChunk()
    {
        for (int i = 0; i < chunkCount; i++)
        {
            spawnChunkPosition = transform.position + new Vector3(0, 0, i * chunkLength);
            GameObject chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
            GameObject newChunkGO = Instantiate(chunkToSpawn, spawnChunkPosition, Quaternion.identity, parentChunk);
            chunks.Add(newChunkGO);

        }
    }

    void DestroyChunk(GameObject chunk)
    {
        if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
        {
            chunks.Remove(chunk);
            Destroy(chunk);
            spawnChunkPosition = chunks[chunks.Count - 1].transform.position + new Vector3(0, 0, chunkLength);
            GameObject chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
            GameObject newChunk = Instantiate(chunkToSpawn, spawnChunkPosition, Quaternion.identity, parentChunk);
            chunks.Add(newChunk);


        }
    }




}
