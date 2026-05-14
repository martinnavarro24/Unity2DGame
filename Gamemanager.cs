using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int lives = 3;
    public int coinsNeededToWin = 5;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public GameObject winText;
    public GameObject loseText;

    void Start()
    {
        UpdateUI();

        winText.SetActive(false);
        loseText.SetActive(false);
    }

    public void AddScore()
    {
        score++;
        UpdateUI();

        if (score >= coinsNeededToWin)
        {
            WinGame();
        }
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            LoseGame();
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }

    void WinGame()
    {
        winText.SetActive(true);
        Time.timeScale = 0;
    }

    void LoseGame()
    {
        loseText.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}