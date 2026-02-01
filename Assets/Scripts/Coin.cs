using UnityEngine;

public class Coin : Pickups
{
    ScoreManager scoreManager;

    
    private void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    protected override void OnPickup()
    {
        scoreManager.IncreaseScore();
    }
}
