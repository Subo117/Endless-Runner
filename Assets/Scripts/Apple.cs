using Unity.VisualScripting;
using UnityEngine;

public class Apple : Pickups
{
    [SerializeField] int speedIncrement = 2;

    ChunkGenerator chunkGenerator;
    TimeManager timeManager;

    private void Start()
    {
        chunkGenerator = FindFirstObjectByType<ChunkGenerator>();
        timeManager = FindFirstObjectByType<TimeManager>();
    }

    protected override void OnPickup()
    {
        chunkGenerator.ChangeMoveSpeed(speedIncrement);
        timeManager.IncreaseTime();

    }
}
