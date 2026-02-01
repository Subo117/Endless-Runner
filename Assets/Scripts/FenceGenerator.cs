using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FenceGenerator : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float appleSpawnChance = 0.3f;
    [SerializeField] float coinSpawnChance = 0.5f;
    [SerializeField] float[] lanes = { -2.5f, 0f, 2.5f };
    [SerializeField] int coinSpacing = 2;
    [SerializeField] float trackLength = 10f;

 

    List<int> availableLanes = new List<int> { 0, 1, 2 };



    private void Start()
    {
        SpawnFence();
        SpawnApple();
        SpawnCoin();
    }


    void SpawnFence()
    {

        int fenceToGenerate = Random.Range(0, lanes.Length);
        for (int i = 0; i < fenceToGenerate; i++)
        {
            if (availableLanes.Count == 0) break;
            int selectedLane = SelectLane();


            Vector3 fencePos = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, fencePos, Quaternion.identity, this.transform);
        }

    }

    void SpawnApple()
    {
        if (Random.value > appleSpawnChance) return;
        if (availableLanes.Count == 0) return;
        int selectedLane = SelectLane();
        Vector3 applePos = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Instantiate(applePrefab, applePos, Quaternion.identity, this.transform).GetComponent<Apple>();
        
    }
    void SpawnCoin()
    {
        if (Random.value > coinSpawnChance) return;
        if (availableLanes.Count == 0) return;
        int selectedLane = SelectLane();

        int maxCoins = 5;
        int coins = Random.Range(0, maxCoins + 1);

        float startPosZ = transform.position.z - trackLength / 2f + 1;

        for (int i = 0; i < coins; i++)
        {
            Vector3 coinPos = new Vector3(lanes[selectedLane], transform.position.y, startPosZ + i * coinSpacing);
            Instantiate(coinPrefab, coinPos, Quaternion.identity, this.transform).GetComponent<Coin>();
            

        }


    }

    int SelectLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }

}
