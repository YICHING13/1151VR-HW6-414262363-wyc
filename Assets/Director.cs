
using UnityEngine;
using TMPro;

public class Director : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;

    public float timeLeft = 60f;
    public int score = 0;

    public bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateUI();
    }

    void Update()
    {
        if (gameOver) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            gameOver = true;
            Time.timeScale = 0f;
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (gameOver) return;

        score += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;

        if (gameOver)
        {
            timerText.text = "Game Over!";
        }
        else
        {
            timerText.text = "Time: " +
                Mathf.CeilToInt(timeLeft);
        }
    }
}
