using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] TimeManager timeManager;

    int score = 0;
    int scoreIncrement = 10;

    public void IncreaseScore()
    {
        if (timeManager.isGameOver()) return;
        score += scoreIncrement;
        text.text = "Score : " + score;
    }
}
