using UnityEngine;
using TMPro; // Make sure TMP is included

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; // Singleton for easy access
    public TMP_Text scoreText;           // Drag your TMP Text here in Inspector
    private int score = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreText();
    }

    public void SubtractScore(int points)
    {
        score -= points;
        if (score < 0) score = 0;
        UpdateScoreText();
    }

    public int GetScore()
    {
        return score;
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
        else
        {
            Debug.LogWarning("⚠️ Score Text is NOT assigned in the Inspector!");
        }
    }
}
