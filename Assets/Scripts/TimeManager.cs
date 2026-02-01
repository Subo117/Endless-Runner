using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] PlayerControl player;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float timeLimit = 5f;
    float currentTime;
    bool gameOver = false;

    private void Start()
    {
        currentTime = timeLimit;
    }

    public void IncreaseTime()
    {
        currentTime += 5;
    }

    private void Update()
    {
        if (gameOver) return;

        currentTime -= Time.deltaTime;
        timeText.text = "Time Remaining : " + currentTime.ToString("f2");
        if (currentTime <= 0)
        {
            GameOver();
        }
    }

    public bool isGameOver()
    {
        return gameOver;
    }
    void GameOver()
    {
        gameOver = true;
        player.enabled = false;
        gameOverText.SetActive(true);
        Time.timeScale = 0.1f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

    }
}
