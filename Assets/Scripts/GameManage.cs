using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManage : MonoBehaviour
{
    public Text scoreText;
    public Text messageText;
    public Text distanceText;

    public GameObject startPanel;
    public GameObject gameOverPanel;

    public Text gameOverText;
    public Text finalScoreText;

    public Transform player;

    public float winDistance = 276f;

    private int score = 0;
    private float distance = 0f;

    private bool gameOver = false;
    private bool gameStarted = false;
    private bool hasWon = false;

    // IMPORTANT :
    // false = afficher StartPanel
    // true = commencer directement après reload
    private static bool startDirectlyAfterReload = false;

    void Start()
    {
        Time.timeScale = 0f;

        score = 0;
        distance = 0f;
        gameOver = false;
        gameStarted = false;
        hasWon = false;

        UpdateScoreText();
        UpdateDistanceText();

        if (messageText != null)
            messageText.text = "";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (startDirectlyAfterReload)
        {
            // Cas Restart : commencer directement
            startDirectlyAfterReload = false;

            if (startPanel != null)
                startPanel.SetActive(false);

            StartGame();
        }
        else
        {
            // Cas Quit ou premier lancement : afficher menu
            if (startPanel != null)
                startPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (!gameStarted || gameOver || hasWon)
            return;

        if (player != null)
        {
            distance = player.position.z;

            if (distance < 0)
                distance = 0;

            UpdateDistanceText();

            if (distance >= winDistance)
            {
                WinGame();
            }
        }
    }

    public void StartGame()
    {
        gameStarted = true;
        gameOver = false;
        hasWon = false;

        if (startPanel != null)
            startPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void AddCoin()
    {
        if (gameOver || !gameStarted || hasWon)
            return;

        score = score + 10;
        UpdateScoreText();
        ShowTemporaryMessage("+10 Coin !");
    }

    public void AddBonus()
    {
        if (gameOver || !gameStarted || hasWon)
            return;

        score = score + 2;
        UpdateScoreText();
        ShowTemporaryMessage("+2 Bonus !");
    }

    public void RemoveScore()
    {
        if (gameOver || !gameStarted || hasWon)
            return;

        score = score - 1;

        if (score <= 0)
        {
            score = 0;
            UpdateScoreText();
            GameOver();
        }
        else
        {
            UpdateScoreText();
            ShowTemporaryMessage("-1 Score !");
        }
    }

    public void HitObstacle()
    {
        if (gameOver || !gameStarted || hasWon)
            return;

        GameOver();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score : " + score;
    }

    void UpdateDistanceText()
    {
        if (distanceText != null)
            distanceText.text = "Distance : " + Mathf.FloorToInt(distance) + " m";
    }

    void ShowTemporaryMessage(string message)
    {
        if (messageText != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowMessage(message));
        }
    }

    IEnumerator ShowMessage(string message)
    {
        messageText.text = message;

        yield return new WaitForSeconds(1f);

        if (!gameOver && !hasWon && messageText != null)
            messageText.text = "";
    }

    public void GameOver()
    {
        gameOver = true;
        gameStarted = false;

        if (messageText != null)
            messageText.text = "";

        if (gameOverText != null)
            gameOverText.text = "GAME OVER";

        if (finalScoreText != null)
            finalScoreText.text =
                "Score final : " + score +
                "\nDistance : " + Mathf.FloorToInt(distance) + " m";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void WinGame()
    {
        hasWon = true;
        gameStarted = false;

        if (messageText != null)
            messageText.text = "";

        if (gameOverText != null)
            gameOverText.text = "YOU WIN!";

        if (finalScoreText != null)
            finalScoreText.text =
                "Score final : " + score +
                "\nDistance : " + Mathf.FloorToInt(distance) + " m";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        // Restart = recharge la scène et démarre directement
        startDirectlyAfterReload = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        // Quit = recharge la scène et revient au menu Start Game
        startDirectlyAfterReload = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}