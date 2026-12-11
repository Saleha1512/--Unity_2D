using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D Instance { get; private set; }

    public Text scoreText;
    public GameObject gameOverPanel;
    private int coins;
    private bool ended;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        coins = 0;
        UpdateScore();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void AddCoin()
    {
        if (ended) return;
        coins++;
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Coins: " + coins;
    }

    public void GameOver()
    {
        if (ended) return;
        ended = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
